' Adding and editing a customer both happen here. The caller sets RecordID --
' 0 to add, a customer id to edit -- and reads the DialogResult: OK means the
' customer was written, anything else means nothing was.
Public Class DlgCustomer
    ' 0 means a new customer.
    Public Property RecordID As Integer

    Private Sub DlgCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If RecordID > 0 Then
            Me.Text = "Edit customer"
            lbltitle.Text = "Edit customer"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New customer"
            lbltitle.Text = "New customer"
            lblrecordid.Text = "new"
        End If

        txtcustomername.Select()
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT name, contact, address FROM customer WHERE id = @id", "dlgcustomer", P("@id", RecordID))
        If ds.Tables("dlgcustomer").Rows.Count = 0 Then
            MsgBox("That customer is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If
        Dim row As DataRow = ds.Tables("dlgcustomer").Rows(0)
        txtcustomername.Text = row("name").ToString()
        txtcontact.Text = row("contact").ToString()
        txtaddress.Text = row("address").ToString()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If txtcustomername.Text.Trim = "" Or txtcontact.Text.Trim = "" Or txtaddress.Text.Trim = "" Then
            MsgBox("All fields are required!", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        Dim saved As Boolean
        If RecordID > 0 Then
            saved = SetQuery("UPDATE customer SET name = @name, contact = @contact, address = @address WHERE id = @id",
                             P("@name", txtcustomername.Text.Trim()), P("@contact", txtcontact.Text.Trim()),
                             P("@address", txtaddress.Text.Trim()), P("@id", RecordID))
            If saved Then Toast.Notify("Customer updated successfully!")
        Else
            saved = SetQuery("INSERT INTO customer (name, contact, address) VALUES (@name, @contact, @address)",
                             P("@name", txtcustomername.Text.Trim()), P("@contact", txtcontact.Text.Trim()),
                             P("@address", txtaddress.Text.Trim()))
            If saved Then Toast.Notify("Customer added successfully!")
        End If
        If Not saved Then Exit Sub

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub txtcustomername_GotFocus(sender As Object, e As EventArgs) Handles txtcustomername.GotFocus
        HandleFocus(shapecustomer, True)
    End Sub

    Private Sub txtcustomername_LostFocus(sender As Object, e As EventArgs) Handles txtcustomername.LostFocus
        HandleFocus(shapecustomer, False)
    End Sub

    Private Sub txtcontact_GotFocus(sender As Object, e As EventArgs) Handles txtcontact.GotFocus
        HandleFocus(shapecontact, True)
    End Sub

    Private Sub txtcontact_LostFocus(sender As Object, e As EventArgs) Handles txtcontact.LostFocus
        HandleFocus(shapecontact, False)
    End Sub

    Private Sub txtaddress_GotFocus(sender As Object, e As EventArgs) Handles txtaddress.GotFocus
        HandleFocus(shapeaddress, True)
    End Sub

    Private Sub txtaddress_LostFocus(sender As Object, e As EventArgs) Handles txtaddress.LostFocus
        HandleFocus(shapeaddress, False)
    End Sub
End Class
