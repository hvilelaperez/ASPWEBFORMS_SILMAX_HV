Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleExpedienteHonorariosEspeciales
    Inherits WebPaginaBasePopup
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Constantes"
    'Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()
    Private Shared ModoPaginaProcesoFraccionamiento As String = ConstantesWeb.VACIO.ToString()
    Private Shared oBEPublic As New System.Collections.Generic.List(Of Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE)

    Private oHonorarioBE As New System.Collections.Generic.List(Of Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE)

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
        Me.LlenarComboAsesor()
        Me.LlenarComboHonorarioEspecial()
        Me.LlenarComboModalidadPago()
        Me.LlenarComboMoneda()
        Me.LlenarComboMontoTipoCambioDetalle()
        Me.LlenarTipoDocumento()
        Me.LlenarEstadoPago()
        Me.LlenarComboMonedaFraccionamiento()
        Me.LlenarComboMontoTipoCambioDetalleFraccionamiento()
        Me.LlenarComboAprobador()
    End Sub


    Public Sub LlenarComboAprobador()

        Dim dt As New DataTable
        Dim oBePersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago As New BePersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago
        Dim oListItem As ListItem
        Dim iIdAreaGestion_TipoExpediente As Integer = Me.RetornaIdAreaGestionTipoExpediente()

        dt = oBePersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago.Listar(iIdAreaGestion_TipoExpediente)

        Me.ddlAprobadorPago.Items.Clear()
        Me.ddlAprobadorPago.DataSource = dt
        Me.ddlAprobadorPago.DataValueField = Enumeradores.colPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago.patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago.ToString()
        Me.ddlAprobadorPago.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()
        Me.ddlAprobadorPago.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlAprobadorPago.Items.Insert(0, oListItem)

    End Sub
    Private Sub LlenarComboAsesor()
        Me.ddlAsesor.Items.Clear()
        Dim oListItem As ListItem
        Dim dt As New DataTable
        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim iIdAreaGestion_TipoExpediente As Integer = Me.RetornaIdAreaGestionTipoExpediente()
        dt = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, iIdAreaGestion_TipoExpediente, ConstantesWeb.ValorConstanteMenosUno)
        If Not dt Is Nothing Then
            Me.ddlAsesor.DataSource = dt
            Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
            Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
            Me.ddlAsesor.DataBind()
        End If
        oListItem = New ListItem(ConstantesWeb.TextoTodos, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlAsesor.Items.Insert(0, oListItem)

    End Sub
    
    'Public Sub LlenarComboAsesor()
    '    Me.ddlAsesor.Items.Clear()
    '    Dim dt As New DataTable
    '    Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente As New BeExpediente_Asesor_AreaGestion_TipoExpediente
    '    Dim oListItem As ListItem
    '    Dim iIdAreaGestion_TipoExpediente As Integer = Me.RetornaIdAreaGestionTipoExpediente()
    '    Dim iIdExpediente As Integer = Me.RetornaIdExpediente()
    '    dt = oBeExpediente_Asesor_AreaGestion_TipoExpediente.ListarAsesores(ConstantesWeb.ValorConstanteMenosUno.ToString(), ConstantesWeb.ValorConstanteMenosUno.ToString(), iIdExpediente)
    '    Dim dw As DataView
    '    dw = dt.DefaultView

    '    Dim filtro As String = Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoPagoAsesor.ToString()
    '    filtro += ConstantesWeb.SignoIGUAL
    '    filtro += ConstantesWeb.ValorConstanteDos.ToString()
    '    dw.RowFilter = filtro
    '    If (dw.Count > 0) Then
    '        Me.ddlAsesor.DataSource = dw
    '        Me.ddlAsesor.DataValueField = Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString()
    '        Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
    '        Me.ddlAsesor.DataBind()
    '    End If
    '    oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
    '    Me.ddlAsesor.Items.Insert(0, oListItem)
    'End Sub

    Public Sub LlenarComboHonorarioEspecial()
        Dim oListItem As ListItem
        HelperWeb.LlenarComboTablaTablas(Me.ddlHonorarioEspecial, Enumeradores.Cabecera_Tabla_Tablas.HonorarioEspecial)
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VALORCONSTANTEMENOSUNO.ToString())
        Me.ddlHonorarioEspecial.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarComboModalidadPago()
        Dim oListItem As ListItem

        HelperWeb.LlenarComboTablaTablas(Me.ddlModalidadPago, Enumeradores.Cabecera_Tabla_Tablas.Forma_Pago)
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VALORCONSTANTEMENOSUNO.ToString())
        Me.ddlModalidadPago.Items.Insert(0, oListItem)

    End Sub

    Public Sub LlenarComboMoneda()
        Dim oListItem As ListItem

        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VALORCONSTANTEMENOSUNO.ToString())
        Me.ddlMoneda.Items.Insert(0, oListItem)

    End Sub

    Public Sub LlenarComboMontoTipoCambioDetalle()

        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim iIdCodigoMoneda As Integer = Me.ddlMoneda.SelectedValue

        Me.ddlTipoCambio.Items.Clear()
        dt = oBeTipoCambio.Listar(iIdCodigoMoneda)
        Me.ddlTipoCambio.DataSource = dt
        Me.ddlTipoCambio.DataValueField = Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString()
        Me.ddlTipoCambio.DataTextField = Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString()
        Me.ddlTipoCambio.DataBind()

    End Sub

    Protected Sub btnModificarFraccionamiento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnModificarFraccionamiento.Click

        If Me.hCodigoFraccionamiento.Value.Length > 0 Then
            ModoPaginaProcesoFraccionamiento = ConstantesWeb.ModoPagina.Modificar.ToString
            Me.CargarModoModificarFraccionamiento()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If

    End Sub

    Protected Sub ddlMoneda_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMoneda.SelectedIndexChanged
        Me.LlenarComboMontoTipoCambioDetalle()
    End Sub

    Protected Sub ddlMonedaFraccionamiento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMonedaFraccionamiento.SelectedIndexChanged
        Me.LlenarComboMontoTipoCambioDetalleFraccionamiento()
    End Sub

    Public Sub LlenarEstadoPago()
        Dim oListItem As ListItem

        HelperWeb.LlenarComboTablaTablas(Me.ddlEstadoPago, Enumeradores.Cabecera_Tabla_Tablas.Estado_Pago)
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VALORCONSTANTEMENOSUNO.ToString())
        Me.ddlEstadoPago.Items.Insert(0, oListItem)

    End Sub

    Public Sub LlenarTipoDocumento()
        Dim oListItem As ListItem

        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoDocumento, Enumeradores.Cabecera_Tabla_Tablas.Documento_Pago)
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VALORCONSTANTEMENOSUNO.ToString())
        Me.ddlTipoDocumento.Items.Insert(0, oListItem)

    End Sub

    Public Sub LlenarComboMonedaFraccionamiento()
        Dim oListItem As ListItem

        HelperWeb.LlenarComboTablaTablas(Me.ddlMonedaFraccionamiento, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VALORCONSTANTEMENOSUNO.ToString())
        Me.ddlMonedaFraccionamiento.Items.Insert(0, oListItem)

    End Sub

    Public Sub LlenarComboMontoTipoCambioDetalleFraccionamiento()

        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim iIdCodigoMoneda As Integer = Me.ddlMonedaFraccionamiento.SelectedValue

        Me.ddlTipocambioFraccionamiento.Items.Clear()
        dt = oBeTipoCambio.Listar(iIdCodigoMoneda)
        Me.ddlTipocambioFraccionamiento.DataSource = dt
        Me.ddlTipocambioFraccionamiento.DataValueField = Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString()
        Me.ddlTipocambioFraccionamiento.DataTextField = Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString()
        Me.ddlTipocambioFraccionamiento.DataBind()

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

        Me.rfvValidaAsesor.ErrorMessage = "Ingresar el Asesor..."
        Me.rfvValidaAsesor.ToolTip = "Ingresar el Asesor..."
        Me.rfvValidaAsesor.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvConcepto.ErrorMessage = "Ingresar Concepto..."
        Me.rfvConcepto.ToolTip = "Ingresar Concepto..."
        Me.rfvConcepto.InitialValue = ConstantesWeb.VACIO

        Me.rfvCondicionPago.ErrorMessage = "Ingresar la condicion de Pago..."
        Me.rfvCondicionPago.ToolTip = "Ingresar la condicion de Pago..."
        Me.rfvCondicionPago.InitialValue = ConstantesWeb.VACIO

        Me.rfvHonorarioEspecial.ErrorMessage = "Ingresar el Tipo de Honorario Especial..."
        Me.rfvHonorarioEspecial.ToolTip = "Ingresar el Tipo de Honorario Especial..."
        Me.rfvHonorarioEspecial.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvModalidadPago.ErrorMessage = "Ingresar la Modalidad de Pago"
        Me.rfvModalidadPago.ToolTip = "Ingresar la Modalidad de Pago"
        Me.rfvModalidadPago.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvMoneda.ErrorMessage = "Ingresar la Moneda"
        Me.rfvMoneda.ToolTip = "Ingresar la Moneda"
        Me.rfvMoneda.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvMontoAcordado.ErrorMessage = "Ingresar el Monto Acordado"
        Me.rfvMontoAcordado.ToolTip = "Ingresar el Monto Acordado"
        Me.rfvMontoAcordado.InitialValue = ConstantesWeb.VACIO

        Me.rfvFechaAcuerdo.ErrorMessage = "Ingresar la Fecha del Acuerdo"
        Me.rfvFechaAcuerdo.ToolTip = "Ingresar la Fecha del Acuerdo"
        Me.rfvFechaAcuerdo.InitialValue = ConstantesWeb.VACIO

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

        oHonorarioBE = Session("oHonorarioBE_")
        If Not Me.validaMontos() Then
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorGrabarFraccionamiento.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Exit Sub
        End If

        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial As New BeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial
        Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE As New Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE
        Dim oBePreFacturadaHonorarioEspecial As New BePreFacturadaHonorarioEspecial
        Dim IdExpediente As Integer = 1 'Me.RetornaIdExpediente()

        Dim vBloqueHE As Integer = oBePreFacturadaHonorarioEspecial.Detalle()
        'eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente()
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdUsuarioRegistra = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())
        'oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = Me.ddlAsesor.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vConcepto = Me.txtConcepto.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdCodigoHonorarioEspecial = Me.ddlHonorarioEspecial.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoFormaPago = Me.ddlModalidadPago.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_nMontoAcordado = Me.nbMontoAcordado.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoMoneda = Me.ddlMoneda.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_dFechaAcuerdo = Me.calFechaAcuerdo.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vCondicionPago = Me.txtCondicionPago.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vBloqueHonorarioEspecial = Format(vBloqueHE, "0000000000")

        Dim retorno As Integer = 0
        retorno = oBePreFacturadaHonorarioEspecial.Insertar(oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE, oHonorarioBE, oBEPublic, Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession()))
        If (retorno > 0) Then
            'Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "", Me.ActualizarVentanaPadre(), True)

        End If
        oHonorarioBE.Clear()
    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar
      
        If (Me.LlenarControlesFormulario() > 0) Then
            Me.pnlGrillaFraccionamiento.Visible = True
            Me.btnGrabar.Enabled = True
            Me.txtConcepto.Focus()
        End If
    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo
        Me.MuestraPanelFraccionamiento(ConstantesWeb.VALORFALSO)

        Me.btnGrabar.Enabled = True
        Me.txtConcepto.Focus()
    End Sub

    Private Sub CargarModoModificarFraccionamiento()
        If (Me.LlenarDatoControlesDetalleFraccionamiento() > 0) Then
            Me.pnlGrillaFraccionamiento.Visible = False
            Me.pnlDetalleFraccionamiento.Visible = True
            Me.btnAgregarFraccionamiento.Enabled = True
            Me.txtConcepto.Focus()
        End If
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

    Private Sub LlenarGrillaPaginacionFraccionamiento()
        Dim oBE As New System.Collections.Generic.List(Of Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE)
        oBE = ListarTablasDatosEntidadFraccionamiento()
        oBEPublic = oBE
        If Not (oBE Is Nothing) Then
            Me.btnModificarFraccionamiento.Visible = True
            Me.btnEliminarFraccionamiento.Visible = True
            Me.gvFraccionamiento.DataSource = oBE
            Me.lblTotalRegistrosFraccionamiento.Text = ConstantesWeb.TotalRegistrosEncontrados + oBE.Count.ToString()
        Else
            Me.gvFraccionamiento.DataSource = Nothing
            Me.btnModificarFraccionamiento.Visible = False
            Me.btnEliminarFraccionamiento.Visible = False
        End If
        Try
            Me.gvFraccionamiento.DataBind()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarGrillaPaginacionFraccionamiento(ByVal oBE As System.Collections.Generic.List(Of Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE))
        If Not (oBE Is Nothing) Then
            Me.btnModificarFraccionamiento.Visible = True
            Me.btnEliminarFraccionamiento.Visible = True
            Me.gvFraccionamiento.DataSource = oBE
            Me.lblTotalRegistrosFraccionamiento.Text = ConstantesWeb.TotalRegistrosEncontrados + oBE.Count.ToString()
        Else
            Me.btnModificarFraccionamiento.Visible = False
            Me.btnEliminarFraccionamiento.Visible = False
            Me.gvFraccionamiento.DataSource = Nothing
        End If
        Try
            Me.gvFraccionamiento.DataBind()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Public Sub Eliminar() Implements IPaginaMantenimiento.Eliminar

    End Sub

    Public Sub Modificar() Implements IPaginaMantenimiento.Modificar
        If Not Me.validaMontos() Then
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorGrabarFraccionamiento.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return
        End If
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial As BeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial
        Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE As Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE
        Dim IdHonorarioEspecial As Integer = Me.RetornaIdExpedienteHonorarioEspecial()
        Dim IdExpediente As Integer = Me.RetornaIdExpediente()
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE = New Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = Me.ddlAsesor.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vConcepto = Me.txtConcepto.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdCodigoHonorarioEspecial = Me.ddlHonorarioEspecial.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoFormaPago = Me.ddlModalidadPago.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_nMontoAcordado = Me.nbMontoAcordado.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoMoneda = Me.ddlMoneda.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_dFechaAcuerdo = Me.calFechaAcuerdo.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vCondicionPago = Me.txtCondicionPago.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdUsuarioModifica = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = Me.RetornaIdExpedienteHonorarioEspecial()
        oBeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = New BeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial
        Dim retorno As Integer = 0
        retorno = oBeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.Modificar(oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE, oBEPublic, HelperWeb.CuIdUsuarioInicioSession())
        If (retorno > 0) Then

            'Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "RecargaPagina", Me.ActualizarVentanaPadre(), True)
        End If
    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos

        If (Me.calFechaAcuerdo.Text.Trim().Length = 0) Then
            HelperWeb.JsMensajeAlert(Me.rfvFechaAcuerdo.ErrorMessage)
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvFechaAcuerdo.ErrorMessage.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If
        Return True
    End Function

