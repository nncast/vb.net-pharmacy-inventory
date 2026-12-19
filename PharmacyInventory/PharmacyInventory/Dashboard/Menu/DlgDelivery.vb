' Both delivery jobs happen here. Assigning a driver to a waiting order sets
' OrderID and leaves RecordID at 0; editing a delivery sets RecordID. The
' caller reads the DialogResult: OK means the delivery was written.
Public Class DlgDelivery
    ' 0 means this is a new assignment for OrderID.
    Public Property RecordID As Integer
    ' The order a new assignment is for. Ignored when RecordID is set.
    Public Property OrderID As Integer

    Private Sub DlgDelivery_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtorderid.ReadOnly = True
        fillDrivers()

        If RecordID > 0 Then
            Me.Text = "Edit delivery"
            lbltitle.Text = "Edit delivery"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "Assign driver"
            lbltitle.Text = "Assign driver"
            lblrecordid.Text = "new"
            txtorderid.Text = OrderID.ToString()
            ' A delivery starts out pending, so there is no status to pick yet,
            ' and the window closes up over the space the status box would take.
            ' The sizes are absolute so running this twice changes nothing.
            Panel3.Visible = False
            pnlinput.Size = New Size(420, 150)
            ShapeContainer2.Size = New Size(420, 150)
            RectangleShape2.Size = New Size(414, 142)
            ' The window shrinks first: the buttons are anchored to its bottom,
            ' so they move with it, and only then are they placed.
            Me.ClientSize = New Size(420, 283)
            btnCancel.Location = New Point(152, 220)
            btnsave.Location = New Point(283, 220)
        End If

        cmbDriver.Select()
    End Sub

    Private Sub fillDrivers()
        GetQuery("SELECT id, name FROM driver ORDER BY name ASC", "dlgdeliverydriver")
        cmbDriver.DataSource = ds.Tables("dlgdeliverydriver").Copy()
        cmbDriver.DisplayMember = "name"
        cmbDriver.ValueMember = "id"
        cmbDriver.SelectedIndex = -1
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT cd.orderid, cd.status, od.driverid " &
                 "FROM customer_delivery cd " &
                 "LEFT JOIN order_driver od ON cd.deliveryid = od.id " &
                 "WHERE cd.id = @id", "dlgdelivery", P("@id", RecordID))
        If ds.Tables("dlgdelivery").Rows.Count = 0 Then
            MsgBox("That delivery is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Dim row As DataRow = ds.Tables("dlgdelivery").Rows(0)
        ' The box is labelled Order ID, so show the delivery's order, not the delivery number.
        txtorderid.Text = row("orderid").ToString()
        If Not IsDBNull(row("driverid")) Then cmbDriver.SelectedValue = row("driverid")
        cmbStatus.SelectedItem = row("status").ToString()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If cmbDriver.SelectedIndex = -1 OrElse cmbDriver.SelectedValue Is Nothing Then
            MsgBox("Select a driver.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        If RecordID > 0 Then
            If cmbStatus.SelectedIndex = -1 Then
                MsgBox("Select a status.", MsgBoxStyle.Information, "Validation Error")
                Exit Sub
            End If

            Dim stockMessage As String
            Try
                stockMessage = DeliveryLogic.UpdateDelivery(RecordID, CInt(cmbDriver.SelectedValue), cmbStatus.SelectedItem.ToString())
            Catch ex As Exception
                ' The delivery may have been removed, or the stock may have run
                ' out under us.
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Exit Sub
            End Try

            Toast.Notify("Delivery status updated." & If(stockMessage = "", "", " " & stockMessage))
        Else
            If OrderID = 0 Then
                MsgBox("Select an order first.", MsgBoxStyle.Information, "Validation Error")
                Exit Sub
            End If

            If CInt(GetValue("SELECT COUNT(*) FROM order_driver WHERE orderid = @o", P("@o", OrderID))) > 0 Then
                MsgBox("This order already has a driver assigned.", MsgBoxStyle.Information, "Already Assigned")
                Me.DialogResult = DialogResult.OK
                Me.Close()
                Exit Sub
            End If

            Try
                DeliveryLogic.AssignDriver(OrderID, CInt(cmbDriver.SelectedValue))
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
                Me.DialogResult = DialogResult.OK
                Me.Close()
                Exit Sub
            End Try

            Toast.Notify("Driver assigned successfully!")
        End If

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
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
End Class
