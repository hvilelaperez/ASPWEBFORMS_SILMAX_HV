Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucConsultaGeneralExpedientes
    Inherits System.Web.UI.UserControl

#Region "Constantes y Variables"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Shared dtFormaFinalizacion As DataTable
#End Region

#Region "Métodos privados"

    Private Sub LlenarMensajeValidadores()
        Me.rfvArea.ErrorMessage = "Falta Area de Gestion"
        Me.rfvArea.ToolTip = Me.rfvArea.ErrorMessage
        Me.rfvArea.InitialValue = ConstantesWeb.ValorConstanteMenosUno

        Me.rfvTipoExpediente.ErrorMessage = "Falta Tipo de Expediente"
        Me.rfvTipoExpediente.ToolTip = Me.rfvTipoExpediente.ErrorMessage
        Me.rfvTipoExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno
    End Sub

    Private Sub LLenarComboTipoExpediente()
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim IdAreaSeleccionada As Integer = 0
        If Me.ddlArea.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then IdAreaSeleccionada = Me.ddlArea.SelectedValue
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IdAreaSeleccionada, ConstantesWeb.VACIO)

        HelperWeb.LlenarCombo(Me.ddlTipoExpediente, Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExpediente)
    End Sub

    Private Sub LlenarComboAsunto()
        Dim IdMateria As Integer = 0
        If Me.ddlTipoExpediente.SelectedValue <> ConstantesWeb.ValorConstanteCero Then IdMateria = Me.ddlTipoExpediente.SelectedValue
        Dim IdAreaGestion_TipoExpediente As Integer = IdMateria
        Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAsunto_AreaGestion_TipoExpediente.Listar(IdAreaGestion_TipoExpediente)
        HelperWeb.LlenarCombo(Me.ddlAsunto, Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)
    End Sub

    Private Sub LlenarComboAreaGestion()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
    End Sub

    Private Function ValidarFiltros() As Boolean
        If Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
            Return False
        End If
        If Me.ddlTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
            Return False
        End If

        Return True
    End Function

    Private Sub CargarPrincipal()
        Me.LlenarComboAreaGestion()
    End Sub

    Private Sub LlenarComboEntidadAdministrativa()
        Dim oBeEntidadDependencia_AreaGestion_TipoExpediente As New BeEntidadDependencia_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeEntidadDependencia_AreaGestion_TipoExpediente.Listar(-1, Me.ddlTipoExpediente.SelectedValue, -1)

        HelperWeb.LlenarCombo(Me.ddlEntidadAdministrativa, Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString(), Enumeradores.colEntidadDependencia.entic_vNombreEntidadDependencia.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlEntidadAdministrativa)
    End Sub

    Private Sub LlenarComboTipoPersonaEmpresa()
        Dim dtAsesor As DataTable
        Dim oBeTablaTablas As New BeTablaTablas
        dtAsesor = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Empresa, -1, "")
        HelperWeb.LlenarCombo(Me.ddlTipoPersonaEmpresa, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtAsesor)
        HelperWeb.ComboAddItemTodos(Me.ddlTipoPersonaEmpresa)
    End Sub

    Private Sub LlenarComboAsesores()
        Dim oBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAsesor_AreaGestion_TipoExpediente.Listar(-1, Me.ddlTipoExpediente.SelectedValue, -1)

        HelperWeb.LlenarCombo(Me.ddlAsesor, Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString(), Enumeradores.colAsesor.asesc_vNombreAsesor.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
    End Sub

    Private Sub LlenarComboRelevancia()
        Dim oTablaTablas As New BeTablaTablas
        Dim dt As DataTable = oTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Relevancia, -1, "")
        HelperWeb.LlenarCombo(Me.ddlRelevancia, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlRelevancia)
    End Sub

    Private Sub LLenarComboEstado()
        Dim oTablaTablas As New BeTablaTablas
        Dim dt As DataTable = oTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente, -1, "")
        HelperWeb.LlenarCombo(Me.ddlEstado, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlEstado)
    End Sub

    Private Sub LlenarComboPretension()
        Dim oBeAreaGestion_TipoExpediente_Pretension As New BeAreaGestion_TipoExpediente_Pretension
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_Pretension.Listar_Detalle(Me.ddlTipoExpediente.SelectedValue, "", ConstantesWeb.ValorConstanteUno)
        HelperWeb.LlenarCombo(Me.ddlPretension, Enumeradores.colAreaGestion_TipoExpediente_Pretension.agtpc_iIdAreaGestion_TipoExpediente_Pretension.ToString(), Enumeradores.colAreaGestion_TipoExpediente_Pretension.vPretension.toString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlPretension)
    End Sub

    Private Sub LlenarComboMes()
        Dim oTablaTablas As New BeTablaTablas
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMes)
        HelperWeb.ComboAddItemTodos(Me.ddlMes)
    End Sub

    Private Sub LlenarComboAnio()
        Dim oTablaTablas As New BeTablaTablas
        Dim AnioInicio As Integer = Date.Today.Year - 5
        Dim NumAnios As Integer = 15
        HelperWeb.LlenarComboWebAnosPeriodo(AnioInicio, NumAnios, Me.ddlanio)
    End Sub

    Private Sub LlenarComboTipoLitigante()
        Dim oBeAreaGestion_TipoExpediente_Litigante As New BeAreaGestion_TipoExpediente_Litigante
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_Litigante.Listar(Me.ddlTipoExpediente.SelectedValue)
        HelperWeb.LlenarCombo(Me.ddlTipoLitigante, Enumeradores.colAreaGestion_TipoExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlTipoLitigante)
    End Sub

    Private Sub LlenarComboFormaFinalizacion()
        Dim oBeAreaGestion_TipoExpediente_FormaFinalizacion As New BeAreaGestion_TipoExpediente_FormaFinalizacion
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_FormaFinalizacion.Listar(Me.ddlTipoExpediente.SelectedValue)
        HelperWeb.LlenarCombo(Me.ddlFormaFinalizacion, Enumeradores.colAreagestion_Tipoexpediente_Formafinalizacion.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlFormaFinalizacion)
    End Sub

    Private Sub LlenarComboViaProcedimental()
        Dim oBeAreaGestion_TipoExpediente_ViaProcedimental As New BeAreaGestion_TipoExpediente_ViaProcedimental
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_ViaProcedimental.Listar(Me.ddlTipoExpediente.SelectedValue)
        HelperWeb.LlenarCombo(Me.ddlViaProcedimental, Enumeradores.colAreaGestion_TipoExpediente_ViaProcedimental.agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlViaProcedimental)
    End Sub

    Private Sub LlenarComboInstancia()
        Dim oBeAreaGestion_TipoExpediente_Instancia As New BeAreaGestion_TipoExpediente_Instancia
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_Instancia.Listar(Me.ddlTipoExpediente.SelectedValue)
        HelperWeb.LlenarCombo(Me.ddlInstancia, Enumeradores.colAreaGestion_TipoExpediente_Instancia.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlInstancia)
    End Sub

    Private Sub LimpiarControles()
        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno

        Me.ddlEntidadAdministrativa.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlTipoPersonaEmpresa.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlTipoLitigante.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlAsesor.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlRelevancia.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlEstado.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlEstadoAcumulado.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlAsunto.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlMes.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlanio.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlPretension.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlFormaFinalizacion.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlViaProcedimental.SelectedValue = ConstantesWeb.ValorTodos
        Me.ddlInstancia.SelectedValue = ConstantesWeb.ValorTodos
        Me.txtNumeroJuzgado.Text = ""
        Me.txtNumeroExpediente.Text = ""
        Me.txtNumeroResolucion.Text = ""
        Me.txtNombre.Text = ""
        Me.txtNumeroSiniestro.Text = ""
        Me.txtUltimoActoProcesal.Text = ""
        Me.calFechaInicioEncargo.Clear()
        Me.calFechaFinEncargo.Clear()
        Me.CalFechaInicioNotificacion.Clear()
        Me.CalFechaFinNotificacion.Clear()
        Me.CalEstadoAFecha.Clear()
        Me.CalFechaActo.Clear()
        Me.CalFechaInicioSiniestro.Clear()
        Me.CalFechaFinSiniestro.Clear()
        Me.gvConsultaExpedientes.DataSource = Nothing
        Me.gvConsultaExpedientes.DataBind()
        Me.lblTotalRegistros.Visible = False
        Me.listLocalidad.Items.Clear()
        If Me.gvFormaFinalizacion.Rows.Count = 0 Then Me.btnEliminarFomaFinalizacion.Enabled = False
    End Sub

    Private Sub CargarControles()
        Me.lblFechaNotificacionDenuncia.Text = "Fecha de Notificacion :"
        Me.lblAsunto.Text = "Asunto :"
        Me.lblPretension.Text = "Pretension :"
        Me.LlenarComboEntidadAdministrativa()
        Me.LlenarComboTipoPersonaEmpresa()
        Me.LlenarComboTipoLitigante()
        Me.LlenarComboAsesores()
        Me.LlenarComboRelevancia()
        Me.LLenarComboEstado()
        Me.LlenarComboMes()
        Me.LlenarComboAnio()
        Me.LlenarComboPretension()
        Me.LlenarComboFormaFinalizacion()
        Me.LlenarComboViaProcedimental()
        Me.LlenarComboInstancia()
        If Me.gvFormaFinalizacion.Rows.Count = 0 Then Me.btnEliminarFomaFinalizacion.Enabled = False
        'Me.LlenarComboCambioDeEstado()
    End Sub

    Private Sub OcultarFilasEnAdministrativo()
        'Ocultando
        Me.trFechaEncargo.Visible = False
        Me.trViaProcedimental.Visible = False
        Me.trUltActoProcesal.Visible = False
        Me.trInstancia.Visible = False
        Me.trEstadoAcum.Visible = False
        Me.lblNumJuzgado.Visible = False
        Me.txtNumeroJuzgado.Visible = False
        Me.trFormaFinalizacion.Visible = False
        Me.trNroSiniestro.Visible = False
        Me.trFechaSiniestro.Visible = False

        'Mostrando
        Me.trFormaFinalizacion.Visible = True
    End Sub

    Private Sub OcultarFilasEnPenal()
        'Ocultando
        Me.trFormaFinalizacion.Visible = False
        Me.trPretension.Visible = False
        Me.trEntidadAdministrativa.visible = False
        Me.trNroSiniestro.Visible = False
        Me.trFechaSiniestro.Visible = False
        Me.trUltActoProcesal.Visible = False
        Me.trInstancia.Visible = False
        Me.lblNumJuzgado.Visible = False
        Me.txtNumeroJuzgado.Visible = False

        'Mostrando
        Me.lblFechaNotificacionDenuncia.Text = "Fecha de Denuncia:"
        Me.lblPretension.Text = "Delito :"
    End Sub

    Private Sub OcultarFilasEnCivilConciliacion()
        'Ocultando
        Me.trFormaFinalizacion.Visible = False
        Me.trNroSiniestro.Visible = False
        Me.trFechaSiniestro.Visible = False

        'Mostrando
        Me.trFechaEncargo.Visible = True
        Me.trViaProcedimental.Visible = True
        Me.lblNumJuzgado.Visible = True
        Me.txtNumeroJuzgado.Visible = True
    End Sub

    Private Sub OcultarFilasEnCivil()
        'Ocultando
        Me.trFormaFinalizacion.Visible = False

        'Mostrando
        Me.trFechaEncargo.Visible = True
        Me.trViaProcedimental.Visible = True
        Me.trNroSiniestro.Visible = True
        Me.trFechaSiniestro.Visible = True
        Me.lblNumJuzgado.Visible = True
        Me.txtNumeroJuzgado.Visible = True        
    End Sub

    Private Sub OcultarFilasEnCivilArbitral()
        'Ocultando
        Me.trFechaEncargo.Visible = False
        Me.trFormaFinalizacion.Visible = False
        Me.trEntidadAdministrativa.Visible = False
        Me.trUltActoProcesal.Visible = False
        Me.trInstancia.Visible = False
        Me.trNroSiniestro.Visible = False
        Me.trFechaSiniestro.Visible = False
        Me.trEstadoAcum.Visible = False

        'Mostrando
        Me.trViaProcedimental.Visible = True        
        Me.lblNumJuzgado.Visible = True
        Me.txtNumeroJuzgado.Visible = True
    End Sub

    Private Sub OcultarFilasEnLaboral()
        'Ocultando
        Me.trViaProcedimental.Visible = False
        Me.trFormaFinalizacion.Visible = False
        Me.trNroSiniestro.Visible = False
        Me.trFechaSiniestro.Visible = False

        'Mostrando
        Me.trFechaEncargo.Visible = True
        Me.trEntidadAdministrativa.Visible = True
        Me.trUltActoProcesal.Visible = True
        Me.trInstancia.Visible = True
        Me.trEstadoAcum.Visible = True
        Me.lblNumJuzgado.Visible = True
        Me.txtNumeroJuzgado.Visible = True
    End Sub

    Private Sub OcultarFilasEnCivilDanosPlanta()
        'Ocultando
        Me.trFormaFinalizacion.Visible = False
        Me.trEstadoAcum.Visible = False
        Me.lblNumJuzgado.Visible = False
        Me.txtNumeroJuzgado.Visible = False

        'Mostrando
        Me.trViaProcedimental.Visible = True
        Me.trNroSiniestro.Visible = True
        Me.trFechaSiniestro.Visible = True
        Me.trFechaEncargo.Visible = True
        Me.trEntidadAdministrativa.Visible = True
        Me.trUltActoProcesal.Visible = True
        Me.trInstancia.Visible = True
        Me.lblNumJuzgado.Visible = True
        Me.txtNumeroJuzgado.Visible = True

        Me.lblAsunto.Text = "Tipo Siniestro :"
    End Sub

    Private Sub MostrarOcultarFilasPorTipoExpediente()
        Dim TipoExpediente As Integer = Me.ddlTipoExpediente.SelectedValue
        Me.CargarControles()
        Select Case TipoExpediente
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_CIVIL)
                Me.OcultarFilasEnCivil()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL)
                Me.OcultarFilasEnCivilDanosPlanta()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL)
                Me.OcultarFilasEnCivilDanosPlanta()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_CONCILIACION)
                Me.OcultarFilasEnCivilConciliacion()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_ARBITRAJE)
                Me.OcultarFilasEnCivilArbitral()

            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO)
                Me.OcultarFilasEnAdministrativo()                
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_COACTIVO)
                Me.OcultarFilasEnAdministrativo()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_CIVIL_CONTENCIOSO)
                Me.OcultarFilasEnCivil()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_PENAL_EXPEDIENTE_PENAL)
                Me.OcultarFilasEnPenal()

            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_ADMINISTRATIVO)
                Me.OcultarFilasEnAdministrativo()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_CONTENCIOSO)
                Me.OcultarFilasEnCivil()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_AMPARO)
                Me.OcultarFilasEnCivil()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_LABORAL)
                Me.OcultarFilasEnLaboral()

            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_ADMINISTRATIVO)
                Me.OcultarFilasEnAdministrativo()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_CIVIL_CONTENCIOSO)
                Me.OcultarFilasEnCivil()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_DE_ARBITRAJE)
                Me.OcultarFilasEnCivilArbitral()
        End Select
    End Sub

    Private Sub CrearColumnas(ByRef dt As DataTable, ByVal sNombreDatatable As String, ByVal iZona As Integer)
        If iZona = ConstantesWeb.ValorConstanteUno Then 'Zona Forma Finalizacion            
            dtFormaFinalizacion = New DataTable(sNombreDatatable)

            dt.Columns.Add(Enumeradores.colAreagestion_Tipoexpediente_Formafinalizacion.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.ToString())
            dt.Columns.Add(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())

        End If
    End Sub

    Private Sub AgregarFormaFinalizacionEnGrilla()
        Dim IdFormaFinalizacion As Integer = Me.ddlFormaFinalizacion.SelectedValue
        Dim txtFormaFinalizacion As String = Me.ddlFormaFinalizacion.SelectedItem.Text

        If (dtFormaFinalizacion Is Nothing) Then
            Me.CrearColumnas(dtFormaFinalizacion, "dtFormaFinalizacion", ConstantesWeb.ValorConstanteUno)
        End If

        Dim NuevaFila As DataRow
        NuevaFila = dtFormaFinalizacion.NewRow()
        NuevaFila(Enumeradores.colAreagestion_Tipoexpediente_Formafinalizacion.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.ToString()) = IdFormaFinalizacion
        NuevaFila(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()) = txtFormaFinalizacion

        dtFormaFinalizacion.Rows.Add(NuevaFila)

        Me.gvFormaFinalizacion.DataSource = dtFormaFinalizacion
        Me.gvFormaFinalizacion.DataBind()
    End Sub

    Private Sub EliminarFormaFinalizacion()
        Dim FilaUbicada As DataRow() = dtFormaFinalizacion.Select(Enumeradores.colAreagestion_Tipoexpediente_Formafinalizacion.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.ToString() & "='" & Me.hCodigoAreaGestion_TipoExpediente_FormaFinalizacion.Value.ToString() & "'")
        FilaUbicada(0).Delete()
        Me.gvFormaFinalizacion.DataSource = dtFormaFinalizacion
        Me.gvFormaFinalizacion.DataBind()
    End Sub

    Private Sub LlenarJScript()
        Me.btnEliminarFomaFinalizacion.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigoAreaGestion_TipoExpediente_FormaFinalizacion.ID))
        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "../webForm/frmSeleccionLocalidad.aspx", Me.btnActualizarLista, ConstantesWeb.ModoPagina.Nuevo)
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 380, 170, 80, 300, False, False)
        Me.btnAgregarLocalidad.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
    End Sub

    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBoton(Me.btnActualizarLista)
    End Sub

    Private Function ListarConsultaExpediente() As DataTable
        Dim dt As DataTable
        Dim oBeConsultasGenerales As New BeConsultasGenerales
        Dim oExpediente As New ExpedienteBE
        oExpediente.Agtec_iIdAreaGestion_TipoExpediente = Me.ddlTipoExpediente.SelectedValue
        oExpediente.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Types.ConvertNullInt32(Me.ddlEntidadAdministrativa.SelectedValue)
        oExpediente.Expec_vNumeroExpediente = Me.txtNumeroExpediente.Text
        oExpediente.Aatec_iIdAsunto_AreaGestion_TipoExpediente = Me.ddlAsunto.SelectedValue
        If Me.ddlTipoExpediente.SelectedValue <> Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL) And Me.ddlTipoExpediente.SelectedValue <> Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL) Then
            'Otros expedientes
            oExpediente.Expec_dFechaSiniestro = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
            If Me.calFechaInicioEncargo.SelectedValue.HasValue Then
                oExpediente.Expec_dFechaSiniestro = Types.ConvertNullDateTime(Me.calFechaInicioEncargo.SelectedValue.Value)
            End If
            oExpediente.Expec_dFechaSiniestroFin = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
            If Me.calFechaFinEncargo.SelectedValue.HasValue Then
                oExpediente.Expec_dFechaSiniestroFin = Types.ConvertNullDateTime(Me.calFechaFinEncargo.SelectedValue.Value)
            End If

            oExpediente.Expec_dFechaNotificacion = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
            If Me.CalFechaInicioNotificacion.SelectedValue.HasValue Then
                oExpediente.Expec_dFechaNotificacion = Types.ConvertNullDateTime(Me.CalFechaInicioNotificacion.SelectedValue.Value)
            End If
            oExpediente.Expec_dFechaNotificacionFin = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
            If Me.CalFechaFinNotificacion.SelectedValue.HasValue Then
                oExpediente.Expec_dFechaNotificacionFin = Types.ConvertNullDateTime(Me.CalFechaFinNotificacion.SelectedValue.Value)
            End If
        Else
            'Daños a la planta
            oExpediente.Expec_dFechaSiniestro = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
            If Me.CalFechaInicioSiniestro.SelectedValue.HasValue Then
                oExpediente.Expec_dFechaSiniestro = Types.ConvertNullDateTime(Me.CalFechaInicioSiniestro.SelectedValue)
            End If
            oExpediente.Expec_dFechaSiniestroFin = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
            If Me.CalFechaFinSiniestro.SelectedValue.HasValue Then
                oExpediente.Expec_dFechaSiniestroFin = Types.ConvertNullDateTime(Me.CalFechaFinSiniestro.SelectedValue)
            End If

            oExpediente.Expec_dFechaNotificacion = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
            If Me.calFechaInicioEncargo.SelectedValue.HasValue Then
                oExpediente.Expec_dFechaNotificacion = Types.ConvertNullDateTime(Me.calFechaInicioEncargo.SelectedValue)
            End If

            oExpediente.Expec_dFechaNotificacionFin = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
            If Me.calFechaFinEncargo.SelectedValue.HasValue Then
                oExpediente.Expec_dFechaNotificacionFin = Types.ConvertNullDateTime(Me.calFechaFinEncargo.SelectedValue)
            End If
        End If

        Dim ubig As String = ""
        Dim elemento As ListItemCollection = Me.listLocalidad.Items
        For Each elem As ListItem In elemento
            ubig = ubig + elem.Value
            ubig = ubig + "@"
        Next
        If ubig.Length > 0 Then ubig = ubig.Substring(0, ubig.Length - 1)

        Dim CodigoFormaFinalizacion As String = ""
        If Not (dtFormaFinalizacion Is Nothing) Then
            For Each FilaDt As DataRow In dtFormaFinalizacion.Rows
                CodigoFormaFinalizacion = CodigoFormaFinalizacion + FilaDt.Item(0).ToString()
                CodigoFormaFinalizacion = CodigoFormaFinalizacion + "@"
            Next
        End If
        If CodigoFormaFinalizacion.Length > 0 Then CodigoFormaFinalizacion = CodigoFormaFinalizacion.Substring(0, CodigoFormaFinalizacion.Length - 1)

        oExpediente.Tablc_iIdTablaCodigoRelevancia = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Relevancia)
        oExpediente.Tablc_iIdCodigoRelevancia = Types.ConvertNullInt32(Me.ddlRelevancia.SelectedValue)
        oExpediente.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental = Types.ConvertNullInt32(Me.ddlViaProcedimental.SelectedValue)
        oExpediente.Tablc_iIdTablaCodigoEstadoExpediente = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente)
        oExpediente.Tablc_iIdCodigoEstadoExpediente = Me.ddlEstado.SelectedValue
        oExpediente.Expec_vNumeroSiniestro = Me.txtNumeroSiniestro.Text

        Dim CambioEstadoAFecha As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
        If Me.CalEstadoAFecha.SelectedValue.HasValue Then
            CambioEstadoAFecha = Me.CalEstadoAFecha.SelectedValue.Value
        End If

        Dim UltimoActoProcesal As String = Me.txtUltimoActoProcesal.Text
        Dim FechaUltimoActoProcesal As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
        If Me.CalFechaActo.SelectedValue.HasValue Then
            FechaUltimoActoProcesal = Me.CalFechaActo.SelectedValue.Value
        End If

        Dim Pretension As Integer = Me.ddlPretension.SelectedValue
        Dim Instancia As Integer = Me.ddlInstancia.SelectedValue
        Dim Asesor As Integer = Me.ddlAsesor.SelectedValue
        Dim NombreLitigante As String = Me.txtNombre.Text
        Dim TipoPersonaEmpresa As Integer = Me.ddlTipoPersonaEmpresa.SelectedValue
        Dim TipoLitigante As Integer = Me.ddlTipoLitigante.SelectedValue
        Dim NumeroJuzgado As String = Me.txtNumeroJuzgado.Text

        'Va Oculto : Historial de Cambio de estado
        Dim CambioEstado As Integer = 1 'Me.ddlCambioEstado.SelectedValue
        Dim CambioEstadoMes As Integer = Me.ddlMes.SelectedValue
        Dim CambioEstadoAnio As Integer = Me.ddlanio.SelectedValue

        'Va Oculto : Estado Acumulado
        Dim EstadoAcumulado As Integer = 1 'Me.ddlEstadoAcumulado.SelectedValue

        dt = oBeConsultasGenerales.ListarConsultaExpediente(oExpediente, ubig, CodigoFormaFinalizacion, CambioEstadoAFecha, UltimoActoProcesal, FechaUltimoActoProcesal, Pretension, Instancia, Asesor, NombreLitigante, TipoPersonaEmpresa, TipoLitigante, CambioEstado, CambioEstadoMes, CambioEstadoAnio, EstadoAcumulado, NumeroJuzgado)
        Return dt
    End Function

    Private Sub LlenarGrillaConsultaExpediente(ByVal IndicePagina As Integer)
        Try
            Dim dt As DataTable = Me.ListarConsultaExpediente
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                Me.gvConsultaExpedientes.DataSource = dt
                IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvConsultaExpedientes.PageSize, IndicePagina)
                Me.gvConsultaExpedientes.PageIndex = IndicePagina
                Me.lblTotalRegistros.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                Me.VisualizarControlesEgresos(True)
                Me.gvConsultaExpedientes.DataBind()
            Else
                Me.gvConsultaExpedientes.DataSource = Nothing
                Me.lblResultado.Text = GRILLAVACIA
                Me.VisualizarControlesEgresos(False)
                Me.gvConsultaExpedientes.DataBind()
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub VisualizarControlesEgresos(ByVal blnEsVisible As Boolean)
        Me.lblResultado.Visible = Not blnEsVisible
        Me.lblTotalRegistros.Visible = blnEsVisible
    End Sub

    Private Sub OcultaArbitraje()
        Me.gvConsultaExpedientes.Columns(3).Visible = False
        Me.gvConsultaExpedientes.Columns(6).Visible = False
        Me.gvConsultaExpedientes.Columns(10).Visible = False
        Me.gvConsultaExpedientes.Columns(11).Visible = False
        Me.gvConsultaExpedientes.Columns(12).Visible = False
        Me.gvConsultaExpedientes.Columns(13).Visible = False
    End Sub

    Private Sub OcultarDanosPlanta()
        Me.gvConsultaExpedientes.Columns(10).Visible = False
        Me.gvConsultaExpedientes.Columns(11).Visible = False
        Me.gvConsultaExpedientes.Columns(12).Visible = False
        Me.gvConsultaExpedientes.Columns(13).Visible = False
    End Sub

    Private Sub OcultaPenal()
        Me.gvConsultaExpedientes.Columns(3).Visible = False
        Me.gvConsultaExpedientes.Columns(10).Visible = False
        Me.gvConsultaExpedientes.Columns(11).Visible = False
        Me.gvConsultaExpedientes.Columns(12).Visible = False
        Me.gvConsultaExpedientes.Columns(13).Visible = False
    End Sub

    Private Sub OcultarColumnasGrilla(ByVal TipoExpediente As Integer)
        Me.gvConsultaExpedientes.Columns(3).Visible = True
        Me.gvConsultaExpedientes.Columns(6).Visible = True
        Me.gvConsultaExpedientes.Columns(10).Visible = True
        Me.gvConsultaExpedientes.Columns(11).Visible = True
        Me.gvConsultaExpedientes.Columns(12).Visible = True
        Me.gvConsultaExpedientes.Columns(13).Visible = True
        Select Case TipoExpediente
            Case 2, 3
                'Daños planta  Extra / Jud
                Me.OcultarDanosPlanta()
            Case 5
                'Arbitraje
                Me.OcultaArbitraje()
            Case 13
                'Penal
                Me.OcultaPenal()
            Case 16
                'EXPEDIENTE DE ARBITRAJE
                Me.OcultaArbitraje()
        End Select

    End Sub

