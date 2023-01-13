Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms


Partial Class UI_reportes_frmReporteComite
    Inherits System.Web.UI.Page


#Region "Métodos Públicos"
    'Public Sub CargarFiltros(ByVal piIdAreaGestion As Integer)
    '    Me.hiIdAreaGestion.Value = piIdAreaGestion.ToString

    'End Sub
#End Region

#Region "IPaginaBase"

    Public Sub HistorialWebIrPaginaSiguiente()

    End Sub

    Public Sub HistorialWebRestablecerPagina()

    End Sub

    Public Sub LlenarCombos()
        Me.LlenarTiposReporte()
        Me.LlenarAreaGestion()
        Me.LlenarAreaGestionTipoExpediente()
        Me.LlenarFormaFinalizacion()
        Me.LlenarPena()
        Me.LlenarDepartamento()
        Me.LLenarEstadoExpediente()        
        Me.LlenarAsunto()
        Me.LlenarCompetencia()
        Me.LlenarAnio()
        Me.LlenarComboMeses()

    End Sub

    Public Sub LlenarDatos()
        'Me.calFechaInicio.SelectedValue = "01/01/2008"
        'Me.calFechaFin.SelectedValue = "31/12/2008"

    End Sub

    Public Sub LlenarGrilla()

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String)

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer)

    End Sub

    Public Sub LlenarJScript() 
        Me.rfvReporte.ErrorMessage = "Seleccione tipo reporte"
        Me.rfvReporte.ToolTip = "Seleccione tipo reporte"
        Me.rfvReporte.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

        Me.rfvTipoExpediente.ErrorMessage = "Seleccione el tipo de expediente"
        Me.rfvTipoExpediente.ToolTip = "Seleccione el tipo de expediente"
        Me.rfvTipoExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

    End Sub

    Public Sub RegistrarJScript()

    End Sub

    Public Function ValidarFiltros() As Boolean
        If Me.calFechaInicio.SelectedValue.HasValue = True AndAlso Me.calFechaFin.SelectedValue.HasValue = True Then
            If Me.calFechaFin.SelectedDate.Date < Me.calFechaInicio.SelectedDate.Date Then
                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
                Return False
            End If
        End If
        Return True
    End Function

    Public Sub ConfigurarAccesoControles()

    End Sub

    Public Sub HacerControlComandoNetAjax()
        

    End Sub

#End Region

