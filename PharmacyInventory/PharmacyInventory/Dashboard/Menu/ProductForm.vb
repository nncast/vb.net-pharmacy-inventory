Public Class ProductForm
    Public productid As Integer = Nothing

    Private Sub ProductForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub

    Public Sub fill()
        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT p.productid, p.productname, p.categoryid, c.categoryname, p.stock, p.price " &
                              "FROM product p LEFT JOIN category c ON p.categoryid = c.id "

        ' Add search filter
        If search <> "" Then
            query &= "WHERE p.productid LIKE @s OR p.productname LIKE @s OR c.categoryname LIKE @s OR p.price LIKE @s OR p.stock LIKE @s "
        End If

        query &= "ORDER BY p.productname ASC"

        GetQuery(query, "product", P("@s", "%" & search & "%"))
        productlist.Items.Clear()

        For Each row As DataRow In ds.Tables("product").Rows
            With productlist.Items.Add(row("productid").ToString())
                .SubItems.Add(row("productname").ToString())
                .SubItems.Add(row("categoryname").ToString())
                .SubItems.Add(row("stock").ToString())
                .SubItems.Add(row("price").ToString())
                .Tag = row("categoryid")
            End With
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the product id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenProduct(recordId As Integer)
        Using dlg As New DlgProduct()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                productid = Nothing
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenProduct(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If productid = Nothing Then
            MsgBox("Select a product to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If
        OpenProduct(productid)
    End Sub

    Private Sub productlist_SelectedIndexChanged(sender As Object, e As EventArgs) Handles productlist.SelectedIndexChanged
        If productlist.SelectedItems.Count = 0 Then
            productid = Nothing
            Exit Sub
        End If
        productid = CInt(productlist.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub productlist_DoubleClick(sender As Object, e As EventArgs) Handles productlist.DoubleClick
        If productlist.SelectedItems.Count = 0 Then Exit Sub
        OpenProduct(CInt(productlist.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If productid = Nothing Then
            MsgBox("Select a product to delete.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        ' The foreign keys cascade, so deleting a product would erase it from past orders and stock history.
        Dim used As Integer = CInt(GetValue("SELECT (SELECT COUNT(*) FROM orderdetails WHERE productid = @id) + (SELECT COUNT(*) FROM stockin_details WHERE productid = @id) + (SELECT COUNT(*) FROM stockout_details WHERE productid = @id)",
                                            P("@id", productid)))
        If used > 0 Then
            MsgBox("This product appears in orders or stock records and can't be deleted.", MsgBoxStyle.Exclamation, "Product In Use")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this product?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
            If SetQuery("DELETE FROM product WHERE productid = @id", P("@id", productid)) Then
                productid = Nothing
                fill()
                Toast.Notify("Product deleted successfully!")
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
        Responsive.Fill(Me.productlist)
        Responsive.Follow(Me.RectangleShape1, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
