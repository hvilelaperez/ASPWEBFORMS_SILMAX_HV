Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleExpedienteMedidasCautelares
    Inherits WebPaginaBasePopup
    Implements IPaginaBase
    Implements IPaginaMantenimiento


#Region "Constantes"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Const ColumnaOrdenamiento As String = "eatmc_dFechaMedidaCautelar DESC"

    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()
    Private Shared ModoPaginaProcesoFraccionamiento As String = ConstantesWeb.VACIO.ToString()

    Private Shared oBEPublic As New System.Collections.Generic.List(Of Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE)

    Private Shared oListItemNumerico As ListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())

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

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos
        If Me.hGrillaIndicePagina.Value.Length = 0 Then
            Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If

        If Me.hGrillaColumnaOrdenamiento.Value.Length = 0 Then
            Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        End If

        Me.MuestraPanelFraccionamiento(ConstantesWeb.VALORFALSO)
    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion

    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript
        Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " window.close(); return false;")

        Me.rfvValidaDescripcion.ErrorMessage = "Ingresar la Descripcion..."
        Me.rfvValidaDescripcion.ToolTip = "Ingresar la Descripcion..."

        Me.rfvValidaMontoOrdenado.ErrorMessage = "Ingresar Monto Ordenado..."
        Me.rfvValidaMontoOrdenado.ToolTip = "Ingresar Monto Ordenado..."

        Me.rfvMoneda.ErrorMessage = "Ingresar la Moneda..."
        Me.rfvMoneda.ToolTip = "Ingresar la Moneda..."

        Me.rfvTipoMedidaCautelar.ErrorMessage = "Ingresar el Tipo de Medida Cautelar..."
        Me.rfvTipoMedidaCautelar.ToolTip = "Ingresar el Tipo de Medida Cautelar..."
        Me.rfvTipoMedidaCautelar.InitialValue = ConstantesWeb.ValorConstanteMenosUno

        Me.rfvFechaMedidaCautelar.ErrorMessage = "Ingresar Fecha de la Medida Cautelar"
        Me.rfvFechaMedidaCautelar.ToolTip = "Ingresar Fecha de la Medida Cautelar"

        Me.rfvFechaOrdenamiento.ErrorMessage = "Ingresar Fecha de Ordenamiento"
        Me.rfvFechaOrdenamiento.ToolTip = "Ingresar Fecha de Ordenamiento"

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "IPaginaMantenimiento"

    Private Sub Agregar() Implements IPaginaMantenimiento.Agregar

        If Not Me.validaMontos() Then
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorGrabarFraccionamiento.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Exit Sub
        End If

        Dim oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar As New BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar
        Dim oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE As New Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE

        Dim IdExpediente As Integer = Me.IdExpediente
        Dim IdTipoMedidaCautelar As Integer = Me.IdTipoMedidaCautelar

        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_iIdUsuarioRegistra = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Expec_iIdExpediente = IdExpediente
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar = IdTipoMedidaCautelar
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vDescripcion = Me.txtDescripcion.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaMedidaCautelar = Convert.ToDateTime(Me.calFechaMedidaCaultelar.Text)
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vObservacion = Me.txtObservacion.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoObjetoEmbargo = Me.ddlObjetoEmbargo.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoTipoEmbargo = Me.ddlTipoEmbargo.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoEmbargoAplicado = Me.ddlEmbargoAplicado.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaOdenamiento = Convert.ToDateTime(Me.calFechaOrdenamiento.Text)
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_nMontoOrdenado = Me.nbMontoOrdenado.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoMoneda = Me.ddlMoneda.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Ticac_iIdTipoCambio = Me.ddlTipoCambio.SelectedValue

        Dim retorno As Integer = oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Insertar(oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE, oBEPublic, Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession()))

        oBEPublic.Clear()

        If (retorno > 0) Then
            'Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "", Me.ActualizarVentanaPadre(), True)
        End If

    End Sub

    Private Sub Eliminar() Implements IPaginaMantenimiento.Eliminar
        Try
            Dim oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar As New BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar
            Dim IdMedidaCautelar As Integer = Me.IdMedidaCautelar
            Dim IdExpediente As Integer = Me.IdExpediente
            Dim IdAreaGestion_TipoExpediente_MedidaCautelar As Integer = Me.IdTipoMedidaCautelar

            Dim lintResult As Integer = 0
            lintResult = oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Eliminar(IdMedidaCautelar, Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession()))
            If (lintResult >= 0) Then                
                ModoPaginaProceso = ConstantesWeb.VACIO
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try

    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar
        If (Me.LlenarDatoControlesDetalle() > 0) Then
            Me.MuestraPanelFraccionamiento(ConstantesWeb.VALORFALSO)
            Me.btnGrabar.Enabled = True
            Me.txtDescripcion.Focus()
        End If
    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo     
        Me.MuestraPanelFraccionamiento(ConstantesWeb.VALORFALSO)
        Me.btnGrabar.Enabled = True
        Me.btnAgregarFraccionamientoDetalle.Visible = True
        Me.btnModificarFraccionamiento.Visible = False
        Me.btnEliminarFraccionamiento.Visible = False
        Me.txtDescripcion.Focus()

        Me.CargarSeccionFormularioDetalle()
    End Sub

    Public Sub CargarModoPagina() Implements IPaginaMantenimiento.CargarModoPagina
        ModoPaginaProceso = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
        Select Case ModoPaginaProceso
            Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                Me.CargarModoNuevo()
            Case ConstantesWeb.ModoPagina.Modificar.ToString()
                Me.CargarModoModificar()
            Case ConstantesWeb.ModoPagina.Consultar.ToString()
                Me.CargarModoConsulta()
        End Select
    End Sub
    
    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos

        Return True
    End Function

    Private Sub CargarModoModificarFraccionamiento()
        If (Me.LlenarDatoControlesDetalleFraccionamiento() > 0) Then
            Me.pnlGrillaFraccionamiento.Visible = False
            Me.pnlDetalleFraccionamiento.Visible = True
            Me.btnAgregarFraccionamiento.Enabled = True
        End If
    End Sub

