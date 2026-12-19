Public Class DeliveryForm
    Public deliveryid As Integer = 0   ' customer_delivery.id of the selected history row
    Public orderid As Integer = 0      ' order picked from "Orders to Deliver"

    Private Sub DeliveryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        EnsureStockAfterColumn()
        fill()
    End Sub

    Public Sub fill()
        fillDeliveryHistory()
        fillOrdersToDeliver()
    End Sub

    Public Sub fillOrdersToDeliver()
        GetQuery("SELECT o.id, c.name, o.orderdate FROM orders o " &
                 "INNER JOIN customer c ON o.customerid = c.id " &
                 "LEFT JOIN order_driver od ON o.id = od.orderid " &
                 "WHERE od.id IS NULL", "orders")

        lvOrdersToDeliver.Items.Clear()
        For Each row As DataRow In ds.Tables("orders").Rows
            With lvOrdersToDeliver.Items.Add(row("id").ToString()).SubItems
                .Add(row("name").ToString())
                .Add(row("orderdate").ToString())
            End With
        Next
        orderid = 0
    End Sub

    Public Sub fillDeliveryHistory()
        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT cd.id, c.name AS customer_name, d.id AS driver_id, d.name AS driver_name, d.license, cd.status, cd.dateassigned " &
                              "FROM customer_delivery cd " &
                              "INNER JOIN customer c ON cd.customerid = c.id " &
                              "LEFT JOIN order_driver od ON cd.deliveryid = od.id " &
                              "LEFT JOIN driver d ON od.driverid = d.id"
        If search <> "" Then
            query &= " WHERE cd.id LIKE @s OR c.name LIKE @s OR d.name LIKE @s OR cd.status LIKE @s"
        End If
        query &= " ORDER BY cd.dateassigned DESC, cd.id DESC"

        GetQuery(query, "delivery", P("@s", "%" & search & "%"))

        lvDeliveryHistory.Items.Clear()
        For Each row As DataRow In ds.Tables("delivery").Rows
            Dim item = lvDeliveryHistory.Items.Add(row("id").ToString())
            item.SubItems.Add(row("customer_name").ToString())
            item.SubItems.Add(If(IsDBNull(row("driver_name")), "N/A", row("driver_name").ToString()))
            item.SubItems.Add(If(IsDBNull(row("license")), "N/A", row("license").ToString()))
            item.SubItems.Add(row("status").ToString())
            item.SubItems.Add(row("dateassigned").ToString())
        Next
        deliveryid = 0
    End Sub

    ' Assigning a driver and editing a delivery both go through the same dialog:
    ' it answers with its DialogResult, and OK means something was written.
    Private Sub OpenDelivery(recordId As Integer, forOrder As Integer)
        Using dlg As New DlgDelivery()
            dlg.RecordID = recordId
            dlg.OrderID = forOrder
            If dlg.ShowDialog(Me) = DialogResult.OK Then fill()
        End Using
    End Sub

    Private Sub btnassign_Click(sender As Object, e As EventArgs) Handles btnassign.Click
        If orderid = 0 Then
            MsgBox("Select an order to deliver first.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If
        OpenDelivery(0, orderid)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If deliveryid = 0 Then
            MsgBox("Select a delivery to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If
        OpenDelivery(deliveryid, 0)
    End Sub

    Private Sub lvOrdersToDeliver_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvOrdersToDeliver.SelectedIndexChanged
        If lvOrdersToDeliver.SelectedItems.Count = 0 Then
            orderid = 0
            Exit Sub
        End If
        orderid = CInt(lvOrdersToDeliver.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub lvOrdersToDeliver_DoubleClick(sender As Object, e As EventArgs) Handles lvOrdersToDeliver.DoubleClick
        If lvOrdersToDeliver.SelectedItems.Count = 0 Then Exit Sub
        OpenDelivery(0, CInt(lvOrdersToDeliver.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub lvDeliveryHistory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvDeliveryHistory.SelectedIndexChanged
        If lvDeliveryHistory.SelectedItems.Count = 0 Then
            deliveryid = 0
            Exit Sub
        End If
        deliveryid = CInt(lvDeliveryHistory.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub lvDeliveryHistory_DoubleClick(sender As Object, e As EventArgs) Handles lvDeliveryHistory.DoubleClick
        If lvDeliveryHistory.SelectedItems.Count = 0 Then Exit Sub
        OpenDelivery(CInt(lvDeliveryHistory.SelectedItems(0).SubItems(0).Text), 0)
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If deliveryid = 0 Then
            MsgBox("Please select a delivery to delete.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        Dim current As DeliveryLogic.DeliveryState
        Try
            current = DeliveryLogic.RequireDelivery(deliveryid)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Not Found")
            fill()
            Exit Sub
        End Try

        Dim question As String = "Are you sure you want to delete this delivery?"
        If current.Status = "Delivered" Then question &= vbCrLf & "It was already delivered, so its stock will be returned to inventory."

        If MsgBox(question, MsgBoxStyle.YesNo, "Confirm Deletion") = MsgBoxResult.No Then Exit Sub

        Try
            DeliveryLogic.DeleteDelivery(deliveryid)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Toast.Notify("Delivery deleted successfully! Order is now available for assignment again.")
        fill()
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fillDeliveryHistory()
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
        Responsive.Fill(Me.lvDeliveryHistory)
        Responsive.Follow(Me.RectangleShape5, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
