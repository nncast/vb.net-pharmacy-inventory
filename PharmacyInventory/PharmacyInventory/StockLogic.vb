' Stock-in operations. A stock-in record and the product stock it added are
' one thing, so each operation runs in a single transaction and nothing is
' allowed to drive a product's stock below zero. Rule violations are thrown
' as ApplicationException with a message that can be shown to the user as it
' is.
Module StockLogic

    Public Function StockOf(productId As Integer) As Integer
        Return CInt(GetValue("SELECT stock FROM product WHERE productid = @p", P("@p", productId)))
    End Function

    ' Records a delivery from a supplier and adds it to the product's stock.
    ' Returns the new stock-in id.
    Public Function AddStockIn(supplierId As Integer, productId As Integer, quantity As Integer) As Integer
        If quantity <= 0 Then
            Throw New ApplicationException("Quantity must be greater than zero.")
        End If

        BeginTransaction()
        Try
            Execute("INSERT INTO stockin (supplierid) VALUES (@s)", P("@s", supplierId))
            Dim stockInId As Integer = GetLastInsertedID()
            Execute("INSERT INTO stockin_details (stockinid, productid, quantity) VALUES (@si, @p, @q)",
                    P("@si", stockInId), P("@p", productId), P("@q", quantity))
            Execute("UPDATE product SET stock = stock + @q WHERE productid = @p", P("@q", quantity), P("@p", productId))

            LogActivity("Stock In", "Added stock-in", stockInId)
            CommitTransaction()
            Return stockInId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    ' Rewrites a stock-in record. The old quantity comes back off the product
    ' it was added to and the new one goes on, which may be a different
    ' product. Stock already sold cannot be taken back out this way.
    Public Sub UpdateStockIn(stockInId As Integer, supplierId As Integer, productId As Integer, quantity As Integer)
        If quantity <= 0 Then
            Throw New ApplicationException("Quantity must be greater than zero.")
        End If

        BeginTransaction()
        Try
            GetQuery("SELECT productid, quantity FROM stockin_details WHERE stockinid = @si", "current_detail", P("@si", stockInId))
            If ds.Tables("current_detail").Rows.Count = 0 Then
                Throw New ApplicationException("This stock-in record no longer exists.")
            End If

            Dim oldProductId As Integer = CInt(ds.Tables("current_detail").Rows(0)("productid"))
            Dim oldQuantity As Integer = CInt(ds.Tables("current_detail").Rows(0)("quantity"))

            ' Undo the old quantity, then add the new one, which may belong to
            ' another product. Only the product losing stock can go short.
            If StockOf(oldProductId) - oldQuantity + If(oldProductId = productId, quantity, 0) < 0 Then
                Throw New ApplicationException("Some of the stock from this record has already been used, so it can't be reduced that much.")
            End If

            Execute("UPDATE product SET stock = stock - @q WHERE productid = @p", P("@q", oldQuantity), P("@p", oldProductId))
            Execute("UPDATE product SET stock = stock + @q WHERE productid = @p", P("@q", quantity), P("@p", productId))
            Execute("UPDATE stockin SET supplierid = @s WHERE id = @si", P("@s", supplierId), P("@si", stockInId))
            Execute("UPDATE stockin_details SET productid = @p, quantity = @q WHERE stockinid = @si",
                    P("@p", productId), P("@q", quantity), P("@si", stockInId))

            LogActivity("Stock In", "Updated stock-in", stockInId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' Removes a stock-in record and the stock it brought in. Refused when any
    ' of that stock has already gone out again.
    Public Sub DeleteStockIn(stockInId As Integer)
        BeginTransaction()
        Try
            GetQuery("SELECT productid, quantity FROM stockin_details WHERE stockinid = @si", "delete_detail", P("@si", stockInId))
            For Each row As DataRow In ds.Tables("delete_detail").Rows
                Dim productId As Integer = CInt(row("productid"))
                Dim quantity As Integer = CInt(row("quantity"))
                If StockOf(productId) < quantity Then
                    Throw New ApplicationException("Some of this stock has already been used, so the record can't be deleted.")
                End If
                Execute("UPDATE product SET stock = stock - @q WHERE productid = @p", P("@q", quantity), P("@p", productId))
            Next
            Execute("DELETE FROM stockin_details WHERE stockinid = @si", P("@si", stockInId))
            Execute("DELETE FROM stockin WHERE id = @si", P("@si", stockInId))

            LogActivity("Stock In", "Deleted stock-in", stockInId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

End Module