#End Region

#Region "Metodos Privados"

    Private Function Modificar() As Boolean

        If Not Me.validaMontos() Then
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorGrabarFraccionamiento.ToString())
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorGrabarFraccionamiento)
            Return ConstantesWeb.VALORFALSO
        End If

        Dim oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar As BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar
        Dim oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE As Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE

        Dim IdTipoMedidaCautelar As Integer = Me.IdTipoMedidaCautelar
        Dim IdMedidaCautelar As Integer = Me.IdMedidaCautelar
        Dim IdExpediente As Integer = Me.IdExpediente

        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE = New Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar = IdMedidaCautelar
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar = IdTipoMedidaCautelar
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vDescripcion = Me.txtDescripcion.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaMedidaCautelar = Me.calFechaMedidaCaultelar.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vObservacion = Me.txtObservacion.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoObjetoEmbargo = Me.ddlObjetoEmbargo.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoTipoEmbargo = Me.ddlTipoEmbargo.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoEmbargoAplicado = Me.ddlEmbargoAplicado.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaOdenamiento = Me.calFechaOrdenamiento.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_nMontoOrdenado = Types.ConvertNullDecimal(Me.nbMontoOrdenado.Text)
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoMoneda = Me.ddlMoneda.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Ticac_iIdTipoCambio = Me.ddlTipoCambio.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_iIdUsuarioModifica = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())
        oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar = New BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar

        Dim retorno As Integer = oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Modificar(oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE, oBEPublic, HelperWeb.CuIdUsuarioInicioSession())        

        If (retorno > 0) Then
            'Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "", Me.ActualizarVentanaPadre(), True)
        End If
        Return ConstantesWeb.VALORVERDADERO
    End Function

    Private Sub AgregarFraccionamiento()
        Dim oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE As New Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento = HelperWeb.Aleatorio()
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar = Me.IdMedidaCautelar
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Tablc_iIdCodigoCondicionEmbargo = Me.ddlCondicionEmbargoFraccionamiento.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_nMonto = Me.nbMontoFraccionamiento.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_dFechaEjecucion = Me.calFechaEjecucionFraccionamiento.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Tablc_iIdCodigoEntidadFinanciera = Me.ddlEntidadFinancieraFraccionamiento.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.EntidadFinanciera = Me.ddlEntidadFinancieraFraccionamiento.SelectedItem.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.CondicionEmbargo = Me.ddlCondicionEmbargoFraccionamiento.SelectedItem.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_iIdUsuarioRegistra = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Ticac_iIdTipoCambio = Me.ddlTipoCambio.SelectedValue
        oBEPublic.Add(oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE)
        Me.LlenarGrillaPaginacionFraccionamiento(oBEPublic)
    End Sub

    Private Sub ModificarFraccionamiento()
        Dim idCodigoFraccionamiento As Integer = Me.hCodigoFraccionamiento.Value
        Dim indice As Integer = 0
        Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE As New Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE
        Dim oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE As New Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE
        For Each oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE In oBEPublic
            If oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento = idCodigoFraccionamiento Then
                Exit For
            End If
            indice = indice + 1
        Next

        oBEPublic.Remove(oBEPublic(indice))
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento = HelperWeb.Aleatorio()
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar = Me.IdMedidaCautelar
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Tablc_iIdCodigoCondicionEmbargo = Me.ddlCondicionEmbargoFraccionamiento.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_nMonto = Me.nbMontoFraccionamiento.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_dFechaEjecucion = Me.calFechaEjecucionFraccionamiento.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Tablc_iIdCodigoEntidadFinanciera = Me.ddlEntidadFinancieraFraccionamiento.SelectedValue
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.EntidadFinanciera = Me.ddlEntidadFinancieraFraccionamiento.SelectedItem.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.CondicionEmbargo = Me.ddlCondicionEmbargoFraccionamiento.SelectedItem.Text
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_iIdUsuarioRegistra = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())
        oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Ticac_iIdTipoCambio = Me.ddlTipoCambio.SelectedValue
        oBEPublic.Add(oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE)
        Me.LlenarGrillaPaginacionFraccionamiento(oBEPublic)

    End Sub
    Private Function ListarTablasDatosEntidadFraccionamiento() As System.Collections.Generic.List(Of Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE)

        Dim dt As New DataTable

        Dim iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar As Integer = Me.IdMedidaCautelar

        Dim oBE As New System.Collections.Generic.List(Of Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE)
        Dim oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE As Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE

        Dim oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento As New BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento
        dt = oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.Listar(iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar)

        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            For Each dr As DataRow In dt.Rows

                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE = New Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE

                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento = HelperWeb.Aleatorio()
                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar = dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar.ToString())
                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Tablc_iIdCodigoCondicionEmbargo = dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.tablc_iIdCodigoCondicionEmbargo.ToString())
                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_nMonto = dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.eatfc_nMonto.ToString())
                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_dFechaEjecucion = dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.eatfc_dFechaEjecucion.ToString())
                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Tablc_iIdCodigoEntidadFinanciera = dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.tablc_iIdCodigoEntidadFinanciera.ToString())
                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Ticac_iIdTipoCambio = dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.ticac_iIdTipoCambio.ToString())
                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_nMontoSoles = dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.eatfc_nMontoSoles.ToString())
                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_nMontoDolares = dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.eatfc_nMontoDolares.ToString())
                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.CondicionEmbargo = dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.CondicionEmbargo.ToString())
                oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.EntidadFinanciera = dr(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.EntidadFinanciera.ToString())

                oBE.Add(oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE)
            Next
        End If

        Return oBE

    End Function
    Private Sub LlenarGrillaPaginacionFraccionamiento()

        Dim oBE As New System.Collections.Generic.List(Of Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE)

        oBE = ListarTablasDatosEntidadFraccionamiento()
        oBEPublic = oBE

        If Not (oBE Is Nothing) Then
            Me.gvFraccionamiento.DataSource = oBE
            Me.lblResultadoFraccionamiento.Visible = False
            Me.lblTotalRegistrosFraccionamiento.Text = ConstantesWeb.TotalRegistrosEncontrados + oBE.Count.ToString()
            Me.VisualizarControles(True)
        Else
            Me.gvFraccionamiento.DataSource = Nothing
            Me.lblResultadoFraccionamiento.Text = GRILLAVACIA
            Me.VisualizarControles(False)
        End If
        Try
            Me.gvFraccionamiento.DataBind()
        Catch ex As Exception
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(HelperWeb.MensajeError(ex, "E00001"))
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"))
        End Try

    End Sub
    Private Sub VisualizarControles(ByVal blnEsVisible As Boolean)
        Me.lblResultadoFraccionamiento.Visible = Not blnEsVisible

    End Sub
    Private Sub LimpiarControlesDetalle()
        oBEPublic.Clear()
        'Me.hCodigo.Value = ConstantesWeb.VACIO.ToString()
        Me.txtDescripcion.Text = ConstantesWeb.VACIO.ToString()
        Me.txtObservacion.Text = ConstantesWeb.VACIO.ToString()
        Me.calFechaMedidaCaultelar.Text = Date.Today
        Me.calFechaOrdenamiento.Text = Date.Today
        Me.nbMontoOrdenado.Text = ConstantesWeb.VACIO.ToString()

        'Me.ddlTipoMedidaCautelar.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlObjetoEmbargo.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlTipoEmbargo.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.ddlEmbargoAplicado.SelectedValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
        Me.LimpiarControlesDetalleFraccionamiento()

    End Sub
    Private Sub CargarSeccionFormularioDetalle()
        Me.LimpiarControlesDetalle()
        Me.LimpiarControGrillaFraccionamiento()
        'Me.CargarModoPagina()
    End Sub

    Private Sub LimpiarControGrillaFraccionamiento()
        Me.gvFraccionamiento.DataSource = Nothing
        Me.gvFraccionamiento.DataBind()
    End Sub
    Private Function LlenarDatoControlesDetalle() As Integer

        Dim oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar As New BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar
        Dim IdMedidaCautelar As Integer = Me.IdMedidaCautelar
        Dim oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE As Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE = oBeExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Detalle(IdMedidaCautelar)

        If Not (oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE Is Nothing) Then

            Me.txtDescripcion.Text = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vDescripcion
            Me.nbMontoOrdenado.Text = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_nMontoOrdenado
            Me.txtObservacion.Text = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_vObservacion

            Me.ddlEmbargoAplicado.SelectedValue = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoEmbargoAplicado
            Me.ddlMoneda.SelectedValue = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoMoneda
            Me.LlenarComboMontoTipoCambioDetalle(Convert.ToDateTime(oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaRegistra))
            Me.ddlTipoCambio.SelectedValue = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Ticac_iIdTipoCambio
            Me.ddlObjetoEmbargo.SelectedValue = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoObjetoEmbargo
            Me.ddlTipoEmbargo.SelectedValue = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Tablc_iIdCodigoTipoEmbargo
            'Me.ddlTipoMedidaCautelar.SelectedValue = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar
            Me.calFechaMedidaCaultelar.Text = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaMedidaCautelar
            Me.calFechaOrdenamiento.Text = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_dFechaOdenamiento

            Me.LlenarGrillaPaginacionFraccionamiento()

            Return 1
        End If

        Return 0

    End Function
    Protected Function validaFraccionamiento() As Boolean
        Dim bRetorna As Boolean = True
        Me.lblfaltaCondicionEmbargo.Visible = False
        Me.lblFaltaEntidadFinanciera.Visible = False
        Me.lblFaltaMonto.Visible = False
        'Me.lblEntidadFinancieraFraccionamiento.Visible = False

        If Me.ddlCondicionEmbargoFraccionamiento.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.lblfaltaCondicionEmbargo.Visible = True
            bRetorna = False
        End If
        If Me.ddlEntidadFinancieraFraccionamiento.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.lblFaltaEntidadFinanciera.Visible = True
            bRetorna = False
        End If
        If Me.nbMontoFraccionamiento.Text = ConstantesWeb.VACIO Then
            Me.lblFaltaMonto.Visible = True
            bRetorna = False
        End If

        If Me.calFechaEjecucionFraccionamiento.Text = ConstantesWeb.VACIO Then
            Me.lblFechaEjecucionFraccionamiento.Visible = True
            bRetorna = False
        End If
        Return bRetorna
    End Function

    Protected Function validaMontos() As Boolean

        Dim bRetorna As Boolean = True
        Dim dMonto As Decimal = 0
        Dim dMontoFraccionamiento As Decimal = 0

        dMonto = Convert.ToDecimal(Me.nbMontoOrdenado.Text)

        For Each oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE As Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE In oBEPublic
            dMontoFraccionamiento = dMontoFraccionamiento + Convert.ToDecimal(oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_nMonto)
        Next

        If dMontoFraccionamiento <> dMonto And dMontoFraccionamiento > 0 Then
            bRetorna = False
        End If

        Return bRetorna

    End Function
    Private Function LlenarDatoControlesDetalleFraccionamiento() As Integer

        Dim oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE As New Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE
        Dim idCodigoFraccionamiento As Integer = Me.hCodigoFraccionamiento.Value
        Dim indice As Integer = 0

        For Each oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE As Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE In oBEPublic
            If oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento = idCodigoFraccionamiento Then
                oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE = oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE
                Exit For
            End If
            indice = indice + 1
        Next

        If Not (oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE Is Nothing) Then

            Me.ddlCondicionEmbargoFraccionamiento.SelectedValue = oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Tablc_iIdCodigoCondicionEmbargo
            Me.ddlEntidadFinancieraFraccionamiento.SelectedValue = oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Tablc_iIdCodigoEntidadFinanciera
            Me.nbMontoFraccionamiento.Text = oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_nMonto
            Me.calFechaEjecucionFraccionamiento.Text = oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_dFechaEjecucion

            Return 1

        End If

        Return 0

    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                oBEPublic.Clear()
                Me.ConfigurarAccesoControles()
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.HistorialWebRestablecerPagina()
                Me.CargarModoPagina()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub btnModificarFraccionamiento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnModificarFraccionamiento.Click

        If Me.hCodigoFraccionamiento.Value.Length > 0 Then
            ModoPaginaProcesoFraccionamiento = ConstantesWeb.ModoPagina.Modificar.ToString
            Me.CargarModoModificarFraccionamiento()
        Else
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeSeleccioneRegistro.ToString())
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro)
        End If

    End Sub
    Protected Sub gvFraccionamiento_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvFraccionamiento.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE As New Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE
            oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE = e.Row.DataItem

            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvFraccionamiento, e)

            Dim IdMedidaCautelarFraccionamiento As Integer = oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoFraccionamiento.ClientID, IdMedidaCautelarFraccionamiento.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If

    End Sub

    Protected Sub btnGrabar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGrabar.Click
        Try
            If (Me.ValidarCampos()) Then
                Dim strModoPagina As String = ModoPaginaProceso
                Select Case ModoPaginaProceso
                    Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                        Me.Agregar()
                    Case ConstantesWeb.ModoPagina.Modificar.ToString()
                        If Me.Modificar() Then
                        End If
                End Select

            End If
        Catch ex As Exception
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(HelperWeb.MensajeError(ex, "E00001"))
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"))
        End Try
    End Sub
    Protected Sub btnAgregarFraccionamiento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAgregarFraccionamiento.Click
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
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(HelperWeb.MensajeError(ex, "E00001"))
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"))
        End Try
    End Sub
    Protected Sub btnAgregarFraccionamientoGrilla_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAgregarFraccionamientoGrilla.Click
        Me.MuestraPanelFraccionamiento(ConstantesWeb.VALORFALSO)
    End Sub

    Protected Sub ddlTipoMoneda_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMoneda.SelectedIndexChanged
        Me.LlenarComboMontoTipoCambioDetalle(Date.Today)
    End Sub

    Public Sub LlenarComboTipoMedidaCautelar()

        Dim dt As New DataTable
        Dim oBeAreaGestion_TipoExpediente_MedidaCautelar As New BeAreaGestion_TipoExpediente_MedidaCautelar

        Dim IdExpediente As Integer = Me.IdExpediente

        Me.ddlTipoMedidaCautelar.Items.Clear()
        dt = oBeAreaGestion_TipoExpediente_MedidaCautelar.Listar(ConstantesWeb.ValorConstanteMenosUno.ToString(), IdExpediente)

        Me.ddlTipoMedidaCautelar.DataSource = dt
        Me.ddlTipoMedidaCautelar.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_MedidaCautelar.atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar.ToString()
        Me.ddlTipoMedidaCautelar.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoMedidaCautelar.DataBind()

        'Me.ddlTipoMedidaCautelar.Items.Insert(0, oListItemNumerico)
        HelperWeb.ComboAddItemSeleccionar(ddlTipoMedidaCautelar)

    End Sub

    Private Sub LlenarCombos()

        Dim pIdExpediente As Integer = Me.IdExpediente

        'Me.LlenarCombo_TipoMedidaCautelar_Expediente(pIdExpediente)
        Me.LlenarComboTipoMedidaCautelar()

        HelperWeb.LlenarComboTablaTablas(Me.ddlObjetoEmbargo, Enumeradores.Cabecera_Tabla_Tablas.Objeto_Embargo)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlObjetoEmbargo)
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoEmbargo, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Embargo)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoEmbargo)
        HelperWeb.LlenarComboTablaTablas(Me.ddlEmbargoAplicado, Enumeradores.Cabecera_Tabla_Tablas.Embargo_Aplicado)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEmbargoAplicado)
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
        'HelperWeb.ComboAddItemSeleccionar(Me.ddlMoneda)

        Me.LlenarComboMontoTipoCambioDetalle(Date.Today)
        Me.LlenarCombosFraccionamiento()

        'Me.ddlObjetoEmbargo.Items.Insert(0, oListItemNumerico)
        'Me.ddlTipoEmbargo.Items.Insert(0, oListItemNumerico)
        'Me.ddlEmbargoAplicado.Items.Insert(0, oListItemNumerico)

    End Sub

    Private Sub OcultaPanelFraccionamiento(ByVal pbVisible As Boolean)

        Me.pnlGrillaFraccionamiento.Visible = pbVisible
        Me.pnlDetalleFraccionamiento.Visible = pbVisible


    End Sub
    Private Sub LlenarCombosFraccionamiento()

        Dim oListItem As ListItem

        HelperWeb.LlenarComboTablaTablas(Me.ddlEntidadFinancieraFraccionamiento, Enumeradores.Cabecera_Tabla_Tablas.Entidad_Financiera)
        HelperWeb.LlenarComboTablaTablas(Me.ddlCondicionEmbargoFraccionamiento, Enumeradores.Cabecera_Tabla_Tablas.Condicion_Embargo)

        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlEntidadFinancieraFraccionamiento.Items.Insert(0, oListItem)
        Me.ddlCondicionEmbargoFraccionamiento.Items.Insert(0, oListItem)

    End Sub

    Private Sub LlenarCombosTablasTablas()
        Me.ddlMoneda.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
        Me.LlenarComboMontoTipoCambioDetalle(Date.Today)

    End Sub

    Private Sub LlenarComboMontoTipoCambioDetalle(ByVal Fecha As Date)
        Me.ddlTipoCambio.Items.Clear()
        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim iIdCodigoMoneda As Integer = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        Dim dtFecha As Date = Fecha.Date
        Dim intEstadoTipoCambio As Integer = Convert.ToInt32(ConstantesWeb.ValorConstanteUno.ToString())

        dt = oBeTipoCambio.Listar(dtFecha, intEstadoTipoCambio, iIdCodigoMoneda)
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            HelperWeb.LlenarCombo(Me.ddlTipoCambio, Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString(), Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString(), dt)
        Else
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeAlertaTipoCambio.ToString())
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeAlertaTipoCambio)
        End If

    End Sub
    Public Sub LlenarComboMontoTipoCambioDetalle()

        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim ModoPag As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA.ToString())
        Dim iIdCodigoMoneda As Integer = -1
        If ModoPag = ConstantesWeb.ModoPagina.Modificar.ToString() Then
            iIdCodigoMoneda = Me.ddlMoneda.SelectedValue
        End If

        Dim intEstadoTipoCambio As Integer = Convert.ToInt32(ConstantesWeb.ValorConstanteUno.ToString())

        Me.ddlTipoCambio.Items.Clear()
        dt = oBeTipoCambio.Listar(iIdCodigoMoneda)
        Me.ddlTipoCambio.DataSource = dt
        Me.ddlTipoCambio.DataValueField = Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString()
        Me.ddlTipoCambio.DataTextField = Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString()
        Me.ddlTipoCambio.DataBind()

    End Sub
    Private Sub LlenarGrillaPaginacionFraccionamiento(ByVal oBE As System.Collections.Generic.List(Of Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE))

        If Not (oBE Is Nothing) Then
            Me.gvFraccionamiento.DataSource = oBE
            'IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvFraccionamiento.PageSize, IndicePagina)
            'Me.gvFraccionamiento.PageIndex = IndicePagina
            Me.lblResultadoFraccionamiento.Visible = False
            Me.lblTotalRegistrosFraccionamiento.Text = ConstantesWeb.TotalRegistrosEncontrados + oBE.Count.ToString()
            'Me.VisualizarControles(True)
            Me.btnModificarFraccionamiento.Visible = True
            Me.btnEliminarFraccionamiento.Visible = True
        Else
            Me.gvFraccionamiento.DataSource = Nothing
            Me.lblResultadoFraccionamiento.Text = GRILLAVACIA
            'Me.VisualizarControles(False)
            Me.btnModificarFraccionamiento.Visible = False
            Me.btnEliminarFraccionamiento.Visible = False
        End If
        Try
            Me.gvFraccionamiento.DataBind()
        Catch ex As Exception
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(HelperWeb.MensajeError(ex, "E00001"))
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"))
        End Try

    End Sub
    Private Sub MuestraPanelFraccionamiento(ByVal pbVisible As Boolean)
        Me.pnlGrillaFraccionamiento.Visible = Not pbVisible
        Me.pnlDetalleFraccionamiento.Visible = pbVisible

    End Sub

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)

    End Function

    Private Sub LimpiarControlesDetalleFraccionamiento()
        Me.nbMontoFraccionamiento.Text = ConstantesWeb.VACIO.ToString()
        Me.ddlCondicionEmbargoFraccionamiento.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlEntidadFinancieraFraccionamiento.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.calFechaEjecucionFraccionamiento.Text = Date.Today

    End Sub