#Region "Metodos Privados"

    Private Sub LlenarAreaGestion()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlAreaGestion)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAreaGestion)

    End Sub
    Private Sub OcultarFilas(ByVal iIdReporte As Integer)
        Select Case iIdReporte
            Case 1, 2
                Me.FilaFechaNoVa.Visible = True
                Me.filaReparacion.Visible = True
                Me.filaPena.Visible = True
                Me.FilaAño.Visible = False
                Me.FilaMesInicio.Visible = False
                Me.FilaMesFin.Visible = False
                Me.lblFechaRegistro.Text = "Fecha Final :"
            Case 3, 4
                Me.FilaFechaNoVa.Visible = True
                Me.filaReparacion.Visible = False
                Me.filaPena.Visible = False
                Me.FilaAño.Visible = False
                Me.FilaMesInicio.Visible = False
                Me.FilaMesFin.Visible = False
                Me.lblFechaRegistro.Text = "Fecha Inicio :"
            Case 5, 6
                Me.FilaAño.Visible = True
                Me.FilaMesInicio.Visible = True
                Me.FilaMesFin.Visible = True
                Me.FilaFechaNoVa.Visible = False
                Me.filaReparacion.Visible = False
                Me.filaPena.Visible = True
                Me.filaFormaFinalizacion.Visible = False
        End Select

    End Sub
    Private Sub LlenarAnio()
        HelperWeb.LlenarComboWebAnosPeriodo(1980, Date.Today.Year - 1980, Me.ddlanio)
        Me.ddlanio.Items.RemoveAt(0)
    End Sub

    Private Sub LlenarComboMeses()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesInicio)
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesFin)
        Me.ddlMesFin.SelectedIndex = 11
    End Sub

    Private Sub LlenarDepartamento()
        HelperWeb.LlenarDepartamento(Me.ddlDepartamento, "")

    End Sub

    Private Sub LlenarFormaFinalizacion()
        Dim oBeAreaGestion_TipoExpediente_FormaFinalizacion As New BeAreaGestion_TipoExpediente_FormaFinalizacion
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_FormaFinalizacion.Listar(Convert.ToInt32(Me.ddlAreaGestionTipoExpediente.SelectedValue))

        If Not dt Is Nothing Then
            HelperWeb.LlenarCombo(Me.ddlFormaFinalizacion, Enumeradores.colAreagestion_Tipoexpediente_Formafinalizacion.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.ToString(), "tablc_vDescripcion", dt)
        End If
        HelperWeb.ComboAddItemSeleccionar(Me.ddlFormaFinalizacion)

    End Sub
    Private Sub LlenarAsunto()
        Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlAreaGestionTipoExpediente.SelectedValue)
        Dim dt As DataTable = oBeAsunto_AreaGestion_TipoExpediente.Listar(IdAreaGestion_TipoExpediente)

        If Not dt Is Nothing Then
            HelperWeb.LlenarCombo(Me.ddlAsunto, Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        End If

        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)
        
    End Sub

    Private Sub LlenarTiposReporte()
        HelperWeb.LlenarComboTablaTablas(Me.ddlReporte, Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Reportes_Comite))
        HelperWeb.ComboAddItemSeleccionar(Me.ddlReporte)

    End Sub
    Private Sub LlenarPena()
        HelperWeb.LlenarComboTablaTablas(Me.ddlPena, Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Pena))
        HelperWeb.ComboAddItemTodos(Me.ddlPena)

    End Sub
    Private Sub LlenarCompetencia()
        Dim idAreaGestion As Integer = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)
        Dim idTipoExpediente As Integer = Convert.ToInt32(Me.ddlAreaGestionTipoExpediente.SelectedValue)
        Dim oCBeCompetencia As New BeCompetencia
        Dim dt As New DataTable
        dt = oCBeCompetencia.ListarCompetenciaAreaGestionTipoExpediente(idTipoExpediente, idAreaGestion)

        If Not dt Is Nothing Then
            HelperWeb.LlenarCombo(Me.ddlLitigante, Enumeradores.colAreaGestion_TipoExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        End If

        HelperWeb.ComboAddItemTodos(Me.ddlLitigante)

    End Sub

    Private Sub LlenarAreaGestionTipoExpediente()
        Dim oBeAreaGestion_TipoExpediente As BeAreaGestion_TipoExpediente
        oBeAreaGestion_TipoExpediente = New BeAreaGestion_TipoExpediente
        Dim iIdAreaGestion As Integer = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)
        Dim dt As DataTable = Nothing

        dt = oBeAreaGestion_TipoExpediente.Listar(iIdAreaGestion, ConstantesWeb.VACIO.ToString())
        If Not dt Is Nothing Then
            HelperWeb.LlenarCombo(Me.ddlAreaGestionTipoExpediente, Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)

        End If

        HelperWeb.ComboAddItemSeleccionar(Me.ddlAreaGestionTipoExpediente)

    End Sub

    Private Sub LLenarEstadoExpediente()
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstadoExpediente, Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEstadoExpediente)

    End Sub
#End Region

