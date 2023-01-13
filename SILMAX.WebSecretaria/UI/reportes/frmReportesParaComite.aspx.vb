Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_reportes_frmReportesParaComite
    Inherits WebPaginaBase
    Implements IPaginaBase

#Region "IPaginaBase"

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        'HelperWeb.LlenarComboTablaTablas(Me.ddlReporte, Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Reportes_Comite))
        HelperWeb.ComboAddItemSeleccionar(Me.ddlReporte)

        Me.LlenarCompetencia()
        Me.LlenarEstado()
        Me.LlenarFormaFinalizacion()
        Me.LlenarAsunto()
        Me.LlenarDepartamento()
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
        'Dim JSbtnConfigurar As String = HelperWeb.JavaScriptVerificarSeleccionControl(Me.hCodigo.ID, ConstantesWeb.MensajeSeleccioneRegistro.ToString())        
        'Me.btnRegresar.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.ID))

        'Me.rfvReporte.ErrorMessage = "Seleccionar Reporte"
        '        Me.rfvReporte.ToolTip = "Seleccionar Reporte"


    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        NetAjax.StyleUpdateProgressPaginaCentral(Me.upgProcesando)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnLimpiar)        
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnRegresar)
    End Sub

#End Region

#Region "Metodos Privados"
    Public Sub LlenarDepartamento()
        Dim dt As New DataTable
        Dim oListItem As ListItem
        Dim oCBeUbigeo As New BeUbigeo

        ' Combo Departamentos
        dt = oCBeUbigeo.ListarDepartamentos(ConstantesWeb.VACIO.ToString())
        Me.ddlDepartamento.DataSource = dt
        Me.ddlDepartamento.DataValueField = Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString()
        Me.ddlDepartamento.DataTextField = Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString()
        Me.ddlDepartamento.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.VACIO.ToString())
        Me.ddlDepartamento.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarEstado()
        Dim oListItem As ListItem

        ' Combo Estado
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstado, Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente)
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlEstado.Items.Insert(0, oListItem)
    End Sub
    Public Sub LlenarFormaFinalizacion()
        Dim oListItem As ListItem

        ' Combo FormaFinalizacion
        HelperWeb.LlenarComboTablaTablas(Me.ddlFormaFinalizacion, Enumeradores.Cabecera_Tabla_Tablas.Forma_Finalizacion)
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlFormaFinalizacion.Items.Insert(0, oListItem)

    End Sub
    Public Sub LlenarAsunto()
        'Asunto
        Dim IdAreaGestion_TipoExpediente As Integer = 13 'ConstAreaGestion_TipoExpediente
        Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAsunto_AreaGestion_TipoExpediente.Listar(IdAreaGestion_TipoExpediente)
        HelperWeb.LlenarCombo(Me.ddlAsunto, Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)

    End Sub

    Public Sub LlenarCompetencia()
        Dim dt As New DataTable
        Dim oListItem As ListItem
        Dim oCBeCompetencia As New BeCompetencia

        ' Combo Competencias
        'dt = oCBeCompetencia.ListarCompetenciaAreaGestionTipoExpediente(ConstAreaGestion_TipoExpediente)
        dt = oCBeCompetencia.ListarCompetenciaAreaGestionTipoExpediente(1, 1)
        Me.rblTipoCompetencia.DataSource = dt
        Me.rblTipoCompetencia.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString()
        Me.rblTipoCompetencia.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.rblTipoCompetencia.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoTodosRBL, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.rblTipoCompetencia.Items.Insert(0, oListItem)
        Me.rblTipoCompetencia.SelectedValue = Convert.ToInt32(ConstantesWeb.ValorConstanteMenosUno.ToString())

    End Sub


#End Region

#Region "Eventos Formulario"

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
                'Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    'Protected Sub ddlConsulta_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlConsulta.SelectedIndexChanged
    '    Dim ItemIndex As Integer = Me.ddlConsulta.SelectedValue
    '    Select Case ItemIndex
    '        Case 1
    '            Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
    '            Me.LlenarCombosConsultaEgresos()
    '        Case 2 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
    '        Case 3 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
    '        Case 4 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
    '        Case 5 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
    '        Case 6 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
    '        Case 7 : Me.mvConsultasGenerales.ActiveViewIndex = ItemIndex - 1
    '    End Select
    'End Sub

#End Region

End Class
