Public Class OrderForm
    Public orderid As Integer = Nothing

    Private Sub OrderForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fillOrderHistory()
    End Sub

    Public Sub fillOrderHistory()
        Dim search As String = txtSearch.Text.Trim()
        Dim query As String = "SELECT o.id, c.name, o.orderdate " &
                              "FROM orders o LEFT JOIN customer c ON o.customerid = c.id "

        If search <> "" Then
            query &= "WHERE o.id LIKE @s OR c.name LIKE @s OR o.orderdate LIKE @s "
        End If

        query &= "ORDER BY o.orderdate DESC"

        GetQuery(query, "orders", P("@s", "%" & search & "%"))
        lvOrderHistory.Items.Clear()

        For Each row As DataRow In ds.Tables("orders").Rows
            With lvOrderHistory.Items.Add(row("id").ToString())
                .SubItems.Add(row("name").ToString())
                .SubItems.Add(CDate(row("orderdate")).ToString())
            End With
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the order id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenOrder(recordId As Integer)
        Using dlg As New DlgOrder()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fillOrderHistory()
                orderid = Nothing
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenOrder(0)
    End Sub

    ' Stock leaves the shelf when an order is delivered, so delivered orders can't be changed.
    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If orderid = Nothing Then
            MsgBox("Please select an order to update.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If
        EditOrder(orderid)
    End Sub

    Private Sub EditOrder(recordId As Integer)
        If OrderLogic.IsDelivered(recordId) Then
            MsgBox("This order has already been delivered, so its items can't be changed.", MsgBoxStyle.Exclamation, "Order Delivered")
            Exit Sub
        End If
        OpenOrder(recordId)
    End Sub

    Private Sub lvOrderHistory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvOrderHistory.SelectedIndexChanged
        If lvOrderHistory.SelectedItems.Count = 0 Then
            orderid = Nothing
            Exit Sub
        End If
        orderid = CInt(lvOrderHistory.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub lvOrderHistory_DoubleClick(sender As Object, e As EventArgs) Handles lvOrderHistory.DoubleClick
        If lvOrderHistory.SelectedItems.Count = 0 Then Exit Sub
        EditOrder(CInt(lvOrderHistory.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If orderid = Nothing Then
            MsgBox("Please select an order to delete.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        If OrderLogic.IsDelivered(orderid) Then
            MsgBox("This order has already been delivered. Delete its delivery first (that returns the stock), then delete the order.", MsgBoxStyle.Exclamation, "Order Delivered")
            Exit Sub
        End If

        Dim question As String = "Are you sure you want to delete this order?"
        If OrderLogic.HasDelivery(orderid) Then
            question &= vbCrLf & "Its pending delivery will also be removed."
        End If

        If MsgBox(question, MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Deletion") = MsgBoxResult.Yes Then
            Try
                OrderLogic.DeleteOrder(orderid)
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
                Exit Sub
            End Try

            Toast.Notify("Order deleted successfully!")
            orderid = Nothing
            fillOrderHistory()
        End If
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fillOrderHistory()
    End Sub

    Private Sub txtsearch_GotFocus(sender As Object, e As EventArgs) Handles txtsearch.GotFocus
        HandleFocus(shapesearch, True)
    End Sub

    Private Sub txtsearch_LostFocus(sender As Object, e As EventArgs) Handles txtsearch.LostFocus
        HandleFocus(shapesearch, False)
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Responsive.Fill(Me.lvOrderHistory)
        Responsive.Follow(Me.RectangleShape5, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
