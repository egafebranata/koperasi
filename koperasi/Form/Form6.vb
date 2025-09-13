Imports System.Data.SqlClient
Imports System.Data
Public Class Form6
    Public koneksi, sql As String
    Public con As SqlClient.SqlConnection
    Public com As SqlClient.SqlCommand
    Public adapter As SqlClient.SqlDataAdapter
    Public reader As SqlClient.SqlDataReader
    Public tabelanggota, tabel As New DataTable
    Sub bersih()
        TextBox1.Text = ""
        nip.Text = ""
        nama.Text = ""
        poko.Text = "0"
        wajib.Text = "0"
        manasuka.Text = "0"
        total.Text = "0"
        RadioButton1.Checked = False
        RadioButton2.Checked = False
    End Sub
    Sub daftar()
        sql = "select No_Anggota,Nama from anggota"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabelanggota.Clear()
        adapter.Fill(tabelanggota)
        DataGridView1.DataSource = tabelanggota
    End Sub
    Sub daftar1()
        sql = "select * from totalsimpanan"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabel.Clear()
        adapter.Fill(tabel)
        Form7.DataGridView1.DataSource = tabel
    End Sub
    Public Sub dgklik()
        Me.nip.Text = Me.DataGridView1.Item(0, DataGridView1.CurrentRow.Index).Value
        Me.nama.Text = Me.DataGridView1.Item(1, DataGridView1.CurrentRow.Index).Value
        Try
            con.Close()
            saldo(nip.Text)
            saldo1(nip.Text)
            saldo2(nip.Text)
        Catch ex As Exception
        End Try
    End Sub
#Region "saldo 3"
    Sub saldo3()
        con.Open()
        sql = "select sum(Simpanan) as setsu,sum(Penarikan) as pen from simpananpoko"
        com = New SqlClient.SqlCommand(sql, con)
        reader = com.ExecuteReader
        If reader.Read Then
            totalpoko.Text = reader(0) - reader(1)
        Else
            totalpoko.Text = 0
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
            totalwajib.Text = reader(0) - reader(1)
        Else
            totalwajib.Text = 0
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
            totalsuka.Text = reader(0) - reader(1)
        Else
            totalsuka.Text = 0
        End If
        con.Close()
    End Sub
#End Region

#Region "saldo"
    Sub saldo(ByVal satu As String)
        con.Open()
        sql = "select SUM(Simpanan) AS setsu, SUM(Penarikan) AS pen  from simpananpoko where No_Anggota = '" & satu & "'"
        com = New SqlClient.SqlCommand(sql, con)
        reader = com.ExecuteReader
        If reader.Read Then
            poko.Text = reader(0) - reader(1)
        Else
            poko.Text = 0
        End If
        con.Close()
    End Sub
#End Region

#Region "saldo 1"
    Sub saldo1(ByVal dua As String)
        con.Open()
        sql = "select SUM(Simpanan) AS setsu, SUM(Penarikan) AS pen  from simpananwajib where No_Anggota = '" & dua & "'"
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

#Region "saldo 2"
    Sub saldo2(ByVal tiga As String)
        con.Open()
        sql = "select SUM(Simpanan) AS setsu, SUM(Penarikan) AS pen  from simpananmanasuka where No_Anggota = '" & tiga & "'"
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

#Region "Form Load"
    Private Sub Form6_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        koneksi = "Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True"
        con = New SqlClient.SqlConnection(koneksi)
        con.Open()
        daftar()
        bersih()
        con.Close()
        saldo3()
        saldo4()
        saldo5()
        totalsaldo.Text = Val(totalpoko.Text) + Val(totalwajib.Text) + Val(totalsuka.Text)
    End Sub
#End Region

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
        bersih()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Label15.Text = Format(Now, "dddd,dd MMMMM yyyy")
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        con.Open()
        If RadioButton1.Checked = True Then
            sql = "select * from anggota where No_Anggota like '%" & TextBox1.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabelanggota.Clear()
            adapter.Fill(tabelanggota)
            DataGridView1.DataSource = tabelanggota
            'sql = "select * from anggota order by Nama ASC"
            con.Close()
        ElseIf RadioButton2.Checked = True Then
            'sql = "select * from anggota order by Nama ASC"
            sql = "select * from anggota where Nama like '%" & TextBox1.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabelanggota.Clear()
            adapter.Fill(tabelanggota)
            DataGridView1.DataSource = tabelanggota
        End If
        con.Close()
        con.Close()
    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        TextBox1.Clear()
        TextBox1.Focus()
    End Sub

    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged
        TextBox1.Focus()
    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        dgklik()
        con.Close()
        total.Text = Val(poko.Text) + Val(wajib.Text) + Val(manasuka.Text)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        con.Close()
        con.Open()
        sql = "select * from totalsimpanan where No_Anggota ='" & nip.Text & "'"
        'sql = "update totalsimpanan set Nama='" & nama.Text & "',Simpanan_Pokok='" & poko.Text & "',Simpanan_Wajib='" & wajib.Text & "',Simpanan_Manasuka='" & manasuka.Text & "' where No_Anggota='" & nip.Text & "'"
        com = New SqlClient.SqlCommand(sql, con)
        reader = com.ExecuteReader()
        If reader.Read Then
            con.Close()
            con.Open()
            sql = "update totalsimpanan set Nama='" & nama.Text & "',Tanggal='" & Format(dttanggal.Value, "yyyy-MM-dd") & "',Simpanan_Pokok='" & poko.Text & "',Simpanan_Wajib='" & wajib.Text & "',Simpanan_Manasuka='" & manasuka.Text & "' where No_Anggota='" & nip.Text & "'"
            Form7.DataGridView1.DataSource = tabel
            com = New SqlClient.SqlCommand(sql, con)
            com.ExecuteNonQuery()
            con.Close()
            daftar1()
        Else
            con.Close()
            con.Open()
            sql = "insert into totalsimpanan values('" & nip.Text & "','" & nama.Text & "','" & Format(dttanggal.Value, "yyyy-MM-dd") & "','" & poko.Text & "','" & wajib.Text & "','" & manasuka.Text & "')"
            com = New SqlClient.SqlCommand(sql, con)
            com.ExecuteNonQuery()
            con.Close()
            Form7.DataGridView1.DataSource = tabel
            daftar1()
        End If
        con.Close()
    End Sub
End Class