Public Class CategoryForm
    Public categoryid As Integer = Nothing

    Private Sub CategoryForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT id, categoryname FROM category"
        If search <> "" Then query &= " WHERE id LIKE @s OR categoryname LIKE @s"

        GetQuery(query, "category", P("@s", "%" & search & "%"))
        categorylist.Items.Clear()

        For Each row As DataRow In ds.Tables("category").Rows
            With categorylist.Items.Add(row("id").ToString())
                .SubItems.Add(row("categoryname").ToString())
            End With
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the category id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenCategory(recordId As Integer)
        Using dlg As New DlgCategory()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                categoryid = Nothing
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenCategory(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If categoryid = Nothing Then
            MsgBox("Select a category to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If
        OpenCategory(categoryid)
    End Sub

    Private Sub categorylist_SelectedIndexChanged(sender As Object, e As EventArgs) Handles categorylist.SelectedIndexChanged
        If categorylist.SelectedItems.Count = 0 Then
            categoryid = Nothing
            Exit Sub
        End If
        categoryid = CInt(categorylist.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub categorylist_DoubleClick(sender As Object, e As EventArgs) Handles categorylist.DoubleClick
        If categorylist.SelectedItems.Count = 0 Then Exit Sub
        OpenCategory(CInt(categorylist.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If categoryid = Nothing Then
            MsgBox("Select a category to delete.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        ' The foreign keys cascade: deleting a category would delete its products
        ' and, with them, every order line and stock record for those products.
        Dim products As Integer = CInt(GetValue("SELECT COUNT(*) FROM product WHERE categoryid = @id", P("@id", categoryid)))
        If products > 0 Then
            MsgBox("This category still has " & products & " product(s). Move or delete them before deleting the category.", MsgBoxStyle.Exclamation, "Category In Use")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this category?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
            If SetQuery("DELETE FROM category WHERE id = @id", P("@id", categoryid)) Then
                categoryid = Nothing
                fill()
                Toast.Notify("Category deleted successfully!")
            End If
        End If
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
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
        Responsive.Follow(Me.shapesearch, Responsive.Follows.Right)
        Responsive.Fill(Me.categorylist)
        Responsive.Follow(Me.RectangleShape1, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
