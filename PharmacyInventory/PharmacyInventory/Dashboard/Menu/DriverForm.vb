Public Class DriverForm
    Public driverid As Integer = Nothing

    Private Sub DriverForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Public Sub fill()
        Dim searchText As String = txtsearch.Text.Trim()

        Dim query As String = "SELECT id, name, license FROM driver"
        If searchText <> "" Then
            query &= " WHERE id LIKE @s OR name LIKE @s OR license LIKE @s"
        End If
        query &= " ORDER BY name ASC"

        GetQuery(query, "driver", P("@s", "%" & searchText & "%"))
        driverlist.Items.Clear()

        For Each row As DataRow In ds.Tables("driver").Rows
            With driverlist.Items.Add(row("id").ToString()).SubItems
                .Add(row("name").ToString())
                .Add(row("license").ToString())
            End With
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the driver id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenDriver(recordId As Integer)
        Using dlg As New DlgDriver()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                driverid = Nothing
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenDriver(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If driverid = Nothing Then
            MsgBox("Select a driver to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If
        OpenDriver(driverid)
    End Sub

    Private Sub driverlist_SelectedIndexChanged(sender As Object, e As EventArgs) Handles driverlist.SelectedIndexChanged
        If driverlist.SelectedItems.Count = 0 Then
            driverid = Nothing
            Exit Sub
        End If
        driverid = CInt(driverlist.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub driverlist_DoubleClick(sender As Object, e As EventArgs) Handles driverlist.DoubleClick
        If driverlist.SelectedItems.Count = 0 Then Exit Sub
        OpenDriver(CInt(driverlist.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If driverid = Nothing Then
            MsgBox("Select a driver to delete.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        ' The foreign keys cascade, so deleting a driver would silently remove their deliveries.
        Dim assigned As Integer = CInt(GetValue("SELECT COUNT(*) FROM order_driver WHERE driverid = @id", P("@id", driverid)))
        If assigned > 0 Then
            MsgBox("This driver is assigned to " & assigned & " delivery(ies) and can't be deleted. Reassign or delete those deliveries first.", MsgBoxStyle.Exclamation, "Driver In Use")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this driver?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
            If SetQuery("DELETE FROM driver WHERE id = @id", P("@id", driverid)) Then
                driverid = Nothing
                fill()
                Toast.Notify("Driver deleted successfully!")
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
        Responsive.Fill(Me.driverlist)
        Responsive.Follow(Me.RectangleShape1, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
