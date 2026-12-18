Public Class DeliveryForm
    Public deliveryid As Integer = 0   ' customer_delivery.id of the selected history row
    Public orderid As Integer = 0      ' order picked from "Orders to Deliver"

    Private Sub DeliveryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        EnsureStockAfterColumn()
        disableButtons()
        pnlinput.Enabled = False

        fillDrivers()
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
            Dim item = lvOrdersToDeliver.Items.Add(row("id").ToString())
            item.SubItems.Add(row("name").ToString())
            item.SubItems.Add(row("orderdate").ToString())
        Next
    End Sub

    Public Sub fillDrivers()
        GetQuery("SELECT id, name FROM driver", "driver")
        Dim dtDriver As DataTable = ds.Tables("driver").Copy()
        cmbDriver.DataSource = dtDriver
        cmbDriver.DisplayMember = "name"
        cmbDriver.ValueMember = "id"
        cmbDriver.SelectedIndex = -1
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
        For i = 0 To ds.Tables("delivery").Rows.Count - 1
            Dim row = ds.Tables("delivery").Rows(i)
            Dim item = lvDeliveryHistory.Items.Add(row("id").ToString())
            item.SubItems.Add(row("customer_name").ToString())
            item.SubItems.Add(If(IsDBNull(row("driver_name")), "N/A", row("driver_name").ToString()))
            item.SubItems.Add(If(IsDBNull(row("license")), "N/A", row("license").ToString())) ' License
            item.SubItems.Add(row("status").ToString())                     ' Status
            item.SubItems.Add(row("dateassigned").ToString())               ' Delivery Date
            item.Tag = If(IsDBNull(row("driver_id")), 0, row("driver_id"))  ' Store Driver ID in Tag
        Next
    End Sub

    Public Sub clearFields()
        cmbDriver.SelectedIndex = -1
        cmbStatus.SelectedIndex = -1
        txtorderid.Clear()
        orderid = 0
        deliveryid = 0
        disableButtons()
        pnlinput.Enabled = False
    End Sub

    Public Sub enableButtons()
        btnassign.Enabled = True
        btncancel.Enabled = True
        btnsave.Enabled = True
    End Sub

    Public Sub disableButtons()
        btnassign.Enabled = False
        btncancel.Enabled = False
        btnsave.Enabled = False
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        enableButtons()
        pnlinput.Enabled = True
    End Sub


    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If deliveryid = 0 Or cmbStatus.SelectedIndex = -1 Then
            MsgBox("Select a delivery and a status.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        If cmbDriver.SelectedIndex = -1 OrElse cmbDriver.SelectedValue Is Nothing Then
            MsgBox("Select a driver.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        Dim stockMessage As String
        Try
            stockMessage = DeliveryLogic.UpdateDelivery(deliveryid, CInt(cmbDriver.SelectedValue), cmbStatus.SelectedItem.ToString())
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
            ' The delivery may have been removed, or the stock may have run out
            ' under us, so show the lists as they now are.
            fillDeliveryHistory()
            Exit Sub
        End Try

        Toast.Notify("Delivery status updated." & If(stockMessage = "", "", " " & stockMessage))
        clearFields()
        fillDeliveryHistory()
    End Sub

    Private Sub lvOrdersToDeliver_DoubleClick(sender As Object, e As EventArgs) Handles lvOrdersToDeliver.DoubleClick
        If lvOrdersToDeliver.SelectedItems.Count = 0 Then Exit Sub

        clearFields()
        orderid = CInt(lvOrdersToDeliver.SelectedItems(0).SubItems(0).Text)
        txtorderid.Text = orderid.ToString()
        pnlinput.Enabled = True
        enableButtons()
    End Sub

    Private Sub lvDeliveryHistory_DoubleClick(sender As Object, e As EventArgs) Handles lvDeliveryHistory.DoubleClick
        If lvDeliveryHistory.SelectedItems.Count = 0 Then Exit Sub

        clearFields()
        Dim item As ListViewItem = lvDeliveryHistory.SelectedItems(0)
        deliveryid = CInt(item.SubItems(0).Text)
        ' The box is labelled Order ID, so show the delivery's order, not the delivery number.
        txtorderid.Text = Convert.ToString(GetValue("SELECT orderid FROM customer_delivery WHERE id = @id", P("@id", deliveryid)))

        Dim driverId = CInt(item.Tag)
        Dim status = item.SubItems(4).Text

        cmbDriver.SelectedValue = driverId
        cmbStatus.SelectedItem = status

        enableButtons()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        clearFields()
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fillDeliveryHistory()
    End Sub

    Private Sub txtorderid_GotFocus(sender As Object, e As EventArgs) Handles txtorderid.GotFocus
        HandleFocus(shapeid, True)
    End Sub
    Private Sub txtorderid_LostFocus(sender As Object, e As EventArgs) Handles txtorderid.LostFocus
        HandleFocus(shapeid, False)
    End Sub
    Private Sub cmbDriver_GotFocus(sender As Object, e As EventArgs) Handles cmbDriver.GotFocus
        HandleFocus(shapedriver, True)
    End Sub
    Private Sub cmbDriver_LostFocus(sender As Object, e As EventArgs) Handles cmbDriver.LostFocus
        HandleFocus(shapedriver, False)
    End Sub
    Private Sub cmbStatus_GotFocus(sender As Object, e As EventArgs) Handles cmbStatus.GotFocus
        HandleFocus(shapestatus, True)
    End Sub
    Private Sub cmbStatus_LostFocus(sender As Object, e As EventArgs) Handles cmbStatus.LostFocus
        HandleFocus(shapestatus, False)
    End Sub

    Private Sub txtsearch_GotFocus(sender As Object, e As EventArgs) Handles txtsearch.GotFocus
        HandleFocus(shapesearch, True)
    End Sub
    Private Sub txtsearch_LostFocus(sender As Object, e As EventArgs) Handles txtsearch.LostFocus
        HandleFocus(shapesearch, False)
    End Sub

    Private Sub btnassign_Click(sender As Object, e As EventArgs) Handles btnassign.Click
        If orderid = 0 Or cmbDriver.SelectedIndex = -1 Then
            MsgBox("Please select an order and a driver before assigning.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        If CInt(GetValue("SELECT COUNT(*) FROM order_driver WHERE orderid = @o", P("@o", orderid))) > 0 Then
            MsgBox("This order already has a driver assigned.", MsgBoxStyle.Information, "Already Assigned")
            fillOrdersToDeliver()
            clearFields()
            Exit Sub
        End If

        Try
            DeliveryLogic.AssignDriver(orderid, CInt(cmbDriver.SelectedValue))
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
            fillOrdersToDeliver()
            clearFields()
            Exit Sub
        End Try

        Toast.Notify("Driver assigned successfully!")

        fillOrdersToDeliver()
        fillDeliveryHistory()
        clearFields()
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
            clearFields()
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

        fillDeliveryHistory()
        fillOrdersToDeliver()
        clearFields()
    End Sub


    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Responsive.Fill(Me.lvDeliveryHistory)
        Responsive.Follow(Me.RectangleShape5, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
