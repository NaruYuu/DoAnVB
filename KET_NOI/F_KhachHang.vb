Imports System.Data.SqlClient

Public Class F_KhachHang
    Dim ketnoi As SqlConnection
    Dim vitrihientai As Integer = 0
    Private Sub F_KhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ketnoi = New SqlConnection("Data Source=NARUYUU\SQLEXPRESS;Initial Catalog=QuanLyTaiKhoan;Integrated Security=True;Encrypt=False")
        ketnoi.Open()
        Dim adapter As New SqlDataAdapter("select * from tblKhachHang", ketnoi)
        Dim dataset As New DataSet
        adapter.Fill(dataset, "tblKhachhang")
        DataDS.DataSource = dataset.Tables("tblKhachHang")
        vitrihientai = 0
        capnhatdatagrid()
    End Sub
    Private Sub load_dulieu()
        Dim dt As New DataTable
        Dim da As New SqlDataAdapter("select * from tblKhachHang", ketnoi)
        da.Fill(dt)
        DataDS.DataSource = dt
    End Sub
    Private Sub capnhatdatagrid()
        If DataDS.Rows.Count > 0 AndAlso vitrihientai >= 0 AndAlso vitrihientai < DataDS.Rows.Count Then
            DataDS.Rows(vitrihientai).Selected = True
            DataDS.CurrentCell = DataDS.Rows(vitrihientai).Cells(0)
        End If
    End Sub

    Private Sub BtThem_Click(sender As Object, e As EventArgs) Handles BtThem.Click
        If TxtMaKhach.Text.Trim() = "" Then
            MsgBox("Khoá chính không được để trống!", vbYes, "Chú ý!!!")
            TxtMaKhach.Focus()
            Exit Sub
        End If
        Dim sqlkiemtra As New SqlDataAdapter("select * from tblKhachHang where MaKH=@MaKH", ketnoi)
        sqlkiemtra.SelectCommand.Parameters.AddWithValue("@MaKH", TxtMaKhach.Text.Trim())
        Dim dbcheck As New DataTable
        sqlkiemtra.Fill(dbcheck)
        If dbcheck.Rows.Count > 0 Then
            MsgBox("Mã khách này đã có, vui lòng nhập lại!", vbYes, "Abort!!!")
            TxtMaKhach.Clear()
            TxtHoTen.Clear()
            TxtDiaChi.Clear()
            TxtDT.Clear()
            TxtMaKhach.Focus()
            Exit Sub
        End If
        Try
            If ketnoi.State = ConnectionState.Closed Then
                ketnoi.Open()
            End If
            Dim sqldangky As New SqlCommand("INSERT INTO tblKhachHang(MaKH, TenKH, DiaChi, SoDienThoai) VALUES (@MaKH,@TenKH,@DiaChi,@DienThoai)", ketnoi)
            sqldangky.Parameters.AddWithValue("@MaKH", TxtMaKhach.Text.Trim())
            sqldangky.Parameters.AddWithValue("@TenKH", TxtHoTen.Text.Trim())
            sqldangky.Parameters.AddWithValue("@DiaChi", TxtDiaChi.Text.Trim())
            sqldangky.Parameters.AddWithValue("@DienThoai", TxtDT.Text.Trim())
            sqldangky.ExecuteNonQuery()
            MsgBox("Thêm thành công!", vbYes, "Abort!!!")
            load_dulieu()
            TxtMaKhach.Clear()
            TxtHoTen.Clear()
            TxtDiaChi.Clear()
            TxtDT.Clear()
            TxtMaKhach.Focus()
        Catch ex As Exception
            MsgBox("Lỗi SQl: " & ex.Message, vbYes, "Lỗi!!!")
        Finally
            ketnoi.Close()
        End Try
    End Sub

    Private Sub BtLuu_Click(sender As Object, e As EventArgs) Handles BtLuu.Click
        If TxtMaKhach.Text.Trim() = "" Then
            MsgBox("Mã khách hàng không được để trống!", vbYes, "Chú ý!!!")
            TxtMaKhach.Focus()
            Exit Sub
        End If
        Try
            If ketnoi.State = ConnectionState.Closed Then
                ketnoi.Open()
            End If
            Dim sqlUpdate As New SqlCommand("UPDATE tblKhachHang SET TenKH=@TenKH, DiaChi=@DiaChi, SoDienThoai=@DienThoai WHERE MaKH=@MaKH", ketnoi)
            sqlUpdate.Parameters.AddWithValue("@MaKH", TxtMaKhach.Text.Trim())
            sqlUpdate.Parameters.AddWithValue("@TenKH", TxtHoTen.Text.Trim())
            sqlUpdate.Parameters.AddWithValue("@DiaChi", TxtDiaChi.Text.Trim())
            sqlUpdate.Parameters.AddWithValue("@DienThoai", TxtDT.Text.Trim())
            Dim rowsAffected As Integer = sqlUpdate.ExecuteNonQuery()
            If rowsAffected > 0 Then
                MsgBox("Lưu thành công!", vbYes, "Thông báo")
                load_dulieu()
                TxtMaKhach.Clear()
                TxtHoTen.Clear()
                TxtDiaChi.Clear()
                TxtDT.Clear()
                TxtMaKhach.Focus()
            Else
                MsgBox("Không tìm thấy khách hàng để cập nhật!", vbYes, "Thông báo")
            End If
        Catch ex As Exception
            MsgBox("Lỗi SQL: " & ex.Message, vbYes, "Lỗi!!!")
        Finally
            ketnoi.Close()
        End Try
    End Sub

    Private Sub BtSua_Click(sender As Object, e As EventArgs) Handles BtSua.Click
        If DataDS.SelectedRows.Count = 0 Then
            MsgBox("Vui lòng chọn khách hàng cần sửa!", vbYes, "Chú ý!!!")
            Exit Sub
        End If

        Dim selectedRow As DataGridViewRow = DataDS.SelectedRows(0)
        TxtMaKhach.Text = selectedRow.Cells("MaKH").Value.ToString()
        TxtHoTen.Text = selectedRow.Cells("TenKH").Value.ToString()
        TxtDiaChi.Text = selectedRow.Cells("DiaChi").Value.ToString()
        TxtDT.Text = selectedRow.Cells("SoDienThoai").Value.ToString()
        TxtMaKhach.Enabled = False
        TxtHoTen.Focus()
    End Sub

    Private Sub BtXoa_Click(sender As Object, e As EventArgs) Handles BtXoa.Click
        If DataDS.SelectedRows.Count = 0 Then
            MsgBox("Vui lòng chọn khách hàng cần xóa!", vbYes, "Chú ý!!!")
            Exit Sub
        End If
        Dim makh As String = DataDS.SelectedRows(0).Cells("MaKH").Value.ToString()
        If MsgBox("Bạn có chắc muốn xóa khách hàng này không?", vbYesNo, "Xác nhận") = vbYes Then
            Try
                If ketnoi.State = ConnectionState.Closed Then
                    ketnoi.Open()
                End If
                Dim sqlDel As New SqlCommand("DELETE FROM tblKhachHang WHERE MaKH=@MaKH", ketnoi)
                sqlDel.Parameters.AddWithValue("@MaKH", makh)
                sqlDel.ExecuteNonQuery()
                MsgBox("Xóa thành công!", vbYes, "Thông báo")
                load_dulieu()
            Catch ex As Exception
                MsgBox("Lỗi SQL: " & ex.Message, vbYes, "Lỗi!!!")
            Finally
                ketnoi.Close()
            End Try
        End If
    End Sub

    Private Sub BtTimKiem_Click(sender As Object, e As EventArgs) Handles BtTimKiem.Click
        Dim tukhoa As String = TxtMaKhach.Text.Trim()
        If tukhoa = "" Then
            MsgBox("Vui lòng nhập mã khách hoặc tên khách để tìm!", vbYes, "Chú ý!!!")
            Exit Sub
        End If
        Dim dt As New DataTable
        Dim sql As String = "SELECT * FROM tblKhachHang WHERE MaKH LIKE @TuKhoa OR TenKH LIKE @TuKhoa"
        Dim da As New SqlDataAdapter(sql, ketnoi)
        da.SelectCommand.Parameters.AddWithValue("@TuKhoa", "%" & tukhoa & "%")
        da.Fill(dt)
        If dt.Rows.Count = 0 Then
            MsgBox("Không tìm thấy khách hàng!", vbYes, "Thông báo")
        End If
        DataDS.DataSource = dt
    End Sub

    Private Sub BtThoat_Click(sender As Object, e As EventArgs) Handles BtThoat.Click
        If MsgBox("Bạn có chắc muốn thoát không?", vbYesNo, "Xác nhận") = vbYes Then
            Me.Close()
        End If
    End Sub

End Class