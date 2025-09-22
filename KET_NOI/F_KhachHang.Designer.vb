<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F_KhachHang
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(F_KhachHang))
        Me.DataDS = New System.Windows.Forms.DataGridView()
        Me.BtThem = New System.Windows.Forms.Button()
        Me.BtSua = New System.Windows.Forms.Button()
        Me.BtXoa = New System.Windows.Forms.Button()
        Me.BtTimKiem = New System.Windows.Forms.Button()
        Me.BtLuu = New System.Windows.Forms.Button()
        Me.BtThoat = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TxtMaKhach = New System.Windows.Forms.TextBox()
        Me.TxtHoTen = New System.Windows.Forms.TextBox()
        Me.TxtDiaChi = New System.Windows.Forms.TextBox()
        Me.TxtDT = New System.Windows.Forms.TextBox()
        CType(Me.DataDS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataDS
        '
        Me.DataDS.BackgroundColor = System.Drawing.SystemColors.Control
        Me.DataDS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataDS.Location = New System.Drawing.Point(20, 20)
        Me.DataDS.Name = "DataDS"
        Me.DataDS.Size = New System.Drawing.Size(587, 153)
        Me.DataDS.TabIndex = 0
        '
        'BtThem
        '
        Me.BtThem.Location = New System.Drawing.Point(44, 291)
        Me.BtThem.Name = "BtThem"
        Me.BtThem.Size = New System.Drawing.Size(77, 33)
        Me.BtThem.TabIndex = 5
        Me.BtThem.Text = "Thêm"
        Me.BtThem.UseVisualStyleBackColor = True
        '
        'BtSua
        '
        Me.BtSua.Location = New System.Drawing.Point(139, 291)
        Me.BtSua.Name = "BtSua"
        Me.BtSua.Size = New System.Drawing.Size(77, 33)
        Me.BtSua.TabIndex = 6
        Me.BtSua.Text = "Sửa"
        Me.BtSua.UseVisualStyleBackColor = True
        '
        'BtXoa
        '
        Me.BtXoa.Location = New System.Drawing.Point(236, 291)
        Me.BtXoa.Name = "BtXoa"
        Me.BtXoa.Size = New System.Drawing.Size(77, 33)
        Me.BtXoa.TabIndex = 7
        Me.BtXoa.Text = "Xoá"
        Me.BtXoa.UseVisualStyleBackColor = True
        '
        'BtTimKiem
        '
        Me.BtTimKiem.Location = New System.Drawing.Point(331, 291)
        Me.BtTimKiem.Name = "BtTimKiem"
        Me.BtTimKiem.Size = New System.Drawing.Size(77, 33)
        Me.BtTimKiem.TabIndex = 8
        Me.BtTimKiem.Text = "Tìm Kiếm"
        Me.BtTimKiem.UseVisualStyleBackColor = True
        '
        'BtLuu
        '
        Me.BtLuu.Location = New System.Drawing.Point(425, 291)
        Me.BtLuu.Name = "BtLuu"
        Me.BtLuu.Size = New System.Drawing.Size(77, 33)
        Me.BtLuu.TabIndex = 9
        Me.BtLuu.Text = "Lưu"
        Me.BtLuu.UseVisualStyleBackColor = True
        '
        'BtThoat
        '
        Me.BtThoat.Location = New System.Drawing.Point(517, 291)
        Me.BtThoat.Name = "BtThoat"
        Me.BtThoat.Size = New System.Drawing.Size(77, 33)
        Me.BtThoat.TabIndex = 10
        Me.BtThoat.Text = "Thoát"
        Me.BtThoat.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(27, 193)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(106, 13)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "Mã Khách Hàng: "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(41, 243)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(57, 13)
        Me.Label2.TabIndex = 12
        Me.Label2.Text = "Họ Tên: "
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(328, 193)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(56, 13)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Địa Chỉ: "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(315, 243)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 13)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "Điện Thoại: "
        '
        'TxtMaKhach
        '
        Me.TxtMaKhach.Location = New System.Drawing.Point(139, 190)
        Me.TxtMaKhach.Multiline = True
        Me.TxtMaKhach.Name = "TxtMaKhach"
        Me.TxtMaKhach.Size = New System.Drawing.Size(161, 27)
        Me.TxtMaKhach.TabIndex = 15
        '
        'TxtHoTen
        '
        Me.TxtHoTen.Location = New System.Drawing.Point(139, 240)
        Me.TxtHoTen.Multiline = True
        Me.TxtHoTen.Name = "TxtHoTen"
        Me.TxtHoTen.Size = New System.Drawing.Size(161, 26)
        Me.TxtHoTen.TabIndex = 16
        '
        'TxtDiaChi
        '
        Me.TxtDiaChi.Location = New System.Drawing.Point(399, 190)
        Me.TxtDiaChi.Multiline = True
        Me.TxtDiaChi.Name = "TxtDiaChi"
        Me.TxtDiaChi.Size = New System.Drawing.Size(171, 27)
        Me.TxtDiaChi.TabIndex = 17
        '
        'TxtDT
        '
        Me.TxtDT.Location = New System.Drawing.Point(398, 240)
        Me.TxtDT.Multiline = True
        Me.TxtDT.Name = "TxtDT"
        Me.TxtDT.Size = New System.Drawing.Size(171, 26)
        Me.TxtDT.TabIndex = 18
        '
        'F_KhachHang
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.KET_NOI.My.Resources.Resources.Screenshot_2025_06_05_102535
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(628, 336)
        Me.Controls.Add(Me.TxtDT)
        Me.Controls.Add(Me.TxtDiaChi)
        Me.Controls.Add(Me.TxtHoTen)
        Me.Controls.Add(Me.TxtMaKhach)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtThoat)
        Me.Controls.Add(Me.BtLuu)
        Me.Controls.Add(Me.BtTimKiem)
        Me.Controls.Add(Me.BtXoa)
        Me.Controls.Add(Me.BtSua)
        Me.Controls.Add(Me.BtThem)
        Me.Controls.Add(Me.DataDS)
        Me.DoubleBuffered = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "F_KhachHang"
        Me.Text = "Phần Mềm Quản Lý Khách Hàng"
        CType(Me.DataDS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataDS As DataGridView
    Friend WithEvents BtThem As Button
    Friend WithEvents BtSua As Button
    Friend WithEvents BtXoa As Button
    Friend WithEvents BtTimKiem As Button
    Friend WithEvents BtLuu As Button
    Friend WithEvents BtThoat As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtMaKhach As TextBox
    Friend WithEvents TxtHoTen As TextBox
    Friend WithEvents TxtDiaChi As TextBox
    Friend WithEvents TxtDT As TextBox
End Class
