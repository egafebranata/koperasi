Imports System.Data
Imports System.Data.SqlClient

Public Class Form3
    Public koneksi, sql As String
    Public con As SqlClient.SqlConnection
    Public com As SqlClient.SqlCommand
    Public adapter As SqlClient.SqlDataAdapter
    Public reader As SqlClient.SqlDataReader
    Public tabelanggota As New DataTable
    Public tabelsimpanan As New DataTable
    Dim us As String
    Dim jenisKelamin As Integer
    Sub bersih()
        nama.Text = ""
        cbjenisKelamin.Items.Clear()
        cbjenisKelamin.Items.Add("Laki-Laki")
        cbjenisKelamin.Items.Add("Perempuan")
        alamat.Text = ""
        telp.Text = ""
        hp.Text = ""
        jabatan.Text = ""
        nip.Text = get_id_anggota()
    End Sub
    Sub daftar()
        sql = "select * from anggota"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabelanggota.Clear()
        adapter.Fill(tabelanggota)
        DataGridView1.DataSource = tabelanggota
    End Sub
    Function get_id_anggota()
        'Kode membuat id anggota otomatis
        Dim tampung As Integer
        Dim datadata As SqlClient.SqlDataAdapter
        Dim tabelLokal As New DataTable
        con.Open()
        sql = "select * from anggota ORDER BY ID DESC"
        com = New SqlClient.SqlCommand(sql, con)
        datadata = New SqlClient.SqlDataAdapter(sql, con)
        tabelLokal.Clear()
        datadata.Fill(tabelLokal)
        con.Close()
        'proses perhitungan jml record
        If tabelLokal.Rows.Count = 0 Then
            Return "A" + "0001"
            con.Close()
        Else
            With tabelLokal.Rows(0)
                tampung = .Item("ID")
            End With
            tampung = tampung + 1
            If tampung < 10 Then
                Return "A000" + tampung.ToString
            ElseIf tampung < 100 Then
                Return "A00" + tampung.ToString
            ElseIf tampung < 1000 Then
                Return "A0" + tampung.ToString
            Else
                Return "A" + tampung.ToString
            End If
            con.Close()
        End If
        con.Close()
    End Function

    Private Sub Form3_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        cbjenisKelamin.Items.Clear()
        cbjenisKelamin.Items.Add("Laki-Laki")
        cbjenisKelamin.Items.Add("Perempuan")

        koneksi = "Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True"
        con = New SqlClient.SqlConnection(koneksi)
        con.Open()
        daftar()

        Button1.Enabled = True
        Button2.Enabled = False

        Button4.Enabled = True

        nama.Enabled = False
        nip.Enabled = False
        cbjenisKelamin.Enabled = False
        alamat.Enabled = False
        telp.Enabled = False
        hp.Enabled = False
        jabatan.Enabled = False
        DateTimePicker1.Enabled = False
        DataGridView1.Hide()
        con.Close()
        'bersih()
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Me.Close()
        nip.Focus()
        nip.Text = ""
        cbjenisKelamin.Text = ""
        nama.Text = ""
        alamat.Text = ""
        telp.Text = ""
        hp.Text = ""
        jabatan.Text = ""

        Me.Close()
        Button1.Text = "Baru"
        nama.Enabled = True
        nip.Enabled = True
        cbjenisKelamin.Enabled = True
        alamat.Enabled = True
        telp.Enabled = True
        hp.Enabled = True
        jabatan.Enabled = True
        DateTimePicker1.Enabled = True
        Button1.Enabled = True
        Button2.Enabled = True
        Button4.Enabled = True
    End Sub
    Private Sub resData()
        'Me.AnggotaTableAdapter.Fill(Me.KoperasiDataSet.anggota)
    End Sub
    Private Sub dgKlik()
        Try
            Me.nip.Text = Me.DataGridView1.Item(1, DataGridView1.CurrentRow.Index).Value
            Me.nama.Text = Me.DataGridView1.Item(2, DataGridView1.CurrentRow.Index).Value
            Me.cbjenisKelamin.Text = Me.DataGridView1(3, DataGridView1.CurrentRow.Index).Value
            Me.alamat.Text = Me.DataGridView1.Item(4, DataGridView1.CurrentRow.Index).Value
            Me.telp.Text = Me.DataGridView1.Item(5, DataGridView1.CurrentRow.Index).Value
            Me.hp.Text = Me.DataGridView1.Item(6, DataGridView1.CurrentRow.Index).Value
            Me.jabatan.Text = Me.DataGridView1.Item(7, DataGridView1.CurrentRow.Index).Value
            Me.DateTimePicker1.Text = Me.DataGridView1.Item(8, DataGridView1.CurrentRow.Index).Value
            us = Me.DataGridView1.Item(0, DataGridView1.CurrentRow.Index).Value
        Catch ex As Exception
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        dgKlik()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        If Button1.Text = "Baru" Then
            bersih()
            nama.Enabled = True
            nip.Enabled = True
            cbjenisKelamin.Enabled = True
            alamat.Enabled = True
            telp.Enabled = True
            hp.Enabled = True
            jabatan.Enabled = True
            DateTimePicker1.Enabled = True
            Button1.Enabled = True
            Button2.Enabled = True
            Button4.Enabled = True
            nama.Focus()
            Button1.Text = "Batal"
        Else
            Button1.Text = "Batal"
            cbjenisKelamin.Items.Clear()
            cbjenisKelamin.Items.Add("Laki-Laki")
            cbjenisKelamin.Items.Add("Perempuan")
            jabatan.Text = ""
            bersih()
            nama.Focus()
        End If
        con.Close()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If nama.Text = "" Then
            MessageBox.Show("Nama Masih Kososng", "Nama", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nama.Focus()
            Return
        ElseIf cbjenisKelamin.Text = "" Then
            MessageBox.Show("Jenis Kelamin Masih Kososng", "Nama", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cbjenisKelamin.Focus()
            Return
        ElseIf jabatan.Text = "" Then
            MessageBox.Show("Jabatan Masih Kosong", "Jabatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            jabatan.Focus()
            Return
        ElseIf alamat.Text = "" Then
            MessageBox.Show("Alamat Masih Kosong", "Alamat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            alamat.Focus()
            Return
        ElseIf telp.Text = "" Then
            MessageBox.Show("No Telp Masih Kosong", "No_Telp", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            telp.Focus()
            Return
        ElseIf hp.Text = "" Then
            MessageBox.Show("No Handphone Masih Kosong", "No Handphone", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            hp.Focus()
            Button1.Focus()
            Return
        End If

        con.Open()
        sql = "select * from anggota where No_Anggota ='" & nip.Text & "'"
        com = New SqlClient.SqlCommand(sql, con)
        reader = com.ExecuteReader()
        If reader.Read Then
            MsgBox("Maaf,NIP Sudah Digunakan,Mohon Untuk Menggantinya")
            nip.Focus()
            Return
        Else
            con.Close()
            con.Open()
            sql = "insert into anggota values('" & nip.Text & "','" & nama.Text & "','" & cbjenisKelamin.Text & "','" & jabatan.Text & "','" & alamat.Text & "','" & telp.Text & "','" & hp.Text & "','" & Format(DateTimePicker1.Value, "yyyy-MM-dd") & "')"
            If MsgBox("Yakin Data Anda Sudah Benar", MsgBoxStyle.YesNo, "PERHATIAN") = MsgBoxResult.No Then
                nip.Focus()
                Return
            Else
                If MsgBoxResult.Yes Then
                    com = New SqlClient.SqlCommand(sql, con)
                    Form4.DataGridView1.DataSource = tabelanggota
                    com.ExecuteNonQuery()
                    con.Close()
                    daftar()
                    Form4.Label6.Text = DataGridView1.Rows.Count
                    bersih()
                    nip.Text = ""
                    Button1.Text = "Baru"
                    Button2.Enabled = False
                    Button1.Enabled = True
                    Button4.Enabled = True
                    nama.Enabled = False
                    nip.Enabled = False
                    cbjenisKelamin.Enabled = False
                    alamat.Enabled = False
                    telp.Enabled = False
                    hp.Enabled = False
                    jabatan.Enabled = False
                    DateTimePicker1.Enabled = False
                    Button2.Enabled = False
                    nip.Focus()
                End If
            End If
        End If
    End Sub

    Private Sub nip_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles nip.KeyPress
        If (InStr("1234567890- ", e.KeyChar) = 0) And (e.KeyChar <> Chr(8)) Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub nama_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles nama.KeyPress
        If (InStr("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ ", e.KeyChar) = 0) And (e.KeyChar <> Chr(8)) Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub telp_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles telp.KeyPress
        If (InStr("1234567890()- ", e.KeyChar) = 0) And (e.KeyChar <> Chr(8)) Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub jabatan_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles jabatan.KeyPress
        If (InStr("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ. ", e.KeyChar) = 0) And (e.KeyChar <> Chr(8)) Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub hp_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles hp.KeyPress
        If (InStr("1234567890()- ", e.KeyChar) = 0) And (e.KeyChar <> Chr(8)) Then
            e.KeyChar = Chr(0)
        End If
    End Sub
End Class