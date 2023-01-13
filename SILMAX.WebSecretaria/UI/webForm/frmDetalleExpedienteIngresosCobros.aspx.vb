Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleExpedienteIngresosCobros   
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
        Me.LlenarComboDocumentoPagos()
        Me.LlenarComboTiposMonedas()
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

        Me.rfvDocumentoPago.ErrorMessage = "Seleccione el Documento de Pago"
        Me.rfvDocumentoPago.ToolTip = "Seleccione el Documento de Pago"

        Me.rfvFechaPago.ErrorMessage = "Ingrese la Fecha de Pago"
        Me.rfvFechaPago.ToolTip = "Ingrese la Fecha de Pago"
        Me.rfvFechaPago.InitialValue = ConstantesWeb.VACIO

        Me.rfvFechaVencimiento.ErrorMessage = "Ingrese la Fecha de Vencimiento"
        Me.rfvFechaVencimiento.ToolTip = "Ingrese la Fecha de Vencimiento"
        Me.rfvFechaVencimiento.InitialValue = ConstantesWeb.VACIO

        Me.rfvMoneda.ErrorMessage = "Seleccione la Moneda"
        Me.rfvMoneda.ToolTip = "Seleccione la Moneda"
        Me.rfvMoneda.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

        Me.rfvMontoPago.ErrorMessage = "Ingrese el Monto de Pago"
        Me.rfvMontoPago.ToolTip = "Ingrese el Monto de Pago"
        Me.rfvMontoPago.InitialValue = ConstantesWeb.VACIO

        Me.rfvNroDocumentoPago.ErrorMessage = "Ingrese el Nro de Documento de Pago"
        Me.rfvNroDocumentoPago.ToolTip = "Ingrese el Nro de Documento de Pago"
        Me.rfvNroDocumentoPago.InitialValue = ConstantesWeb.VACIO

        Me.rfvNumeroAbono.ErrorMessage = "Ingrese el Nro de Abono"
        Me.rfvNumeroAbono.ToolTip = "Ingrese el Nro de Abono"
        Me.rfvNumeroAbono.InitialValue = ConstantesWeb.VACIO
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

        Dim oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros As Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE
        'LINEAS COMENTADO POR FALLA DE LA CLASE
        'Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros As BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros
        Dim oBeAsunto_AreaGestion_TipoExpediente As BeAsunto_AreaGestion_TipoExpediente

        Dim ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso As Integer = Convert.ToInt32(Me.IdEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso())

        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = New Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE

        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_nMontoPago = Convert.ToDecimal(Me.nbMontoPago.Text.Trim)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_dFechaVencimiento = Me.calFechaVencimiento.Text.Trim
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_dFechaPago = Types.ConvertNullDateTime(Me.calFechaPago.Text.Trim)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Tablc_iIdCodigoDocumentoPago = Convert.ToInt32(Me.ddlDocumentoPago.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_vNumeroDocumento = Me.txtnrodocumentopago.Text.Trim
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ticac_iIdTipoCambio = Convert.ToInt32(Me.ddlTipoCambio.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_vNumeroAbono = Convert.ToString(Me.txNumeroAbono.Text.Trim)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession()

        'oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = New BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros
        oBeAsunto_AreaGestion_TipoExpediente = New BeAsunto_AreaGestion_TipoExpediente

        Dim retorno As Integer = 0
        'retorno = oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros)
        retorno = oBeAsunto_AreaGestion_TipoExpediente.Insertar1(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros)

        If (retorno > 0) Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If

    End Sub

    Public Sub Eliminar() Implements IPaginaMantenimiento.Eliminar

    End Sub

    Public Sub Modificar() Implements IPaginaMantenimiento.Modificar
        Dim oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros As Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE
        'LINEAS COMENTADO POR FALLA DE LA CLASE
        'Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros As BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros
        Dim oBeAsunto_AreaGestion_TipoExpediente As BeAsunto_AreaGestion_TipoExpediente

        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = New Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE

        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = Convert.ToInt32(Me.IdEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso())
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = Convert.ToInt32(Me.IdEttcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros()) 'hCodigo.Value)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_nMontoPago = Convert.ToDecimal(Me.nbMontoPago.Text.Trim)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_dFechaVencimiento = Me.calFechaVencimiento.Text.Trim
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_dFechaPago = Types.ConvertNullDateTime(Me.calFechaPago.Text.Trim)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Tablc_iIdCodigoDocumentoPago = Convert.ToInt32(Me.ddlDocumentoPago.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_vNumeroDocumento = Me.txtnrodocumentopago.Text.Trim
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ticac_iIdTipoCambio = Convert.ToInt32(Me.ddlTipoCambio.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_vNumeroAbono = Convert.ToString(Me.txNumeroAbono.Text.Trim)
        oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Ettcc_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession()

        'oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = New BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros
        oBeAsunto_AreaGestion_TipoExpediente = New BeAsunto_AreaGestion_TipoExpediente

        Dim retorno As Integer = 0
        'retorno = oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros)
        retorno = oBeAsunto_AreaGestion_TipoExpediente.Modificar1(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros)

        If retorno > 0 Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If
    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar
        Me.LlenarControlesFormulario()
    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo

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

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
        If (Me.nbMontoPago.Text.ToString.Trim.Length = 0) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvMontoPago.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.calFechaPago.Text.ToString.Trim().Length = 0) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvFechaPago.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.calFechaVencimiento.Text.ToString.Trim().Length = 0) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvFechaVencimiento.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.ddlDocumentoPago.SelectedValue = -1) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvDocumentoPago.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.txtnrodocumentopago.Text.ToString.Trim.Length = 0) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvNroDocumentoPago.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.ddlMoneda.SelectedValue = -1) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvMoneda.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If (Me.txNumeroAbono.Text.ToString.Trim.Length = 0) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvNumeroAbono.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        Return True
    End Function

