' Adding and editing a supplier both happen here. The caller sets RecordID --
' 0 to add, a supplier id to edit -- and reads the DialogResult: OK means the
' supplier was written, anything else means nothing was.
Public Class DlgSupplier
    ' 0 means a new supplier.
    Public Property RecordID As Integer

    Private Sub DlgSupplier_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If RecordID > 0 Then
            Me.Text = "Edit supplier"
            lbltitle.Text = "Edit supplier"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New supplier"
            lbltitle.Text = "New supplier"
            lblrecordid.Text = "new"
        End If

        txtsuppliername.Select()
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT name, contact, address FROM supplier WHERE id = @id", "dlgsupplier", P("@id", RecordID))
        If ds.Tables("dlgsupplier").Rows.Count = 0 Then
            MsgBox("That supplier is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If
        Dim row As DataRow = ds.Tables("dlgsupplier").Rows(0)
        txtsuppliername.Text = row("name").ToString()
        txtcontact.Text = row("contact").ToString()
        txtaddress.Text = row("address").ToString()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If txtsuppliername.Text.Trim = "" Or txtcontact.Text.Trim = "" Or txtaddress.Text.Trim = "" Then
            MsgBox("All fields are required!", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        Dim saved As Boolean
        If RecordID > 0 Then
            saved = SetQuery("UPDATE supplier SET name = @name, contact = @contact, address = @address WHERE id = @id",
                             P("@name", txtsuppliername.Text.Trim()), P("@contact", txtcontact.Text.Trim()),
                             P("@address", txtaddress.Text.Trim()), P("@id", RecordID))
            If saved Then Toast.Notify("Supplier updated successfully!")
        Else
            saved = SetQuery("INSERT INTO supplier (name, contact, address) VALUES (@name, @contact, @address)",
                             P("@name", txtsuppliername.Text.Trim()), P("@contact", txtcontact.Text.Trim()),
                             P("@address", txtaddress.Text.Trim()))
            If saved Then Toast.Notify("Supplier added successfully!")
        End If
        If Not saved Then Exit Sub

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub txtsuppliername_GotFocus(sender As Object, e As EventArgs) Handles txtsuppliername.GotFocus
        HandleFocus(shapesupplier, True)
    End Sub

    Private Sub txtsuppliername_LostFocus(sender As Object, e As EventArgs) Handles txtsuppliername.LostFocus
        HandleFocus(shapesupplier, False)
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
