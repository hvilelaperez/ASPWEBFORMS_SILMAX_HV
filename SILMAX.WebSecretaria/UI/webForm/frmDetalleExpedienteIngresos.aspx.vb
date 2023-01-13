

Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleExpedienteIngresos
    Inherits WebPaginaBasePopup
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Constantes"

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
        Me.LlenarComboTipoDocumentoPago()
        Me.LlenarComboMoneda()
        Me.LlenarComboMontoTipoCambioDetalle(Date.Today)
        Me.LlenarComboTipoIngreso()
    End Sub

    Private Sub LlenarComboTipoIngreso()
        Dim dt As DataTable
        Dim oBeAreaGestion_TipoExpediente_TipoIngreso As New BeAreaGestion_TipoExpediente_TipoIngreso
        dt = oBeAreaGestion_TipoExpediente_TipoIngreso.Listar(Convert.ToInt32(IdAreaGestionTipoExpediente()))
        HelperWeb.LlenarCombo(Me.ddlTiposIngreso, Enumeradores.colAreaGestion_TipoExpediente_TipoIngreso.attic_iIdAreaGestion_TipoExpediente_TipoIngreso.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTiposIngreso)
    End Sub

    Private Sub LlenarComboMontoTipoCambioDetalle(ByVal Fecha As Date)
        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim iIdCodigoMoneda As Integer = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        Dim dtFecha As Date = Fecha
        Dim intEstadoTipoCambio As Integer = Convert.ToInt32(ConstantesWeb.ValorConstanteUno.ToString())
        dt = oBeTipoCambio.Listar(dtFecha, intEstadoTipoCambio, iIdCodigoMoneda)
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            HelperWeb.LlenarCombo(Me.ddlMontoTipoCambio, Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString(), Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString(), dt)
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeAlertaTipoCambio.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Private Sub LlenarComboTipoDocumentoPago()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoDocumentoPago, Enumeradores.Cabecera_Tabla_Tablas.Documento_Pago)
        HelperWeb.ComboAddItemSeleccionar(ddlTipoDocumentoPago)
    End Sub

    Private Sub LlenarComboMoneda()
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
    End Sub

    Protected Sub ddlMoneda_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMoneda.SelectedIndexChanged
        Me.LlenarComboMontoTipoCambioDetalle(Date.Today)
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
        '*********************************
        '*********************************
        Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " window.close(); return false;")
        'Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " ActualizarFormulario();")

        Me.rfvMontoIngreso.ErrorMessage = "Ingrese monto ingreso"
        Me.rfvMontoIngreso.ToolTip = "Ingrese monto ingreso"
        Me.rfvMontoIngreso.InitialValue = ConstantesWeb.VACIO.ToString()

        Me.rfvNroDocumentoPago.ErrorMessage = "Ingrese Nro. documento pago"
        Me.rfvNroDocumentoPago.ToolTip = "Ingrese Nro. documento pago"
        Me.rfvNroDocumentoPago.InitialValue = ConstantesWeb.VACIO.ToString()

        Me.rfvTipoDocumentoPago.ErrorMessage = "Seleccionar tipo documento pago"
        Me.rfvTipoDocumentoPago.ToolTip = "Seleccionar tipo documento pago"
        Me.rfvTipoDocumentoPago.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

        Me.rfvFechaIngreso.ErrorMessage = "Ingrese la fecha de ingreso"
        Me.rfvFechaIngreso.ToolTip = "Ingrese la fecha de ingreso"
        Me.rfvFechaIngreso.InitialValue = ConstantesWeb.VACIO.ToString()

        Me.rfvTipoIngreso.ErrorMessage = "Seleccionar tipo ingreso"
        Me.rfvTipoIngreso.ToolTip = "Seleccionar tipo ingreso"
        Me.rfvTipoIngreso.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        'Dim strNombreMetodoActualizar As String = Convert.ToString(Me.Page.Request.Params("BtnfuncionControl")) '"ActulizarSeccionListadoSeguimientoExpediente"
        'Dim JsActua As String = "function " + strNombreMetodoActualizar + "()" + ConstantesWeb.SaltoLinea
        'JsActua += "{" + ConstantesWeb.SaltoLinea
        'JsActua += "  window.opener." + strNombreMetodoActualizar + "();" + ConstantesWeb.SaltoLinea
        'JsActua += "  alert('Los datos se grabaron con Exito');" + ConstantesWeb.SaltoLinea
        'JsActua += "  window.close();" + ConstantesWeb.SaltoLinea
        'JsActua += "}" + ConstantesWeb.SaltoLinea
        'HelperWeb.RegistrarJavaScriptEnHead(Me.Page, strNombreMetodoActualizar, JsActua)

        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page)

    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar

        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso As BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso
        Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE As Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE
        Dim iIdExpediente As Integer = Convert.ToInt32(IdExpediente())
        Dim idCodigoAreaGestion As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente())

        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE = New Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Attic_iIdAreaGestion_TipoExpediente_TipoIngreso = Me.ddlTiposIngreso.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Tablc_iIdCodigoDocumentoPago = Convert.ToInt32(Me.ddlTipoDocumentoPago.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_vNumeroDocumento = Me.txtNroDocumentoPago.Text.Trim
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_nMontoIngreso = Convert.ToDecimal(Me.nbMontoIngreso.Text.Trim)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ticac_iIdTipoCambio = Convert.ToInt32(Me.ddlMontoTipoCambio.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaIngreso = Convert.ToDateTime(Me.calFechaIngreso.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaConsignacion = Types.ConvertNullDateTime(Me.calFechaConsignacion.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaEndose = Types.ConvertNullDateTime(Me.calFechaEndose.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaRecojoCertificado = Types.ConvertNullDateTime(Me.calFechaRecojoCertificado.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaDeposito = Types.ConvertNullDateTime(Me.calFechaDeposito.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = Types.ConvertNullInt32(ConstantesWeb.ValorConstanteMenosUno.ToString())
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Expec_iIdExpediente = iIdExpediente
        oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = New BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso
        Dim retorno As Integer = 0
        retorno = oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Insertar(oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE)
        If (retorno > 0) Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If

    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar
        Me.LlenarControlesFormulario()
    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo
        Me.OcultarFilas(IdAreaGestionTipoExpediente())
    End Sub

    Public Sub CargarModoPagina() Implements IPaginaMantenimiento.CargarModoPagina
        Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
        Select Case ModoPagina
            Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                Me.CargarModoNuevo()
            Case ConstantesWeb.ModoPagina.Modificar.ToString()
                Me.CargarModoModificar()
            Case ConstantesWeb.ModoPagina.Consultar.ToString()
                Me.CargarModoConsulta()
        End Select
    End Sub

    Public Sub Eliminar() Implements IPaginaMantenimiento.Eliminar

    End Sub

    Public Sub Modificar() Implements IPaginaMantenimiento.Modificar
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso As BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso
        Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE As Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE
        'Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        'Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.hCodigoAreaGestion.Value)

        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE = New Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = Convert.ToInt32(IdExpedienteIngreso())
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Attic_iIdAreaGestion_TipoExpediente_TipoIngreso = Convert.ToInt32(Me.ddlTiposIngreso.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Tablc_iIdCodigoDocumentoPago = Convert.ToInt32(Me.ddlTipoDocumentoPago.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_vNumeroDocumento = Me.txtNroDocumentoPago.Text.Trim
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_nMontoIngreso = Convert.ToDecimal(Me.nbMontoIngreso.Text.Trim)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ticac_iIdTipoCambio = Convert.ToInt32(Me.ddlMontoTipoCambio.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaIngreso = Convert.ToDateTime(Me.calFechaIngreso.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaConsignacion = Types.ConvertNullDateTime(Me.calFechaConsignacion.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaEndose = Types.ConvertNullDateTime(Me.calFechaEndose.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaRecojoCertificado = Types.ConvertNullDateTime(Me.calFechaRecojoCertificado.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaDeposito = Types.ConvertNullDateTime(Me.calFechaDeposito.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_iIdUsuarioModifica = HelperWeb.CuIdUsuarioInicioSession
        oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = New BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso

        Dim retorno As Integer = 0
        retorno = oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Modificar(oEntExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE)

        If retorno > 0 Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If
    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
    
        If (Me.nbMontoIngreso.Text.Trim.Length = 0) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvMontoIngreso.ErrorMessage)
            Return False
        End If
        If (Me.txtNroDocumentoPago.Text.Trim().Length = 0) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvNroDocumentoPago.ErrorMessage)
            Return False
        End If
        If (Me.ddlTipoDocumentoPago.SelectedValue = -1) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvTipoDocumentoPago.ErrorMessage)
            Return False
        End If
        If (Me.calFechaIngreso.Text.Trim().Length = 0) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvFechaIngreso.ErrorMessage)
            Return False
        End If
        If (Me.ddlTiposIngreso.Text.Trim().Length = 0) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvTipoIngreso.ErrorMessage)
            Return False
        End If
        Return True
    End Function

#End Region

#Region "Metodos Privados"


    Private Function LlenarControlesFormulario() As Integer
        Me.OcultarFilas(IdAreaGestionTipoExpediente())
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso As New BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso
        Dim iIdEAAGTETI As Integer = Convert.ToInt32(IdExpedienteIngreso())
        Dim oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE As Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE
        Dim dtFecha As Date
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE = oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Detalle(iIdEAAGTETI)
        If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE Is Nothing) Then
            dtFecha = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaRegistra
            Me.txtNroDocumentoPago.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_vNumeroDocumento
            Me.ddlTiposIngreso.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Attic_iIdAreaGestion_TipoExpediente_TipoIngreso
            Me.ddlTipoDocumentoPago.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Tablc_iIdCodigoDocumentoPago
            Me.ddlMoneda.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Tablc_iIdCodigoMoneda
            Me.LlenarComboMontoTipoCambioDetalle(dtFecha)
            Me.ddlMontoTipoCambio.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ticac_iIdTipoCambio
            Me.nbMontoIngreso.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_nMontoIngreso
            Me.calFechaIngreso.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaIngreso

            If oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaRecojoCertificado.HasValue Then
                Me.calFechaRecojoCertificado.Text = Convert.ToDateTime(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaRecojoCertificado).Date
            End If
            If oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaEndose.HasValue Then
                Me.calFechaEndose.Text = Convert.ToDateTime(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaEndose).Date
            End If
            If oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaDeposito.HasValue Then
                Me.calFechaDeposito.Text = Convert.ToDateTime(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaDeposito)
            End If
            If oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaConsignacion.HasValue Then
                Me.calFechaConsignacion.Text = Convert.ToDateTime(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE.Ettic_dFechaConsignacion)
            End If
            Return 1
        End If

        Return 0

    End Function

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
                Me.CargarModoPagina()
                ' Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub btnGrabar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGrabar.Click
        Try
            If Me.IsValid Then
                If Me.ValidarCampos() Then
                    Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
                    Select Case ModoPagina
                        Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                            Me.Agregar()
                        Case ConstantesWeb.ModoPagina.Modificar.ToString()
                            Me.Modificar()
                    End Select
                End If
            End If

        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    
#Region "Funciones Recuperan Parametros"

    Private Function IdExpedienteIngreso() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ToString())
        Return Id
    End Function

    Private Function IdExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString())
        Return Id
    End Function

    Private Function IdAreaGestionTipoExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString())
        Return Id
    End Function

#End Region

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

#End Region

    Private Sub OcultarFilas(ByVal IdAreaGestionTipoExpediente As Integer)
        Select Case IdAreaGestionTipoExpediente
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_CIVIL
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_ARBITRAJE
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_CONCILIACION
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL
                Me.filaEndose.Visible = False
                Me.filaDeposito.Visible = False
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_CIVIL_CONTENCIOSO
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_COACTIVO
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_ADMINISTRATIVO
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_AMPARO
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_CONTENCIOSO
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_LABORAL
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_PENAL_EXPEDIENTE_PENAL
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_ADMINISTRATIVO
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_CIVIL_CONTENCIOSO
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_DE_ARBITRAJE
                Me.filaEndose.Visible = True
                Me.filaDeposito.Visible = True
        End Select
    End Sub

End Class
