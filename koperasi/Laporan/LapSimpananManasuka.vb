Public Class LapSimpananManasuka
    Dim rep As New ReportSimpananManasuka
    Dim dt As DataTable
    Dim dtSimpananmanasuka As koperasiDataSet21TableAdapters.totalsimpananTableAdapter

    Private Sub LapSimpananManasuka_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dtSimpananmanasuka = New koperasiDataSet21TableAdapters.totalsimpananTableAdapter
        dt = dtSimpananmanasuka.GetDataSimpananManasukaByPeriode2(Proses2.Tanggal1, Proses2.Tanggal2)
        rep.SetDataSource(dt)
        Me.CrystalReportViewer1.ReportSource = rep
    End Sub
End Class