Imports System.Data.SqlClient
Imports System.Data
Public Class Form10
    Public koneksi, sql As String
    Public con As SqlClient.SqlConnection
    Public com As SqlClient.SqlCommand
    Public adapter As SqlClient.SqlDataAdapter
    Public dreader As SqlClient.SqlDataReader
    Public tabelanggota As New DataTable
    Public waktu As Timer
    Sub bersih()
        nip.Text = ""
        nama.Text = ""
        alamat.Text = ""
        telp.Text = ""
        hp.Text = ""
        jabatan.Text = ""
    End Sub
    Sub daftar()
        con.Open()
        sql = "select * from anggota"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabelanggota.Clear()
        adapter.Fill(tabelanggota)
        con.Close()
    End Sub

    Private Sub Form10_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        nip.ReadOnly = True
        DateTimePicker1.Enabled = False
        koneksi = "Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True"
        con = New SqlClient.SqlConnection(koneksi)
        bersih()
        daftar()
        With Form4.DataGridView1.CurrentRow.Cells(0).Value
        End With
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        con.Open()
        sql = "UPDATE anggota SET Nama='" & nama.Text & "', Jenis_Kelamin='" & cbjenisKelamin.Text & "', Alamat='" & alamat.Text & "', No_Telp='" & telp.Text & "', No_Handphone='" & hp.Text & "', Jabatan='" & jabatan.Text & "' WHERE No_Anggota='" & nip.Text & "'"
        com = New SqlClient.SqlCommand(sql, con)
        Form4.DataGridView1.DataSource = tabelanggota
        com.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("Data dengan NIP " & nip.Text & " Berhasil diupdate", "Konfirmasi")
        com.Dispose()
        daftar()
        bersih()
        con.Close()
        Try
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information)
        End Try
        Me.Close()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class