Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptExpedienteLaboralJudicial

    Inherits System.Web.UI.Page
    Implements IPaginaBase

#Region "Constantes - Variables"

    Private Const ColumnaOrdenamiento As String = "expec_iIdExpediente DESC"
    Private Const ConstGrillaVacia As String = "NO SE ENCONTRO REGISTROS..."
    Private Const ControlLinkBoton As String = "hlkbId"
    Private Const UrlDetalle As String = "frmDetalleExpedienteCivil.aspx?"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO

    ' Reemplazar
    Private Const ConstAreaGestion_TipoExpediente As Integer = Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_CIVIL
    Private Const ConstAreaGestion As Integer = Enumeradores.AreaGestion.AREA_CIVIL

#End Region

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnNuevo)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnBuscar)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnEliminar)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnModificar)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.ddlDepartamento)
    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboTablas()
    End Sub

    Public Sub LlenarComboTablas()
        LlenarAsunto()
        LlenarDependencia()
        LlenarAsesor()
        LlenarDepartamento()
        LlenarCompetencia()
        LlenarEstado()
        LlenarProvincia()
        llenarListaReportes()
        llenarTipoReporte()
        LlenarRegiones()
        llenarMoneda()
        llenarPretension()
        LlenarCesados()
        LlenarRealizada()
        LlenarOrdenarPor()
        LlenarAgruparPor()
    End Sub

    Public Sub LlenarOrdenarPor()
        Me.ddlOrdenadoPor.Items.Add(New ListItem("Numero de Expediente", 0))
        Me.ddlOrdenadoPor.Items.Add(New ListItem("Asesor", 1))
        Me.ddlOrdenadoPor.Items.Add(New ListItem("Pretension", 2))
    End Sub

    Public Sub LlenarAgruparPor()
        Me.ddlAgrupar.Items.Add(New ListItem("Numero de Expediente", 0))
        Me.ddlAgrupar.Items.Add(New ListItem("Asesor", 1))
        Me.ddlAgrupar.Items.Add(New ListItem("Pretension", 2))
    End Sub

    Public Sub LlenarCesados()
        Me.ddlCesados.Items.Add(New ListItem("Todos", 0))
        Me.ddlCesados.Items.Add(New ListItem("Si", 1))
        Me.ddlCesados.Items.Add(New ListItem("No", 2))
    End Sub

    Public Sub LlenarRealizada()
        Me.ddlRealizada.Items.Add(New ListItem("Todos", 0))
        Me.ddlRealizada.Items.Add(New ListItem("Si", 1))
        Me.ddlRealizada.Items.Add(New ListItem("No", 2))
        Me.ddlRealizada.Items.Add(New ListItem("En Tramite", 3))
    End Sub

    Public Sub LlenarFormaFinalizacion()
        Dim oListItem As ListItem
        HelperWeb.LlenarComboTablaTablas(ddlFormaFinalizacion, Enumeradores.Cabecera_Tabla_Tablas.Forma_Finalizacion)
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlFormaFinalizacion.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarPretension()
        Dim oListItem As ListItem
        HelperWeb.LlenarComboTablaTablas(ddlPretencion, Enumeradores.Cabecera_Tabla_Tablas.Pretension)
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlPretencion.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarAsunto()
        'Asunto
        Dim IdAreaGestion_TipoExpediente As Integer = ConstAreaGestion_TipoExpediente
        Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAsunto_AreaGestion_TipoExpediente.Listar(IdAreaGestion_TipoExpediente)
        HelperWeb.LlenarCombo(Me.ddlAsunto, Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)
    End Sub

    Public Sub LlenarListaReportes()
        Dim dt As New DataTable
        'Dim oListItem As ListItem
        Dim oCBeUbigeo As New BeUbigeo

        ' Combo Departamentos
        dt = oCBeUbigeo.ListarDepartamentos(ConstantesWeb.VACIO.ToString())
        Me.ddlEmpresaTDP.DataSource = dt
        Me.ddlEmpresaTDP.DataValueField = Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString()
        Me.ddlEmpresaTDP.DataTextField = Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString()
        Me.ddlEmpresaTDP.DataBind()
        'oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.VACIO.ToString())
        'Me.cbEmpresaTDP.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarDependencia()
        Dim oListItem As ListItem
        'Dependencia
        HelperWeb.LlenarComboTablaTablas(ddlDependencia, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Empresa)
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlDependencia.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarTipoReporte()
        Dim oListItem As ListItem

        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoReporte, 55)
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlTipoReporte.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarAsesor()
        Dim dt As New DataTable
        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim oListItem As ListItem

        ' Combo Asesor
        dt = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, ConstAreaGestion_TipoExpediente, ConstantesWeb.ValorConstanteMenosUno)
        Me.ddlAsesor.DataSource = dt
        Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlAsesor.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarDepartamento()
        'Dim dt As New DataTable
        'Dim oListItem As ListItem
        'Dim oCBeUbigeo As New BeUbigeo

        '' Combo Departamentos
        'dt = oCBeUbigeo.ListarDepartamentos(ConstantesWeb.VACIO.ToString())
        'Me.ddlDepartamento.DataSource = dt
        'Me.ddlDepartamento.DataValueField = Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString()
        'Me.ddlDepartamento.DataTextField = Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString()
        'Me.ddlDepartamento.DataBind()
        'oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.VACIO.ToString())
        'Me.ddlDepartamento.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarProvincia()
        'Dim oListItem As ListItem

        '' Combo Provincias
        'oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.VACIO.ToString())
        'Me.ddlProvincia.Items.Insert(0, oListItem)

    End Sub

    Public Sub LlenarCompetencia()
        Dim dt As New DataTable
        Dim oListItem As ListItem
        Dim oCBeCompetencia As New BeCompetencia

        ' Combo Competencias
        dt = oCBeCompetencia.ListarCompetenciaAreaGestionTipoExpediente(ConstAreaGestion_TipoExpediente, ConstAreaGestion)
        Me.rblTipoCompetencia.DataSource = dt
        Me.rblTipoCompetencia.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString()
        Me.rblTipoCompetencia.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.rblTipoCompetencia.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoTodosRBL, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.rblTipoCompetencia.Items.Insert(0, oListItem)
        Me.rblTipoCompetencia.SelectedValue = Convert.ToInt32(ConstantesWeb.ValorConstanteMenosUno.ToString())
    End Sub

    Public Sub LlenarEstado()
        Dim oListItem As ListItem

        ' Combo Estado
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstado, Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente)
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlEstado.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarMoneda()
        Me.ddlMoneda.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)

    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos

    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        NetAjax.StyleUpdateProgressPaginaCentral(Me.upgProcesando)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.HistorialWebRestablecerPagina()
                Me.lbEmpresaTDP.Items.Clear()
            End If
        Catch ex As Exception
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click

        If Me.calFechaInicio.SelectedValue.HasValue = True AndAlso Me.calFechaFin.SelectedValue.HasValue = True Then
            If Me.calFechaFin.SelectedDate.Date < Me.calFechaInicio.SelectedDate.Date Then
                NetAjax.JsMensajeAlert(Me.Page, "La fecha de ingreso final debe ser mayor a la fecha inicio")
            End If
        End If
        'Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))

        Try

            Dim dt As DataTable = Me.ListarTablasDatos(Me.ddlTipoReporte.SelectedValue.ToString)
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                Select Case Me.ddlTipoReporte.SelectedValue.ToString
                    Case 1
                        dt.TableName = "dtExpedienteLaboral"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer, "RptExpedienteLaboralJudicial.rdlc", "dsExpedienteLaboral_dtExpedienteLaboral", dt)
                        Me.pnlReporte.Visible = True
                        pnlVacio.Visible = False
                    Case 2
                        dt.TableName = "dtExpedienteLaboral"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer, "RptExpedienteLaboralJudicial2.rdlc", "dsExpedienteLaboral_dtExpedienteLaboral", dt)
                        Me.pnlReporte.Visible = True
                        pnlVacio.Visible = False
                    Case 3
                        dt.TableName = "dtExpedienteLaboral2"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer, "RptExpedienteLaboralJudicial3.rdlc", "dsExpedienteLaboral_dtExpedienteLaboral2", dt)
                        Me.pnlReporte.Visible = True
                        pnlVacio.Visible = False
                    Case 4
                        dt.TableName = "dtExpedienteLaboral3"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer, "RptExpedienteLaboralJudicial4.rdlc", "dsExpedienteLaboral_dtExpedienteLaboral3", dt)
                        Me.pnlReporte.Visible = True
                        pnlVacio.Visible = False
                    Case 5
                        dt.TableName = "dtExpedienteLaboral4"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer, "RptExpedienteLaboralJudicial5.rdlc", "dsExpedienteLaboral_dtExpedienteLaboral4", dt)
                        Me.pnlReporte.Visible = True
                        pnlVacio.Visible = False
                    Case 6
                        dt.TableName = "dtExpedienteLaboral"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer, "RptExpedienteLaboralJudicial6.rdlc", "dsExpedienteLaboral_dtExpedienteLaboral", dt)
                        Me.pnlReporte.Visible = True
                        pnlVacio.Visible = False
                    Case 7
                        dt.TableName = "dtExpedienteLaboral"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer, "RptExpedienteLaboralJudicial7.rdlc", "dsExpedienteLaboral_dtExpedienteLaboral", dt)
                        Me.pnlReporte.Visible = True
                        pnlVacio.Visible = False
                    Case 8
                        dt.TableName = "dtExpedienteLaboral"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer, "RptExpedienteLaboralJudicia8.rdlc", "dsExpedienteLaboral_dtExpedienteLaboral", dt)
                        Me.pnlReporte.Visible = True
                        pnlVacio.Visible = False
                    Case 9
                        dt.TableName = "dtExpedienteLaboral5"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer, "RptExpedienteLaboralJudicial9.rdlc", "dsExpedienteLaboral_dtExpedienteLaboral5", dt)
                        Me.pnlReporte.Visible = True
                        pnlVacio.Visible = False
                    Case 10
                        dt.TableName = "dtExpedienteLaboral6"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer, "RptExpedienteLaboralJudicial10.rdlc", "dsExpedienteLaboral_dtExpedienteLaboral6", dt)
                        Me.pnlReporte.Visible = True
                        pnlVacio.Visible = False
                    Case 11
                        dt.TableName = "dtExpedienteLaboral7"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer, "RptExpedienteLaboralJudicial11.rdlc", "dsExpedienteLaboral_dtExpedienteLaboral7", dt)
                        Me.pnlReporte.Visible = True
                        pnlVacio.Visible = False
                End Select
            Else
                pnlVacio.Visible = True
                VisibleReportes()
            End If
        Catch ex As Exception
            Dim str As String = ex.Message
        End Try
    End Sub

    Private Function ListarTablasDatos(ByVal rep As Integer) As DataTable
        'Dim peric_anio As Nullable(Of Integer) = Nothing
        'Dim peric_mes As Nullable(Of Integer) = Nothing
        'Dim agtpc_iIdAreaGestion_TipoExpediente_Pretension As Nullable(Of Integer) = Nothing
        'Dim prescripcion As Nullable(Of Integer) = Nothing
        'Dim localizacion As String = ""

        'peric_anio = Convert.ToInt32(Me.ddlAno.SelectedValue)
        'peric_mes = Convert.ToInt32(Me.ddlMes.SelectedValue)
        'agtpc_iIdAreaGestion_TipoExpediente_Pretension = Convert.ToInt32(Me.ddlArea.SelectedValue)
        'prescripcion = Convert.ToInt32(Me.ddlPrescipcion.SelectedValue)
        'localizacion = Ubigeo

        Dim oBeReporteGeneral As New BeExpediente
        Dim empresa As String
        Dim forma_finalizacion As Int32
        Dim estado As Int32
        Dim pretension As Int32
        Dim monto As String
        Dim asesor As Int32
        Dim FechaActoInicio As Date
        Dim FechaActoFin As Date
        Dim asunto As Int32
        Dim nombre As String
        Dim FechaNotificacionInicio As Date
        Dim FechaNotificacionFin As Date
        Dim FechaDigitacionInicio As Date
        Dim FechaDigitacionFin As Date
        Dim FechaArchivamientoInicio As Date
        Dim FechaArchivamientoFin As Date
        Dim distrito As String = ConstantesWeb.VACIO
        Dim provincia As String = ConstantesWeb.VACIO
        Dim departamento As String = ConstantesWeb.VACIO
        Dim region As String = ConstantesWeb.VACIO

        If Me.lbEmpresaTDP.Items.Count = 0 Then
            empresa = ConstantesWeb.VACIO
        Else
            empresa = Me.lbEmpresaTDP.Items.Item(0).Text
        End If

        If Me.lbFormaFinalizacion.Items.Count = 0 Then
            forma_finalizacion = -1
        Else
            forma_finalizacion = lbFormaFinalizacion.Items.Item(0).Value
        End If

        If Me.ddlEstado.SelectedValue = -1 Then
            estado = -1
        Else
            estado = ddlEstado.SelectedValue
        End If

        If Me.lbPretencion.Items.Count = 0 Then
            pretension = -1
        Else
            pretension = lbPretencion.Items.Item(0).Value
        End If

        If txtMontoPretendido.Text Is Nothing Then
            monto = ConstantesWeb.VACIO
        Else
            monto = Me.txtMontoPretendido.Text
        End If

        If Me.lbAsesor.Items.Count = 0 Then
            asesor = -1
        Else
            asesor = lbAsesor.Items.Item(0).Value
        End If

        If Me.calFechaActoInicio.SelectedValue.HasValue Then
            FechaActoInicio = calFechaActoInicio.SelectedValue
        Else
            FechaActoInicio = "01/01/1901"
        End If

        If Me.calFechaActoFin.SelectedValue.HasValue Then
            FechaActoFin = calFechaActoFin.SelectedValue
        Else
            FechaActoFin = "01/01/3000"
        End If

        If Me.ddlAsunto.SelectedValue = -1 Then
            asunto = -1
        Else
            asunto = ddlAsunto.SelectedValue
        End If

        If Me.txtNombre.Text Is Nothing Then
            nombre = ConstantesWeb.VACIO
        Else
            nombre = Me.txtNombre.Text
        End If

        If Me.calFechaInicio.SelectedValue.HasValue Then
            FechaNotificacionInicio = calFechaInicio.SelectedValue
        Else
            FechaNotificacionInicio = "01/01/1901"
        End If

        If Me.calFechaActoFin.SelectedValue.HasValue Then
            FechaNotificacionFin = calFechaFin.SelectedValue
        Else
            FechaNotificacionFin = "01/01/3000"
        End If

        If Me.calFechaDigitacionInicio.SelectedValue.HasValue Then
            FechaDigitacionInicio = calFechaDigitacionInicio.SelectedValue
        Else
            FechaDigitacionInicio = "01/01/1901"
        End If

        If Me.calFechaDigitacionFin.SelectedValue.HasValue Then
            FechaDigitacionFin = calFechaDigitacionFin.SelectedValue
        Else
            FechaDigitacionFin = "01/01/3000"
        End If

        If Me.calFechaArchivoInicio.SelectedValue.HasValue Then
            FechaArchivamientoInicio = calFechaArchivoInicio.SelectedValue
        Else
            FechaArchivamientoInicio = "01/01/1901"
        End If

        If Me.calFechaArchivoFin.SelectedValue.HasValue Then
            FechaArchivamientoFin = calFechaArchivoFin.SelectedValue
        Else
            FechaArchivamientoFin = "01/01/3000"
        End If

        If Me.lblocalidad.Items.Count > 0 Then
            If Len(Me.lblocalidad.Items.Item(0).Value) = 23 Then
                distrito = Right(Me.lblocalidad.Items.Item(0).Value, 6)
            End If
            If Len(Me.lblocalidad.Items.Item(0).Value) = 16 Then
                provincia = Right(Me.lblocalidad.Items.Item(0).Value, 6)
            End If
            If Len(Me.lblocalidad.Items.Item(0).Value) = 9 Then
                departamento = Right(Me.lblocalidad.Items.Item(0).Value, 6)
            End If
            If Len(Me.lblocalidad.Items.Item(0).Value) = 2 Then
                region = Right(Me.lblocalidad.Items.Item(0).Value, 2)
            End If
        End If

        Return oBeReporteGeneral.ListarReporteExpedienteLaboral(rep, empresa, forma_finalizacion, "4", region, departamento, provincia, distrito, pretension, monto, estado, asesor, FechaActoInicio, FechaActoFin, 15, 16, asunto, nombre, 19, 20, FechaNotificacionInicio, FechaNotificacionFin, FechaDigitacionInicio, FechaDigitacionFin, FechaArchivamientoInicio, FechaArchivamientoFin, 27, -1, 29)


    End Function

