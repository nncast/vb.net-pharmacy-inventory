Public Class StockInForm
    Public stockinid As Integer = Nothing

    Private Sub StockInForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    ' Every way into this screen calls fill(), so the history picks up records
    ' added elsewhere.
    Public Sub fill()
        fillstockinhistory()
    End Sub

    Public Sub fillstockinhistory()
        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT s.id, sup.name AS supplier, sup.address, p.productname, sd.quantity, s.transactiondate " &
                              "FROM stockin s " &
                              "JOIN supplier sup ON s.supplierid = sup.id " &
                              "JOIN stockin_details sd ON s.id = sd.stockinid " &
                              "JOIN product p ON sd.productid = p.productid "

        If search <> "" Then
            query &= "WHERE s.id LIKE @s OR sup.name LIKE @s OR sup.address LIKE @s OR p.productname LIKE @s OR sd.quantity LIKE @s OR s.transactiondate LIKE @s "
        End If

        query &= "ORDER BY s.transactiondate DESC"

        GetQuery(query, "stockin_history", P("@s", "%" & search & "%"))
        liststockin.Items.Clear()

        For Each row As DataRow In ds.Tables("stockin_history").Rows
            With liststockin.Items.Add(row("id").ToString()).SubItems
                .Add(row("supplier").ToString())
                .Add(row("address").ToString())
                .Add(row("productname").ToString())
                .Add(row("quantity").ToString())
                .Add(Convert.ToDateTime(row("transactiondate")).ToString("yyyy-MM-dd HH:mm:ss"))
            End With
        Next
    End Sub

    ' New, Update and the list's double-click all go through the same dialog:
    ' it takes the stock-in id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenStockIn(recordId As Integer)
        Using dlg As New DlgStockIn()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fillstockinhistory()
                stockinid = Nothing
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenStockIn(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If stockinid = Nothing Then
            MsgBox("Please select a stock-in record to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If
        OpenStockIn(stockinid)
    End Sub

    Private Sub liststockin_SelectedIndexChanged(sender As Object, e As EventArgs) Handles liststockin.SelectedIndexChanged
        If liststockin.SelectedItems.Count = 0 Then
            stockinid = Nothing
            Exit Sub
        End If
        stockinid = CInt(liststockin.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub liststockin_DoubleClick(sender As Object, e As EventArgs) Handles liststockin.DoubleClick
        If liststockin.SelectedItems.Count = 0 Then Exit Sub
        OpenStockIn(CInt(liststockin.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If stockinid = Nothing Then
            MsgBox("Please select a stock-in record to delete.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this stock-in record? Its quantity will be removed from the product's stock.", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
            Try
                StockLogic.DeleteStockIn(stockinid)
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.Critical, "Error")
                Exit Sub
            End Try

            stockinid = Nothing
            fillstockinhistory()
            Toast.Notify("Stock-In Record Deleted Successfully!")
        End If
    End Sub

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fillstockinhistory()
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
        Responsive.Fill(Me.liststockin)
        Responsive.Follow(Me.RectangleShape3, Responsive.Follows.Width Or Responsive.Follows.Height)
    End Sub
End Class
