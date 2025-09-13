Imports System.Data
Imports System.Data.SqlClient

Public Class Form8
    Public koneksi, sql As String
    Public con As SqlClient.SqlConnection
    Public com As SqlClient.SqlCommand
    Public reader As SqlClient.SqlDataReader
    Public adapter As SqlClient.SqlDataAdapter
    Public tabel, tabel1 As New DataTable
    Sub daftar()
        sql = "select * from pinjaman"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabel.Clear()
        adapter.Fill(tabel)
        dgvpinjaman.DataSource = tabel
    End Sub
    Sub daftar1()
        sql = "select No_anggota,Nama,Jabatan from anggota"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabel1.Clear()
        adapter.Fill(tabel1)
        dgvanggota.DataSource = tabel1
    End Sub
    Sub bersih()
        NoPinjaman.Text = ""
        cari.Text = ""
        anggota.Text = ""
        nama.Text = ""
        jabatan.Text = ""
        jmlpin.Text = ""
        jmlbyr.Text = ""
        bungapinjaman.Text = "0"
    End Sub

    Private Sub ButtonExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles keluar.Click
        Me.Close()
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        baru.Enabled = True
    End Sub

    Private Sub Form8_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        RadioButton1.Enabled = False
        RadioButton2.Enabled = False
        cari.Enabled = False
        NoPinjaman.Enabled = False
        tgl.Enabled = False
        jmlpin.Enabled = False
        jmlbyr.Enabled = False
        simpan.Enabled = False
        batal.Enabled = False

        koneksi = "Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True"
        con = New SqlClient.SqlConnection(koneksi)
        con.Open()
        daftar()
        daftar1()
        bersih()
        con.Close()
    End Sub

    Private Sub baru_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles baru.Click
        RadioButton1.Enabled = True
        RadioButton2.Enabled = True
        cari.Enabled = True
        tgl.Enabled = True
        jmlpin.Enabled = True
        jmlbyr.Enabled = True
        simpan.Enabled = True
        batal.Enabled = True
        cari.Focus()
        baru.Enabled = False
    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        'If RadioButton1.Checked = True Then
        'cari.Enabled = True
        cari.Focus()
        'End If
    End Sub

    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged
        'If RadioButton2.Checked = True Then
        'cari.Enabled = True
        cari.Focus()
        'End If
    End Sub

    Private Sub jmlpin_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles jmlpin.KeyUp
        bungapinjaman.Text = Val(jmlpin.Text) * 2 / 100
    End Sub

    Private Sub jmlbyr_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles jmlbyr.KeyUp
        totalbyr.Text = Val(jmlbyr.Text) + Val(bungapinjaman.Text)
    End Sub

    Private Sub simpan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles simpan.Click
        If anggota.Text = "" Then
            MessageBox.Show("Nomor Anggota Masih Kosong", "Nomor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        ElseIf nama.Text = "" Then
            MessageBox.Show("Nama Masih Kosong", "Nomor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        ElseIf jabatan.Text = "" Then
            MessageBox.Show("Jabatan Masih Kosong", "Nomor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        ElseIf jmlpin.Text = "" Then
            MessageBox.Show("Jumlah Pinjaman Masih Kosong", "Nomor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        ElseIf jmlbyr.Text = "" Then
            MessageBox.Show("Jumlah Bayar Masih Kosong", "Nomor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        con.Close()
        con.Open()
        sql = "insert into pinjaman values('" & anggota.Text & "','" & nama.Text & "','" & jabatan.Text & "','" & Format(tgl.Value, "yyyy-MM-dd") & "','" & jmlpin.Text & "','" & jmlbyr.Text & "','" & bungapinjaman.Text & "','" & totalbyr.Text & "'"
        If MsgBox("Yakin Data Anda Sudah Benar", MsgBoxStyle.YesNo, "PERHATIAN") = MsgBoxResult.No Then
            jmlpin.Focus()
            Return
        Else
            If MsgBoxResult.Yes Then
                com = New SqlClient.SqlCommand(sql, con)
                com.ExecuteNonQuery()
                con.Close()
                daftar()
                bersih()

                NoPinjaman.Enabled = False
                tgl.Enabled = False
                jmlpin.Enabled = False
                jmlbyr.Enabled = False
                simpan.Enabled = False
                batal.Enabled = False
            End If
        End If
    End Sub

    Private Sub cari_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cari.TextChanged
        con.Open()
        If RadioButton1.Checked = True Then
            sql = "select * from anggota where No_Anggota like '%" & cari.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabel1.Clear()
            adapter.Fill(tabel1)
            dgvanggota.DataSource = tabel1
            con.Close()
        ElseIf RadioButton2.Checked = True Then
            sql = "select * from anggota where Nama like '%" & cari.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabel1.Clear()
            adapter.Fill(tabel1)
            dgvanggota.DataSource = tabel1
        End If
        con.Close()
        con.Close()
    End Sub

    Private Sub batal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles batal.Click
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        cari.Text = ""
        cari.Focus()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Form14.ShowDialog()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Form4.ShowDialog()
    End Sub
End Class