Imports System.Data.SqlClient
Imports System.Data
Public Class Form7
    Public koneksi, sql As String
    Public con As SqlClient.SqlConnection
    Public com As SqlClient.SqlCommand
    Public adapter As SqlClient.SqlDataAdapter
    Public reader As SqlClient.SqlDataReader
    Public tabel As New DataTable
    Sub daftar()
        sql = "select * from totalsimpanan"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabel.Clear()
        adapter.Fill(tabel)
        DataGridView1.DataSource = tabel
    End Sub
    Sub saldo(ByVal satu As String)
        con.Open()
        sql = "select SUM(Simpanan) AS setsu, SUM(Penarikan) AS pen  from simpananpoko where No_Anggota = '" & satu & "'"
        com = New SqlClient.SqlCommand(sql, con)
        reader = com.ExecuteReader
        If reader.Read Then
            Form6.poko.Text = reader(0) - reader(1)
        Else
            Form6.poko.Text = 0
        End If
        con.Close()
    End Sub
#Region "saldo 3"
    Sub saldo3()
        con.Open()
        sql = "select sum(Simpanan) as setsu,sum(Penarikan) as pen from simpananpoko"
        com = New SqlClient.SqlCommand(sql, con)
        reader = com.ExecuteReader
        If reader.Read Then
            pokok.Text = reader(0) - reader(1)
        Else
            pokok.Text = 0
        End If
        con.Close()
    End Sub
#End Region

#Region "saldo 4"
    Sub saldo4()
        con.Open()
        sql = "select sum(Simpanan) as setsu,sum(Penarikan) as pen from simpananwajib"
        com = New SqlClient.SqlCommand(sql, con)
        reader = com.ExecuteReader
        If reader.Read Then
            wajib.Text = reader(0) - reader(1)
        Else
            wajib.Text = 0
        End If
        con.Close()
    End Sub
#End Region

#Region "saldo 5"
    Sub saldo5()
        con.Open()
        sql = "select sum(Simpanan) as setsu,sum(Penarikan) as pen from simpananmanasuka"
        com = New SqlClient.SqlCommand(sql, con)
        reader = com.ExecuteReader
        If reader.Read Then
            manasuka.Text = reader(0) - reader(1)
        Else
            manasuka.Text = 0
        End If
        con.Close()
    End Sub
#End Region

    Private Sub Form7_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("Nomor Induk")
        ComboBox1.Items.Add("Nama")

        koneksi = "Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True"
        con = New SqlClient.SqlConnection(koneksi)
        con.Open()
        daftar()
        con.Close()
        saldo3()
        saldo4()
        saldo5()
        total.Text = Val(pokok.Text) + Val(wajib.Text) + Val(manasuka.Text)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
        ComboBox1.Text = ""
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Label3.Text = Format(Now, "dddd,dd MMMMM yyyy")
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        con.Open()
        sql = "select * from totalsimpanan where No_Anggota ='" & Button1.Text & "'"
        com = New SqlClient.SqlCommand(sql, con)
        reader = com.ExecuteReader()
        If reader.Read Then
            sql = "update totalsimpanan set Nama='" & Form11.Nama.Text & "',Simpanan_Pokok='" & Form4.nama.Text = DataGridView1.Rows(DataGridView1.CurrentRow.Index).Cells(1).ToString & "', where No_Anggota='" & Form11.NIP.Text & "')"
            com = New SqlClient.SqlCommand(sql, con)
            DataGridView1.DataSource = tabel
            com.ExecuteNonQuery()
            con.Close()
            daftar()
        Else
        End If
        con.Close()
    End Sub
End Class