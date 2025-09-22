<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.DataDS = New System.Windows.Forms.DataGridView()
        Me.TxtMaSV = New System.Windows.Forms.TextBox()
        Me.TxtTenSV = New System.Windows.Forms.TextBox()
        Me.TxtToan = New System.Windows.Forms.TextBox()
        Me.TxtVan = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.BtThem = New System.Windows.Forms.Button()
        Me.BtTimKiem = New System.Windows.Forms.Button()
        Me.BtThoat = New System.Windows.Forms.Button()
        CType(Me.DataDS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataDS
        '
        Me.DataDS.BackgroundColor = System.Drawing.SystemColors.Control
        Me.DataDS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataDS.Location = New System.Drawing.Point(25, 17)
        Me.DataDS.Name = "DataDS"
        Me.DataDS.Size = New System.Drawing.Size(756, 252)
        Me.DataDS.TabIndex = 0
        '
        'TxtMaSV
        '
        Me.TxtMaSV.Location = New System.Drawing.Point(92, 323)
        Me.TxtMaSV.Name = "TxtMaSV"
        Me.TxtMaSV.Size = New System.Drawing.Size(278, 20)
        Me.TxtMaSV.TabIndex = 16
        '
        'TxtTenSV
        '
        Me.TxtTenSV.Location = New System.Drawing.Point(92, 386)
        Me.TxtTenSV.Name = "TxtTenSV"
        Me.TxtTenSV.Size = New System.Drawing.Size(278, 20)
        Me.TxtTenSV.TabIndex = 17
        '
        'TxtToan
        '
        Me.TxtToan.Location = New System.Drawing.Point(506, 323)
        Me.TxtToan.Name = "TxtToan"
        Me.TxtToan.Size = New System.Drawing.Size(258, 20)
        Me.TxtToan.TabIndex = 18
        '
        'TxtVan
        '
        Me.TxtVan.Location = New System.Drawing.Point(506, 386)
        Me.TxtVan.Name = "TxtVan"
        Me.TxtVan.Size = New System.Drawing.Size(258, 20)
        Me.TxtVan.TabIndex = 19
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(44, 326)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 13)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Mã SV:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(44, 389)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(46, 13)
        Me.Label2.TabIndex = 21
        Me.Label2.Text = "Tên SV:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(426, 326)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 13)
        Me.Label3.TabIndex = 22
        Me.Label3.Text = "Điểm Toán:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(426, 389)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(56, 13)
        Me.Label4.TabIndex = 23
        Me.Label4.Text = "Điểm Văn:"
        '
        'BtThem
        '
        Me.BtThem.Location = New System.Drawing.Point(128, 436)
        Me.BtThem.Name = "BtThem"
        Me.BtThem.Size = New System.Drawing.Size(75, 23)
        Me.BtThem.TabIndex = 24
        Me.BtThem.Text = "Thêm"
        Me.BtThem.UseVisualStyleBackColor = True
        '
        'BtTimKiem
        '
        Me.BtTimKiem.Location = New System.Drawing.Point(369, 436)
        Me.BtTimKiem.Name = "BtTimKiem"
        Me.BtTimKiem.Size = New System.Drawing.Size(75, 23)
        Me.BtTimKiem.TabIndex = 25
        Me.BtTimKiem.Text = "Tìm Kiếm"
        Me.BtTimKiem.UseVisualStyleBackColor = True
        '
        'BtThoat
        '
        Me.BtThoat.ForeColor = System.Drawing.Color.Red
        Me.BtThoat.Location = New System.Drawing.Point(604, 436)
        Me.BtThoat.Name = "BtThoat"
        Me.BtThoat.Size = New System.Drawing.Size(75, 23)
        Me.BtThoat.TabIndex = 26
        Me.BtThoat.Text = "Thoát"
        Me.BtThoat.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 487)
        Me.Controls.Add(Me.BtThoat)
        Me.Controls.Add(Me.BtTimKiem)
        Me.Controls.Add(Me.BtThem)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtVan)
        Me.Controls.Add(Me.TxtToan)
        Me.Controls.Add(Me.TxtTenSV)
        Me.Controls.Add(Me.TxtMaSV)
        Me.Controls.Add(Me.DataDS)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataDS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataDS As DataGridView
    Friend WithEvents TxtMaSV As TextBox
    Friend WithEvents TxtTenSV As TextBox
    Friend WithEvents TxtToan As TextBox
    Friend WithEvents TxtVan As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents BtThem As Button
    Friend WithEvents BtTimKiem As Button
    Friend WithEvents BtThoat As Button
End Class
