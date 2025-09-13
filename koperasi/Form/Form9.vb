Imports System.Data
Imports System.Data.SqlClient

Public Class Form9
    Public koneksi, sql As String
    Public con As SqlClient.SqlConnection
    Public com As SqlClient.SqlCommand
    Public reader As SqlClient.SqlDataReader
    Public adapter As SqlClient.SqlDataAdapter
    Public tabel1, tabel2, tabel3 As New DataTable
    Sub daftar1()
        sql = "select * from pembayaran "
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabel1.Clear()
        adapter.Fill(tabel1)
        dgvbayar.DataSource = tabel1
    End Sub
    Sub daftar2()
        sql = "select No_Pinjaman,No_Anggota,Nama,Jumlah_Pinjaman,Jumlah_Bayar from pinjaman"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabel2.Clear()
        adapter.Fill(tabel2)
        DataGridView1.DataSource = tabel2
    End Sub
    Sub daftar3()
        sql = "select* from lunas"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabel3.Clear()
        adapter.Fill(tabel3)
        dgvlunas.DataSource = tabel3
    End Sub
    Sub bersih()
        cbkategori.Items.Clear()
        cbkategori.Items.Add("Bayar")
        cbkategori.Items.Add("Lunas")
        nopinjaman.Text = ""
        angsuran.Text = ""
        no.Text = ""
        anggota.Text = ""
        nama.Text = ""
        totalpinjaman.Text = "0"
        totalbyr.Text = "0"
        sisabayar.Text = "0"
    End Sub
    Private Sub Form9_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        nopinjaman.Enabled = False
        Button1.Enabled = False
        Button2.Enabled = False
        Button3.Enabled = False
        TabControl1.DeselectTab(1)

        cbkategori.Items.Clear()
        cbkategori.Items.Add("Bayar")
        cbkategori.Items.Add("Lunas")

        koneksi = "Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True"
        con = New SqlClient.SqlConnection(koneksi)
        daftar1()
        daftar2()
        daftar3()
        bersih()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
        bersih()
        cbkategori.Text = ""
    End Sub

    Private Sub cbkategori_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbkategori.SelectedIndexChanged
        If cbkategori.Text = "Bayar" Then
            nopinjaman.Enabled = True
            nopinjaman.Focus()
            Button1.Enabled = True
            Button2.Enabled = True
            Button3.Enabled = False
        ElseIf cbkategori.Text = "Lunas" Then
            nopinjaman.Enabled = True
            nopinjaman.Focus()
            Button1.Enabled = True
            Button3.Enabled = True
            Button2.Enabled = False
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Form14.ShowDialog()
    End Sub
End Class