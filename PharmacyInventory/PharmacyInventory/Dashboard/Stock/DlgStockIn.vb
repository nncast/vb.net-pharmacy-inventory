' Adding and editing a stock-in record both happen here. The caller sets
' RecordID -- 0 to add, a stock-in id to edit -- and reads the DialogResult:
' OK means the record was written, anything else means nothing was.
Public Class DlgStockIn
    ' 0 means a new stock-in.
    Public Property RecordID As Integer

    Private Sub DlgStockIn_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' The designer left the default limit of 100 units per stock-in.
        numquantity.Maximum = 1000000
        fillSuppliers()
        fillProducts()

        If RecordID > 0 Then
            Me.Text = "Edit stock-in"
            lbltitle.Text = "Edit stock-in"
            lblrecordid.Text = "#" & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New stock-in"
            lbltitle.Text = "New stock-in"
            lblrecordid.Text = "new"
        End If

        cmbsupplier.Select()
    End Sub

    Private Sub fillSuppliers()
        GetQuery("SELECT id, name FROM supplier ORDER BY name ASC", "dlgstockinsupplier")
        cmbsupplier.DataSource = ds.Tables("dlgstockinsupplier").Copy()
        cmbsupplier.DisplayMember = "name"
        cmbsupplier.ValueMember = "id"
        cmbsupplier.SelectedIndex = -1
    End Sub

    Private Sub fillProducts()
        GetQuery("SELECT productid, productname FROM product ORDER BY productname ASC", "dlgstockinproduct")
        cmbProduct.DataSource = ds.Tables("dlgstockinproduct").Copy()
        cmbProduct.DisplayMember = "productname"
        cmbProduct.ValueMember = "productid"
        cmbProduct.SelectedIndex = -1
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT s.supplierid, sd.productid, sd.quantity " &
                 "FROM stockin s JOIN stockin_details sd ON s.id = sd.stockinid " &
                 "WHERE s.id = @si", "dlgstockin", P("@si", RecordID))
        If ds.Tables("dlgstockin").Rows.Count = 0 Then
            MsgBox("That stock-in record is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Dim row As DataRow = ds.Tables("dlgstockin").Rows(0)
        cmbsupplier.SelectedValue = row("supplierid")
        cmbProduct.SelectedValue = row("productid")
        numquantity.Value = Math.Min(CDec(row("quantity")), numquantity.Maximum)
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If cmbsupplier.SelectedIndex = -1 Or cmbProduct.SelectedIndex = -1 Then
            MsgBox("Please complete all fields.", MsgBoxStyle.Information, "Missing Information")
            Exit Sub
        End If

        If numquantity.Value <= 0 Then
            MsgBox("Quantity must be greater than zero.", MsgBoxStyle.Information, "Missing Information")
            Exit Sub
        End If

        Dim supplierId As Integer = CInt(cmbsupplier.SelectedValue)
        Dim productId As Integer = CInt(cmbProduct.SelectedValue)
        Dim quantity As Integer = CInt(numquantity.Value)

        Try
            If RecordID > 0 Then
                StockLogic.UpdateStockIn(RecordID, supplierId, productId, quantity)
                Toast.Notify("Stock-In Record Updated Successfully!")
            Else
                StockLogic.AddStockIn(supplierId, productId, quantity)
                Toast.Notify("Stock-In Record Added Successfully!")
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub cmbsupplier_GotFocus(sender As Object, e As EventArgs) Handles cmbsupplier.GotFocus
        HandleFocus(shapesupplier, True)
    End Sub

    Private Sub cmbsupplier_LostFocus(sender As Object, e As EventArgs) Handles cmbsupplier.LostFocus
        HandleFocus(shapesupplier, False)
    End Sub

    Private Sub cmbProduct_GotFocus(sender As Object, e As EventArgs) Handles cmbProduct.GotFocus
        HandleFocus(shapeproduct, True)
    End Sub

    Private Sub cmbProduct_LostFocus(sender As Object, e As EventArgs) Handles cmbProduct.LostFocus
        HandleFocus(shapeproduct, False)
    End Sub

    Private Sub numquantity_GotFocus(sender As Object, e As EventArgs) Handles numquantity.GotFocus
        HandleFocus(shapequantity, True)
    End Sub

    Private Sub numquantity_LostFocus(sender As Object, e As EventArgs) Handles numquantity.LostFocus
        HandleFocus(shapequantity, False)
    End Sub
End Class