#Region "Metodos Privados"

    Private Sub LimpiarControlesDetalle()
        'Me.txtCodigoSIL.Text = ConstantesWeb.VACIO.ToString()
        Me.txtNombre.Text = ConstantesWeb.VACIO.ToString()
        'Me.txtNroExpActual.Text = ConstantesWeb.VACIO.ToString()
        'Me.chkEliminados.Checked = False
        Me.ddlAsesor.Items.Clear()
        Me.ddlAsunto.Items.Clear()
        Me.ddlDepartamento.Items.Clear()
        Me.ddlEstado.Items.Clear()
        Me.ddlProvincia.Items.Clear()
        Me.rblTipoCompetencia.Items.Clear()
        Me.calFechaInicio.SelectedDate = Nothing
        Me.calFechaFin.SelectedDate = Nothing
        pnlVacio.Visible = False
    End Sub

    Private Function ListarTablasDatos() As DataTable

        Dim expec_dFechaNotificacion_inicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
        Dim expec_dFechaNotificacion_fin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())

        If calFechaInicio.SelectedValue.HasValue Then
            expec_dFechaNotificacion_inicio = Me.calFechaInicio.SelectedValue.Value
        End If

        If calFechaFin.SelectedValue.HasValue Then
            expec_dFechaNotificacion_fin = Me.calFechaFin.SelectedValue.Value
        End If

        Dim iInd_Estado As Integer = 1
        Dim asesc_iIdAsesor As Integer = Convert.ToInt32(Me.ddlAsesor.SelectedValue)
        Dim aatec_iIdAsunto_AreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlAsunto.SelectedValue)
        Dim expec_vIdCodigoSilmax As String = ConstantesWeb.VACIO
        Dim expec_vNumeroExpediente As String = ConstantesWeb.VACIO
        Dim tablc_iIdCodigoEstadoExpediente As String = Convert.ToString(Me.ddlEstado.SelectedValue)
        Dim ubigc_vIdDepartamento As String = Convert.ToString(Me.ddlDepartamento.SelectedValue)
        Dim ubigc_vIdProvincia As String = Convert.ToString(Me.ddlProvincia.SelectedValue)
        Dim atelc_iIdAreaGestion_TipoExpediente_Litigante As Integer = Convert.ToInt32(Me.rblTipoCompetencia.SelectedValue)
        Dim pvDescripcion As String = Convert.ToString(Me.txtNombre.Text)
        Dim oCExpediente As New BeExpediente
        Dim expec_iIdDependencia As Integer = Convert.ToInt32(Me.ddlDependencia.SelectedValue)
        Dim expec_iIdTipoCompetencia As Integer = Convert.ToInt32(Me.rblTipoCompetencia.SelectedValue)
        Return oCExpediente.ListarExpediente(ConstAreaGestion_TipoExpediente, ConstAreaGestion, expec_vNumeroExpediente, expec_vIdCodigoSilmax, ubigc_vIdDepartamento, ubigc_vIdProvincia, aatec_iIdAsunto_AreaGestion_TipoExpediente, atelc_iIdAreaGestion_TipoExpediente_Litigante, asesc_iIdAsesor, tablc_iIdCodigoEstadoExpediente, iInd_Estado, expec_dFechaNotificacion_inicio, expec_dFechaNotificacion_fin, "01/01/1901", "01/01/3000", pvDescripcion, -1, expec_iIdTipoCompetencia, expec_iIdDependencia, -1, ConstantesWeb.VACIO)
    End Function

