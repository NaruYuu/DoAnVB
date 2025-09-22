<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class F_DangKy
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(F_DangKy))
        Me.BtDangKy = New System.Windows.Forms.Button()
        Me.TxtMK = New System.Windows.Forms.TextBox()
        Me.TxtTenDN = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.BtThoat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'BtDangKy
        '
        Me.BtDangKy.Location = New System.Drawing.Point(217, 181)
        Me.BtDangKy.Name = "BtDangKy"
        Me.BtDangKy.Size = New System.Drawing.Size(75, 23)
        Me.BtDangKy.TabIndex = 8
        Me.BtDangKy.Text = "Đăng Ký"
        Me.BtDangKy.UseVisualStyleBackColor = True
        '
        'TxtMK
        '
        Me.TxtMK.Location = New System.Drawing.Point(187, 127)
        Me.TxtMK.Multiline = True
        Me.TxtMK.Name = "TxtMK"
        Me.TxtMK.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TxtMK.Size = New System.Drawing.Size(144, 30)
        Me.TxtMK.TabIndex = 7
        Me.TxtMK.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TxtTenDN
        '
        Me.TxtTenDN.Location = New System.Drawing.Point(187, 73)
        Me.TxtTenDN.Multiline = True
        Me.TxtTenDN.Name = "TxtTenDN"
        Me.TxtTenDN.Size = New System.Drawing.Size(144, 30)
        Me.TxtTenDN.TabIndex = 6
        Me.TxtTenDN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(66, 130)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(56, 13)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Mật Khẩu:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(66, 76)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(87, 13)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Tên Đăng Nhập:"
        '
        'BtThoat
        '
        Me.BtThoat.Location = New System.Drawing.Point(91, 181)
        Me.BtThoat.Name = "BtThoat"
        Me.BtThoat.Size = New System.Drawing.Size(75, 23)
        Me.BtThoat.TabIndex = 11
        Me.BtThoat.Text = "Thoát"
        Me.BtThoat.UseVisualStyleBackColor = True
        '
        'F_DangKy
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(389, 261)
        Me.Controls.Add(Me.BtThoat)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtDangKy)
        Me.Controls.Add(Me.TxtMK)
        Me.Controls.Add(Me.TxtTenDN)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "F_DangKy"
        Me.Text = "Đăng Ký Tài Khoản"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtDangKy As Button
    Friend WithEvents TxtMK As TextBox
    Friend WithEvents TxtTenDN As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents BtThoat As Button
End Class