#Region "Eventos Formulario"
    Protected Sub ddlAreaGestionTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAreaGestionTipoExpediente.SelectedIndexChanged
        Try
            Me.ReportViewer1.Visible = False
            Me.LlenarCompetencia()
            Me.LlenarAsunto()
            Me.LlenarFormaFinalizacion()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, ex.Message)
        End Try
    End Sub

    Private Function ListarDatos() As DataTable
        Dim expec_dFecha_inicio As Nullable(Of DateTime) = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
        Dim expec_dFecha_fin As Nullable(Of DateTime) = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
        Dim iIAreaGestion As Integer = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.ddlAreaGestionTipoExpediente.SelectedValue)
        Dim iIdAsunto, iIFormaFinalizaicon, iIPena, iIdLitigante, iIdEstadoExpediente As Nullable(Of Integer)
        Dim vIDepartamento As String = ConstantesWeb.VACIO
        Dim dReparacion As Nullable(Of Decimal)
        Dim iAnio As Integer
        Dim iMesInicio As Integer
        Dim iMesFin As Integer

        If Me.ddlAsunto.SelectedValue <> "-1" Then iIdAsunto = Convert.ToInt32(Me.ddlAsunto.SelectedValue)
        If Me.ddlDepartamento.SelectedValue <> "-1" Then vIDepartamento = Me.ddlDepartamento.SelectedValue
        If Me.ddlFormaFinalizacion.SelectedValue <> "-1" Then iIFormaFinalizaicon = Convert.ToInt32(Me.ddlFormaFinalizacion.SelectedValue)
        If Me.ddlPena.SelectedValue <> "-1" Then iIPena = Convert.ToInt32(Me.ddlPena.SelectedValue)
        If Me.ddlLitigante.SelectedValue <> "-1" Then iIdLitigante = Convert.ToInt32(Me.ddlLitigante.SelectedValue)
        If Me.ddlEstadoExpediente.SelectedValue <> "-1" Then iIdEstadoExpediente = Convert.ToInt32(Me.ddlEstadoExpediente.SelectedValue)

        iAnio = Me.ddlanio.SelectedItem.Value
        iMesInicio = Me.ddlMesInicio.SelectedItem.Value
        iMesFin = Me.ddlMesFin.SelectedItem.Value

        If Me.nbReparacion.Text.Trim().Length <> 0 Then
            dReparacion = Convert.ToDecimal(Me.nbReparacion.Text)
        Else
            dReparacion = 0
        End If

        If calFechaInicio.SelectedValue.HasValue Then
            expec_dFecha_inicio = Me.calFechaInicio.SelectedValue.Value
        End If

        If calFechaFin.SelectedValue.HasValue Then
            expec_dFecha_fin = Me.calFechaFin.SelectedValue.Value
        End If

        Dim oBeReporteComite As BeReporteComite
        oBeReporteComite = New BeReporteComite
        Dim dt As New DataTable

        Select Case ddlReporte.SelectedIndex
            Case 1 ' Reporte de Procesos Archivados como Demandado                
                dt = oBeReporteComite.ListarReporteProcesosArchivados(iIdAreaGestionTipoExpediente, iIdLitigante, vIDepartamento, iIdAsunto, dReparacion, iIPena, expec_dFecha_inicio, expec_dFecha_fin, iIFormaFinalizaicon, iIdEstadoExpediente)

            Case 2 ' Reporte de Procesos Archivados como Demandante                
                dt = oBeReporteComite.ListarReporteArchivadoAgrupado(iIdAreaGestionTipoExpediente, iIdLitigante, vIDepartamento, iIdAsunto, dReparacion, iIPena, expec_dFecha_inicio, expec_dFecha_fin, iIFormaFinalizaicon, iIdEstadoExpediente)

            Case 3 ' Reporte de Procesos Iniciados como Demandado                
                dt = oBeReporteComite.ListarReporteProcesosArchivados(iIdAreaGestionTipoExpediente, iIdLitigante, vIDepartamento, iIdAsunto, dReparacion, iIPena, expec_dFecha_inicio, expec_dFecha_fin, iIFormaFinalizaicon, iIdEstadoExpediente)

            Case 4 ' Reporte de Procesos Iniciados como Demandante
                Select Case Me.ddlAreaGestionTipoExpediente.SelectedIndex
                    Case 10, 11, 12
                        dt = oBeReporteComite.ListarReporteProcedimientosAdministrativosPorcentaje(iIdAreaGestionTipoExpediente, iIdLitigante, vIDepartamento, iIdAsunto, dReparacion, iIPena, expec_dFecha_inicio, expec_dFecha_fin, iIFormaFinalizaicon, iIdEstadoExpediente)

                    Case Else
                        dt = oBeReporteComite.ListarReporteArchivadoAgrupado(iIdAreaGestionTipoExpediente, iIdLitigante, vIDepartamento, iIdAsunto, dReparacion, iIPena, expec_dFecha_inicio, expec_dFecha_fin, iIFormaFinalizaicon, iIdEstadoExpediente)

                End Select
            Case 5, 6 ' Reporte de Procesos Por año como demandado
                dt = oBeReporteComite.ListarReporteProcesosJudicialesAnio(iIdAreaGestionTipoExpediente, iIdLitigante, vIDepartamento, iIdAsunto, iIPena, iAnio, iMesInicio, iMesFin, iIdEstadoExpediente)

                'Case 6 ' Reporte de Procesos Por año como demandante
                'dt = oBeReporteComite.ListarReporteArchivadoAgrupado(iIdAreaGestionTipoExpediente, iIdLitigante, vIDepartamento, iIdAsunto, dReparacion, iIPena, expec_dFecha_inicio, expec_dFecha_fin, iIFormaFinalizaicon, iIdEstadoExpediente)

            Case Else
                Me.ReportViewer1.Visible = False

        End Select

        Return dt

    End Function

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If Me.ValidarFiltros() Then
                Dim dt As DataTable = Me.ListarDatos()                            
                If Not dt Is Nothing Then
                    Select Case ddlReporte.SelectedIndex
                        Case 1
                            dt.TableName = "dtProcesosLaboralesArchivados"
                            HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptProcesosLaboralesArchivados.rdlc", "dsProcesosLaboralesArchivados", dt)

                        Case 2
                            dt.TableName = "dtProcesosArchivadosAgrupados"
                            HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptProcesosArchivadosAgrupados.rdlc", "dsProcesosArchivadosAgrupados", dt)

                        Case 3
                            dt.TableName = "dtProcesosLaboralesArchivados"
                            HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptProcesosLaboralesArchivados.rdlc", "dsProcesosLaboralesArchivados", dt)

                        Case 4
                            Select Case Me.ddlAreaGestionTipoExpediente.SelectedIndex
                                Case 10, 11, 12
                                    dt.TableName = "dtProcedimientosAdministrativosPorcentaje"
                                    HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptProcedimientosAdministrativosPorcentaje.rdlc", "dsProcedimientosAdministrativosPorcentaje", dt)

                                Case Else
                                    dt.TableName = "dtProcesosArchivadosAgrupados"
                                    HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptProcesosArchivadosAgrupados.rdlc", "dsProcesosArchivadosAgrupados", dt)

                            End Select
                        Case 5
                            dt.TableName = "dtProcesosJudicialesAnio"
                            HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptProcesosJudicialesAnio.rdlc", "dsProcesosJudicialesAnio", dt)

                        Case 6
                            dt.TableName = "dtProcesosArchivadosAgrupados"
                            HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptProcesosArchivadosAgrupados.rdlc", "dsProcesosArchivadosAgrupados", dt)

                        Case Else
                            Me.ReportViewer1.Visible = False

                    End Select
                Else
                    NetAjax.JsMensajeAlert(Me.Page, "No hay datos de retorno.")
                    Me.ReportViewer1.Visible = False

                End If
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, ex.Message)
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()

            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.HistorialWebRestablecerPagina()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub ddlReporte_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlReporte.SelectedIndexChanged
        Me.ReportViewer1.Visible = False
        Me.OcultarFilas(Convert.ToInt32(Me.ddlReporte.SelectedValue))

    End Sub

#End Region

    Protected Sub ddlAreaGestion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAreaGestion.SelectedIndexChanged
        Me.ReportViewer1.Visible = False
        Me.LlenarAreaGestionTipoExpediente()

    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Me.ddlAreaGestion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlAreaGestionTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlAsunto.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlDepartamento.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlFormaFinalizacion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlLitigante.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlPena.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.nbReparacion.Text = ConstantesWeb.VACIO.ToString()
        Me.calFechaInicio.Clear()
        Me.calFechaFin.Clear()
        Me.ddlEstadoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlReporte.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlAreaGestionTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlAreaGestion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

    End Sub
End Class