#End Region





    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        LimpiarControles()
        VisibleReportes()
    End Sub

    Protected Sub ddlRegion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRegion.SelectedIndexChanged
        Me.LlenarDepartamento(Me.ddlRegion.SelectedItem.Value)
    End Sub

    Protected Sub ddlDepartamento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDepartamento.SelectedIndexChanged
        Me.LlenarProvincia(Me.ddlDepartamento.SelectedItem.Value)
        Me.UpdatePanel2.Update()
    End Sub

    Protected Sub ddlProvincia_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProvincia.SelectedIndexChanged
        Me.LlenarDistritos(Me.ddlDepartamento.SelectedItem.Value, Me.ddlProvincia.SelectedItem.Value)
        Me.UpdatePanel4.Update()
    End Sub

    Protected Sub btAdjuntarEmpresaTDP_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btAdjuntarEmpresaTDP.Click
        Dim lItem As ListItem = Me.lbEmpresaTDP.Items.FindByValue(Me.ddlEmpresaTDP.SelectedValue)
        If Me.ddlEmpresaTDP.SelectedIndex <> 0 Then
            If Me.lbEmpresaTDP.Items.Count > 0 Then
                If Not (lItem Is Nothing) Then
                    'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("* Elemento seleccionado ya existe en la Lista")
                    NetAjax.JsMensajeAlert(Me.Page, "* Elemento seleccionado ya existe en la Lista")
                    'Me.UpdatePanel5.Update()
                Else
                    Me.lbEmpresaTDP.Items.Add(New ListItem(Me.ddlEmpresaTDP.SelectedItem.Text, Me.ddlEmpresaTDP.SelectedValue.ToString()))
                    Me.UpdatePanel5.Update()
                End If
            Else
                Me.lbEmpresaTDP.Items.Add(New ListItem(Me.ddlEmpresaTDP.SelectedItem.Text, Me.ddlEmpresaTDP.SelectedValue.ToString()))
                Me.UpdatePanel5.Update()
            End If
        Else
            NetAjax.JsMensajeAlert(Me.Page, "* Seleccione un elemento")
        End If
    End Sub

    Protected Sub VisiblePaneles()
        Me.pnlAgrupar.Visible = False
        Me.pnlAnio.Visible = False
        Me.pnlAsesor.Visible = False
        Me.pnlAsunto.Visible = False
        Me.pnlCesados.Visible = False
        Me.pnlEmpresaTDP.Visible = False
        Me.pnlEstadoExpediente.Visible = False
        Me.pnlFechaActo.Visible = False
        Me.pnlFechaArchivo.Visible = False
        Me.pnlFechaDigitacion.Visible = False
        Me.pnlFechaNotificacion.Visible = False
        Me.pnlFormaFinalizacion.Visible = False
        Me.pnlLocalidad.Visible = False
        Me.pnlMes.Visible = False
        Me.pnlMoneda.Visible = False
        Me.pnlMontoPretendido.Visible = False
        Me.pnlNombre.Visible = False
        Me.pnlOrdenadoPor.Visible = False
        Me.pnlPretencion.Visible = False
        Me.pnlRealizada.Visible = False
        Me.ddlAgrupar.Items.Clear()
        llenarComboEmpresaTDP()

        Select Case Me.ddlTipoReporte.SelectedValue
            Case 0

            Case 1
                Me.pnlEmpresaTDP.Visible = True
                Me.pnlLocalidad.Visible = True
                Me.pnlMoneda.Visible = True
                Me.pnlFormaFinalizacion.Visible = True
                Me.pnlAgrupar.Visible = True
                Me.ddlAgrupar.Items.Add(New ListItem("-Todos-", 0))
                Me.ddlAgrupar.Items.Add(New ListItem("Provincia", 1))
                Me.ddlAgrupar.Items.Add(New ListItem("Forma de Finalizacion", 2))
                Me.ddlAgrupar.SelectedIndex = 0
                LlenarFormaFinalizacion()
            Case 2
                Me.pnlEmpresaTDP.Visible = True
                Me.pnlLocalidad.Visible = True
                Me.pnlMoneda.Visible = True
                Me.pnlPretencion.Visible = True
                Me.pnlMontoPretendido.Visible = True
                Me.pnlEstadoExpediente.Visible = True
                Me.pnlAgrupar.Visible = True
                Me.ddlAgrupar.Items.Add(New ListItem("-Todos-", 0))
                Me.ddlAgrupar.Items.Add(New ListItem("Provincia", 1))
                Me.ddlAgrupar.Items.Add(New ListItem("Pretencion", 2))
            Case 3
                Me.pnlEmpresaTDP.Visible = True
                Me.pnlLocalidad.Visible = True
                Me.pnlEstadoExpediente.Visible = True
                Me.pnlAgrupar.Visible = True
                Me.ddlAgrupar.Items.Add(New ListItem("-Todos-", 0))
                Me.ddlAgrupar.Items.Add(New ListItem("Provincia", 1))
                Me.ddlAgrupar.Items.Add(New ListItem("Instancia", 2))
            Case 4
                Me.pnlEmpresaTDP.Visible = True
                Me.pnlLocalidad.Visible = True
                Me.pnlAsesor.Visible = True
                Me.pnlFechaActo.Visible = True
                Me.pnlAgrupar.Visible = True
                Me.pnlRealizada.Visible = True
                Me.ddlAgrupar.Items.Add(New ListItem("-Todos-", 0))
                Me.ddlAgrupar.Items.Add(New ListItem("Provincia", 1))
                Me.ddlAgrupar.Items.Add(New ListItem("Asesor", 2))
            Case 5
                Me.pnlEmpresaTDP.Visible = True
                Me.pnlLocalidad.Visible = True
                Me.pnlPretencion.Visible = True
                Me.pnlAgrupar.Visible = True
                Me.pnlEstadoExpediente.Visible = True
                Me.ddlAgrupar.Items.Add(New ListItem("-Todos-", 0))
                Me.ddlAgrupar.Items.Add(New ListItem("Provincia", 1))
                Me.ddlAgrupar.Items.Add(New ListItem("Pretencion", 2))
               
            Case 6
                Me.pnlEmpresaTDP.Visible = True
                Me.pnlLocalidad.Visible = True
                Me.pnlAsesor.Visible = True
                Me.pnlAgrupar.Visible = True
                Me.pnlEstadoExpediente.Visible = True
                Me.ddlOrdenadoPor.Items.Add(New ListItem("Numero de Expediente", 0))
                Me.ddlOrdenadoPor.Items.Add(New ListItem("Asesor", 1))
                Me.ddlOrdenadoPor.Items.Add(New ListItem("Pretension", 2))
            Case 7
                Me.pnlEmpresaTDP.Visible = True
                Me.pnlLocalidad.Visible = True
                Me.pnlAsesor.Visible = True
                Me.pnlAgrupar.Visible = True
                Me.pnlEstadoExpediente.Visible = True
                Me.pnlMontoPretendido.Visible = True
                Me.pnlMoneda.Visible = True
                Me.ddlOrdenadoPor.Items.Add(New ListItem("Numero de Expediente Padre", 0))
            Case 8
                Me.pnlEmpresaTDP.Visible = True
                Me.pnlLocalidad.Visible = True
                Me.pnlAsesor.Visible = True
                Me.pnlEstadoExpediente.Visible = True
                Me.pnlMoneda.Visible = True
                Me.pnlOrdenadoPor.Visible = True
                Me.ddlOrdenadoPor.Items.Add(New ListItem("Numero de Expediente", 0))
                Me.ddlOrdenadoPor.Items.Add(New ListItem("Asesor", 1))
                Me.ddlOrdenadoPor.Items.Add(New ListItem("Pretension", 2))
                Me.ddlOrdenadoPor.Items.Add(New ListItem("Monto Pretension", 3))
            Case 9
                Me.pnlEmpresaTDP.Visible = True
                Me.pnlMes.Visible = True
                Me.pnlAnio.Visible = True
            Case 10
                Me.pnlPretencion.Visible = True
                Me.pnlLocalidad.Visible = True
                Me.pnlAsesor.Visible = True
                Me.pnlAsunto.Visible = True
                Me.pnlMontoPretendido.Visible = True
                Me.pnlNombre.Visible = True
                Me.pnlFechaNotificacion.Visible = True
                Me.pnlFechaDigitacion.Visible = True
                Me.pnlCesados.Visible = True
                Me.pnlMoneda.Visible = True
                Me.pnlEstadoExpediente.Visible = True
                Me.pnlFechaActo.Visible = True
            Case 11
                Me.pnlPretencion.Visible = True
                Me.pnlEstadoExpediente.Visible = True
                Me.pnlAgrupar.Visible = True
                Me.ddlAgrupar.Items.Add(New ListItem("-Todos-", 0))
                Me.ddlAgrupar.Items.Add(New ListItem("Provincia", 1))
                Me.ddlAgrupar.Items.Add(New ListItem("Pretencion", 2))
            Case 12
                Me.pnlMes.Visible = True
                Me.pnlAnio.Visible = True
        End Select
    End Sub

    Protected Sub ddlTipoReporte_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoReporte.SelectedIndexChanged
        VisiblePaneles()
        Me.btnBuscar.Visible = True
        Me.btnLimpiar.Visible = True
        LimpiarControles()
        VisibleReportes()
    End Sub

    Protected Sub BtAndjuntarLocalidad_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtAndjuntarLocalidad.Click
        Dim cadena As String = ConstantesWeb.VACIO
        Dim valor As String = ConstantesWeb.VACIO
        If Me.ddlRegion.SelectedIndex > 0 And Me.ddlDepartamento.SelectedIndex > 0 And Me.ddlProvincia.SelectedIndex > 0 And Me.ddlDistrito.SelectedIndex > 0 Then
            cadena = Me.ddlRegion.SelectedItem.Text & " - " & Me.ddlDepartamento.SelectedItem.Text & " - " & Me.ddlProvincia.SelectedItem.Text & " - " & Me.ddlDistrito.SelectedItem.Text
            valor = Me.ddlRegion.SelectedValue.ToString & "," & Me.ddlDepartamento.SelectedValue.ToString & "," & Me.ddlProvincia.SelectedValue.ToString & "," & Me.ddlDistrito.SelectedValue.ToString
        Else
            If Me.ddlRegion.SelectedIndex > 0 And Me.ddlDepartamento.SelectedIndex > 0 And Me.ddlProvincia.SelectedIndex > 0 Then
                cadena = Me.ddlRegion.SelectedItem.Text & " - " & Me.ddlDepartamento.SelectedItem.Text & " - " & Me.ddlProvincia.SelectedItem.Text
                valor = Me.ddlRegion.SelectedValue.ToString & "," & Me.ddlDepartamento.SelectedValue.ToString & "," & Me.ddlProvincia.SelectedValue.ToString
            Else
                If Me.ddlRegion.SelectedIndex > 0 And Me.ddlDepartamento.SelectedIndex > 0 Then
                    cadena = Me.ddlRegion.SelectedItem.Text & " - " & Me.ddlDepartamento.SelectedItem.Text
                    valor = Me.ddlRegion.SelectedValue.ToString & "," & Me.ddlDepartamento.SelectedValue.ToString
                Else
                    If Me.ddlRegion.SelectedIndex > 0 Then
                        cadena = Me.ddlRegion.SelectedItem.Text
                        valor = Me.ddlRegion.SelectedValue.ToString
                    End If
                End If
            End If
        End If

        If Not (cadena Is Nothing) Then
            Dim lItem As ListItem = Me.lblocalidad.Items.FindByValue(valor)
            If Me.lblocalidad.Items.Count > 0 Then

                If Not (lItem Is Nothing) Then
                    NetAjax.JsMensajeAlert(Me.Page, "* Elemento seleccionado ya existe en la Lista")
                Else
                    Me.lblocalidad.Items.Add(New ListItem(cadena, valor))
                    Me.UpdatePanel7.Update()
                End If
            Else
                Me.lblocalidad.Items.Add(New ListItem(cadena, valor))
                Me.UpdatePanel7.Update()
            End If
        Else
            NetAjax.JsMensajeAlert(Me.Page, "* Seleccione un elemento")
        End If
    End Sub

    Protected Sub btQuitarEmpresaTDP_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btQuitarEmpresaTDP.Click

        Dim n As Int32

        n = Me.lbEmpresaTDP.SelectedIndex
        If n <> -1 Then
            Me.lbEmpresaTDP.Items.RemoveAt(n)
        Else
            NetAjax.JsMensajeAlert(Me.Page, "* Seleccione un elemento")
        End If


    End Sub

    Protected Sub BtQuitarFormaFinalizacion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtQuitarFormaFinalizacion.Click
        Dim n As Int32

        n = Me.lbFormaFinalizacion.SelectedIndex
        If n <> -1 Then
            Me.lbFormaFinalizacion.Items.RemoveAt(n)
        Else
            NetAjax.JsMensajeAlert(Me.Page, "* Seleccione un elemento")
        End If
    End Sub

    Protected Sub btQuitarLocalidad_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btQuitarLocalidad.Click
        Dim n As Int32

        n = Me.lblocalidad.SelectedIndex
        If n <> -1 Then
            Me.lblocalidad.Items.RemoveAt(n)
        Else
            NetAjax.JsMensajeAlert(Me.Page, "* Seleccione un elemento")
        End If
    End Sub

    Protected Sub btQuitarAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btQuitarAsesor.Click
        Dim n As Int32

        n = Me.lbAsesor.SelectedIndex
        If n <> -1 Then
            Me.lbAsesor.Items.RemoveAt(n)
        Else
            NetAjax.JsMensajeAlert(Me.Page, "* Seleccione un elemento")
        End If
    End Sub

    Protected Sub btQuitarPretencion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btQuitarPretencion.Click
        Dim n As Int32

        n = Me.lbPretencion.SelectedIndex
        If n <> -1 Then
            Me.lbPretencion.Items.RemoveAt(n)
        Else
            NetAjax.JsMensajeAlert(Me.Page, "* Seleccione un elemento")
        End If
    End Sub

    Protected Sub BtAdjuntarAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtAdjuntarAsesor.Click
        Dim lItem As ListItem = Me.lbAsesor.Items.FindByValue(Me.ddlAsesor.SelectedValue)
        If Me.ddlAsesor.SelectedIndex <> 0 Then
            If Me.lbAsesor.Items.Count > 0 Then

                If Not (lItem Is Nothing) Then
                    'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("* Elemento seleccionado ya existe en la Lista")
                    NetAjax.JsMensajeAlert(Me.Page, "* Elemento seleccionado ya existe en la Lista")
                    'Me.UpdatePanel5.Update()
                Else
                    Me.lbAsesor.Items.Add(New ListItem(Me.ddlAsesor.SelectedItem.Text, Me.ddlAsesor.SelectedValue.ToString()))
                    Me.UpdatePanel8.Update()
                End If
            Else
                Me.lbAsesor.Items.Add(New ListItem(Me.ddlAsesor.SelectedItem.Text, Me.ddlAsesor.SelectedValue.ToString()))
                Me.UpdatePanel8.Update()
            End If
        Else
            NetAjax.JsMensajeAlert(Me.Page, "* Seleccione un elemento")
        End If
    End Sub

    Protected Sub btAdjuntarPretencion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btAdjuntarPretencion.Click
        Dim lItem As ListItem = Me.lbPretencion.Items.FindByValue(Me.ddlPretencion.SelectedValue)
        If Me.ddlPretencion.SelectedIndex <> 0 Then
            If Me.lbPretencion.Items.Count > 0 Then

                If Not (lItem Is Nothing) Then

                    NetAjax.JsMensajeAlert(Me.Page, "* Elemento seleccionado ya existe en la Lista")

                Else
                    Me.lbPretencion.Items.Add(New ListItem(Me.ddlPretencion.SelectedItem.Text, Me.ddlPretencion.SelectedValue.ToString()))
                    Me.UpdatePanel9.Update()
                End If
            Else
                Me.lbPretencion.Items.Add(New ListItem(Me.ddlPretencion.SelectedItem.Text, Me.ddlPretencion.SelectedValue.ToString()))
                Me.UpdatePanel9.Update()
            End If
        Else
            NetAjax.JsMensajeAlert(Me.Page, "* Seleccione un elemento")
        End If
    End Sub

    Protected Sub BtAdjuntarFormaFinalizacion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtAdjuntarFormaFinalizacion.Click
        Dim lItem As ListItem = Me.lbFormaFinalizacion.Items.FindByValue(Me.ddlFormaFinalizacion.SelectedValue)
        If Me.ddlFormaFinalizacion.SelectedIndex <> 0 Then
            If Me.lbFormaFinalizacion.Items.Count > 0 Then

                If Not (lItem Is Nothing) Then
                    NetAjax.JsMensajeAlert(Me.Page, "* Elemento seleccionado ya existe en la Lista")
                Else
                    Me.lbFormaFinalizacion.Items.Add(New ListItem(Me.ddlFormaFinalizacion.SelectedItem.Text, Me.ddlFormaFinalizacion.SelectedValue.ToString()))
                    Me.UpdatePanel6.Update()
                End If
            Else
                Me.lbFormaFinalizacion.Items.Add(New ListItem(Me.ddlFormaFinalizacion.SelectedItem.Text, Me.ddlFormaFinalizacion.SelectedValue.ToString()))
                Me.UpdatePanel6.Update()
            End If
        Else
            NetAjax.JsMensajeAlert(Me.Page, "* Seleccione un elemento")
        End If
    End Sub

    Protected Sub VisibleReportes()
        Me.pnlReporte.Visible = False
    End Sub

    Protected Sub LlenarComboEmpresaTDP()
        Dim dt As DataTable = Me.ListarPersonaEmpresa
        Dim oListItem As ListItem
        Me.ddlEmpresaTDP.Items.Clear()
        ddlEmpresaTDP.DataSource = dt

        Me.ddlEmpresaTDP.DataValueField = Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString
        Me.ddlEmpresaTDP.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString
        Me.ddlEmpresaTDP.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.VACIO.ToString())
        Me.ddlEmpresaTDP.Items.Insert(0, oListItem)
    End Sub

    Private Function ListarPersonaEmpresa() As DataTable
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Return oBePersonaEmpresa.Listar(Me.ddlDependencia.SelectedValue, Me.txtNombre.Text, "", "")
    End Function

    Protected Sub LimpiarControles()
        ddlRegion.SelectedIndex = 0
        ddlDepartamento.Items.Clear()
        ddlProvincia.Items.Clear()
        Me.ddlDistrito.Items.Clear()
        Me.lblocalidad.Items.Clear()

        Me.lbEmpresaTDP.Items.Clear()
        Me.ddlEmpresaTDP.SelectedIndex = 0

        txtNombre.Text = ConstantesWeb.VACIO
        rblTipoCompetencia.SelectedIndex = 0
        Me.ddlDependencia.SelectedIndex = 0

        ddlAsunto.SelectedIndex = 0
        ddlEstado.SelectedIndex = 0


        calFechaInicio.SelectedDate = Nothing
        calFechaFin.SelectedDate = Nothing

        Me.calFechaActoFin.SelectedDate = Nothing
        Me.calFechaActoInicio.SelectedDate = Nothing

        Me.calFechaArchivoFin.SelectedDate = Nothing
        Me.calFechaArchivoInicio.SelectedDate = Nothing

        Me.calFechaDigitacionFin.SelectedDate = Nothing
        Me.calFechaDigitacionInicio.SelectedDate = Nothing

        ddlAsesor.SelectedIndex = 0
        Me.lbAsesor.Items.Clear()

        'Me.ddlFormaFinalizacion.SelectedIndex = 0
        Me.lbFormaFinalizacion.Items.Clear()

        'Me.ddlAgrupar.SelectedIndex = 0
        Me.txtMontoPretendido.Text = ""
        'Me.ddlMes.SelectedIndex = 0
        'Me.ddlAnio.SelectedIndex = 2
        'Me.ddlCesados.SelectedIndex = 0
        'Me.ddlRealizada.SelectedIndex = 0
        'Me.ddlMoneda.SelectedIndex = 0
        'Me.ddlPretencion.SelectedIndex = 0
        Me.lbPretencion.Items.Clear()
        'Me.ddlOrdenadoPor.SelectedIndex = 0
    End Sub

    Private Sub LlenarRegiones()
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarRegiones()
        HelperWeb.LlenarCombo(Me.ddlRegion, Enumeradores.colRegion.regic_vIdRegion.ToString(), Enumeradores.colRegion.regic_vNombre_Region.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlRegion)
        Me.UpdatePanel3.Update()
    End Sub

    Private Sub LlenarDepartamento(ByVal pdIdRegion As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarDepartamentos(pdIdRegion)
        HelperWeb.LlenarCombo(Me.ddlDepartamento, Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString(), Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDepartamento)
    End Sub

    Private Sub LlenarProvincia(ByVal pdIdDepartamento As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarProvincias(pdIdDepartamento)
        HelperWeb.LlenarCombo(Me.ddlProvincia, Enumeradores.colProvincias.vproc_vIdProvincia.ToString(), Enumeradores.colProvincias.vproc_vNombre.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlProvincia)
    End Sub

    Private Sub LlenarDistritos(ByVal pdIdDepartamento As String, ByVal pdIdProvincia As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarDistritos(pdIdDepartamento, pdIdProvincia)
        HelperWeb.LlenarCombo(Me.ddlDistrito, Enumeradores.colDistritos.vdisc_vIdDistrito.ToString(), Enumeradores.colDistritos.vdisc_vNombre.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDistrito)
    End Sub

    Private Sub LlenarComboProvincia(ByVal psIdDepartamento As String)
        Dim dt As New DataTable
        Dim oCBeUbigeo As New BeUbigeo
        Dim oListItem As ListItem

        dt = oCBeUbigeo.ListarProvincias(psIdDepartamento)
        Me.ddlProvincia.Items.Clear()
        Me.ddlProvincia.DataSource = dt
        Me.ddlProvincia.DataValueField = Enumeradores.colProvincias.vproc_vIdProvincia.ToString()
        Me.ddlProvincia.DataTextField = Enumeradores.colProvincias.vproc_vNombre.ToString()
        Me.ddlProvincia.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.VACIO.ToString())
        Me.ddlProvincia.Items.Insert(0, oListItem)
    End Sub

    Protected Sub lblocalidad_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles lblocalidad.SelectedIndexChanged
        '
    End Sub
End Class



