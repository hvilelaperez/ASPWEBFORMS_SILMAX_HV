Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_reportes_frmReporteHonorariosEspeciales
    Inherits WebPaginaBase
    Implements IPaginaBase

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
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpedientes(Convert.ToInt32(IIf(Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno, "-2", Me.ddlArea.SelectedValue)))
        Me.LlenarComboEmpresa()
        Me.LlenarComboInstancia(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue))
        Me.LlenarComboAsesor()
        Me.LlenarComboAsuntos(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue))
        Me.LlenarComboMoneda()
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

        Return True
    End Function
#End Region

#Region "Métodos Privados"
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

    Private Sub LlenarComboEmpresa()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim Dt As DataTable = oBePersonaEmpresa.ListarTipoPersonaFacturada()

        Me.ddlEmpresa.DataSource = Dt
        Me.ddlEmpresa.DataValueField = Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()
        Me.ddlEmpresa.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()
        Me.ddlEmpresa.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlEmpresa)
    End Sub

    Private Sub LlenarComboInstancia(ByVal IdTipoExpediente As Integer)
        Me.ddlInstancia.Items.Clear()
        Dim oBeAreaGestion_TipoExpediente_Instancia As New BeAreaGestion_TipoExpediente_Instancia
        Dim Dt As DataTable = oBeAreaGestion_TipoExpediente_Instancia.Listar_Detalle(IdTipoExpediente, Nothing, 1)

        Me.ddlInstancia.DataSource = Dt
        Me.ddlInstancia.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_Instancia.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString()
        Me.ddlInstancia.DataTextField = Enumeradores.colAreaGestion_TipoExpediente_Instancia.vInstancia.ToString()
        Me.ddlInstancia.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlInstancia)
    End Sub

    Private Sub LlenarComboAsesor()
        Me.ddlAsesor.Items.Clear()
        Me.listAsesor.Items.Clear()

        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim Dt As DataTable = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, IIf(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) = ConstantesWeb.ValorConstanteMenosUno, "-2", Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)), ConstantesWeb.ValorConstanteMenosUno)

        Me.ddlAsesor.DataSource = Dt
        Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
    End Sub

    Private Sub LlenarComboAsuntos(ByVal IdTipoExpediente As Integer)
        Me.ddlAsunto.Items.Clear()
        Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAsunto_AreaGestion_TipoExpediente.Listar(Convert.ToInt32(IdTipoExpediente))

        Me.ddlAsunto.DataSource = dt
        Me.ddlAsunto.DataValueField = Enumeradores.colAsunto_AreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Me.ddlAsunto.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlAsunto.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)
    End Sub

    Private Sub LlenarComboMoneda()
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
    End Sub

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("Asesor", GetType(String))
        DtParametros.Columns.Add("Instancia", GetType(String))
        DtParametros.Columns.Add("Empresa", GetType(String))
        DtParametros.Columns.Add("Moneda", GetType(String))
        DtParametros.Columns.Add("MontoTotalMayor", GetType(Decimal))
        DtParametros.Columns.Add("Rol", GetType(String))
        DtParametros.Columns.Add("Asunto", GetType(String))
        DtParametros.Columns.Add("MontoPagadoMayor", GetType(Decimal))

        Dim row As DataRow = DtParametros.NewRow()
        row("TipoExpediente") = Me.ddlTipoExpediente.SelectedItem.Text
        row("Asesor") = IIf(Me.listAsesor.Items.Count > 0, HelperWeb.CadenaConcatenada(Me.listAsesor), "-").ToString()
        row("Instancia") = Me.ddlInstancia.SelectedItem.Text
        row("Empresa") = IIf(Me.listEmpresa.Items.Count > 0, HelperWeb.CadenaConcatenada(Me.listEmpresa), "-").ToString()
        row("Moneda") = Me.ddlMoneda.SelectedItem.Text
        row("MontoTotalMayor") = IIf(Len(Trim(Me.txtMontoTotalMayor.Text)) > 0, Trim(Me.txtMontoTotalMayor.Text), DBNull.Value)
        row("Rol") = IIf(Me.rbDemandante.Checked = True, "Demandantes", "Demandados").ToString()
        row("Asunto") = Me.ddlAsunto.SelectedItem.Text
        row("MontoPagadoMayor") = IIf(Len(Trim(Me.txtMontoPagadoMayor.Text)) > 0, Trim(Me.txtMontoPagadoMayor.Text), DBNull.Value)
        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Function ListarDatos() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente, tablc_iIdCodigoLitigante, tablc_iIdCodigoMoneda As Integer
        Dim peemc_iIdPersonaEmpresa As String = Nothing
        Dim asesc_iIdAsesor As String = Nothing
        Dim ateic_iIdAreaGestion_TipoExpediente_Intancia, aatec_iIdAsunto_AreaGestion_TipoExpediente As Nullable(Of Integer)
        Dim eahec_nMontoTotalMayor, eahec_nMontoPagadoMayor As Nullable(Of Decimal)

        If Me.ddlTipoExpediente.SelectedValue <> "-1" Then agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
        tablc_iIdCodigoLitigante = Convert.ToInt32(IIf(Me.rbDemandante.Checked = True, 1, 2))
        If Me.listEmpresa.Items.Count > 0 Then peemc_iIdPersonaEmpresa = HelperWeb.CadenaConcatenada(Me.listEmpresa)
        If Me.ddlInstancia.SelectedValue <> "-1" Then ateic_iIdAreaGestion_TipoExpediente_Intancia = Convert.ToInt32(Me.ddlInstancia.SelectedValue)
        tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        If Len(Trim(Me.txtMontoTotalMayor.Text)) > 0 Then eahec_nMontoTotalMayor = Convert.ToDecimal(Trim(Me.txtMontoTotalMayor.Text))
        If Me.listAsesor.Items.Count > 0 Then asesc_iIdAsesor = HelperWeb.CadenaConcatenada(Me.listAsesor)
        If Me.ddlAsunto.SelectedValue <> "-1" Then aatec_iIdAsunto_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAsunto.SelectedValue)
        If Len(Trim(Me.txtMontoPagadoMayor.Text)) > 0 Then eahec_nMontoPagadoMayor = Convert.ToDecimal(Trim(Me.txtMontoPagadoMayor.Text))

        Dim oBeReporteGeneral As New BeReporteGeneral()
        Return oBeReporteGeneral.Reporte_Honorarios_Especiales(agtec_iIdAreaGestion_TipoExpediente, tablc_iIdCodigoLitigante, peemc_iIdPersonaEmpresa, ateic_iIdAreaGestion_TipoExpediente_Intancia, tablc_iIdCodigoMoneda, eahec_nMontoTotalMayor, asesc_iIdAsesor, aatec_iIdAsunto_AreaGestion_TipoExpediente, eahec_nMontoPagadoMayor)
    End Function

    Private Sub LimpiarFiltros(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_SelectedIndexChanged(sender, e)
        Me.ddlEmpresa.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.listEmpresa.Items.Clear()
        Me.ddlMoneda.SelectedIndex = 0
        Me.txtMontoTotalMayor.Text = ""
        Me.txtMontoPagadoMayor.Text = ""
        Me.ReportViewer1.Visible = False
    End Sub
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

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.LlenarComboInstancia(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue))
            Me.LlenarComboAsesor()
            Me.LlenarComboAsuntos(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue))

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub bntAdicionarEmpresa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntAdicionarEmpresa.Click
        Try
            If Me.ddlEmpresa.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.listEmpresa.Items.FindByValue(Me.ddlEmpresa.SelectedValue)
                If oListItem Is Nothing Then
                    Dim Item As New ListItem(Me.ddlEmpresa.SelectedItem.Text, Me.ddlEmpresa.SelectedValue)
                    Me.listEmpresa.Items.Add(Item)
                Else
                    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
                End If
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub bntQuitarEmpresa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntQuitarEmpresa.Click
        Try
            If ((Me.listEmpresa.Items.Count > 0) AndAlso (Me.listEmpresa.SelectedIndex > -1)) Then
                Me.listEmpresa.Items.RemoveAt(Me.listEmpresa.SelectedIndex)
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub bntAdicionarAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntAdicionarAsesor.Click
        Try
            If Me.ddlAsesor.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.listAsesor.Items.FindByValue(Me.ddlAsesor.SelectedValue)
                If oListItem Is Nothing Then
                    Dim Item As New ListItem(Me.ddlAsesor.SelectedItem.Text, Me.ddlAsesor.SelectedValue)
                    Me.listAsesor.Items.Add(Item)
                Else
                    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
                End If
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub bntQuitarAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntQuitarAsesor.Click
        Try
            If ((Me.listAsesor.Items.Count > 0) AndAlso (Me.listAsesor.SelectedIndex > -1)) Then
                Me.listAsesor.Items.RemoveAt(Me.listAsesor.SelectedIndex)
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If Me.ValidarFiltros() Then
                Dim DtParametros As DataTable = Me.CargarParametros()
                Dim DtDetalle As DataTable = Me.ListarDatos()
                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptHonorariosEspeciales.rdlc", "dsHonorariosEspeciales", DtParametros, DtDetalle)
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.LimpiarFiltros(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
End Class