#End Region

#Region "Funciones Recuperan Parametros"

    Private Function IdExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.expec_iIdExpediente.ToString())
        Return Id
    End Function

    Private Function IdMedidaCautelar() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar.ToString())
        Return Id
    End Function

    Private Function IdTipoMedidaCautelar() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_MedidaCautelar.atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar.ToString())
        Return Id
    End Function

#End Region

#Region "Metodos Formulario"
    Protected Sub ddlMoneda_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMoneda.SelectedIndexChanged
        Me.LlenarComboMontoTipoCambioDetalle(Date.Today)
    End Sub

    Protected Sub btnEliminarFraccionamiento_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminarFraccionamiento.Click
        If Me.hCodigoFraccionamiento.Value.Length > 0 Then
            Dim idCodigoFraccionamiento As Integer = Me.hCodigoFraccionamiento.Value
            Dim indice As Integer = 0
            For Each oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE As Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE In oBEPublic
                If oEntExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE.Eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento = idCodigoFraccionamiento Then
                    Exit For
                End If
                indice = indice + 1
            Next
            oBEPublic.Remove(oBEPublic(indice))
            LlenarGrillaPaginacionFraccionamiento(oBEPublic)
            LimpiarControlesDetalleFraccionamiento()
        Else
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeSeleccioneRegistro.ToString())
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro)
        End If
    End Sub
    Protected Sub btnAgregarFraccionamientoDetalle_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAgregarFraccionamientoDetalle.Click
        Me.MuestraPanelFraccionamiento(ConstantesWeb.VALORVERDADERO)
        ModoPaginaProcesoFraccionamiento = ConstantesWeb.ModoPagina.Nuevo.ToString
        Me.LimpiarControlesDetalleFraccionamiento()
    End Sub

#End Region

    Public Sub Modificar1() Implements IPaginaMantenimiento.Modificar

    End Sub

    Public Sub LlenarCombos1() Implements IPaginaBase.LlenarCombos

    End Sub
End Class

