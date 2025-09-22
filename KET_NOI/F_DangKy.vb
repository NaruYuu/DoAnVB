Imports System.Data.SqlClient
Public Class F_DangKy
    Dim ketnoi As SqlConnection
    Private Sub F_DangKy_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ketnoi = New SqlConnection("Data Source=NARUYUU\SQLEXPRESS;Initial Catalog=QuanLyTaiKhoan;Integrated Security=True;Encrypt=False")
        ketnoi.Open()
    End Sub

    Private Sub BtDangKy_Click(sender As Object, e As EventArgs) Handles BtDangKy.Click
        If TxtTenDN.Text.Trim() = "" Then
            MsgBox("Tên đăng nhập không được để trống!")
            Exit Sub
        End If

        If TxtMK.Text.Trim() = "" Then
            MsgBox("Mật khẩu không được để trống!")
            Exit Sub
        End If

        If TxtMK.Text.Length < 8 Then
            MsgBox("Mật khẩu phải có ít nhất 8 kí tự")
            Exit Sub
        End If

        Dim sqlkiemtra As New SqlDataAdapter("SELECT * FROM TaiKhoan WHERE TENDN=@TENDN", ketnoi)
        sqlkiemtra.SelectCommand.Parameters.AddWithValue("@TENDN", TxtTenDN.Text.Trim())

        Dim dbcheck As New DataTable
        sqlkiemtra.Fill(dbcheck)

        If dbcheck.Rows.Count > 0 Then
            MsgBox("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!")
            Exit Sub
        End If

        Dim sqldangky As New SqlCommand("INSERT INTO TaiKhoan (TENDN, MATKHAU) VALUES (@TENDN, @MATKHAU)", ketnoi)
        sqldangky.Parameters.AddWithValue("@TENDN", TxtTenDN.Text.Trim())
        sqldangky.Parameters.AddWithValue("@MATKHAU", TxtMK.Text)

        Try
            sqldangky.ExecuteNonQuery()
            MsgBox("Đăng ký thành công!")
            Me.Close()
            F_DangNhap.Show()
        Catch ex As Exception
            MsgBox("Có lỗi xảy ra trong quá trình đăng ký: " & ex.Message)
        End Try
    End Sub

    Private Sub BtThoat_Click(sender As Object, e As EventArgs) Handles BtThoat.Click
        Close()
        F_DangNhap.Show()
    End Sub
End Class
