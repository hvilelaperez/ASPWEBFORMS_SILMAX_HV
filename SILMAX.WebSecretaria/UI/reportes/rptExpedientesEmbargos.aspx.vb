Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptExpedientesEmbargos
    Inherits WebPaginaBase
    Implements IPaginaBase

#Region "Metodos Privados"
    Private Sub LlenarComboAreas()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)

        'HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        'HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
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

        MostrarCamposResultados()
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

    Private Sub MostrarCamposResultados()
        Dim Resultado As Integer = Convert.ToInt32(Me.ddlResultado.SelectedValue)

        Try
            Select Case Resultado
                Case 1 'CONSOLIDADO'
                    Label6.Visible = False
                    txtJuzgado.Visible = False

                    Label11.Visible = False
                    ddlTipoNota.Visible = False

                Case 2 'LISTADO DEL EXPEDIENTE'
                    Label6.Visible = True
                    txtJuzgado.Visible = True

                    Label11.Visible = True
                    ddlTipoNota.Visible = True

                Case 3 'DETALLE DEL EXPEDIENTE'
                    Label6.Visible = True
                    txtJuzgado.Visible = True

                    Label11.Visible = True
                    ddlTipoNota.Visible = True
            End Select

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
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

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("Resultado", GetType(String))
        DtParametros.Columns.Add("Cliente", GetType(String))
        DtParametros.Columns.Add("Banco", GetType(String))
        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("FechaEmision", GetType(String))
        DtParametros.Columns.Add("MemoInformativo", GetType(String))
        DtParametros.Columns.Add("Departamento", GetType(String))
        DtParametros.Columns.Add("TipoEmbargo", GetType(String))
        DtParametros.Columns.Add("CentroRecaudacion", GetType(String))
        DtParametros.Columns.Add("DocumentoRegistro", GetType(String))
        DtParametros.Columns.Add("Region", GetType(String))
        DtParametros.Columns.Add("TipoNota", GetType(String))
        DtParametros.Columns.Add("Demandado", GetType(String))
        DtParametros.Columns.Add("EstadoNota", GetType(String))
        DtParametros.Columns.Add("Distrito", GetType(String))
        DtParametros.Columns.Add("NroExpediente", GetType(String))
        DtParametros.Columns.Add("Demandante", GetType(String))
        DtParametros.Columns.Add("Juzgado", GetType(String))
        DtParametros.Columns.Add("Provincia", GetType(String))
        DtParametros.Columns.Add("Situacion", GetType(String))
        DtParametros.Columns.Add("Nrocuenta", GetType(String))
        DtParametros.Columns.Add("Asesor", GetType(String))
        DtParametros.Columns.Add("EstadoExpediente", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        row("Resultado") = Me.ddlResultado.SelectedItem.Text
        row("Cliente") = Me.ddlCampo1.SelectedItem.Text
        row("Banco") = Me.ddlBanco.SelectedItem.Text
        row("TipoExpediente") = Me.ddlTipoExpediente.SelectedItem.Text
        row("FechaEmision") = Me.FormatCadenaFecha()
        row("MemoInformativo") = Me.txtMemoInformativo.Text
        row("Departamento") = Me.ddlDepartamento.SelectedItem.Text
        row("TipoEmbargo") = Me.ddlTipoEmbargo.SelectedItem.Text
        row("CentroRecaudacion") = Me.ddlCampo1.SelectedItem.Text
        row("DocumentoRegistro") = Me.txtDocumentoRegistro.Text
        row("Region") = Me.ddlRegion.SelectedItem.Text
        row("TipoNota") = Me.ddlTipoNota.SelectedItem.Text()
        row("Demandado") = Me.ddlDemandado.SelectedItem.Text
        row("EstadoNota") = Me.ddlEstadoNota.SelectedItem.Text
        row("Distrito") = Me.ddlDistrito.SelectedItem.Text
        row("NroExpediente") = Me.txtNroExpediente.Text
        row("Demandante") = Me.txtDemandante.Text
        row("Juzgado") = Me.txtJuzgado.Text
        row("Provincia") = Me.ddlProvincia.SelectedItem.Text
        row("Situacion") = ""
        row("Nrocuenta") = Me.ddlCuentaCorriente.SelectedItem.Text
        row("Asesor") = Me.ddlAsesor.SelectedItem.Text
        row("EstadoExpediente") = Me.ddlAsesor.SelectedItem.Text

        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Function FormatCadenaFecha() As String
        Dim Cadena As String = Nothing

        If calFechaEmisionInicio.SelectedValue.HasValue Then
            Cadena = Mid(calFechaEmisionInicio.SelectedValue.Value.ToString(), 1, 10)
        End If

        If calFechaEmisionFin.SelectedValue.HasValue Then
            Cadena += " del al " + Mid(calFechaEmisionFin.SelectedValue.Value.ToString(), 1, 10)
        End If

        Return Cadena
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

    Protected Sub ddlResultado_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlResultado.SelectedIndexChanged
        MostrarCamposResultados()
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
        Dim tablc_iIdCodigoTipoEmbargo, agtec_iIdAreaGestion_TipoExpediente As Integer
        Dim expec_vNumeroExpediente, peemc_vNombrePersonaEmpresa, peemc_vDemandante, eatmc_vNumeroDocumento, eatec_vJuzgado, regic_vIdRegion, ubigc_vIdProvincia, eatmc_vDescripcion, ubigc_vIdDepartamento, ubigc_vIdDistrito As String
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
        Return oBeReporteGeneral.Reporte_Embargos(tablc_iIdCodigoTipoEmbargo, expec_vNumeroExpediente, peemc_vNombrePersonaEmpresa, tablc_iIdCodigoCentroRecaudacion, peemc_vDemandante, tablc_iIdCodigoPersonaEmpresa, eatmc_vNumeroDocumento, entic_iIdEntidadDependencia, eatec_vJuzgado, agtec_iIdAreaGestion_TipoExpediente, regic_vIdRegion, ubigc_vIdProvincia, tablc_iIdCodigoEstadoExpediente, tablc_iIdCodigoTipoNota, eatmc_dFechaMedidaCautelarInicio, eatmc_dFechaMedidaCautelarFin, peemc_iIdPersonaEmpresa, eatmc_vDescripcion, entcc_iIdEntidadDependencia_CuentaCorriente, aagtc_iIdAsesor_AreaGestion_TipoExpediente, ubigc_vIdDepartamento, ubigc_vIdDistrito, tablc_iIdCodigoEstadoNota)

    End Function

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If Me.ValidarFiltros() Then
                Dim DtParametros As DataTable = Me.CargarParametros()

                Dim DtEmbargos As DataTable = Me.ListarDatos()

                Select Case Me.ddlResultado.SelectedValue
                    Case 1 'Consolidado
                        Select Case Me.ddlTipoEmbargo.SelectedValue
                            Case "1" 'Banco
                                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "rptEmbargos_Consolidados_Banco.rdlc", "dsExpedienteEmbargo", DtParametros, DtEmbargos)
                                'Case "2" 'Centro de Recaudacion
                                '    HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptNotasCentrosRecaudacion.rdlc", "dsNotas", DtDetalle)
                            Case "3" 'Cliente
                                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "rptEmbargos_Consolidados_Cliente.rdlc", "dsExpedienteEmbargo", DtParametros, DtEmbargos)
                            Case Else
                                Me.ReportViewer1.Visible = False
                        End Select
                    Case 2 'Detalle Expediente
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "rptEmbargos_DetalleExpediente.rdlc", "dsExpedienteEmbargo", DtParametros, DtEmbargos)
                    Case 3 'Listado Expediente
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "rptEmbargos_ListadoExpediente.rdlc", "dsExpedienteEmbargo", DtParametros, DtEmbargos)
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
