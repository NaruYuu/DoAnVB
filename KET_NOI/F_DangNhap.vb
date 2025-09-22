Imports System.Data.SqlClient
Public Class F_DangNhap
    Dim ketnoi As SqlConnection
    Private Sub F_DangNhap_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ketnoi = New SqlConnection("Data Source=NARUYUU\SQLEXPRESS;Initial Catalog=QuanLyTaiKhoan;Integrated Security=True;Encrypt=False")
        ketnoi.Open()
    End Sub

    Private Sub BtDangNhap_Click(sender As Object, e As EventArgs) Handles BtDangNhap.Click
        If TxtTenDN.Text.Trim() = "" Then
            MsgBox("Tên Đăng Nhập Không Được Để Trống")
            Exit Sub
        End If
        Dim sql As New SqlDataAdapter("SELECT * FROM TaiKhoan WHERE TENDN=@TENDN AND MATKHAU=@MATKHAU", ketnoi)
        sql.SelectCommand.Parameters.AddWithValue("@TENDN", TxtTenDN.Text.Trim())
        sql.SelectCommand.Parameters.AddWithValue("@MATKHAU", TxtMK.Text)

        Dim db As New DataTable
        sql.Fill(db)
        If db.Rows.Count > 0 Then
            MsgBox("Đăng Nhập Thành Công")
            Me.Hide()
            F_KhachHang.Show()
        Else

            MsgBox("Sai Tên Đăng Nhập Hoặc Mật Khẩu")
        End If

    End Sub

    Private Sub BtDangKy_Click(sender As Object, e As EventArgs) Handles BtDangKy.Click
        F_DangKy.Show()
        Me.Hide()
        TxtTenDN.Clear()
        TxtMK.Clear()
        TxtTenDN.Focus()
    End Sub

    Private Sub BtThoat_Click(sender As Object, e As EventArgs) Handles BtThoat.Click
        Close()
    End Sub
End Class
