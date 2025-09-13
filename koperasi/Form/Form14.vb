Imports System.Data.SqlClient
Imports System.Data

Public Class Form14
    Public koneksi, sql As String
    Public con As SqlClient.SqlConnection
    Public com As SqlClient.SqlCommand
    Public reader As SqlClient.SqlDataReader
    Public adapter As SqlClient.SqlDataAdapter
    Public tabel As New DataTable

    Sub daftar()
        sql = "select * from pinjaman"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabel.Clear()
        adapter.Fill(tabel)
        DataGridView1.DataSource = tabel
    End Sub
    Private Sub Form14_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("No. Pinjaman")
        ComboBox1.Items.Add("No. Anggota")
        ComboBox1.Items.Add("Nama")

        koneksi = "Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True"
        con = New SqlClient.SqlConnection(koneksi)
        daftar()
    End Sub

    Private Sub keluar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles keluar.Click
        Me.Close()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        TextBox1.Focus()
        TextBox1.Clear()
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        con.Open()
        If ComboBox1.Text = "No. Pinjaman" Then
            sql = "select * from pinjaman where No_Pinjaman like '%" & TextBox1.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabel.Clear()
            adapter.Fill(tabel)
            DataGridView1.DataSource = tabel
            TextBox1.Focus()
        ElseIf ComboBox1.Text = "No. Anggota" Then
            sql = "select * from pinjaman where No_Anggota like '%" & TextBox1.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabel.Clear()
            adapter.Fill(tabel)
            DataGridView1.DataSource = tabel
            TextBox1.Focus()
        ElseIf ComboBox1.Text = "Nama" Then
            sql = "select * from pinjaman where Nama like '%" & TextBox1.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabel.Clear()
            adapter.Fill(tabel)
            DataGridView1.DataSource = tabel
            TextBox1.Focus()
        End If
        con.Close()
    End Sub
End Class