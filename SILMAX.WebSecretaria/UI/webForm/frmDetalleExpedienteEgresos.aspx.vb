Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleExpedienteEgresos
    Inherits WebPaginaBase
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Constantes"
    Private dtFechaTipoCambio As Date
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
        'Me.LlenarComboModalidadEgreso()
        Me.LlenarComboTipoEgreso(Me.IdModalidadEgreso())
        Me.LlenarComboViaPago()
        Me.LlenarComboDocumentoPago()
        Me.LlenarComboEstadoPago()

        'COMBOS ADICIONADOS
        Me.LlenarComboUIT()
        Me.LlenarComboFormaPago()
        Me.LlenarComboEntidadDependencia()
        Me.LlenarComboGrupo()
    End Sub

    Private Sub LlenarComboUIT()
        Dim iIdTablaCodigo As Integer = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.UIT)
        Dim oBeTablaTablas As New BeTablaTablas
        Dim dt As DataTable = oBeTablaTablas.ListarTablaTablas(iIdTablaCodigo, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.VACIO.ToString())
        Me.ddlUIT.Items.Clear()
        If (Not dt Is Nothing) Then
            Dim dw As DataView
            dw = dt.DefaultView
            dw.RowFilter = Enumeradores.colTabla_Tablas.tablc_iEstado.ToString() + ConstantesWeb.SignoIGUAL + ConstantesWeb.ValorConstanteUno.ToString()
            Me.ddlUIT.DataSource = dw
            Me.ddlUIT.DataValueField = Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString()
            Me.ddlUIT.DataTextField = Enumeradores.colTabla_Tablas.tablc_nValor1.ToString()
        End If
        Me.ddlUIT.DataBind()
        HelperWeb.ComboAddItemSeleccionar(Me.ddlUIT)
    End Sub

    Private Sub LlenarComboFormaPago()
        Dim iIdTablaCodigo As Integer = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Forma_Pago)
        HelperWeb.LlenarComboTablaTablas(Me.ddlFormaPago, iIdTablaCodigo)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlFormaPago)
    End Sub

    Private Sub LlenarComboEntidadDependencia()
        Dim oBeEntidadDependencia_AreaGestion_TipoExpediente As New BeEntidadDependencia_AreaGestion_TipoExpediente
        Dim dt As New DataTable
        Dim piIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.IdAreaGestionTipoExpediente())
        dt = oBeEntidadDependencia_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, piIdAreaGestionTipoExpediente, ConstantesWeb.ValorConstanteMenosUno)
        HelperWeb.LlenarCombo(Me.ddlEntidadDependencia, Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString(), Enumeradores.colEntidadDependencia.entic_vNombreEntidadDependencia.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlFormaPago)
    End Sub

    Private Sub LlenarComboGrupo()
        Dim oBeAreaGestion_TipoExpediente_GrupoEgreso As New BeAreaGestion_TipoExpediente_GrupoEgreso
        Dim dt As New DataTable
        Dim piIdAreaGestionTipoExpediente As Integer = Me.IdAreaGestionTipoExpediente()
        dt = oBeAreaGestion_TipoExpediente_GrupoEgreso.Listar(piIdAreaGestionTipoExpediente)
        HelperWeb.LlenarCombo(Me.ddlGrupo, Enumeradores.ColAreaGestion_TipoExpdiente_GrupoEgreso.atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlGrupo)

        HelperWeb.ComboAddItemSeleccionar(Me.ddlCuadroTasa)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlConcepto)
    End Sub

    Protected Sub ddlGrupo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlGrupo.SelectedIndexChanged
        Dim piIdAreaGestion_TipoExpediente_GrupoEgreso As Integer = Convert.ToInt32(Me.ddlGrupo.SelectedValue)
        Me.LlenarComboCuadroTasa(piIdAreaGestion_TipoExpediente_GrupoEgreso)

        Me.ddlConcepto.Items.Clear()
        HelperWeb.ComboAddItemSeleccionar(Me.ddlConcepto)
    End Sub

    Protected Sub ddlCuadroTasa_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCuadroTasa.SelectedIndexChanged
        Dim piIdAreaGestion_TipoExpediente_GrupoEgreso_Concepto As Integer = Convert.ToInt32(Me.ddlCuadroTasa.SelectedValue)
        Me.LlenarComboConcepto(piIdAreaGestion_TipoExpediente_GrupoEgreso_Concepto)
    End Sub

    Private Sub LlenarComboCuadroTasa(ByVal piIdAreaGestion_TipoExpediente_GrupoEgreso As Integer)
        Dim oBeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa As New BeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa
        Dim dt As New DataTable
        dt = oBeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa.Listar(piIdAreaGestion_TipoExpediente_GrupoEgreso)
        HelperWeb.LlenarCombo(Me.ddlCuadroTasa, Enumeradores.ColAreaGestion_TipoExpdiente_GrupoEgreso_CuadroTasa.atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlCuadroTasa)
    End Sub

    Private Sub LlenarComboConcepto(ByVal piIdAreaGestion_TipoExpediente_GrupoEgreso_Concepto As Integer)
        Dim oBeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto As New BeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto
        Dim dt As New DataTable
        dt = oBeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto.Listar(piIdAreaGestion_TipoExpediente_GrupoEgreso_Concepto)
        HelperWeb.LlenarCombo(Me.ddlConcepto, Enumeradores.ColAreaGestion_TipoExpdiente_GrupoEgreso_CuadroTasa_Concepto.agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlConcepto)
    End Sub

    Private Sub LlenarComboViaPago()
        HelperWeb.LlenarComboTablaTablas(Me.ddlViaPago, Enumeradores.Cabecera_Tabla_Tablas.Via_Pago)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlViaPago)
    End Sub

    Private Sub LlenarComboDocumentoPago()
        HelperWeb.LlenarComboTablaTablas(Me.ddlDocumentoPago, Enumeradores.Cabecera_Tabla_Tablas.Documento_Pago)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDocumentoPago)

    End Sub
    Private Sub LlenarComboEstadoPago()
        Me.ddlEstadoPago.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstadoPago, Enumeradores.Cabecera_Tabla_Tablas.Estado_Pago)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEstadoPago)
    End Sub
    Private Sub LlenarComboTipoDocumentoPago()
        HelperWeb.LlenarComboTablaTablas(Me.ddlDocumentoPago, Enumeradores.Cabecera_Tabla_Tablas.Documento_Pago)
        HelperWeb.ComboAddItemSeleccionar(ddlDocumentoPago)
    End Sub

    Private Sub LlenarComboTipoEgreso(ByVal piIdModalidadEgreso As Integer)
        Dim dt As New DataTable
        Dim oBeAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As New BeAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
        Dim piIdAreaGestion_TipoExpediente_ModalidadEgreso As Integer = piIdModalidadEgreso
        dt = oBeAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Listar(piIdAreaGestion_TipoExpediente_ModalidadEgreso)
        HelperWeb.LlenarCombo(Me.ddlTipoEgreso, Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoEgreso)
    End Sub

    Private Sub LlenarComboMontoTipoCambioDetalle(ByVal Fecha As Date)
        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim iIdCodigoMoneda As Integer = Convert.ToInt32(Me.ddlTipoMoneda.SelectedValue)
        Dim dtFecha As Date = Fecha
        Dim intEstadoTipoCambio As Integer = Convert.ToInt32(ConstantesWeb.ValorConstanteUno.ToString())
        dt = oBeTipoCambio.Listar(dtFecha, intEstadoTipoCambio, iIdCodigoMoneda)
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            HelperWeb.LlenarCombo(Me.ddlMontoTipoCambio, Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString(), Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString(), dt)
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeAlertaTipoCambio.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Private Sub LlenarComboMoneda()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
    End Sub

    Protected Sub ddlMoneda_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoMoneda.SelectedIndexChanged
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

        Me.rfvTipoEgreso.ErrorMessage = "Seleccionar Tipo Egreso"
        Me.rfvTipoEgreso.ToolTip = "Seleccionar Tipo Egreso"
        Me.rfvTipoEgreso.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

        Me.rfvViaPago.ErrorMessage = "Seleccionar Via Pago"
        Me.rfvViaPago.ToolTip = "Seleccionar Via Pago"
        Me.rfvViaPago.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

        Me.rfvDocumentoPago.ErrorMessage = "Ingresar documento de pago"
        Me.rfvDocumentoPago.ToolTip = "Ingresar documento de pago"
        Me.rfvDocumentoPago.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

        Me.rfvNroDocumento.ErrorMessage = "Ingresar Nro. Documento"
        Me.rfvNroDocumento.ToolTip = "Ingresar Nro. Documento"
        Me.rfvNroDocumento.InitialValue = ConstantesWeb.VACIO.ToString

        Me.rfvEstadoPago.ErrorMessage = "Seleccionar el Estado de Pago"
        Me.rfvEstadoPago.ToolTip = "Seleccionar el Estado de Pago"
        Me.rfvEstadoPago.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString

        'Me.rfvChequeEmitido.ErrorMessage = "Ingresar cheque emitido"
        'Me.rfvChequeEmitido.ToolTip = "Ingresar cheque emitido"
        'Me.rfvObservacionesEgreso.InitialValue = ConstantesWeb.VACIO.ToString

        Me.rfvObservacionesEgreso.ErrorMessage = "Ingresar las observaciones"
        Me.rfvObservacionesEgreso.ToolTip = "Ingresar las observaciones"
        Me.rfvObservacionesEgreso.InitialValue = ConstantesWeb.VACIO.ToString

        Me.rfvMontoEgreso.ErrorMessage = "Ingresar el monto"
        Me.rfvMontoEgreso.ToolTip = "Ingresar el monto"
        Me.rfvMontoEgreso.InitialValue = ConstantesWeb.VACIO.ToString

        Me.rfvPorcentaje.ErrorMessage = "Ingrese el porcentaje"
        Me.rfvPorcentaje.ToolTip = "Ingrese el porcentaje"
        Me.rfvPorcentaje.InitialValue = ConstantesWeb.VACIO

        Me.rfvFormaPago.ErrorMessage = "Seleccione la forma de pago"
        Me.rfvFormaPago.ToolTip = "Seleccione la forma de pago"
        Me.rfvFormaPago.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvEntidadDependencia.ErrorMessage = "Seleccione la entidad"
        Me.rfvEntidadDependencia.ToolTip = "Seleccione la entidad"
        Me.rfvEntidadDependencia.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvGrupo.ErrorMessage = "Seleccione el grupo"
        Me.rfvGrupo.ToolTip = "Seleccione el grupo"
        Me.rfvGrupo.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvCuadroTasa.ErrorMessage = "Seleccione el Cuadro - Tasa"
        Me.rfvCuadroTasa.ToolTip = "Seleccione el Cuadro - Tasa"
        Me.rfvCuadroTasa.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvConcepto.ErrorMessage = "Seleccione el Concepto"
        Me.rfvConcepto.ToolTip = "Seleccione el Concepto"
        Me.rfvConcepto.ErrorMessage = ConstantesWeb.ValorConstanteMenosUno.ToString()
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar

        Dim oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As BeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
        Dim oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE
        Dim piIdExpediente As Integer = Me.IdExpediente()
        Dim piIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente)
        Dim iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As Integer = Convert.ToInt32(Me.ddlTipoEgreso.SelectedValue)

        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = New Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE

        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Expec_iIdExpediente = piIdExpediente
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoViaPago = Types.ConvertNullInt32(Me.ddlViaPago.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoDocumentoPago = Types.ConvertNullInt32(Me.ddlDocumentoPago.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vNumeroDocumento = Types.ConvertNullString(Me.txtNroDocumento.Text.Trim)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nMontoEgreso = Types.ConvertNullDecimal(Me.nbMontoEgreso.Text.Trim())
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoMoneda = Types.ConvertNullInt32(Me.ddlTipoMoneda.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoEstadoPago = Convert.ToInt32(Me.ddlEstadoPago.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaLiquidacionPago = Types.ConvertNullDateTime(Me.calFechaLiquidacionPago.Text)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Ticac_iIdTipoCambio = Convert.ToInt32(Me.ddlMontoTipoCambio.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vChequeEmitidoA = Types.ConvertNullString(Me.txtChequeEmitido.Text.Trim)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaChequeEmitido = Types.ConvertNullDateTime(Me.calFechaChequeEmitido.Text)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vObservacionEgreso = Types.ConvertNullString(Me.txtObservacionesEgreso.Text.Trim)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_iIdUsuarioRegistra = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())

        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoUIT = Types.ConvertNullInt32(Enumeradores.Cabecera_Tabla_Tablas.UIT)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoUIT = Types.ConvertNullInt32(Me.ddlUIT.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nPorcentajeUIT = Types.ConvertNullDecimal(Me.nbPorcentaje.Text)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaEgreso = Types.ConvertNullDateTime(Me.calFechaEgreso.Text)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoFormaPago = Types.ConvertNullInt32(Enumeradores.Cabecera_Tabla_Tablas.Forma_Pago)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoFormaPago = Types.ConvertNullInt32(Me.ddlFormaPago.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Types.ConvertNullInt32(Me.ddlEntidadDependencia.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso = Types.ConvertNullInt32(Me.ddlGrupo.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa = Types.ConvertNullInt32(Me.ddlCuadroTasa.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto = Types.ConvertNullInt32(Me.ddlConcepto.SelectedValue)

        oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = New BeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso

        Dim lintResult As Integer = 0
        lintResult = oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Insertar(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso)
        If lintResult > 0 Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If
    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar
        Me.LlenarControlesFormulario()
    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo
        Me.calFechaEgreso.Text = Date.Today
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
        Dim oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As BeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
        Dim oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE
        'Dim iIdEAGTEMETE As Integer = Convert.ToInt32(Me.hiIdEAGTEMETE.Value)
        Dim piIdEAGTEMETE As Integer = Me.IdExpedienteEgreso()
        Dim piIdExpediente As Integer = Me.IdExpediente()
        Dim idAreasGestionTipoExpediente As Integer = Convert.ToInt32(Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente)

        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = New Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = Convert.ToInt32(piIdEAGTEMETE)
        'oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = Convert.ToInt32(Me.ddlModalidadEgreso.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Expec_iIdExpediente = Convert.ToInt32(IdExpediente)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = Convert.ToInt32(Me.ddlTipoEgreso.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoViaPago = Types.ConvertNullInt32(Me.ddlViaPago.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoDocumentoPago = Types.ConvertNullInt32(Me.ddlDocumentoPago.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vNumeroDocumento = Types.ConvertNullString(Me.txtNroDocumento.Text.Trim)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nMontoEgreso = Types.ConvertNullDecimal(Me.nbMontoEgreso.Text.Trim)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlTipoMoneda.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoEstadoPago = Convert.ToInt32(Me.ddlEstadoPago.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaLiquidacionPago = Types.ConvertNullDateTime(Me.calFechaLiquidacionPago.Text)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Ticac_iIdTipoCambio = Convert.ToInt32(Me.ddlMontoTipoCambio.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vChequeEmitidoA = Types.ConvertNullString(Me.txtChequeEmitido.Text.Trim)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaChequeEmitido = Types.ConvertNullDateTime(Me.calFechaChequeEmitido.Text)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vObservacionEgreso = Me.txtObservacionesEgreso.Text.Trim
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_iIdUsuarioModifica = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())

        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoUIT = Types.ConvertNullInt32(Enumeradores.Cabecera_Tabla_Tablas.UIT)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoUIT = Types.ConvertNullInt32(Me.ddlUIT.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nPorcentajeUIT = Types.ConvertNullDecimal(Me.nbPorcentaje.Text)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaEgreso = Types.ConvertNullDateTime(Me.calFechaEgreso.Text)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdTablaCodigoFormaPago = Types.ConvertNullInt32(Enumeradores.Cabecera_Tabla_Tablas.Forma_Pago)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoFormaPago = Types.ConvertNullInt32(Me.ddlFormaPago.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Types.ConvertNullInt32(Me.ddlEntidadDependencia.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso = Types.ConvertNullInt32(Me.ddlGrupo.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa = Types.ConvertNullInt32(Me.ddlCuadroTasa.SelectedValue)
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto = Types.ConvertNullInt32(Me.ddlConcepto.SelectedValue)

        oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = New BeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso

        Dim lintResult As Integer = 0
        lintResult = oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Modificar(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso)

        If lintResult > 0 Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If
    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos

        If (Me.ddlTipoEgreso.SelectedIndex = -1) Then
            HelperWeb.JsMensajeAlert(Me.rfvTipoEgreso.ErrorMessage)
            Return False
        End If

        'If (Me.ddlViaPago.SelectedValue = -1) Then
        '    HelperWeb.JsMensajeAlert(Me.rfvViaPago.ErrorMessage)
        '    Return False
        'End If

        'If (Me.ddlDocumentoPago.SelectedValue = -1) Then
        '    HelperWeb.JsMensajeAlert(Me.rfvDocumentoPago.ErrorMessage)
        '    Return False
        'End If

        If (Me.ddlEstadoPago.SelectedValue = -1) Then
            HelperWeb.JsMensajeAlert(Me.rfvEstadoPago.ErrorMessage)
            Return False
        End If

        If (Me.txtObservacionesEgreso.Text.Trim().Length = 0) Then
            HelperWeb.JsMensajeAlert(Me.rfvObservacionesEgreso.ErrorMessage)
            Return False
        End If

        'If (Me.txtChequeEmitido.Text.Trim().Length = 0) Then
        '    HelperWeb.JsMensajeAlert(Me.rfvChequeEmitido.ErrorMessage)
        '    Return False
        'End If

        'If (Me.txtNroDocumento.Text.Trim().Length = 0) Then
        '    HelperWeb.JsMensajeAlert(Me.rfvNroDocumento.ErrorMessage)
        '    Return False
        'End If

        If (Me.nbMontoEgreso.Text.Trim().Length = 0) Then
            HelperWeb.JsMensajeAlert(Me.rfvMontoEgreso.ErrorMessage)
            Return False
        End If


        Return True
    End Function

#End Region

#Region "Metodos Privados"

    Private Function LlenarControlesFormulario() As Integer
        Dim oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As New BeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
        Dim oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso As Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE
        Dim piIdEAGTEMETE As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.ToString())
        oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = oBeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Detalle(piIdEAGTEMETE)
        If Not (oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso Is Nothing) Then
            dtFechaTipoCambio = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaRegistra.Date
            Me.ddlViaPago.SelectedValue = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoViaPago.ToString()
            Me.ddlDocumentoPago.SelectedValue = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoDocumentoPago.ToString()
            Me.txtNroDocumento.Text = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vNumeroDocumento.ToString()
            Me.nbMontoEgreso.Text = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nMontoEgreso.ToString()
            Me.ddlTipoMoneda.SelectedValue = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoMoneda.ToString()
            Me.LlenarComboMontoTipoCambioDetalle(dtFechaTipoCambio)
            Me.ddlMontoTipoCambio.SelectedValue = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Ticac_iIdTipoCambio.ToString()
            Me.txtChequeEmitido.Text = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vChequeEmitidoA.ToString()
            Me.calFechaChequeEmitido.Text = Convert.ToDateTime(Types.ConvertNullDateTime(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaChequeEmitido)).Date
            Me.txtObservacionesEgreso.Text = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_vObservacionEgreso.ToString()
            Me.calFechaLiquidacionPago.Text = Convert.ToDateTime(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaLiquidacionPago).Date
            Me.ddlEstadoPago.SelectedValue = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoEstadoPago.ToString()
            Me.ddlTipoEgreso.SelectedValue = oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.ToString()
            If oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoUIT.HasValue Then
                HelperWeb.SeleccionarItemComboWeb(Me.ddlUIT, Convert.ToString(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoUIT))
            End If
            If oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nPorcentajeUIT.HasValue Then
                Me.nbPorcentaje.Text = Convert.ToString(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_nPorcentajeUIT)
            End If
            If oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaEgreso.HasValue Then
                Me.calFechaEgreso.Text = Convert.ToDateTime(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eamec_dFechaEgreso).Date
            End If
            If oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoFormaPago.HasValue Then
                HelperWeb.SeleccionarItemComboWeb(Me.ddlFormaPago, Convert.ToString(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Tablc_iIdCodigoFormaPago))
            End If
            If oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.HasValue Then
                HelperWeb.SeleccionarItemComboWeb(Me.ddlEntidadDependencia, Convert.ToString(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente))
            End If
            If oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso.HasValue Then
                HelperWeb.SeleccionarItemComboWeb(Me.ddlGrupo, Convert.ToString(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso))
                Me.LlenarComboCuadroTasa(Convert.ToInt32(Me.ddlGrupo.SelectedValue))
                If oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa.HasValue Then
                    HelperWeb.SeleccionarItemComboWeb(Me.ddlCuadroTasa, Convert.ToString(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa))
                    Me.LlenarComboConcepto(Convert.ToInt32(Me.ddlCuadroTasa.SelectedValue))
                    If oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto.HasValue Then
                        HelperWeb.SeleccionarItemComboWeb(Me.ddlConcepto, Convert.ToString(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto))
                    End If
                End If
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
                If Me.vModalidadEgreso() = ConstantesWeb.ME_PagoVentanillaUnica Then
                    Me.filaViaPago.Visible = True
                Else
                    Me.filaViaPago.Visible = False
                End If
                Me.HistorialWebRestablecerPagina()
                Me.CargarModoPagina()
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

    Private Function IdExpedienteEgreso() As Integer
        Dim Id As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.ToString()))
        Return Id
    End Function

    Private Function IdExpediente() As Integer
        Dim Id As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
        Return Id
    End Function

    Private Function IdAreaGestionTipoExpediente() As Integer
        Dim Id As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()))
        Return Id
    End Function

    Private Function IdModalidadEgreso() As Integer
        Dim Id As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso.atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso.ToString()))
        Return Id
    End Function

    Private Function vModalidadEgreso() As String
        Dim vText As String = Convert.ToString(Me.Page.Request.Params("vModalidadEgreso"))
        Return vText
    End Function

#End Region

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

#End Region

    Private Sub OcultarFilas(ByVal bool As Boolean)
        Me.filaChequeEmitidoA.Visible = bool
        Me.filaCuadroConcepto.Visible = bool
        Me.filaDocumentoNumero.Visible = bool
        Me.filaEntidad.Visible = bool
        Me.filaGrupo.Visible = bool

        Me.filaUITPorcentaje.Visible = bool
        If Me.filaViaPago.Visible = True Then
            Me.filaViaPago.Visible = True
            If (Me.ddlViaPago.SelectedItem.Text).Replace(ConstantesWeb.ESPACIO, ConstantesWeb.SignoGUIONBAJO) = ConstantesWeb.VP_FondoFijo Then
                Me.filaFormaPago.Visible = True
            Else
                Me.filaFormaPago.Visible = bool
            End If
        Else
            Me.filaViaPago.Visible = bool
            Me.filaFormaPago.Visible = bool
        End If
    End Sub


    Private Sub MostrarCamposTipoEgreso(ByVal pvModalidadEgreso As String, _
                                ByVal pvValorTipoEgreso As String, _
                                    ByVal piIdAreaGestionTipoExpediente As Integer)
        Me.OcultarFilas(False)
        If pvModalidadEgreso = ConstantesWeb.ME_EntregasRendirCuenta Then
            If pvValorTipoEgreso = ConstantesWeb.TipoEgreso.TASAS.ToString() Then
                If piIdAreaGestionTipoExpediente = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO) _
                   Or piIdAreaGestionTipoExpediente = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_ADMINISTRATIVO) _
                   Or piIdAreaGestionTipoExpediente = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_ADMINISTRATIVO) Then
                    Me.filaChequeEmitidoA.Visible = True
                    'Me.filaCuadroConcepto.Visible = True
                    Me.filaDocumentoNumero.Visible = True
                    Me.filaEntidad.Visible = True
                    'Me.filaGrupo.Visible = True
                    'Me.filaFormaPago.Visible = True
                    Me.filaUITPorcentaje.Visible = True
                    'Me.filaViaPago.Visible = True
                ElseIf piIdAreaGestionTipoExpediente = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_ARBITRAJE) _
                Or piIdAreaGestionTipoExpediente = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_DE_ARBITRAJE) Then
                    Me.filaChequeEmitidoA.Visible = True
                    'Me.filaCuadroConcepto.Visible = True
                    Me.filaDocumentoNumero.Visible = True
                    'Me.filaEntidad.Visible = True
                    'Me.filaGrupo.Visible = True
                    'Me.filaFormaPago.Visible = True
                    Me.filaUITPorcentaje.Visible = True
                    'Me.filaViaPago.Visible = True
                Else
                    Me.filaChequeEmitidoA.Visible = True
                    Me.filaCuadroConcepto.Visible = True
                    Me.filaDocumentoNumero.Visible = True
                    'Me.filaEntidad.Visible = True
                    Me.filaGrupo.Visible = True
                    'Me.filaFormaPago.Visible = True
                    Me.filaUITPorcentaje.Visible = True
                    'Me.filaViaPago.Visible = True
                End If
            End If
        ElseIf pvModalidadEgreso = ConstantesWeb.ME_PagoVentanillaUnica Then
            If piIdAreaGestionTipoExpediente = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO) _
                               Or piIdAreaGestionTipoExpediente = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_ADMINISTRATIVO) _
                               Or piIdAreaGestionTipoExpediente = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_ADMINISTRATIVO) Then
                Me.filaChequeEmitidoA.Visible = True
                'Me.filaCuadroConcepto.Visible = True
                Me.filaDocumentoNumero.Visible = True
                Me.filaEntidad.Visible = True
                'Me.filaGrupo.Visible = True
                'Me.filaFormaPago.Visible = True
                Me.filaUITPorcentaje.Visible = True
                'Me.filaViaPago.Visible = True
            ElseIf piIdAreaGestionTipoExpediente = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_ARBITRAJE) _
            Or piIdAreaGestionTipoExpediente = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_DE_ARBITRAJE) Then
                Me.filaChequeEmitidoA.Visible = True
                'Me.filaCuadroConcepto.Visible = True
                Me.filaDocumentoNumero.Visible = True
                'Me.filaEntidad.Visible = True
                'Me.filaGrupo.Visible = True
                'Me.filaFormaPago.Visible = True
                Me.filaUITPorcentaje.Visible = True
                'Me.filaViaPago.Visible = True
            Else
                Me.filaChequeEmitidoA.Visible = True
                Me.filaCuadroConcepto.Visible = True
                Me.filaDocumentoNumero.Visible = True
                'Me.filaEntidad.Visible = True
                Me.filaGrupo.Visible = True
                'Me.filaFormaPago.Visible = True
                Me.filaUITPorcentaje.Visible = True
                'Me.filaViaPago.Visible = True
            End If
        End If

    End Sub

    Protected Sub ddlTipoEgreso_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoEgreso.SelectedIndexChanged
        If ddlTipoEgreso.SelectedIndex > 0 Then
            Dim pvValorTipoEgreso As String = Convert.ToString(Me.ddlTipoEgreso.SelectedItem.Text)
            Dim piIdAreaGestionTipoExpediente As Integer = Me.IdAreaGestionTipoExpediente()

            Me.MostrarCamposTipoEgreso(Me.vModalidadEgreso(), pvValorTipoEgreso.Replace(ConstantesWeb.ESPACIO, ConstantesWeb.SignoGUIONBAJO), piIdAreaGestionTipoExpediente)

        End If
    End Sub

    Protected Sub ddlViaPago_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlViaPago.SelectedIndexChanged
        If Me.ddlViaPago.SelectedIndex > 0 Then
            Dim vViaPago As String = Me.ddlViaPago.SelectedItem.Text
            If vViaPago.Replace(ConstantesWeb.ESPACIO, ConstantesWeb.SignoGUIONBAJO) = ConstantesWeb.VP_FondoFijo Then
                Me.filaFormaPago.Visible = True
            Else
                Me.filaFormaPago.Visible = False
            End If
        End If
    End Sub


End Class