#End Region

#Region "Metodos Privados"


    Private Function LlenarControlesFormulario() As Integer
        Try
            Dim oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE As New Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE
            Dim ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros As Integer = Convert.ToInt32(Me.IdEttcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros())
            Dim Fecha As Date = Convert.ToDateTime(Me.dtFechaRegistro())

            'LINEAS COMENTADO POR FALLA DE LA CLASE
            'Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros As New BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros
            Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente

            'oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE = oBeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Detalle(ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros)
            oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE = oBeAsunto_AreaGestion_TipoExpediente.Detalle1(ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros)

            If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE Is Nothing) Then
                'Tipo Ingreso

                If oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_nMontoPago Then
                    Me.nbMontoPago.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_nMontoPago.ToString()
                End If

                Me.calFechaPago.Text = Convert.ToDateTime(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_dFechaPago).Date
                Me.calFechaVencimiento.Text = Convert.ToDateTime(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_dFechaVencimiento).Date

                Me.ddlDocumentoPago.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Tablc_iIdCodigoDocumentoPago.ToString()

                Me.txtnrodocumentopago.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_vNumeroDocumento.ToString()

                If oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Tablc_iIdCodigoMoneda Then
                    Me.ddlMoneda.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Tablc_iIdCodigoMoneda.ToString()
                End If

                Me.LlenarComboMontoTipoCambioDetalle(Fecha)
                If oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ticac_iIdTipoCambio Then
                    Me.ddlTipoCambio.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ticac_iIdTipoCambio.ToString()
                End If

                Me.txNumeroAbono.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE.Ettcc_vNumeroAbono.ToString()

                Return 1
            End If
            Return 0
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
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

    Protected Sub ddlMoneda_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMoneda.SelectedIndexChanged
        Me.LlenarComboMontoTipoCambioDetalle()
    End Sub

    Public Sub LlenarComboDocumentoPagos()
        HelperWeb.LlenarComboTablaTablas(Me.ddlDocumentoPago, Enumeradores.Cabecera_Tabla_Tablas.Documento_Pago)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDocumentoPago)
    End Sub

    Public Sub LlenarComboTiposMonedas()
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlMoneda)
    End Sub

    Public Sub LlenarComboMontoTipoCambioDetalle()
        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim iIdCodigoMoneda As Integer = Me.ddlMoneda.SelectedValue
        Me.ddlTipoCambio.Items.Clear()
        dt = oBeTipoCambio.Listar(iIdCodigoMoneda)
        If Not dt Is Nothing Then
            Me.ddlTipoCambio.DataSource = dt
            Me.ddlTipoCambio.DataValueField = Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString()
            Me.ddlTipoCambio.DataTextField = Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString()
            Me.ddlTipoCambio.DataBind()
        End If
    End Sub

    Private Sub LlenarComboMontoTipoCambioDetalle(ByVal Fecha As Date)
        Me.ddlTipoCambio.Items.Clear()
        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim iIdCodigoMoneda As Integer = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        Dim dtFecha As Date = Fecha
        Dim intEstadoTipoCambio As Integer = Convert.ToInt32(ConstantesWeb.ValorConstanteUno.ToString())

        dt = oBeTipoCambio.Listar(dtFecha, intEstadoTipoCambio, iIdCodigoMoneda)
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            HelperWeb.LlenarCombo(Me.ddlTipoCambio, Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString(), Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString(), dt)
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeAlertaTipoCambio.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If

    End Sub

    Private Sub LimpiarControles()
        Me.nbMontoPago.Text = ConstantesWeb.VACIO
        Me.calFechaPago.Text = ConstantesWeb.VACIO
        Me.calFechaVencimiento.Text = ConstantesWeb.VACIO
        Me.ddlDocumentoPago.DataSource = Nothing
        Me.txtnrodocumentopago.Text = ConstantesWeb.VACIO
        Me.ddlMoneda.DataSource = Nothing
        Me.ddlTipoCambio.Items.Clear()
        Me.txNumeroAbono.Text = ConstantesWeb.VACIO
    End Sub

#End Region

#Region "Funciones Recuperan Parametros"

    Private Function IdEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.ToString())
        Return Id
    End Function

    Private Function IdEttcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ToString())
        Return Id
    End Function

    Private Function dtFechaRegistro() As Date
        Dim Id As Date = Convert.ToDateTime(Me.Page.Request.Params(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.ettcc_dFechaRegistra.ToString())).Date
        Return Id
    End Function

#End Region

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

End Class