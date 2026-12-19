' Adding and editing a driver both happen here. The caller sets RecordID --
' 0 to add, a driver id to edit -- and reads the DialogResult: OK means the
' driver was written, anything else means nothing was.
Public Class DlgDriver
    ' 0 means a new driver.
    Public Property RecordID As Integer

    Private Sub DlgDriver_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If RecordID > 0 Then
            Me.Text = "Edit driver"
            lbltitle.Text = "Edit driver"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New driver"
            lbltitle.Text = "New driver"
            lblrecordid.Text = "new"
        End If

        txtname.Select()
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT name, license FROM driver WHERE id = @id", "dlgdriver", P("@id", RecordID))
        If ds.Tables("dlgdriver").Rows.Count = 0 Then
            MsgBox("That driver is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If
        Dim row As DataRow = ds.Tables("dlgdriver").Rows(0)
        txtname.Text = row("name").ToString()
        txtlicense.Text = row("license").ToString()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If txtname.Text.Trim = "" Or txtlicense.Text.Trim = "" Then
            MsgBox("All fields are required!", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        ' A licence number belongs to one driver only.
        If CInt(GetValue("SELECT COUNT(*) FROM driver WHERE license = @l AND id <> @id",
                         P("@l", txtlicense.Text.Trim()), P("@id", If(RecordID > 0, RecordID, -1)))) > 0 Then
            MsgBox("Another driver already has that licence number.", MsgBoxStyle.Critical, "Validation Error")
            Exit Sub
        End If

        Dim saved As Boolean
        If RecordID > 0 Then
            saved = SetQuery("UPDATE driver SET name = @name, license = @license WHERE id = @id",
                             P("@name", txtname.Text.Trim()), P("@license", txtlicense.Text.Trim()), P("@id", RecordID))
            If saved Then Toast.Notify("Driver updated successfully!")
        Else
            saved = SetQuery("INSERT INTO driver (name, license) VALUES (@name, @license)",
                             P("@name", txtname.Text.Trim()), P("@license", txtlicense.Text.Trim()))
            If saved Then Toast.Notify("Driver added successfully!")
        End If
        If Not saved Then Exit Sub

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub txtname_GotFocus(sender As Object, e As EventArgs) Handles txtname.GotFocus
        HandleFocus(shapename, True)
    End Sub

    Private Sub txtname_LostFocus(sender As Object, e As EventArgs) Handles txtname.LostFocus
        HandleFocus(shapename, False)
    End Sub

    Private Sub txtlicense_GotFocus(sender As Object, e As EventArgs) Handles txtlicense.GotFocus
        HandleFocus(shapelicense, True)
    End Sub

    Private Sub txtlicense_LostFocus(sender As Object, e As EventArgs) Handles txtlicense.LostFocus
        HandleFocus(shapelicense, False)
    End Sub
End Class
