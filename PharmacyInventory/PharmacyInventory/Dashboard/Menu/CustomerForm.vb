Public Class CustomerForm
    Public customerid As Integer = Nothing

    Private Sub CustomerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT id, name, contact, address FROM customer"
        If search <> "" Then
            query &= " WHERE id LIKE @s OR name LIKE @s OR contact LIKE @s OR address LIKE @s"
        End If
        query &= " ORDER BY name ASC"

        GetQuery(query, "customer", P("@s", "%" & search & "%"))
        customerlist.Items.Clear()

        For Each row As DataRow In ds.Tables("customer").Rows
            With customerlist.Items.Add(row("id").ToString()).SubItems
                .Add(row("name").ToString())
                .Add(row("contact").ToString())
                .Add(row("address").ToString())
            End With
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the customer id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenCustomer(recordId As Integer)
        Using dlg As New DlgCustomer()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                customerid = Nothing
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenCustomer(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If customerid = Nothing Then
            MsgBox("Select a customer to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If
        OpenCustomer(customerid)
    End Sub

    Private Sub customerlist_SelectedIndexChanged(sender As Object, e As EventArgs) Handles customerlist.SelectedIndexChanged
        If customerlist.SelectedItems.Count = 0 Then
            customerid = Nothing
            Exit Sub
        End If
        customerid = CInt(customerlist.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub customerlist_DoubleClick(sender As Object, e As EventArgs) Handles customerlist.DoubleClick
        If customerlist.SelectedItems.Count = 0 Then Exit Sub
        OpenCustomer(CInt(customerlist.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If customerid = Nothing Then
            MsgBox("Select a customer to delete.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        ' The foreign keys cascade, so deleting a customer would silently delete their orders and deliveries.
        Dim orders As Integer = CInt(GetValue("SELECT COUNT(*) FROM orders WHERE customerid = @id", P("@id", customerid)))
        If orders > 0 Then
            MsgBox("This customer has " & orders & " order(s) and can't be deleted.", MsgBoxStyle.Exclamation, "Customer In Use")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this customer?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
            If SetQuery("DELETE FROM customer WHERE id = @id", P("@id", customerid)) Then
                customerid = Nothing
                fill()
                Toast.Notify("Customer deleted successfully!")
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
        Responsive.Fill(Me.customerlist)
        Responsive.Follow(Me.RectangleShape1, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
