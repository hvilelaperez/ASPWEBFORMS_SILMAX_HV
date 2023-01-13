Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_reportes_frmReporteNotas
    Inherits WebPaginaBase
    Implements IPaginaBase

#Region "Metodos Privados"
    Private Sub LlenarComboAreas()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
    End Sub

    Private Sub LlenarComboTipoExpedientes(ByVal IdArea As Integer)
        Me.ddlTipoExpediente.Items.Clear()

        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(Convert.ToInt32(IdArea), Nothing)

        Me.ddlTipoExpediente.DataSource = dt
        Me.ddlTipoExpediente.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Me.ddlTipoExpediente.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoExpediente.DataBind()

        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExpediente)
    End Sub

    Private Sub LlenarComboAsesor(ByVal pIntIdAreaGestion_TipoExpediente As Integer)
        Me.ddlAsesor.Items.Clear()

        Dim oBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim Dt As DataTable = oBeAsesor_AreaGestion_TipoExpediente.Listar(-1, pIntIdAreaGestion_TipoExpediente, -1)

        Me.ddlAsesor.DataSource = Dt
        Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
    End Sub

    Private Sub LLenarComboTipoEmbargo()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoEmbargo, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Embargo)
    End Sub

    Private Sub LlenarComboCentrosRecaudacion()
        HelperWeb.LlenarComboTablaTablas(Me.ddlCampo1, Enumeradores.Cabecera_Tabla_Tablas.Centros_Recaudacion)
        HelperWeb.ComboAddItemTodos(Me.ddlCampo1)
    End Sub

    Private Sub LlenarComboTipoDemandante()
        Dim oBeTablaTablas As New BeTablaTablas
        Dim Dt As DataTable = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Empresa, -1, Nothing)
        Dim row As DataRow() = Dt.Select(Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString() & "='3'")
        row(0).Delete()

        Me.ddlTipoDemandante.DataSource = Dt
        Me.ddlTipoDemandante.DataValueField = Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString()
        Me.ddlTipoDemandante.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoDemandante.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlTipoDemandante)
    End Sub

    Private Sub LlenarComboDemandado()
        Me.ddlDemandado.Items.Clear()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersonaFacturada()
        Me.ddlDemandado.DataSource = dt
        Me.ddlDemandado.DataValueField = Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()
        Me.ddlDemandado.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()
        Me.ddlDemandado.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlDemandado)
    End Sub

    Private Sub LlenarComboRegion()
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarRegiones()
        HelperWeb.LlenarCombo(Me.ddlRegion, Enumeradores.colRegion.regic_vIdRegion.ToString(), Enumeradores.colRegion.regic_vNombre_Region.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlRegion)
    End Sub

    Private Sub LlenarComboDepartamento(ByVal IdRegion As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarDepartamentos(IdRegion)
        HelperWeb.LlenarCombo(Me.ddlDepartamento, Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString(), Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDepartamento)
    End Sub

    Private Sub LlenarComboProvincia(ByVal IdDepartamento As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarProvincias(IdDepartamento)
        HelperWeb.LlenarCombo(Me.ddlProvincia, Enumeradores.colProvincias.vproc_vIdProvincia.ToString(), Enumeradores.colProvincias.vproc_vNombre.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlProvincia)
    End Sub

    Private Sub LlenarComboDistrito(ByVal IdDepartamento As String, ByVal IdProvincia As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarDistritos(IdDepartamento, IdProvincia)
        HelperWeb.LlenarCombo(Me.ddlDistrito, Enumeradores.colDistritos.vdisc_vIdDistrito.ToString(), Enumeradores.colDistritos.vdisc_vNombre.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDistrito)
    End Sub

    Private Sub LlenarComboEstadoExpediente()
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstadoExpediente, Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente)
        HelperWeb.ComboAddItemTodos(Me.ddlEstadoExpediente)
    End Sub

    Private Sub LlenarComboEstadoNota()
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstadoNota, Enumeradores.Cabecera_Tabla_Tablas.Estado_Nota)
        HelperWeb.ComboAddItemTodos(Me.ddlEstadoNota)
    End Sub

    Private Sub LlenarComboTipoNota()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoNota, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Nota)
        HelperWeb.ComboAddItemTodos(Me.ddlTipoNota)
    End Sub

    Private Sub LlenarComboBanco()
        Me.ddlBanco.Items.Clear()
        Dim oBeEntidadDependencia As New BeEntidadDependencia()
        Dim Dt As DataTable = oBeEntidadDependencia.Listar()

        Me.ddlBanco.DataSource = Dt
        Me.ddlBanco.DataValueField = Enumeradores.colEntidadDependencia.entic_iIdEntidadDependencia.ToString()
        Me.ddlBanco.DataTextField = Enumeradores.colEntidadDependencia.entic_vNombreEntidadDependencia.ToString()
        Me.ddlBanco.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlBanco)
    End Sub

    Private Sub LlenarComboNroCuenta(ByVal pIntEntic_iIdEntidadDependencia As Integer)
        Me.ddlCuentaCorriente.Items.Clear()
        Dim oBeEntidadDependencia_CuentaCorriente As New BeEntidadDependencia_CuentaCorriente()
        Dim Dt As DataTable = oBeEntidadDependencia_CuentaCorriente.Listar(pIntEntic_iIdEntidadDependencia)

        Me.ddlCuentaCorriente.DataSource = Dt
        Me.ddlCuentaCorriente.DataValueField = Enumeradores.colEntidadDependencia_CuentaCorriente.entcc_iIdEntidadDependencia_CuentaCorriente.ToString()
        Me.ddlCuentaCorriente.DataTextField = Enumeradores.colEntidadDependencia_CuentaCorriente.entcc_vNumeroCuenta.ToString()
        Me.ddlCuentaCorriente.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlCuentaCorriente)
    End Sub

    Private Sub LimìarFiltros(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_SelectedIndexChanged(sender, e)
        Me.ddlTipoEmbargo.SelectedIndex = 0
        Me.txtNroExpediente.Text = ConstantesWeb.VACIO
        Me.ddlCampo1.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.txtCampo1.Text = ConstantesWeb.VACIO
        Me.txtDemandante.Text = ConstantesWeb.VACIO
        Me.ddlTipoDemandante.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlBanco.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlBanco_SelectedIndexChanged(sender, e)
        Me.txtDocumentoRegistro.Text = ConstantesWeb.VACIO
        Me.txtJuzgado.Text = ConstantesWeb.VACIO
        Me.ddlRegion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlRegion_SelectedIndexChanged(sender, e)
        Me.ddlEstadoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlTipoNota.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.calFechaEmisionInicio.Clear()
        Me.calFechaEmisionFin.Clear()
        Me.ddlDemandado.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlCuentaCorriente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.txtMemoInformativo.Text = ConstantesWeb.VACIO
        Me.ddlEstadoNota.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ReportViewer1.Visible = False
    End Sub
#End Region

#Region "IPaginaBase "
    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpedientes(Convert.ToInt32(IIf(Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno, "-2", Me.ddlArea.SelectedValue)))
        Me.LlenarComboAsesor(Convert.ToInt32(IIf(Me.ddlTipoExpediente.SelectedValue = "-1", "-2", Me.ddlTipoExpediente.SelectedValue)))
        Me.LLenarComboTipoEmbargo()
        Me.LlenarComboCentrosRecaudacion()
        Me.LlenarComboTipoDemandante()
        Me.LlenarComboDemandado()
        Me.LlenarComboRegion()
        Me.LlenarComboDepartamento(Me.ddlRegion.SelectedValue)
        Me.LlenarComboProvincia(Me.ddlDepartamento.SelectedValue)
        Me.LlenarComboDistrito(Me.ddlDepartamento.SelectedValue, Me.ddlProvincia.SelectedValue)
        Me.LlenarComboEstadoExpediente()
        Me.LlenarComboEstadoNota()
        Me.LlenarComboTipoNota()
        Me.LlenarComboBanco()
        Me.LlenarComboNroCuenta(Convert.ToInt32(Me.ddlBanco.SelectedValue))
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
        Me.rfvAreaExpediente.ErrorMessage = "Falta Seleccionar el Area de Gestion"
        Me.rfvAreaExpediente.ToolTip = Me.rfvAreaExpediente.ErrorMessage
        Me.rfvAreaExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvTipoExpediente.ErrorMessage = "Falta Seleccionar el Tipo de Expediente"
        Me.rfvTipoExpediente.ToolTip = Me.rfvTipoExpediente.ErrorMessage
        Me.rfvTipoExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript

    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros
        If Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvAreaExpediente.ErrorMessage)
            Return False
        End If

        If Me.ddlTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvTipoExpediente.ErrorMessage)
            Return False
        End If

        If Me.calFechaEmisionInicio.SelectedValue.HasValue = False And Me.calFechaEmisionFin.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de inicio")
            Return False
        End If

        If Me.calFechaEmisionFin.SelectedValue.HasValue = False And Me.calFechaEmisionInicio.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de fin")
            Return False
        End If

        If Me.calFechaEmisionInicio.SelectedValue.HasValue And Me.calFechaEmisionFin.SelectedValue.HasValue Then
            If Me.calFechaEmisionInicio.SelectedValue.Value > Me.calFechaEmisionFin.SelectedValue.Value Then
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("La fecha de inicio no puede ser mayor a la fecha fin")
                Return False
            End If
        End If

        Return True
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

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.LlenarComboTipoExpedientes(Convert.ToInt32(IIf(Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno, "-2", Me.ddlArea.SelectedValue)))
            Me.ddlTipoExpediente_SelectedIndexChanged(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlTipoEmbargo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoEmbargo.SelectedIndexChanged
        Dim TipoEmbargo As Integer = Convert.ToInt32(Me.ddlTipoEmbargo.SelectedValue)

        Try
            Select Case TipoEmbargo
                Case 1 'Bancos'
                    Me.Label5.Text = "Banco:"
                    Me.ddlBanco.Visible = True
                    Me.txtDocumentoRegistro.Visible = False
                    Me.Label11.Text = "Tipo de Nota:"
                    Me.Label14.Text = "Nro. De Cuenta:"
                    Me.ddlCuentaCorriente.Visible = True
                    Me.txtMemoInformativo.Visible = False
                    Me.trFila1.Visible = False

                Case 2 'Centros de Recaudacion'
                    Me.Label3.Text = "Centros De Recaudacion:"
                    Me.ddlCampo1.Visible = True
                    Me.txtCampo1.Visible = False
                    Me.Label5.Text = "Documento de Registro:"
                    Me.ddlBanco.Visible = False
                    Me.txtDocumentoRegistro.Visible = True
                    Me.Label11.Text = "Situacion:"
                    Me.Label14.Text = "Memo Informativo:"
                    Me.ddlCuentaCorriente.Visible = False
                    Me.txtMemoInformativo.Visible = True
                    Me.trFila1.Visible = True

                Case 3 'Clientes'
                    Me.Label3.Text = "Cliente:"
                    Me.ddlCampo1.Visible = False
                    Me.txtCampo1.Visible = True
                    Me.Label5.Text = "Documento de Registro:"
                    Me.ddlBanco.Visible = False
                    Me.txtDocumentoRegistro.Visible = True
                    Me.Label11.Text = "Situacion:"
                    Me.Label14.Text = "Memo Informativo:"
                    Me.ddlCuentaCorriente.Visible = False
                    Me.txtMemoInformativo.Visible = True
                    Me.trFila1.Visible = True

                Case 4 'Montos Duplicados'
                    Me.Label5.Text = "Documento de Registro:"
                    Me.ddlBanco.Visible = False
                    Me.txtDocumentoRegistro.Visible = True
                    Me.Label11.Text = "Situacion:"
                    Me.Label14.Text = "Memo Informativo:"
                    Me.ddlCuentaCorriente.Visible = False
                    Me.txtMemoInformativo.Visible = True
                    Me.trFila1.Visible = False
            End Select

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlBanco_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlBanco.SelectedIndexChanged
        Try
            Me.LlenarComboNroCuenta(Convert.ToInt32(Me.ddlBanco.SelectedValue))

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.LlenarComboAsesor(Convert.ToInt32(IIf(Me.ddlTipoExpediente.SelectedValue = "-1", "-2", Me.ddlTipoExpediente.SelectedValue)))

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlRegion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRegion.SelectedIndexChanged
        Try
            Me.LlenarComboDepartamento(Me.ddlRegion.SelectedValue)
            Me.ddlDepartamento_SelectedIndexChanged(sender, e)
            Me.ddlProvincia_SelectedIndexChanged(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlDepartamento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDepartamento.SelectedIndexChanged
        Try
            Me.LlenarComboProvincia(Me.ddlDepartamento.SelectedValue)
            Me.ddlProvincia_SelectedIndexChanged(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlProvincia_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProvincia.SelectedIndexChanged
        Try
            Me.LlenarComboDistrito(Me.ddlDepartamento.SelectedValue, Me.ddlProvincia.SelectedValue)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Private Function ListarDatos() As DataTable
        Dim tablc_iIdCodigoTipoEmbargo As Integer = Nothing
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer = Nothing
        Dim expec_vNumeroExpediente As String = Nothing
        Dim peemc_vNombrePersonaEmpresa As String = Nothing
        Dim peemc_vDemandante As String = Nothing
        Dim eatmc_vNumeroDocumento As String = Nothing
        Dim eatec_vJuzgado As String = Nothing
        Dim regic_vIdRegion As String = Nothing
        Dim ubigc_vIdProvincia As String = Nothing
        Dim eatmc_vDescripcion As String = Nothing
        Dim ubigc_vIdDepartamento As String = Nothing
        Dim ubigc_vIdDistrito As String = Nothing
        Dim tablc_iIdCodigoCentroRecaudacion, tablc_iIdCodigoPersonaEmpresa, entic_iIdEntidadDependencia, tablc_iIdCodigoEstadoExpediente, tablc_iIdCodigoTipoNota, peemc_iIdPersonaEmpresa, entcc_iIdEntidadDependencia_CuentaCorriente, tablc_iIdCodigoEstadoNota, aagtc_iIdAsesor_AreaGestion_TipoExpediente As Nullable(Of Integer)
        Dim eatmc_dFechaMedidaCautelarInicio, eatmc_dFechaMedidaCautelarFin As Nullable(Of DateTime)

        tablc_iIdCodigoTipoEmbargo = Convert.ToInt32(Me.ddlTipoEmbargo.SelectedValue)
        If Len(Trim(Me.txtNroExpediente.Text)) > 0 Then expec_vNumeroExpediente = Trim(Me.txtNroExpediente.Text)
        If Len(Trim(Me.txtCampo1.Text)) > 0 Then peemc_vNombrePersonaEmpresa = Trim(Me.txtCampo1.Text)
        If Me.ddlCampo1.SelectedValue <> "-1" Then tablc_iIdCodigoCentroRecaudacion = Convert.ToInt32(Me.ddlCampo1.SelectedValue)
        If Len(Trim(Me.txtDemandante.Text)) > 0 Then peemc_vDemandante = Trim(Me.txtDemandante.Text)
        If Me.ddlTipoDemandante.SelectedValue <> "-1" Then tablc_iIdCodigoPersonaEmpresa = Convert.ToInt32(Me.ddlTipoDemandante.SelectedValue)
        If Len(Trim(Me.txtDocumentoRegistro.Text)) > 0 Then eatmc_vNumeroDocumento = Trim(Me.txtDocumentoRegistro.Text)
        If Me.ddlBanco.SelectedValue <> "-1" Then entic_iIdEntidadDependencia = Convert.ToInt32(Me.ddlBanco.SelectedValue)
        If Len(Trim(Me.txtJuzgado.Text)) > 0 Then eatec_vJuzgado = Trim(Me.txtJuzgado.Text)
        agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
        If Me.ddlRegion.SelectedValue <> "-1" Then regic_vIdRegion = Me.ddlRegion.SelectedValue
        If Me.ddlProvincia.SelectedValue <> "-1" Then ubigc_vIdProvincia = Me.ddlProvincia.SelectedValue
        If Me.ddlEstadoExpediente.SelectedValue <> "-1" Then tablc_iIdCodigoEstadoExpediente = Convert.ToInt32(Me.ddlEstadoExpediente.SelectedValue)
        If Me.ddlTipoNota.SelectedValue <> "-1" Then tablc_iIdCodigoTipoNota = Convert.ToInt32(Me.ddlTipoNota.SelectedValue)
        If Me.calFechaEmisionInicio.SelectedValue.HasValue Then eatmc_dFechaMedidaCautelarInicio = Me.calFechaEmisionInicio.SelectedValue
        If Me.calFechaEmisionFin.SelectedValue.HasValue Then eatmc_dFechaMedidaCautelarFin = Me.calFechaEmisionFin.SelectedValue
        If Me.ddlDemandado.SelectedValue <> "-1" Then peemc_iIdPersonaEmpresa = Convert.ToInt32(Me.ddlDemandado.SelectedValue)
        If Len(Trim(Me.txtMemoInformativo.Text)) > 0 Then eatmc_vDescripcion = Trim(Me.txtMemoInformativo.Text)
        If Me.ddlCuentaCorriente.SelectedValue <> "-1" Then entcc_iIdEntidadDependencia_CuentaCorriente = Convert.ToInt32(Me.ddlCuentaCorriente.SelectedValue)
        If Me.ddlEstadoNota.SelectedValue <> "-1" Then tablc_iIdCodigoEstadoNota = Convert.ToInt32(Me.ddlEstadoNota.SelectedValue)
        If Me.ddlAsesor.SelectedValue <> "-1" Then aagtc_iIdAsesor_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAsesor.SelectedValue)
        If Me.ddlDepartamento.SelectedValue <> "-1" Then ubigc_vIdDepartamento = Me.ddlDepartamento.SelectedValue
        If Me.ddlDistrito.SelectedValue <> "-1" Then ubigc_vIdDistrito = Me.ddlDistrito.SelectedValue

        Dim oBeReporteGeneral As New BeReporteGeneral()
        Return oBeReporteGeneral.Reporte_Notas(tablc_iIdCodigoTipoEmbargo, expec_vNumeroExpediente, peemc_vNombrePersonaEmpresa, tablc_iIdCodigoCentroRecaudacion, peemc_vDemandante, tablc_iIdCodigoPersonaEmpresa, eatmc_vNumeroDocumento, entic_iIdEntidadDependencia, eatec_vJuzgado, agtec_iIdAreaGestion_TipoExpediente, regic_vIdRegion, ubigc_vIdProvincia, tablc_iIdCodigoEstadoExpediente, tablc_iIdCodigoTipoNota, eatmc_dFechaMedidaCautelarInicio, eatmc_dFechaMedidaCautelarFin, peemc_iIdPersonaEmpresa, eatmc_vDescripcion, entcc_iIdEntidadDependencia_CuentaCorriente, aagtc_iIdAsesor_AreaGestion_TipoExpediente, ubigc_vIdDepartamento, ubigc_vIdDistrito, tablc_iIdCodigoEstadoNota)
    End Function

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If Me.ValidarFiltros() Then
                Dim DtDetalle As DataTable = Me.ListarDatos()

                Select Case Me.ddlTipoEmbargo.SelectedValue
                    Case "1"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptNotasBanco.rdlc", "dsNotas", DtDetalle)
                    Case "2"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptNotasCentrosRecaudacion.rdlc", "dsNotas", DtDetalle)
                    Case "3"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptNotasClientes.rdlc", "dsNotas", DtDetalle)
                    Case Else
                        Me.ReportViewer1.Visible = False
                End Select
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.LimìarFiltros(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
End Class
