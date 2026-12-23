<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DlgProduct
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlheader = New System.Windows.Forms.Panel()
        Me.lbltitle = New System.Windows.Forms.Label()
        Me.lblrecordid = New System.Windows.Forms.Label()
        Me.txtproductname = New Sash.UI.Controls.SashTextBox()
        Me.cbocategory = New Sash.UI.Controls.SashComboBox()
        Me.txtprice = New Sash.UI.Controls.SashTextBox()
        Me.txtstock = New Sash.UI.Controls.SashNumberBox()
        Me.pnlinput = New System.Windows.Forms.Panel()
        Me.ShapeContainer3 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape2 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.btnsave = New Sash.UI.Controls.SashButton()
        Me.btncancel = New Sash.UI.Controls.SashButton()
        Me.pnlheader.SuspendLayout()
        Me.pnlinput.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlheader
        '
        Me.pnlheader.BackColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.pnlheader.Controls.Add(Me.lbltitle)
        Me.pnlheader.Controls.Add(Me.lblrecordid)
        Me.pnlheader.Location = New System.Drawing.Point(0, 0)
        Me.pnlheader.Name = "pnlheader"
        Me.pnlheader.Size = New System.Drawing.Size(580, 56)
        Me.pnlheader.TabIndex = 0
        '
        'lbltitle
        '
        Me.lbltitle.AutoSize = True
        Me.lbltitle.BackColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lbltitle.Font = New System.Drawing.Font("Candara", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitle.ForeColor = System.Drawing.Color.White
        Me.lbltitle.Location = New System.Drawing.Point(18, 11)
        Me.lbltitle.Name = "lbltitle"
        Me.lbltitle.Size = New System.Drawing.Size(160, 33)
        Me.lbltitle.TabIndex = 0
        Me.lbltitle.Text = "New product"
        '
        'lblrecordid
        '
        Me.lblrecordid.AutoSize = True
        Me.lblrecordid.BackColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.lblrecordid.Font = New System.Drawing.Font("Candara", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblrecordid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(152, Byte), Integer))
        Me.lblrecordid.Location = New System.Drawing.Point(460, 18)
        Me.lblrecordid.Name = "lblrecordid"
        Me.lblrecordid.Size = New System.Drawing.Size(40, 24)
        Me.lblrecordid.TabIndex = 1
        Me.lblrecordid.Text = "new"
        '
        'txtproductname
        '
        Me.txtproductname.LabelText = "Product name"
        Me.txtproductname.Location = New System.Drawing.Point(45, 44)
        Me.txtproductname.Name = "txtproductname"
        Me.txtproductname.Size = New System.Drawing.Size(490, 84)
        Me.txtproductname.TabIndex = 0
        '
        'cbocategory
        '
        Me.cbocategory.LabelText = "Category"
        Me.cbocategory.Location = New System.Drawing.Point(45, 140)
        Me.cbocategory.Name = "cbocategory"
        Me.cbocategory.Size = New System.Drawing.Size(205, 84)
        Me.cbocategory.TabIndex = 1
        '
        'txtprice
        '
        Me.txtprice.LabelText = "Price"
        Me.txtprice.Location = New System.Drawing.Point(406, 140)
        Me.txtprice.Name = "txtprice"
        Me.txtprice.Size = New System.Drawing.Size(129, 84)
        Me.txtprice.TabIndex = 3
        '
        'txtstock
        '
        Me.txtstock.LabelText = "Stock"
        Me.txtstock.Location = New System.Drawing.Point(264, 140)
        Me.txtstock.Name = "txtstock"
        Me.txtstock.Size = New System.Drawing.Size(128, 84)
        Me.txtstock.TabIndex = 2
        '
        'pnlinput
        '
        Me.pnlinput.BackColor = System.Drawing.Color.White
        Me.pnlinput.Controls.Add(Me.txtprice)
        Me.pnlinput.Controls.Add(Me.txtstock)
        Me.pnlinput.Controls.Add(Me.cbocategory)
        Me.pnlinput.Controls.Add(Me.txtproductname)
        Me.pnlinput.Controls.Add(Me.ShapeContainer3)
        Me.pnlinput.Location = New System.Drawing.Point(0, 56)
        Me.pnlinput.Name = "pnlinput"
        Me.pnlinput.Size = New System.Drawing.Size(580, 275)
        Me.pnlinput.TabIndex = 14
        '
        'ShapeContainer3
        '
        Me.ShapeContainer3.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer3.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer3.Name = "ShapeContainer3"
        Me.ShapeContainer3.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape2})
        Me.ShapeContainer3.Size = New System.Drawing.Size(580, 275)
        Me.ShapeContainer3.TabIndex = 11
        Me.ShapeContainer3.TabStop = False
        '
        'RectangleShape2
        '
        Me.RectangleShape2.CornerRadius = 10
        Me.RectangleShape2.FillColor = System.Drawing.Color.White
        Me.RectangleShape2.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape2.Location = New System.Drawing.Point(6, 4)
        Me.RectangleShape2.Name = "RectangleShape2"
        Me.RectangleShape2.Size = New System.Drawing.Size(568, 267)
        '
        'btnsave
        '
        Me.btnsave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnsave.Location = New System.Drawing.Point(443, 345)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(119, 49)
        Me.btnsave.TabIndex = 11
        Me.btnsave.Text = "Save"
        '
        'btncancel
        '
        Me.btncancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btncancel.Location = New System.Drawing.Point(312, 345)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(119, 49)
        Me.btncancel.TabIndex = 10
        Me.btncancel.Text = "Cancel"
        Me.btncancel.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'DlgProduct
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 24.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(580, 408)
        Me.Controls.Add(Me.pnlheader)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.pnlinput)
        Me.Font = New System.Drawing.Font("Candara", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgProduct"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "New product"
        Me.pnlheader.ResumeLayout(False)
        Me.pnlheader.PerformLayout()
        Me.pnlinput.ResumeLayout(False)
        Me.pnlinput.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents lblrecordid As System.Windows.Forms.Label
    Friend WithEvents txtproductname As Sash.UI.Controls.SashTextBox
    Friend WithEvents cbocategory As Sash.UI.Controls.SashComboBox
    Friend WithEvents txtprice As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtstock As Sash.UI.Controls.SashNumberBox
    Friend WithEvents pnlinput As System.Windows.Forms.Panel
    Friend WithEvents ShapeContainer3 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape2 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents btnsave As Sash.UI.Controls.SashButton
    Friend WithEvents btncancel As Sash.UI.Controls.SashButton
End Class