#End Region

#Region "Metodos Privados"


    Private Function LlenarControlesFormulario() As Integer
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial As New BeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial
        Dim iIdHonorarioEspecial As Integer = Me.RetornaIdExpedienteHonorarioEspecial()
        Dim oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE As Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE = oBeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.Detalle(iIdHonorarioEspecial)

        If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE Is Nothing) Then

            Me.txtConcepto.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vConcepto
            Me.ddlHonorarioEspecial.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdCodigoHonorarioEspecial
            Me.ddlModalidadPago.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoFormaPago
            Me.nbMontoAcordado.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_nMontoAcordado
            Me.ddlMoneda.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoMoneda
            Me.calFechaAcuerdo.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_dFechaAcuerdo
            Me.txtCondicionPago.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vCondicionPago
            Me.ddlAsesor.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente
            Me.LlenarComboMontoTipoCambioDetalle()
            Me.LlenarGrillaPaginacionFraccionamiento()
            Return 1
        End If
        Return 0
    End Function

    Private Function ListarTablasDatosEntidadFraccionamiento() As System.Collections.Generic.List(Of Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE)

        Dim dt As New DataTable

        Dim iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial As Integer = Me.RetornaIdExpedienteHonorarioEspecial()

        Dim oBE As New System.Collections.Generic.List(Of Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE)
        Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE As Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE

        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento As New BeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento
        dt = oBeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.Listar(iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial)

        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            For Each dr As DataRow In dt.Rows

                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE = New Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = HelperWeb.Aleatorio()
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.ToString())
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaCarta = Types.ConvertNullDateTime(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_dFechaCarta.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaDocumento = Types.ConvertNullDateTime(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_dFechaDocumento.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaModifica = Types.ConvertNullDateTime(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_dFechaModifica.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaPago = dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_dFechaPago.ToString())
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaRegistra = dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_dFechaRegistra.ToString())
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdUsuarioModifica = Types.ConvertNullInt32(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_iIdUsuarioModifica.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdUsuarioRegistra = dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_iIdUsuarioRegistra.ToString())
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoCarta = Types.ConvertNullDecimal(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_nMontoCarta.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoPago = dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_nMontoPago.ToString())
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoPagoDolares = Types.ConvertNullDecimal(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_nMontoPagoDolares.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoPagoSoles = Types.ConvertNullDecimal(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_nMontoPagoSoles.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vCondicionPago = Types.ConvertNullString(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vCondicionPago.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCarta = Types.ConvertNullString(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vNumeroCarta.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCT = Types.ConvertNullString(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vNumeroCT.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroDocumento = Types.ConvertNullString(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vNumeroDocumento.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroFile = Types.ConvertNullString(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vNumeroFile.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago = Types.ConvertNullInt32(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago.ToString()))
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoEstadoPago = dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdCodigoEstadoPago.ToString())
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoMoneda = dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdCodigoMoneda.ToString())
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoRegistro = dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdCodigoRegistro.ToString())
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Ticac_iIdTipoCambio = dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.ticac_iIdTipoCambio.ToString())
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vEstadopago = dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vEstadopago.ToString())
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vMoneda = dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.eahfc_vMoneda.ToString())
                oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoDocumentoPago = Types.ConvertNullInt32(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.tablc_iIdCodigoDocumentoPago.ToString()))
                oBE.Add(oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE)
            Next
        End If
        Return oBE
    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            'Dim asss As String = Format(Today.Day, "0000000000")
            
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                oBEPublic.Clear()
                Me.ConfigurarAccesoControles()
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.HistorialWebRestablecerPagina()
                Me.OcultaPanelFraccionamiento(False)
                Me.CargarModoPagina()
                ' Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            End If
        Catch ex As Exception
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
            NetAjax.JsMensajeAlert(Me.Page, ex.Message)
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
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
            NetAjax.JsMensajeAlert(Me.Page, ex.Message)
        End Try
    End Sub


    Protected Sub btnAgregarFraccionamientoDetalle_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAgregarFraccionamientoDetalle.Click
        Me.MuestraPanelFraccionamiento(ConstantesWeb.VALORVERDADERO)
        ModoPaginaProcesoFraccionamiento = ConstantesWeb.ModoPagina.Nuevo.ToString
        Me.LimpiarControlesDetalleFraccionamiento()
    End Sub

    Protected Sub btnAgregarFraccionamientoGrilla_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAgregarFraccionamientoGrilla.Click
        Me.MuestraPanelFraccionamiento(ConstantesWeb.VALORFALSO)
    End Sub

    Private Sub AgregarFraccionamiento()

        Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE As New Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = HelperWeb.Aleatorio()
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = Me.RetornaIdExpedienteHonorarioEspecial()
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaCarta = Types.ConvertNullDateTime(Me.calFechaCarta.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaDocumento = Types.ConvertNullDateTime(Me.calFechaDocumento.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaPago = Me.calFechaPago.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoCarta = Types.ConvertNullDecimal(Me.nbMontoCarga.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoPago = Me.nbMontoPago.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vCondicionPago = Types.ConvertNullString(Me.txtCondicionPagoFraccionamiento.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCarta = Types.ConvertNullString(Me.txtNumeroCarta.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCT = Types.ConvertNullString(Me.txtNumeroCT.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroDocumento = Types.ConvertNullString(Me.txtNumeroDocumento.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroFile = Types.ConvertNullString(Me.txtNumeroFile.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago = Types.ConvertNullInt32(Me.ddlAprobadorPago.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoEstadoPago = Me.ddlEstadoPago.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoMoneda = Me.ddlMonedaFraccionamiento.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Ticac_iIdTipoCambio = Me.ddlTipocambioFraccionamiento.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoDocumentoPago = Types.ConvertNullInt32(Me.ddlTipoDocumento.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vEstadopago = Me.ddlEstadoPago.SelectedItem.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vMoneda = Me.ddlMonedaFraccionamiento.SelectedItem.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdUsuarioRegistra = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())

        oBEPublic.Add(oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE)

        Me.LlenarGrillaPaginacionFraccionamiento(oBEPublic)

    End Sub

    Private Sub ModificarFraccionamiento()

        Dim idCodigoFraccionamiento As Integer = Me.hCodigoFraccionamiento.Value
        Dim indice As Integer = 0
        Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE As New Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE


        For Each oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE In oBEPublic
            If oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = idCodigoFraccionamiento Then
                Exit For
            End If
            indice = indice + 1
        Next

        oBEPublic.Remove(oBEPublic(indice))

        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = HelperWeb.Aleatorio()
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = Me.RetornaIdExpedienteHonorarioEspecial()
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaCarta = Types.ConvertNullDateTime(Me.calFechaCarta.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaDocumento = Types.ConvertNullDateTime(Me.calFechaDocumento.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaPago = Me.calFechaPago.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoCarta = Types.ConvertNullDecimal(Me.nbMontoCarga.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoPago = Me.nbMontoPago.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vCondicionPago = Types.ConvertNullString(Me.txtCondicionPagoFraccionamiento.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCarta = Types.ConvertNullString(Me.txtNumeroCarta.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCT = Types.ConvertNullString(Me.txtNumeroCT.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroDocumento = Types.ConvertNullString(Me.txtNumeroDocumento.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroFile = Types.ConvertNullString(Me.txtNumeroFile.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago = Types.ConvertNullInt32(Me.ddlAprobadorPago.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoEstadoPago = Me.ddlEstadoPago.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoMoneda = Me.ddlMonedaFraccionamiento.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Ticac_iIdTipoCambio = Me.ddlTipocambioFraccionamiento.SelectedValue
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoDocumentoPago = Types.ConvertNullInt32(Me.ddlTipoDocumento.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vEstadopago = Me.ddlEstadoPago.SelectedItem.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vMoneda = Me.ddlMonedaFraccionamiento.SelectedItem.Text
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdUsuarioRegistra = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())

        oBEPublic.Add(oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE)

        Me.LlenarGrillaPaginacionFraccionamiento(oBEPublic)


    End Sub

    Protected Sub btnAgregarFraccionamientoVisible_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAgregarFraccionamiento.Click
        Try
            If (Me.validaFraccionamiento()) Then
                Select Case ModoPaginaProcesoFraccionamiento
                    Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                        Me.AgregarFraccionamiento()
                        Me.MuestraPanelFraccionamiento(ConstantesWeb.VALORFALSO)
                    Case ConstantesWeb.ModoPagina.Modificar.ToString()
                        Me.ModificarFraccionamiento()
                        Me.MuestraPanelFraccionamiento(ConstantesWeb.VALORFALSO)
                        Me.hCodigoFraccionamiento.Value = ConstantesWeb.VACIO.ToString()
                End Select
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub btnEliminarFraccionamiento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminarFraccionamiento.Click
        If Me.hCodigoFraccionamiento.Value.Length > 0 Then
            Dim idCodigoFraccionamiento As Integer = Me.hCodigoFraccionamiento.Value
            Dim indice As Integer = 0
            For Each oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE As Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE In oBEPublic
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = idCodigoFraccionamiento Then
                    Exit For
                End If
                indice = indice + 1
            Next
            oBEPublic.Remove(oBEPublic(indice))
            LlenarGrillaPaginacionFraccionamiento(oBEPublic)
            LimpiarControlesDetalleFraccionamiento()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Function validaMontos() As Boolean
        Dim bRetorna As Boolean = True
        Dim dMonto As Decimal = 0
        Dim dMontoFraccionamiento As Decimal = 0
        dMonto = Convert.ToDecimal(Me.nbMontoAcordado.Text)
        For Each oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE As Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE In oBEPublic
            dMontoFraccionamiento = dMontoFraccionamiento + Convert.ToDecimal(oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoPago)
        Next
        If dMontoFraccionamiento <> dMonto And dMontoFraccionamiento > 0 Then
            bRetorna = False
        End If
        Return bRetorna
    End Function

    Protected Function validaFraccionamiento() As Boolean
        Dim bRetorna As Boolean = True
        Me.lblFaltaEstadoPago.Visible = False
        Me.lblFaltaMontoPago.Visible = False
        Me.lblFaltaMoneda.Visible = False
        Me.lblFaltaMontoCarta.Visible = False
        Me.lblFaltaAprobadorPago.Visible = False
        Me.lblFaltaTipoDocumento.Visible = False
        If Me.ddlEstadoPago.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.lblFaltaEstadoPago.Visible = True
            bRetorna = False
        End If
        If Me.nbMontoPago.Text = ConstantesWeb.VACIO Then
            Me.lblFaltaMontoPago.Visible = True
            bRetorna = False
        End If
        If Me.ddlMonedaFraccionamiento.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.lblFaltaMoneda.Visible = True
            bRetorna = False
        End If
        If Me.ddlTipoDocumento.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.lblFaltaTipoDocumento.Visible = True
            bRetorna = False
        End If
        If Me.ddlAprobadorPago.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.lblFaltaAprobadorPago.Visible = True
            bRetorna = False
        End If

        If Me.nbMontoCarga.Text = ConstantesWeb.VACIO Then
            Me.lblFaltaMontoCarta.Visible = True
            bRetorna = False
        End If

        Return bRetorna

    End Function

    Private Sub OcultaPanelFraccionamiento(ByVal pbVisible As Boolean)
        Me.pnlGrillaFraccionamiento.Visible = pbVisible
        Me.pnlDetalleFraccionamiento.Visible = pbVisible
    End Sub

    Private Sub MuestraPanelFraccionamiento(ByVal pbVisible As Boolean)
        Me.pnlGrillaFraccionamiento.Visible = Not pbVisible
        Me.pnlDetalleFraccionamiento.Visible = pbVisible
    End Sub

    Private Sub LimpiarControlesDetalle()
        oBEPublic.Clear()
        Me.ddlAsesor.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.txtConcepto.Text = ConstantesWeb.VACIO.ToString()
        Me.ddlHonorarioEspecial.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlModalidadPago.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.nbMontoAcordado.Text = ConstantesWeb.VACIO.ToString()
        Me.ddlMoneda.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.calFechaAcuerdo.Text = Date.Now.ToString(ConstantesWeb.FormatoFecha1)
        Me.txtCondicionPago.Text = ConstantesWeb.VACIO.ToString()
        Me.LimpiarControlesDetalleFraccionamiento()
    End Sub

    Private Sub LimpiarControGrillaFraccionamiento()
        Me.gvFraccionamiento.DataSource = Nothing
        Me.gvFraccionamiento.DataBind()
    End Sub

    Private Sub LimpiarControlesDetalleFraccionamiento()
        Me.txtNumeroCT.Text = ConstantesWeb.VACIO.ToString()
        Me.txtNumeroFile.Text = ConstantesWeb.VACIO.ToString()
        Me.txtNumeroDocumento.Text = ConstantesWeb.VACIO.ToString()
        Me.calFechaDocumento.Text = Date.Now.Date
        Me.nbMontoPago.Text = ConstantesWeb.VACIO.ToString()
        Me.calFechaPago.Text = Date.Now.Date
        Me.ddlMonedaFraccionamiento.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.txtCondicionPagoFraccionamiento.Text = ConstantesWeb.VACIO.ToString()
        Me.ddlAprobadorPago.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlEstadoPago.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.txtNumeroCarta.Text = ConstantesWeb.VACIO.ToString()
        Me.calFechaCarta.Text = Date.Now.Date
        Me.nbMontoCarga.Text = ConstantesWeb.VACIO.ToString()
    End Sub

    Private Function LlenarDatoControlesDetalleFraccionamiento() As Integer
        Dim oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE As New Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE
        Dim iIdHonorarioEspecialFraccionamiento As Integer = Me.hCodigoFraccionamiento.Value
        Dim idCodigoFraccionamiento As Integer = Me.hCodigoFraccionamiento.Value
        Dim indice As Integer = 0
        For Each oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE As Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE In oBEPublic
            If oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = idCodigoFraccionamiento Then
                oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE = oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE
                Exit For
            End If
            indice = indice + 1
        Next
        If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE Is Nothing) Then
            If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCT Is Nothing) Then
                Me.txtNumeroCT.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCT
            End If
            If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroFile Is Nothing) Then
                Me.txtNumeroFile.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroFile
            End If
            If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroDocumento Is Nothing) Then
                Me.txtNumeroDocumento.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroDocumento
            End If
            If oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaDocumento.HasValue Then
                Me.calFechaDocumento.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaDocumento.Value.ToString(ConstantesWeb.FormatoFecha1)
            End If
            If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoDocumentoPago.ToString Is Nothing) Then
                Me.ddlTipoDocumento.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoDocumentoPago
            End If
            Me.nbMontoPago.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoPago.ToString()
            If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaPago.ToString Is Nothing) Then
                Me.calFechaPago.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaPago
            End If
            If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoMoneda.ToString Is Nothing) Then
                Me.ddlMonedaFraccionamiento.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoMoneda
            End If
            If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vCondicionPago Is Nothing) Then
                Me.txtCondicionPagoFraccionamiento.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vCondicionPago
            End If
            If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago.ToString Is Nothing) Then
                Me.ddlAprobadorPago.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago
            End If
            If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoEstadoPago.ToString Is Nothing) Then
                Me.ddlEstadoPago.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Tablc_iIdCodigoEstadoPago
            End If
            If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCarta Is Nothing) Then
                Me.txtNumeroCarta.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_vNumeroCarta
            End If
            If oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaCarta.HasValue Then
                Me.calFechaCarta.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_dFechaCarta.Value.ToString(ConstantesWeb.FormatoFecha1)
            End If
            Me.nbMontoCarga.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_nMontoCarta
            Me.LlenarComboMontoTipoCambioDetalleFraccionamiento()
            Return 1
        End If
        Return 0
    End Function

    Protected Sub gvFraccionamiento_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvFraccionamiento.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE As New Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE = e.Row.DataItem
            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvFraccionamiento, e)
            Dim IdHonorarioEspecialFraccionamiento As Integer = oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoFraccionamiento.ClientID, IdHonorarioEspecialFraccionamiento.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

#Region "Funciones Recuperan Parametros"

    Private Function RetornaIdExpedienteHonorarioEspecial() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.ToString())
        Return Id
    End Function

    Private Function RetornaIdExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString())
        Return Id
    End Function

    Private Function RetornaIdAreaGestionTipoExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString())
        Return Id
    End Function

#End Region

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

#End Region

   
End Class
