Imports System.Data.SqlClient
Imports System.Data

Public Class Form2
    Public koneksi, sql As String
    Public con As SqlClient.SqlConnection
    Public com As SqlClient.SqlCommand
    Public adapter As SqlClient.SqlDataAdapter
    Public reader As SqlClient.SqlDataReader
    Public tabel, tabel1 As New DataTable
    Sub daftar()
        sql = "select * from dataadmin"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabel.Clear()
        adapter.Fill(tabel)
        dgv.DataSource = tabel
    End Sub
    Sub daftar1()
        sql = "select * from admin"
        adapter = New SqlClient.SqlDataAdapter(sql, con)
        tabel1.Clear()
        adapter.Fill(tabel1)
    End Sub
    Sub bersih()
        no.Text = ""
        nama.Text = ""
        jenis.Items.Clear()
        jenis.Items.Add("Laki-Laki")
        jenis.Items.Add("Perempuan")
        jabatan.Text = ""
        alamat.Text = ""
        hp.Text = ""
        telp.Text = ""
    End Sub
    Private Sub dgKlik()
        Try
            Me.tanggal.Text = Me.dgv.Item(0, dgv.CurrentRow.Index).Value
            Me.no.Text = Me.dgv.Item(1, dgv.CurrentRow.Index).Value
            Me.nama.Text = Me.dgv.Item(2, dgv.CurrentRow.Index).Value
            Me.jenis.Text = Me.dgv.Item(3, dgv.CurrentRow.Index).Value
            Me.jabatan.Text = Me.dgv.Item(4, dgv.CurrentRow.Index).Value
            Me.alamat.Text = Me.dgv.Item(5, dgv.CurrentRow.Index).Value
            Me.hp.Text = Me.dgv.Item(6, dgv.CurrentRow.Index).Value
            Me.telp.Text = Me.dgv.Item(7, dgv.CurrentRow.Index).Value
        Catch ex As Exception
        End Try
    End Sub

    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        jenis.Items.Clear()
        jenis.Items.Add("Laki-Laki")
        jenis.Items.Add("Perempuan")

        cari.Items.Clear()
        cari.Items.Add("Nomor Induk")
        cari.Items.Add("Nama")

        koneksi = "Data Source=EGGA-PC;Initial Catalog=koperasi;Integrated Security=True"
        con = New SqlClient.SqlConnection(koneksi)
        con.Open()
        daftar()
        bersih()

        Button1.Enabled = True
        Button2.Enabled = False
        Button3.Enabled = False
        Button4.Enabled = False
        Button5.Enabled = True
        Button6.Enabled = False

        tanggal.Enabled = False
        no.Enabled = False
        nama.Enabled = False
        jenis.Enabled = False
        jabatan.Enabled = False
        alamat.Enabled = False
        hp.Enabled = False
        telp.Enabled = False
        con.Close()
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Me.Close()
        bersih()

        Me.Close()
        Button1.Text = "Baru"
        tanggal.Enabled = True
        no.Enabled = True
        nama.Enabled = True
        jenis.Enabled = True
        jabatan.Enabled = True
        alamat.Enabled = True
        hp.Enabled = True
        telp.Enabled = True
        Button2.Enabled = True
        Button3.Enabled = True
        Button4.Enabled = True
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Button1.Text = "Baru" Then
            tanggal.Enabled = True
            no.Enabled = True
            nama.Enabled = True
            jenis.Enabled = True
            jabatan.Enabled = True
            alamat.Enabled = True
            hp.Enabled = True
            telp.Enabled = True
            Button2.Enabled = True
            Button3.Enabled = False
            Button4.Enabled = False
            no.Focus()
            Button1.Text = "Batal"
        Else
            Button1.Text = "Batal"
            bersih()
            
            Button2.Enabled = True
            Button3.Enabled = False
            Button4.Enabled = False
            no.Focus()
        End If
    End Sub

    Private Sub cari_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cari.SelectedIndexChanged
        pencarian.Focus()
    End Sub

    Private Sub no_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles no.KeyPress
        If (InStr("1234567890-", e.KeyChar) = 0) And (e.KeyChar <> Chr(8)) Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub nama_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles nama.KeyPress
        If (InStr("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ ", e.KeyChar) = 0) And (e.KeyChar <> Chr(8)) Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub jabatan_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles jabatan.KeyPress
        If (InStr("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890. ", e.KeyChar) = 0) And (e.KeyChar <> Chr(8)) Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub hp_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles hp.KeyPress
        If (InStr("1234567890()- ", e.KeyChar) = 0) And (e.KeyChar <> Chr(8)) Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub telp_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles telp.KeyPress
        If (InStr("1234567890()- ", e.KeyChar) = 0) And (e.KeyChar <> Chr(8)) Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If no.Text = "" Then
            MessageBox.Show("Nomor Induk Anda Masih Kosong", "Nomor", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            no.Focus()
            Return
        ElseIf nama.Text = "" Then
            MessageBox.Show("Nama Masih Kososng", "Nama", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nama.Focus()
            Return
        ElseIf jenis.Text = "" Then
            MessageBox.Show("Jenis Kelamin Masih Kososng", "Nama", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            jenis.Focus()
            Return
        ElseIf jabatan.Text = "" Then
            MessageBox.Show("Jabatan Masih Kosong", "Jabatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            jabatan.Focus()
            Return
        ElseIf alamat.Text = "" Then
            MessageBox.Show("Alamat Masih Kosong", "Alamat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            alamat.Focus()
            Return
        ElseIf hp.Text = "" Then
            MessageBox.Show("No Telp Masih Kosong", "No_Telp", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            hp.Focus()
            Return
        ElseIf telp.Text = "" Then
            MessageBox.Show("No Handphone Masih Kosong", "No Handphone", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            telp.Focus()
            Return
        End If
        con.Close()
        con.Open()
        sql = "select * from dataadmin where Nomor_Induk ='" & no.Text & "'"
        com = New SqlClient.SqlCommand(sql, con)
        reader = com.ExecuteReader()
        If reader.Read Then
            MsgBox("Maaf,NIP Sudah Digunakan,Mohon Untuk Menggantinya")
            no.Focus()
            Return
        Else
            con.Close()
            con.Open()
            sql = "insert into dataadmin values('" & Format(tanggal.Value, "yyyy-MM-dd") & "','" & no.Text & "','" & nama.Text & "','" & jenis.Text & "','" & jabatan.Text & "','" & alamat.Text & "','" & hp.Text & "','" & telp.Text & "')"
            'sql = "insert into admin values('" & username.Text & "','" & pass.Text & "')"
            If MsgBox("Yakin Data Anda Sudah Benar", MsgBoxStyle.YesNo, "PERHATIAN") = MsgBoxResult.No Then
                no.Focus()
                Return
            Else
                If MsgBoxResult.Yes Then
                    com = New SqlClient.SqlCommand(sql, con)
                    com.ExecuteNonQuery()
                    con.Close()
                    daftar()
                    bersih()
                    dataadmin.pass.Focus()
                    Button1.Text = "Baru"
                    Button2.Enabled = False
                    Button3.Enabled = False
                    Button4.Enabled = False
                    tanggal.Enabled = False
                    no.Enabled = False
                    nama.Enabled = False
                    jenis.Enabled = False
                    jabatan.Enabled = False
                    alamat.Enabled = False
                    hp.Enabled = False
                    telp.Enabled = False
                    Me.Close()
                End If
                dataadmin.ShowDialog()
            End If
        End If
    End Sub

    Private Sub dgv_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgv.CellContentClick
        dgKlik()

        Button1.Text = "Baru"
        tanggal.Enabled = False
        no.Enabled = False
        Button1.Enabled = False
        Button2.Enabled = False
        Button3.Enabled = True
        Button4.Enabled = True
        Button6.Enabled = True
        nama.Enabled = True
        jenis.Enabled = True
        jabatan.Enabled = True
        alamat.Enabled = True
        hp.Enabled = True
        telp.Enabled = True
        no.Focus()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        con.Open()
        sql = "update dataadmin set Nama='" & nama.Text & "',Jenis_Kelamin='" & jenis.Text & "',Jabatan='" & jabatan.Text & "',Alamat='" & alamat.Text & "',No_Handphone='" & hp.Text & "',No_Telp='" & telp.Text & "' where Nomor_Induk=" & no.Text & ""
        com = New SqlClient.SqlCommand(sql, con)
        dgv.DataSource = tabel
        com.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("Data dengan Nomor Induk : " & no.Text & " | | Nama : " & nama.Text & " Berhasil diupdate", "Konfirmasi")
        daftar()
        bersih()
        Button1.Enabled = True
        Button3.Enabled = False
        Button4.Enabled = False
        Button6.Enabled = False
        no.Enabled = False
        nama.Enabled = False
        jenis.Enabled = False
        jabatan.Enabled = False
        alamat.Enabled = False
        hp.Enabled = False
        telp.Enabled = False
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        con.Open()
        If MsgBox("Apakah Anda Ingin Mengapus Data sbb : ====================================================  Nomor Induk : " & no.Text & "                                                                                                                Nama              : " & nama.Text & " ==================================================== Jika Ingin Menghapusnya Tekan * Yes * | Jika Tidak Tekan * No * ", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            sql = "delete from dataadmin where Nomor_Induk='" & no.Text & "'"
            com = New SqlClient.SqlCommand(sql, con)
            com.ExecuteNonQuery()
            con.Close()
            MessageBox.Show("Data Dengan | | Nomor Induk : " & no.Text & " | | Nama : " & nama.Text & " | | Berhasil Dihapus")
            com.Dispose()
            bersih()
            daftar()

            Button1.Enabled = True
            Button4.Enabled = False
            Button3.Enabled = False
            Button6.Enabled = False
            no.Enabled = False
            nama.Enabled = False
            jenis.Enabled = False
            jabatan.Enabled = False
            alamat.Enabled = False
            hp.Enabled = False
            telp.Enabled = False
        End If
        con.Close()
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        bersih()
        Button3.Enabled = False
        Button4.Enabled = False
        Button1.Enabled = True
        tanggal.Enabled = False
        no.Enabled = False
        nama.Enabled = False
        jenis.Enabled = False
        jabatan.Enabled = False
        alamat.Enabled = False
        hp.Enabled = False
        telp.Enabled = False
        pencarian.Text = ""
        Button6.Enabled = False
    End Sub

    Private Sub pencarian_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pencarian.TextChanged
        con.Open()
        If cari.Text = "Nomor Induk" Then
            sql = "select * from dataadmin where Nomor_Induk like '%" & pencarian.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabel.Clear()
            adapter.Fill(tabel)
            dgv.DataSource = tabel
        ElseIf cari.Text = "Nama" Then
            sql = "select * from dataadmin where Nama like '%" & pencarian.Text & "%'"
            adapter = New SqlClient.SqlDataAdapter(sql, con)
            tabel.Clear()
            adapter.Fill(tabel)
            dgv.DataSource = tabel
        End If
        con.Close()
    End Sub
End Class