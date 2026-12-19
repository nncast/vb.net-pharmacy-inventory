Public Class SupplierForm
    Public supplierid As Integer = Nothing

    Private Sub SupplierForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT id, name, contact, address FROM supplier"

        If search <> "" Then
            query &= " WHERE id LIKE @s OR name LIKE @s OR contact LIKE @s OR address LIKE @s"
        End If

        query &= " ORDER BY name ASC"
        GetQuery(query, "supplier", P("@s", "%" & search & "%"))

        supplierlist.Items.Clear()

        For Each row As DataRow In ds.Tables("supplier").Rows
            With supplierlist.Items.Add(row("id").ToString()).SubItems
                .Add(row("name").ToString())
                .Add(row("contact").ToString())
                .Add(row("address").ToString())
            End With
        Next
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the supplier id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenSupplier(recordId As Integer)
        Using dlg As New DlgSupplier()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                supplierid = Nothing
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenSupplier(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If supplierid = Nothing Then
            MsgBox("Select a supplier to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If
        OpenSupplier(supplierid)
    End Sub

    Private Sub supplierlist_SelectedIndexChanged(sender As Object, e As EventArgs) Handles supplierlist.SelectedIndexChanged
        If supplierlist.SelectedItems.Count = 0 Then
            supplierid = Nothing
            Exit Sub
        End If
        supplierid = CInt(supplierlist.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub supplierlist_DoubleClick(sender As Object, e As EventArgs) Handles supplierlist.DoubleClick
        If supplierlist.SelectedItems.Count = 0 Then Exit Sub
        OpenSupplier(CInt(supplierlist.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If supplierid = Nothing Then
            MsgBox("Select a supplier to delete.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        ' The foreign keys cascade, so deleting a supplier would silently delete its stock-in history.
        Dim stockIns As Integer = CInt(GetValue("SELECT COUNT(*) FROM stockin WHERE supplierid = @id", P("@id", supplierid)))
        If stockIns > 0 Then
            MsgBox("This supplier has " & stockIns & " stock-in record(s) and can't be deleted.", MsgBoxStyle.Exclamation, "Supplier In Use")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this supplier?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
            If SetQuery("DELETE FROM supplier WHERE id = @id", P("@id", supplierid)) Then
                supplierid = Nothing
                fill()
                Toast.Notify("Supplier deleted successfully!")
            End If
        End If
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
        Responsive.Fill(Me.supplierlist)
        Responsive.Follow(Me.RectangleShape1, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
