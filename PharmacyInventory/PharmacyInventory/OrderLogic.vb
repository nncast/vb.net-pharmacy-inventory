' Order operations. Each one runs in a single database transaction, so an
' order and its lines are either both written or neither is. Rule violations
' are thrown as ApplicationException with a message that can be shown to the
' user as it is; the forms only check their own controls before calling in.
Module OrderLogic

    ' One line of the order cart.
    Public Class CartLine
        Public ProductID As Integer
        Public Name As String
        Public Qty As Integer
        Public Price As Decimal
    End Class

    ' Reads the cart ListView of the order screen
    ' (columns: name, qty, price, total, product id).
    Public Function ReadCart(lv As ListView) As List(Of CartLine)
        Dim lines As New List(Of CartLine)
        For Each item As ListViewItem In lv.Items
            lines.Add(New CartLine With {
                .Name = item.SubItems(0).Text,
                .Qty = CInt(item.SubItems(1).Text),
                .Price = CDec(item.SubItems(2).Text),
                .ProductID = CInt(item.SubItems(4).Text)
            })
        Next
        Return lines
    End Function

    Public Function CartTotal(lines As List(Of CartLine)) As Decimal
        Dim total As Decimal = 0
        For Each line As CartLine In lines
            total += line.Qty * line.Price
        Next
        Return total
    End Function

    ' True once any of the order's deliveries has gone out. Stock has left the
    ' building at that point, so the order itself must not be edited away.
    Public Function IsDelivered(orderId As Integer) As Boolean
        Return CInt(GetValue("SELECT COUNT(*) FROM customer_delivery WHERE orderid = @o AND status = 'Delivered'", P("@o", orderId))) > 0
    End Function

    Public Function HasDelivery(orderId As Integer) As Boolean
        Return CInt(GetValue("SELECT COUNT(*) FROM customer_delivery WHERE orderid = @o", P("@o", orderId))) > 0
    End Function

    ' Writes a new order and its lines. Returns the new order id.
    Public Function CreateOrder(customerId As Integer, lines As List(Of CartLine)) As Integer
        If lines Is Nothing OrElse lines.Count = 0 Then
            Throw New ApplicationException("An order needs at least one item.")
        End If

        BeginTransaction()
        Try
            Execute("INSERT INTO orders (customerid) VALUES (@c)", P("@c", customerId))
            Dim orderId As Integer = GetLastInsertedID()

            For Each line As CartLine In lines
                InsertLine(orderId, line)
            Next

            LogActivity("Orders", "Created order", orderId)
            CommitTransaction()
            Return orderId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    ' Replaces the customer and the lines of an existing order. An order whose
    ' stock has already gone out cannot be rewritten: the delivery has to be
    ' deleted first, which is what puts the stock back.
    Public Sub UpdateOrder(orderId As Integer, customerId As Integer, lines As List(Of CartLine))
        If lines Is Nothing OrElse lines.Count = 0 Then
            Throw New ApplicationException("An order needs at least one item.")
        End If
        If IsDelivered(orderId) Then
            Throw New ApplicationException("This order has already been delivered. Delete its delivery first, which returns the stock, then edit the order.")
        End If

        BeginTransaction()
        Try
            If CInt(GetValue("SELECT COUNT(*) FROM orders WHERE id = @o", P("@o", orderId))) = 0 Then
                Throw New ApplicationException("This order no longer exists.")
            End If

            Execute("UPDATE orders SET customerid = @c WHERE id = @o", P("@c", customerId), P("@o", orderId))
            Execute("DELETE FROM orderdetails WHERE orderid = @o", P("@o", orderId))

            For Each line As CartLine In lines
                InsertLine(orderId, line)
            Next

            LogActivity("Orders", "Updated order", orderId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' Removes an order and its lines. order_driver and customer_delivery rows
    ' go with it through ON DELETE CASCADE, so a pending delivery disappears
    ' too; a delivery that already went out blocks the whole thing.
    Public Sub DeleteOrder(orderId As Integer)
        If IsDelivered(orderId) Then
            Throw New ApplicationException("This order has already been delivered. Delete its delivery first, which returns the stock, then delete the order.")
        End If

        BeginTransaction()
        Try
            Execute("DELETE FROM orderdetails WHERE orderid = @o", P("@o", orderId))
            Execute("DELETE FROM orders WHERE id = @o", P("@o", orderId))

            LogActivity("Orders", "Deleted order", orderId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    Private Sub InsertLine(orderId As Integer, line As CartLine)
        If line.Qty <= 0 Then
            Throw New ApplicationException("The quantity for " & line.Name & " must be more than zero.")
        End If
        Execute("INSERT INTO orderdetails (orderid, productid, quantity, price) VALUES (@o, @p, @q, @price)",
                P("@o", orderId), P("@p", line.ProductID), P("@q", line.Qty), P("@price", line.Price))
    End Sub

End Module
