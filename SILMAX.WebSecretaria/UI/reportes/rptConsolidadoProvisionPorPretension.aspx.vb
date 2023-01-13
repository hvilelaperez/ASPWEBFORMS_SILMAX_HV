Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptConsolidadoProvisionPorPretension
    Inherits WebPaginaBase
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Controles"
#End Region

#Region "Constantes"
    Dim pInfo As ReportParameterInfoCollection
    Dim paramList As New Generic.List(Of ReportParameter)
#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar

    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar

    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo

    End Sub

    Public Sub CargarModoPagina() Implements IPaginaMantenimiento.CargarModoPagina

    End Sub

    Public Sub Eliminar() Implements IPaginaMantenimiento.Eliminar

    End Sub

    Public Sub Modificar() Implements IPaginaMantenimiento.Modificar

    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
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

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Private Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        LlenarComboPeriodo()
        LlenarComboMeses()
        LlenarComboAreas()
        LlenarComboTipoExpedientes()
        LlenarComboTipoPretensiones()
        LlenarComboPrescripcion()
    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos

    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal columnaOrdenar As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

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

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "Metodos Formulario"

    Private Sub LlenarControlesFormulario()

    End Sub

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.ddlTipoExpediente.Items.Clear()
            LlenarComboTipoExpedientes()

            Me.ddlPretension.Items.Clear()
            Me.LlenarComboTipoPretensiones()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.ddlPretension.Items.Clear()
            Me.LlenarComboTipoPretensiones()
        Catch ex As Exception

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

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If Me.ValidarCampos() Then
                Dim DtParametros As DataTable = Me.CargarParametros()
                DtParametros.TableName = "DtParametros"

                Dim Ubigeo As String = HelperWeb.CadenaConcatenada(Me.listLocalidad)
                Dim dt As DataTable = Me.ListarTablasDatos(Ubigeo)
                dt.TableName = "Dt"


                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptConsolidadoProvinsionPretension.rdlc", "dsConsolidadoProvisionPretension", dt, DtParametros)
            End If

        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try

    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.LimpiarFiltros(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

#End Region

#Region "Métodos Privados"

    Private Sub LlenarComboPeriodo()
        HelperWeb.LlenarComboWebAnosPeriodo(2000, 20, Me.ddlAnho)
    End Sub

    Private Sub LlenarComboMeses()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMes)
        HelperWeb.ComboAddItemTodos(Me.ddlMes)
    End Sub

    Private Sub LlenarComboAreas()
        'HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        'HelperWeb.ComboAddItemTodos(Me.ddlArea)
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
    End Sub

    Private Sub LlenarComboTipoExpedientes()
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IIf(Convert.ToInt32(Me.ddlArea.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlArea.SelectedValue)), Nothing)

        Me.ddlTipoExpediente.Items.Clear()
        Me.ddlTipoExpediente.DataSource = dt
        Me.ddlTipoExpediente.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Me.ddlTipoExpediente.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoExpediente.DataBind()

        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExpediente)
    End Sub

    Private Sub LlenarComboTipoPretensiones()
        'Método en observacion : cristian poma lo va chekar: ya q solo debería recibir 1 parametro no 2
        Dim oBeAreaGestion_TipoExpediente_Pretension As New BeAreaGestion_TipoExpediente_Pretension
        'Dim iIdExpediente As Integer = 1 'Convert.ToInt32(Me.IdExpediente())
        Dim dt As DataTable
        'dt = oBeAreaGestion_TipoExpediente_Pretension.Listar(iIdExpediente, IIf(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)))
        dt = oBeAreaGestion_TipoExpediente_Pretension.Listar(IIf(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)))

        HelperWeb.LlenarCombo(Me.ddlPretension, Enumeradores.colAreaGestion_TipoExpediente_Pretension.agtpc_iIdAreaGestion_TipoExpediente_Pretension.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlPretension)
    End Sub

    Private Sub LlenarComboPrescripcion()
        HelperWeb.ComboValidacionSiNo(Me.ddlPrescipcion)
        HelperWeb.ComboAddItemTodos(Me.ddlPrescipcion)
    End Sub

    Private Function ListarTablasDatos(ByVal Ubigeo As String) As DataTable
        Dim peric_anio As Nullable(Of Integer) = Nothing
        Dim peric_mes As Nullable(Of Integer) = Nothing
        Dim agtpc_iIdAreaGestion_TipoExpediente_Pretension As Nullable(Of Integer) = Nothing
        Dim prescripcion As Nullable(Of Integer) = Nothing
        Dim localizacion As String = Ubigeo
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer

        If Me.ddlAnho.SelectedValue <> "-1" Then peric_anio = Convert.ToInt32(Me.ddlAnho.SelectedValue)
        If Me.ddlMes.SelectedValue <> "-1" Then peric_mes = Convert.ToInt32(Me.ddlMes.SelectedValue)
        If Me.ddlPretension.SelectedValue <> "-1" Then agtpc_iIdAreaGestion_TipoExpediente_Pretension = Convert.ToInt32(Me.ddlPretension.SelectedValue)
        If Me.ddlPrescipcion.SelectedValue <> "-1" Then prescripcion = Convert.ToInt32(Me.ddlPrescipcion.SelectedValue)
        localizacion = Ubigeo
        If Me.ddlTipoExpediente.SelectedValue <> "-1" Then agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)


        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Consolidado_Provision_Pretension(peric_anio, peric_mes, agtpc_iIdAreaGestion_TipoExpediente_Pretension, prescripcion, localizacion, agtec_iIdAreaGestion_TipoExpediente)
    End Function

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("anio", GetType(String))
        DtParametros.Columns.Add("mes", GetType(String))
        DtParametros.Columns.Add("pretension", GetType(String))
        DtParametros.Columns.Add("localidad", GetType(String))
        DtParametros.Columns.Add("prescripcion", GetType(String))
        DtParametros.Columns.Add("resultadoProcesal", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        row("anio") = Me.ddlAnho.SelectedItem.Text
        row("mes") = Me.ddlMes.SelectedItem.Text
        row("pretension") = Me.ddlPretension.SelectedItem.Text
        row("localidad") = IIf(Me.listLocalidad.Items.Count = 0, "", HelperWeb.CadenaConcatenada(Me.listLocalidad, ","))
        row("prescripcion") = Me.ddlPrescipcion.SelectedItem.Text
        row("resultadoProcesal") = ""
      
        DtParametros.Rows.Add(row)
        Return DtParametros
    End Function

    Private Sub LimpiarFiltros(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_SelectedIndexChanged(sender, e)
        Me.ddlAnho.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.listLocalidad.Items.Clear()
        Me.ddlPretension.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlPrescipcion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ReportViewer1.Visible = False
    End Sub

#End Region

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                Me.LlenarJScript()
                Me.LlenarCombos()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

End Class