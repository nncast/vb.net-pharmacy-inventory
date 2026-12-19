' Adding and editing a product both happen here. The caller sets RecordID --
' 0 to add, a product id to edit -- and reads the DialogResult: OK means the
' product was written, anything else means nothing was.
Public Class DlgProduct
    ' 0 means a new product.
    Public Property RecordID As Integer

    Private Sub DlgProduct_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' The designer left the default limit of 100, which silently cut larger stock counts to 100 on save.
        txtstock.Maximum = 1000000
        LoadCategories()

        If RecordID > 0 Then
            Me.Text = "Edit product"
            lbltitle.Text = "Edit product"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New product"
            lbltitle.Text = "New product"
            lblrecordid.Text = "new"
        End If

        txtproductname.Select()
    End Sub

    Private Sub LoadCategories()
        GetQuery("SELECT id, categoryname FROM category ORDER BY categoryname ASC", "dlgproductcategory")
        cbocategory.DisplayMember = "categoryname"
        cbocategory.ValueMember = "id"
        cbocategory.DataSource = ds.Tables("dlgproductcategory").Copy()
        cbocategory.SelectedIndex = -1
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT productname, categoryid, stock, price FROM product WHERE productid = @id", "dlgproduct", P("@id", RecordID))
        If ds.Tables("dlgproduct").Rows.Count = 0 Then
            MsgBox("That product is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Dim row As DataRow = ds.Tables("dlgproduct").Rows(0)
        txtproductname.Text = row("productname").ToString()
        Dim stock As Decimal
        Decimal.TryParse(row("stock").ToString(), stock)
        txtstock.Value = Math.Max(0D, Math.Min(stock, txtstock.Maximum))
        txtprice.Text = row("price").ToString()

        If IsDBNull(row("categoryid")) Then
            cbocategory.SelectedIndex = -1
        Else
            cbocategory.SelectedValue = row("categoryid")
        End If
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim price As Decimal

        If txtproductname.Text.Trim = "" Or cbocategory.SelectedIndex = -1 Or txtprice.Text.Trim = "" Then
            MsgBox("All fields are required!", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        If Not Decimal.TryParse(txtprice.Text.Trim(), price) OrElse price < 0 Then
            MsgBox("Price must be a valid amount (0 or more).", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        Dim saved As Boolean
        If RecordID > 0 Then
            saved = SetQuery("UPDATE product SET productname = @name, categoryid = @cat, stock = @stock, price = @price WHERE productid = @id",
                             P("@name", txtproductname.Text.Trim()), P("@cat", cbocategory.SelectedValue),
                             P("@stock", CInt(txtstock.Value)), P("@price", price), P("@id", RecordID))
            If saved Then Toast.Notify("Product updated successfully!")
        Else
            saved = SetQuery("INSERT INTO product (productname, categoryid, stock, price) VALUES (@name, @cat, @stock, @price)",
                             P("@name", txtproductname.Text.Trim()), P("@cat", cbocategory.SelectedValue),
                             P("@stock", CInt(txtstock.Value)), P("@price", price))
            If saved Then Toast.Notify("Product added successfully!")
        End If
        If Not saved Then Exit Sub

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub txtproductname_GotFocus(sender As Object, e As EventArgs) Handles txtproductname.GotFocus
        HandleFocus(shapeproduct, True)
    End Sub

    Private Sub txtproductname_LostFocus(sender As Object, e As EventArgs) Handles txtproductname.LostFocus
        HandleFocus(shapeproduct, False)
    End Sub

    Private Sub cbocategory_GotFocus(sender As Object, e As EventArgs) Handles cbocategory.GotFocus
        HandleFocus(shapecategory, True)
    End Sub

    Private Sub cbocategory_LostFocus(sender As Object, e As EventArgs) Handles cbocategory.LostFocus
        HandleFocus(shapecategory, False)
    End Sub

    Private Sub txtstock_GotFocus(sender As Object, e As EventArgs) Handles txtstock.GotFocus
        HandleFocus(shapestock, True)
    End Sub

    Private Sub txtstock_LostFocus(sender As Object, e As EventArgs) Handles txtstock.LostFocus
        HandleFocus(shapestock, False)
    End Sub

    Private Sub txtprice_GotFocus(sender As Object, e As EventArgs) Handles txtprice.GotFocus
        HandleFocus(shapeprice, True)
    End Sub

    Private Sub txtprice_LostFocus(sender As Object, e As EventArgs) Handles txtprice.LostFocus
        HandleFocus(shapeprice, False)
    End Sub
End Class
