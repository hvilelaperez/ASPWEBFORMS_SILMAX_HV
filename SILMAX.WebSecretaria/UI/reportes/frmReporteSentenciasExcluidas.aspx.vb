Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_reportes_frmReporteSentenciasExcluidas
    Inherits WebPaginaBase
    Implements IPaginaBase

#Region "Métodos Privados"
    Private Sub LlenarComboAnio()
        HelperWeb.LlenarComboWebAnosPeriodo(2000, 20, Me.ddlAnio)
        Me.ddlAnio.Items.RemoveAt(0)
    End Sub

    Private Sub LlenarComboMeses()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMes)
        HelperWeb.ComboAddItemTodos(Me.ddlMes)
    End Sub

    Private Sub LlenarComboExcluidos()
        HelperWeb.ComboLlenarDatosSiNo(Me.ddlExcluidos)
        HelperWeb.ComboAddItemTodos(Me.ddlExcluidos)
    End Sub

    Private Function ListarDatos() As DataTable
        Dim tablc_vAnio As Integer
        Dim tablc_vMes, tablc_vExcluido As Nullable(Of Integer)

        tablc_vAnio = Convert.ToInt32(Me.ddlAnio.SelectedItem.Text)
        If Me.ddlMes.SelectedValue <> "-1" Then tablc_vMes = Convert.ToInt32(Me.ddlMes.SelectedValue)
        If Me.ddlExcluidos.SelectedValue <> "-1" Then tablc_vExcluido = Convert.ToInt32(Me.ddlExcluidos.SelectedValue)
        
        Dim oBeReporteGeneral As New BeReporteGeneral()
        Return oBeReporteGeneral.Reporte_Sentencias_Excluidas(tablc_vAnio, tablc_vMes, tablc_vExcluido)
    End Function

    Private Sub LimpiarFiltros()
        Me.ddlAnio.SelectedItem.Text = Convert.ToString(Now.Year)
        Me.ddlMes.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlExcluidos.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
    End Sub
#End Region

#Region "IPaginaBase"
    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboAnio()
        Me.LlenarComboMeses()
        Me.LlenarComboExcluidos()
    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos

    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion

    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript

    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function
#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.RegistrarJScript()

            If Not (Me.IsPostBack) Then
                Me.LlenarJScript()
                Me.LlenarCombos()
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            Dim DtDetalle As DataTable = Me.ListarDatos()
            HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptSentenciasExcluidas.rdlc", "dsSentenciasExcluidas", DtDetalle)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
End Class
