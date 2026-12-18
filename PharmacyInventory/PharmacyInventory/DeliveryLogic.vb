' Delivery operations, and the stock movements that hang off them. Stock
' leaves inventory the moment a delivery becomes Delivered and comes back if
' that is undone, so every one of these runs in a single transaction: the
' delivery row, the stock-out records and the product stock move together or
' not at all. Rule violations are thrown as ApplicationException with a
' message that can be shown to the user as it is.
Module DeliveryLogic

    ' What a delivery looked like before the change, so a caller can tell the
    ' user what happened to the stock.
    Public Class DeliveryState
        Public Status As String
        Public OrderID As Integer
        Public OrderDriverID As Integer
    End Class

    ' Reads the delivery, or raises if it has been removed meanwhile.
    Public Function RequireDelivery(deliveryId As Integer) As DeliveryState
        GetQuery("SELECT status, orderid, deliveryid FROM customer_delivery WHERE id = @id", "delivery_state", P("@id", deliveryId))
        If ds.Tables("delivery_state").Rows.Count = 0 Then
            Throw New ApplicationException("This delivery no longer exists.")
        End If

        Dim row As DataRow = ds.Tables("delivery_state").Rows(0)
        Return New DeliveryState With {
            .Status = row("status").ToString(),
            .OrderID = CInt(row("orderid")),
            .OrderDriverID = CInt(row("deliveryid"))
        }
    End Function

    ' Puts a driver on an order and opens a pending delivery for it.
    Public Function AssignDriver(orderId As Integer, driverId As Integer) As Integer
        If CInt(GetValue("SELECT COUNT(*) FROM order_driver WHERE orderid = @o", P("@o", orderId))) > 0 Then
            Throw New ApplicationException("This order already has a driver assigned.")
        End If

        BeginTransaction()
        Try
            Execute("INSERT INTO order_driver (orderid, driverid) VALUES (@o, @d)", P("@o", orderId), P("@d", driverId))
            Dim orderDriverId As Integer = GetLastInsertedID()
            Execute("INSERT INTO customer_delivery (customerid, orderid, deliveryid, status) " &
                    "VALUES ((SELECT customerid FROM orders WHERE id = @o), @o, @od, 'Pending')",
                    P("@o", orderId), P("@od", orderDriverId))
            Dim deliveryId As Integer = GetLastInsertedID()

            LogActivity("Delivery", "Assigned driver", deliveryId)
            CommitTransaction()
            Return deliveryId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    ' Moves a delivery to a new status and driver. Returns a sentence about
    ' what happened to the stock, or an empty string when nothing moved.
    Public Function UpdateDelivery(deliveryId As Integer, driverId As Integer, newStatus As String) As String
        Dim before As DeliveryState = RequireDelivery(deliveryId)
        Dim stockMessage As String = ""

        BeginTransaction()
        Try
            Execute("UPDATE customer_delivery SET status = @s WHERE id = @id", P("@s", newStatus), P("@id", deliveryId))
            ' customer_delivery.deliveryid points at the order_driver row; its id is not the delivery's id.
            Execute("UPDATE order_driver SET driverid = @d WHERE id = @od", P("@d", driverId), P("@od", before.OrderDriverID))

            If newStatus = "Delivered" AndAlso before.Status <> "Delivered" Then
                TakeStockOut(deliveryId, before.OrderID)
                stockMessage = "Its stock was taken out of inventory."
            ElseIf before.Status = "Delivered" AndAlso newStatus <> "Delivered" Then
                ReverseStockout(deliveryId)
                stockMessage = "The delivery is no longer Delivered, so its stock was returned to inventory."
            End If

            LogActivity("Delivery", "Set status " & newStatus, deliveryId)
            CommitTransaction()
            Return stockMessage
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    ' Removes a delivery and the driver assignment behind it, returning the
    ' stock first if it had already gone out.
    Public Sub DeleteDelivery(deliveryId As Integer)
        Dim before As DeliveryState = RequireDelivery(deliveryId)

        BeginTransaction()
        Try
            If before.Status = "Delivered" Then ReverseStockout(deliveryId)
            Execute("DELETE FROM customer_delivery WHERE id = @id", P("@id", deliveryId))
            ' Remove the driver assignment of this delivery's order, looked up rather
            ' than taken from the form.
            Execute("DELETE FROM order_driver WHERE id = @od", P("@od", before.OrderDriverID))

            LogActivity("Delivery", "Deleted delivery", deliveryId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' Records the stock-out for a delivery and takes the quantities off the
    ' products. An order can list the same product more than once, so each
    ' line has to see what the lines before it already took.
    Private Sub TakeStockOut(deliveryId As Integer, orderId As Integer)
        GetQuery("SELECT od.productid, od.quantity, p.stock, p.productname FROM orderdetails od " &
                 "INNER JOIN product p ON od.productid = p.productid WHERE od.orderid = @o",
                 "stockout_lines", P("@o", orderId))

        Execute("INSERT INTO stockout (customer_delivery_id, transactiondate) VALUES (@cd, NOW())", P("@cd", deliveryId))
        Dim stockoutId As Integer = GetLastInsertedID()

        Dim stockLeft As New Dictionary(Of Integer, Integer)
        For Each row As DataRow In ds.Tables("stockout_lines").Rows
            Dim productId As Integer = CInt(row("productid"))
            Dim quantity As Integer = CInt(row("quantity"))
            If Not stockLeft.ContainsKey(productId) Then stockLeft(productId) = CInt(row("stock"))

            If quantity > stockLeft(productId) Then
                Throw New ApplicationException("Not enough stock for " & row("productname").ToString() &
                                               " (needs " & quantity & ", has " & stockLeft(productId) & ").")
            End If
            stockLeft(productId) -= quantity

            Execute("INSERT INTO stockout_details (stockoutid, productid, quantity, stock_after) VALUES (@so, @p, @q, @after)",
                    P("@so", stockoutId), P("@p", productId), P("@q", quantity), P("@after", stockLeft(productId)))
            Execute("UPDATE product SET stock = stock - @q WHERE productid = @p", P("@q", quantity), P("@p", productId))
        Next
    End Sub

    ' Puts back the stock of every stock-out recorded for a delivery and
    ' removes those records.
    Private Sub ReverseStockout(deliveryId As Integer)
        GetQuery("SELECT sod.productid, sod.quantity FROM stockout so " &
                 "INNER JOIN stockout_details sod ON so.id = sod.stockoutid WHERE so.customer_delivery_id = @cd",
                 "reverse_stockout", P("@cd", deliveryId))
        For Each row As DataRow In ds.Tables("reverse_stockout").Rows
            Execute("UPDATE product SET stock = stock + @q WHERE productid = @p", P("@q", CInt(row("quantity"))), P("@p", CInt(row("productid"))))
        Next
        Execute("DELETE FROM stockout WHERE customer_delivery_id = @cd", P("@cd", deliveryId))
    End Sub

End Module
