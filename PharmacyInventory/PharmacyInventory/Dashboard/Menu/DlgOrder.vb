' Adding and editing an order both happen here. The caller sets RecordID --
' 0 to add, an order id to edit -- and reads the DialogResult: OK means the
' order was written, anything else means nothing was.
Public Class DlgOrder
    ' 0 means a new order.
    Public Property RecordID As Integer

    Private Sub DlgOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        fillCustomers()
        fillProducts()
        cmbcustomer.SelectedIndex = -1
        cmbproduct.SelectedIndex = -1
        lbltotal.Text = "00.00"

        If RecordID > 0 Then
            Me.Text = "Edit order"
            lbltitle.Text = "Edit order"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New order"
            lbltitle.Text = "New order"
            lblrecordid.Text = "new"
        End If

        cmbcustomer.Select()
    End Sub

    Private Sub fillCustomers()
        GetQuery("SELECT id, name FROM customer ORDER BY name", "dlgordercustomer")
        cmbcustomer.DataSource = ds.Tables("dlgordercustomer").Copy()
        cmbcustomer.DisplayMember = "name"
        cmbcustomer.ValueMember = "id"
    End Sub

    Private Sub fillProducts()
        GetQuery("SELECT productid, productname, price, stock FROM product ORDER BY productname", "dlgorderproduct")
        cmbproduct.DataSource = ds.Tables("dlgorderproduct").Copy()
        cmbproduct.DisplayMember = "productname"
        cmbproduct.ValueMember = "productid"
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT o.customerid, od.productid, od.quantity, od.price, p.productname " &
                 "FROM orders o " &
                 "INNER JOIN orderdetails od ON o.id = od.orderid " &
                 "INNER JOIN product p ON od.productid = p.productid " &
                 "WHERE o.id = @o", "dlgorder", P("@o", RecordID))

        lvcart.Items.Clear()

        If ds.Tables("dlgorder").Rows.Count = 0 Then
            ' An order without items: still show its customer so it can be fixed.
            Dim owner As Object = GetValue("SELECT customerid FROM orders WHERE id = @o", P("@o", RecordID))
            If owner Is Nothing OrElse IsDBNull(owner) Then
                MsgBox("That order is no longer there.", MsgBoxStyle.Information, "Not Found")
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Exit Sub
            End If
            cmbcustomer.SelectedValue = owner
            Exit Sub
        End If

        Dim totalPrice As Decimal = 0
        For Each row As DataRow In ds.Tables("dlgorder").Rows
            Dim quantityItem As Integer = CInt(row("quantity"))
            Dim priceItem As Decimal = CDec(row("price"))
            Dim itemTotal As Decimal = quantityItem * priceItem
            totalPrice += itemTotal

            With lvcart.Items.Add(row("productname").ToString()).SubItems
                .Add(quantityItem.ToString())
                .Add(priceItem.ToString("F2"))
                .Add(itemTotal.ToString("F2"))
                .Add(row("productid").ToString())
            End With
        Next

        cmbcustomer.SelectedValue = ds.Tables("dlgorder").Rows(0)("customerid")
        lbltotal.Text = totalPrice.ToString("F2")
    End Sub

    Private Sub btnAddToCart_Click(sender As Object, e As EventArgs) Handles btnaddtocart.Click
        ' The customer is checked when the order is saved, so items can go in first.
        If cmbproduct.SelectedIndex = -1 Then
            MsgBox("Please select a product.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        ' With no stock the quantity box is capped at 0, so say why instead of asking for a quantity.
        If CInt(cmbproduct.SelectedItem("stock")) <= 0 Then
            MsgBox(cmbproduct.Text & " is out of stock.", MsgBoxStyle.Information, "Out of Stock")
            Exit Sub
        End If

        If numquantity.Value <= 0 Then
            MsgBox("Please enter a quantity greater than zero.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        Dim selectedProduct = cmbproduct.SelectedItem
        Dim productName = selectedProduct("productname").ToString()
        Dim productId = CInt(selectedProduct("productid"))
        Dim price = CDec(selectedProduct("price"))
        Dim stock = CInt(selectedProduct("stock"))
        Dim quantity = CInt(numquantity.Value)

        ' Adding a product that is already in the cart increases that line instead of duplicating it.
        Dim existing As ListViewItem = Nothing
        For Each item As ListViewItem In lvcart.Items
            If CInt(item.SubItems(4).Text) = productId Then existing = item
        Next

        Dim newQuantity As Integer = quantity + If(existing Is Nothing, 0, CInt(existing.SubItems(1).Text))
        If newQuantity > stock Then
            MsgBox("Only " & stock & " in stock for " & productName & ".", MsgBoxStyle.Information, "Not Enough Stock")
            Exit Sub
        End If

        If existing IsNot Nothing Then
            Dim existingPrice As Decimal = CDec(existing.SubItems(2).Text)
            existing.SubItems(1).Text = newQuantity.ToString()
            existing.SubItems(3).Text = (existingPrice * newQuantity).ToString("F2")
        Else
            With lvcart.Items.Add(productName).SubItems
                .Add(quantity.ToString())
                .Add(price.ToString("F2"))
                .Add((price * quantity).ToString("F2"))
                .Add(productId.ToString())
            End With
        End If

        UpdateTotal()
        ' Ready for the next product
        cmbproduct.SelectedIndex = -1
        cmbproduct.Focus()
    End Sub

    Private Sub UpdateTotal()
        Dim totalPrice As Decimal = 0
        For Each item As ListViewItem In lvcart.Items
            totalPrice += CDec(item.SubItems(3).Text)
        Next
        lbltotal.Text = totalPrice.ToString("F2")
    End Sub

    Private Sub btnRemoveFromCart_Click(sender As Object, e As EventArgs) Handles btnremovefromcart.Click
        If lvcart.SelectedItems.Count = 0 Then
            MsgBox("Please select an item to remove.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        ' Only the cart changes here; the order itself is written when the dialog
        ' is saved, so Cancel still discards the removal.
        lvcart.Items.Remove(lvcart.SelectedItems(0))
        UpdateTotal()
    End Sub

    ' Delete removes the selected cart line; Enter in the product or quantity box adds to the cart.
    Private Sub lvcart_KeyDown(sender As Object, e As KeyEventArgs) Handles lvcart.KeyDown
        If e.KeyCode = Keys.Delete AndAlso lvcart.SelectedItems.Count > 0 Then
            btnremovefromcart.PerformClick()
            e.Handled = True
        End If
    End Sub

    Private Sub AddOnEnter(sender As Object, e As KeyEventArgs) Handles cmbproduct.KeyDown, numquantity.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnaddtocart.PerformClick()
            e.Handled = True
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub cmbproduct_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbproduct.SelectedIndexChanged
        If cmbproduct.SelectedIndex >= 0 Then
            Dim stock As Integer = CInt(cmbproduct.SelectedItem("stock"))
            numquantity.Maximum = Math.Max(0, stock)
            ' Most items are sold one at a time, so start at 1 instead of 0
            If numquantity.Value = 0 AndAlso stock > 0 Then numquantity.Value = 1
        Else
            numquantity.Maximum = 0
        End If
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If lvcart.Items.Count = 0 Then
            MsgBox("Your cart is empty. Please add items before saving the order.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        If cmbcustomer.SelectedIndex = -1 OrElse cmbcustomer.SelectedValue Is Nothing Then
            MsgBox("Please select a customer.", MsgBoxStyle.Information, "Validation Error")
            Exit Sub
        End If

        Dim customerId As Integer = CInt(cmbcustomer.SelectedValue)

        Try
            If RecordID > 0 Then
                OrderLogic.UpdateOrder(RecordID, customerId, OrderLogic.ReadCart(lvcart))
                Toast.Notify("Order updated successfully!")
            Else
                RecordID = OrderLogic.CreateOrder(customerId, OrderLogic.ReadCart(lvcart))
                Toast.Notify("Order added successfully!")
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        ' Ask only when there is something to lose.
        If lvcart.Items.Count > 0 AndAlso
           MsgBox("Are you sure you want to cancel? All unsaved changes will be lost.",
                  MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Cancel") = MsgBoxResult.No Then
            Exit Sub
        End If

        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub cmbcustomer_GotFocus(sender As Object, e As EventArgs) Handles cmbcustomer.GotFocus
        HandleFocus(shapecustomer, True)
    End Sub

    Private Sub cmbcustomer_LostFocus(sender As Object, e As EventArgs) Handles cmbcustomer.LostFocus
        HandleFocus(shapecustomer, False)
    End Sub

    Private Sub cmbproduct_GotFocus(sender As Object, e As EventArgs) Handles cmbproduct.GotFocus
        HandleFocus(shapeproduct, True)
    End Sub

    Private Sub cmbproduct_LostFocus(sender As Object, e As EventArgs) Handles cmbproduct.LostFocus
        HandleFocus(shapeproduct, False)
    End Sub

    Private Sub numquantity_GotFocus(sender As Object, e As EventArgs) Handles numquantity.GotFocus
        HandleFocus(shapequantity, True)
    End Sub

    Private Sub numquantity_LostFocus(sender As Object, e As EventArgs) Handles numquantity.LostFocus
        HandleFocus(shapequantity, False)
    End Sub
End Class
