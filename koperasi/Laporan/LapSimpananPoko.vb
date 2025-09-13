Public Class LapSimpananPoko
    Dim rep As New ReportSimpananPokok
    Dim dt As DataTable
    Dim dtSimpananpoko As koperasiDataSet21TableAdapters.totalsimpananTableAdapter
    Private Sub LapSimpananPoko_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        dtSimpananpoko = New koperasiDataSet21TableAdapters.totalsimpananTableAdapter
        'dt = dtSimpananpoko.GetDataSimpananpokoByPeriode(Proses.Tanggal1, Proses.Tanggal2)
        dt = dtSimpananpoko.GetDataSimpananPokokByPeriode(Proses.Tanggal1, Proses.Tanggal2)
        rep.SetDataSource(dt)
        Me.CrystalReportViewer1.ReportSource = rep
    End Sub
End Class