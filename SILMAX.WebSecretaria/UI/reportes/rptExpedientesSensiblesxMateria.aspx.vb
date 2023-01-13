Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_reportes_rptExpedientesSensiblesxMateria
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
        Me.LlenarComboFormaFinalizacion()
        Me.LlenarComboEmpresa()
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
        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "../webForm/frmSeleccionLocalidad.aspx", Me.btnActualizarLista, ConstantesWeb.ModoPagina.Nuevo)
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 380, 170, 80, 300, False, False)

        Me.btnAdicionarLocalidad.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

        Me.rfvAreaExpediente.ErrorMessage = "Falta Seleccionar el Area de Gestion"
        Me.rfvAreaExpediente.ToolTip = Me.rfvAreaExpediente.ErrorMessage
        Me.rfvAreaExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvTipoExpediente.ErrorMessage = "Falta Seleccionar el Tipo de Expediente"
        Me.rfvTipoExpediente.ToolTip = Me.rfvTipoExpediente.ErrorMessage
        Me.rfvTipoExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBoton(Me.btnActualizarLista)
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

    Private Sub LlenarComboFormaFinalizacion()
        Me.listFormaFinalizacion.Items.Clear()
        Me.ddlFormaFinalizacion.Items.Clear()

        Dim oBeAreaGestion_TipoExpediente_FormaFinalizacion As New BeAreaGestion_TipoExpediente_FormaFinalizacion
        Dim Dt As DataTable = oBeAreaGestion_TipoExpediente_FormaFinalizacion.Listar_Detalle(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue), Nothing, 1)

        Me.ddlFormaFinalizacion.DataSource = Dt
        Me.ddlFormaFinalizacion.DataValueField = Enumeradores.colAreagestion_Tipoexpediente_Formafinalizacion.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.ToString()
        Me.ddlFormaFinalizacion.DataTextField = Enumeradores.colAreagestion_Tipoexpediente_Formafinalizacion.vFormaFinalizada.ToString()
        Me.ddlFormaFinalizacion.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlFormaFinalizacion)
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

    Private Sub LlenarComboMoneda()
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
    End Sub

    Private Sub LimpiarFiltros(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_SelectedIndexChanged(sender, e)
        Me.ddlFormaFinalizacion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlEmpresa.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.listEmpresa.Items.Clear()
        Me.listLocalidad.Items.Clear()
        Me.ddlMoneda.SelectedIndex = 0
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
            Me.LlenarComboFormaFinalizacion()
            
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub bntAdicionarFinalizacion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntAdicionarFinalizacion.Click
        Try
            If Me.ddlFormaFinalizacion.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.listFormaFinalizacion.Items.FindByValue(Me.ddlFormaFinalizacion.SelectedValue)
                If oListItem Is Nothing Then
                    Dim Item As New ListItem(Me.ddlFormaFinalizacion.SelectedItem.Text, Me.ddlFormaFinalizacion.SelectedValue)
                    Me.listFormaFinalizacion.Items.Add(Item)
                Else
                    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
                End If
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub bntQuitarFinalizacion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntQuitarFinalizacion.Click
        Try
            If ((Me.listFormaFinalizacion.Items.Count > 0) AndAlso (Me.listFormaFinalizacion.SelectedIndex > -1)) Then
                Me.listFormaFinalizacion.Items.RemoveAt(Me.listFormaFinalizacion.SelectedIndex)
            End If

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

    Protected Sub btnActualizarLista_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarLista.Click
        Dim retorno As Integer = HelperWeb.AddItemListBoxSeleccionarLocalidad(Me.listLocalidad)
        If (retorno < 0) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
        End If
    End Sub

    Protected Sub btnQuitarLocalidad_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnQuitarLocalidad.Click
        If ((Me.listLocalidad.Items.Count > 0) AndAlso (Me.listLocalidad.SelectedIndex > -1)) Then
            Me.listLocalidad.Items.RemoveAt(Me.listLocalidad.SelectedIndex)
        End If
    End Sub

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("Finalizacion", GetType(String))
        DtParametros.Columns.Add("Empresa", GetType(String))
        DtParametros.Columns.Add("Moneda", GetType(String))
        DtParametros.Columns.Add("CodigoMoneda", GetType(Integer))
        DtParametros.Columns.Add("Localidad", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        row("TipoExpediente") = Me.ddlTipoExpediente.SelectedItem.Text
        row("Finalizacion") = HelperWeb.CadenaConcatenada(Me.listFormaFinalizacion, ",")
        row("Empresa") = HelperWeb.CadenaConcatenada(Me.listEmpresa, ",")
        row("Moneda") = Me.ddlMoneda.SelectedItem.Text
        row("CodigoMoneda") = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        row("Localidad") = HelperWeb.CadenaConcatenada(Me.listLocalidad, ",")
        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Function ListarDatos() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer
        Dim atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion As String = Nothing
        Dim peemc_iIdPersonaEmpresa As String = Nothing
        Dim ubigc_vIdLocalidad As String = Nothing
        Dim tablc_iCodigoMoneda As Integer

        agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
        If Me.listFormaFinalizacion.Items.Count > 0 Then atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion = HelperWeb.CadenaConcatenada(Me.listFormaFinalizacion)
        If Me.listEmpresa.Items.Count > 0 Then peemc_iIdPersonaEmpresa = HelperWeb.CadenaConcatenada(Me.listEmpresa)
        If Me.listLocalidad.Items.Count > 0 Then ubigc_vIdLocalidad = HelperWeb.CadenaConcatenada(Me.listLocalidad)
        tablc_iCodigoMoneda = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        
        Dim oBeReporteGeneral As New BeReporteGeneral()
        Return oBeReporteGeneral.Reporte_Expedientes_Sensibles_Materia(agtec_iIdAreaGestion_TipoExpediente, atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion, peemc_iIdPersonaEmpresa, ubigc_vIdLocalidad, tablc_iCodigoMoneda, 1)
    End Function

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If Me.ValidarFiltros() Then
                Dim DtParametros As DataTable = Me.CargarParametros()
                Dim DtDetalle As DataTable = Me.ListarDatos()

                Select Case Me.ddlAgrupar.SelectedValue
                    Case "1"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptExpedientesSensiblesMateria.rdlc", "dsExpedientesSensiblesMateria", DtParametros, DtDetalle)
                    Case "2"
                        HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptExpedientesSensiblesMateriaFinalizacion.rdlc", "dsExpedientesSensiblesMateria", DtParametros, DtDetalle)
                End Select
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
