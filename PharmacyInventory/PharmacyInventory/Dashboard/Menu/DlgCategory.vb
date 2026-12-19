' Adding and editing a category both happen here. The caller sets RecordID --
' 0 to add, a category id to edit -- and reads the DialogResult: OK means the
' category was written, anything else means nothing was.
Public Class DlgCategory
    ' 0 means a new category.
    Public Property RecordID As Integer

    Private Sub DlgCategory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If RecordID > 0 Then
            Me.Text = "Edit category"
            lbltitle.Text = "Edit category"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New category"
            lbltitle.Text = "New category"
            lblrecordid.Text = "new"
        End If

        txtcategoryname.Select()
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT categoryname FROM category WHERE id = @id", "dlgcategory", P("@id", RecordID))
        If ds.Tables("dlgcategory").Rows.Count = 0 Then
            MsgBox("That category is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If
        txtcategoryname.Text = ds.Tables("dlgcategory").Rows(0)("categoryname").ToString()
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If txtcategoryname.Text.Trim = "" Then
            MsgBox("Category name is required!", MsgBoxStyle.Critical, "Validation Error")
            Exit Sub
        End If

        If CInt(GetValue("SELECT COUNT(*) FROM category WHERE categoryname = @n AND id <> @id",
                         P("@n", txtcategoryname.Text.Trim()), P("@id", If(RecordID > 0, RecordID, -1)))) > 0 Then
            MsgBox("A category with this name already exists.", MsgBoxStyle.Critical, "Validation Error")
            Exit Sub
        End If

        Dim saved As Boolean
        If RecordID > 0 Then
            saved = SetQuery("UPDATE category SET categoryname = @n WHERE id = @id",
                             P("@n", txtcategoryname.Text.Trim()), P("@id", RecordID))
            If saved Then Toast.Notify("Category updated successfully!")
        Else
            saved = SetQuery("INSERT INTO category (categoryname) VALUES (@n)", P("@n", txtcategoryname.Text.Trim()))
            If saved Then Toast.Notify("Category added successfully!")
        End If
        If Not saved Then Exit Sub

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub txtcategoryname_GotFocus(sender As Object, e As EventArgs) Handles txtcategoryname.GotFocus
        HandleFocus(shapecategory, True)
    End Sub

    Private Sub txtcategoryname_LostFocus(sender As Object, e As EventArgs) Handles txtcategoryname.LostFocus
        HandleFocus(shapecategory, False)
    End Sub
End Class