#End Region

#Region "Métodos de Formulario"

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.LLenarComboTipoExpediente()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.LlenarComboAsunto()
            Me.MostrarOcultarFilasPorTipoExpediente()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End Try
    End Sub

    Protected Sub btnConsultar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConsultar.Click
        Try
            If Me.ValidarFiltros Then
                Me.hGrillaIndicePagina.Value = "0"
                Me.LlenarGrillaConsultaExpediente(Convert.ToInt32(Me.hGrillaIndicePagina.Value))
                Me.OcultarColumnasGrilla(Me.ddlTipoExpediente.SelectedItem.Value)
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End Try
    End Sub

    Protected Sub btnAgregarFormaFinalizacion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAgregarFormaFinalizacion.Click
        If Me.ddlFormaFinalizacion.SelectedValue <> -1 Then
            Me.AgregarFormaFinalizacionEnGrilla()
            If Me.gvFormaFinalizacion.Rows.Count > 0 Then
                Me.btnEliminarFomaFinalizacion.Enabled = True
            Else
                Me.btnEliminarFomaFinalizacion.Enabled = False
            End If
        End If
    End Sub

    Protected Sub gvFormaFinalizacion_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvFormaFinalizacion.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)

            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvFormaFinalizacion, e)

            Dim IdAreaGestion_TipoExpediente_FormaFinalizacion As Integer = Convert.ToInt32(dr(Enumeradores.colAreagestion_Tipoexpediente_Formafinalizacion.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoAreaGestion_TipoExpediente_FormaFinalizacion.ClientID, IdAreaGestion_TipoExpediente_FormaFinalizacion.ToString())

            strJs += HelperWeb.AsignarDatoControlHtml(Me.hCodigoAreaGestion_TipoExpediente_FormaFinalizacion.ClientID, IdAreaGestion_TipoExpediente_FormaFinalizacion.ToString())

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub btnEliminarFomaFinalizacion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminarFomaFinalizacion.Click
        If Me.hCodigoAreaGestion_TipoExpediente_FormaFinalizacion.Value.Length > 0 Then
            Me.EliminarFormaFinalizacion()
            If Me.gvFormaFinalizacion.Rows.Count = 0 Then Me.btnEliminarFomaFinalizacion.Enabled = False
            Me.hCodigoAreaGestion_TipoExpediente_FormaFinalizacion.Value = ""
        Else
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End If
    End Sub

    Protected Sub btnAgregarLocalidad_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAgregarLocalidad.Click

    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.LimpiarControles()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End Try
    End Sub

    Protected Sub btnEliminarLocalidad_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminarLocalidad.Click
        If ((Me.listLocalidad.Items.Count > 0) AndAlso (Me.listLocalidad.SelectedIndex > -1)) Then
            Me.listLocalidad.Items.RemoveAt(Me.listLocalidad.SelectedIndex)
        End If
    End Sub

    Protected Sub btnActualizarLista_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarLista.Click
        Dim retorno As Integer = HelperWeb.AddItemListBoxSeleccionarLocalidad(Me.listLocalidad)
        If (retorno < 0) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.RegistrarJScript()
        Try
            If Not (Me.IsPostBack) Then
                Me.CargarFormulario()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub gvConsultaExpedientes_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvConsultaExpedientes.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvConsultaExpedientes, e)

            Dim IdExpediente As Integer = Convert.ToString(dr(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
            Dim NumExpediente As String = Convert.ToString(dr(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()))
            Dim link As HyperLink = CType(e.Row.FindControl("LinkVerExpediente"), HyperLink)
            link.Text = Convert.ToString(dr(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()))
            Dim url As String = HelperWeb.ObtenerUrlEnBaseTipoExpediente(Me.ddlTipoExpediente.SelectedValue)
            url = HelperWeb.FormarParametrosUrl(url, IdExpediente, Me.ddlTipoExpediente.SelectedValue, NumExpediente)
            link.NavigateUrl = url
            link.Target = "_Blank"
        End If
    End Sub

    Protected Sub gvConsultaExpedientes_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvConsultaExpedientes.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaConsultaExpediente(Convert.ToInt32(Me.hGrillaIndicePagina.Value))
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

#End Region

#Region "Métodos públicos"

    Public Sub CargarFormulario()
        Try
            Me.LlenarMensajeValidadores()
            Me.LlenarJScript()
            Me.CargarPrincipal()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region


End Class
