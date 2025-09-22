Imports System.Data.SqlClient
Imports System.Xml

Public Class Form1
    Dim ketnoi As SqlConnection
    Dim vitrihientai As Integer = 0
    Private Sub F_KhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ketnoi = New SqlConnection("Data Source=NARUYUU\SQLEXPRESS;Initial Catalog=QLSV;Integrated Security=True;Encrypt=False")
        ketnoi.Open()
        Dim adapter As New SqlDataAdapter("select * from SINHVIEN", ketnoi)
        Dim dataset As New DataSet
        adapter.Fill(dataset, "SINHVIEN")
        DataDS.DataSource = dataset.Tables("SINHVIEN")
        vitrihientai = 0
        capnhatdatagrid()
    End Sub
    Private Sub load_dulieu()
        Dim dt As New DataTable
        Dim da As New SqlDataAdapter("select * from SINHVIEN", ketnoi)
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
        If TxtMaSV.Text.Trim() = "" Then
            MsgBox("Khoá chính không được để trống!", vbYes, "Chú ý!!!")
            TxtMaSV.Focus()
            Exit Sub
        End If
        Dim sqlkiemtra As New SqlDataAdapter("select * from SINHVIEN where MaSV=@MaSV", ketnoi)
        sqlkiemtra.SelectCommand.Parameters.AddWithValue("@MaSV", TxtMaSV.Text.Trim())
        Dim dbcheck As New DataTable
        sqlkiemtra.Fill(dbcheck)
        If dbcheck.Rows.Count > 0 Then
            MsgBox("Mã SV này đã có, vui lòng nhập lại!", vbYes, "Abort!!!")
            TxtMaSV.Clear()
            TxtTenSV.Clear()
            TxtToan.Clear()
            TxtVan.Clear()
            TxtMaSV.Focus()
            Exit Sub
        End If
        Try
            If ketnoi.State = ConnectionState.Closed Then
                ketnoi.Open()
            End If
            Dim sqldangky As New SqlCommand("INSERT INTO SINHVIEN(MASV, TENSV, TOAN, VAN, DIEMTB) VALUES (@MASV,@TENSV,@TOAN,@VAN,@DIEMTB)", ketnoi)
            sqldangky.Parameters.AddWithValue("@MASV", TxtMaSV.Text.Trim())
            sqldangky.Parameters.AddWithValue("@TENSV", TxtTenSV.Text.Trim())
            sqldangky.Parameters.AddWithValue("@TOAN", TxtToan.Text.Trim())
            sqldangky.Parameters.AddWithValue("@VAN", TxtVan.Text.Trim())
            Dim diemTB As Double = (Convert.ToDouble(TxtToan.Text.Trim()) + Convert.ToDouble(TxtVan.Text.Trim())) / 2
            sqldangky.Parameters.AddWithValue("@DIEMTB", diemTB)
            sqldangky.ExecuteNonQuery()
            MsgBox("Thêm thành công!", vbYes, "Abort!!!")
            load_dulieu()
            TxtMaSV.Clear()
            TxtTenSV.Clear()
            TxtToan.Clear()
            TxtVan.Clear()
            TxtMaSV.Focus()
        Catch ex As Exception
            MsgBox("Lỗi SQl: " & ex.Message, vbYes, "Lỗi!!!")
        Finally
            ketnoi.Close()
        End Try
    End Sub
    Private Sub BtTimKiem_Click(sender As Object, e As EventArgs) Handles BtTimKiem.Click
        Dim masv As String = InputBox("Nhập mã SV cần tìm:", "Tìm Kiếm SV")

        If masv = "" Then
            MessageBox.Show("Bạn chưa nhập mã SV!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim query As String = "SELECT * FROM SINHVIEN WHERE MASV = @MASV"
        Dim command As New SqlCommand(query, ketnoi)
        command.Parameters.AddWithValue("@MASV", masv)

        Dim adapter As New SqlDataAdapter(command)
        Dim table As New DataTable()
        adapter.Fill(table)

        If table.Rows.Count > 0 Then

            TxtMaSV.Text = table.Rows(0)("MASV").ToString()
            TxtTenSV.Text = table.Rows(0)("TENSV").ToString()
            TxtToan.Text = table.Rows(0)("TOAN").ToString()
            TxtVan.Text = table.Rows(0)("VAN").ToString()


            For Each row As DataGridViewRow In DataDS.Rows
                If row.Cells("MASV").Value.ToString() = masv Then
                    row.Selected = True
                    DataDS.CurrentCell = row.Cells(0)
                    Exit For
                End If
            Next
        Else
            MessageBox.Show("Không tìm thấy mã SV này", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub BtThoat_Click(sender As Object, e As EventArgs) Handles BtThoat.Click
        Close()
    End Sub
End Class