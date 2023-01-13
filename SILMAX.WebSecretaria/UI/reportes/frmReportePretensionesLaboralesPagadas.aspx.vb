Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UI_reportes_frmReportePretensionesLaboralesPagadas
    Inherits WebPaginaBase
    Implements IPaginaBase

#Region "Metodos Formulario"
    Private Sub LlenarComboAreas()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
    End Sub

    Private Sub LlenarComboTipoExpedientes(ByVal pIntAreaGestion As Integer)
        Me.ddlTipoExpediente.Items.Clear()

        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(pIntAreaGestion, Nothing)

        Me.ddlTipoExpediente.DataSource = dt
        Me.ddlTipoExpediente.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Me.ddlTipoExpediente.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoExpediente.DataBind()

        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExpediente)
    End Sub

    Private Sub LlenarComboPretension(ByVal pIntAreaGestion_TipoExpediente As Integer)
        Dim oBeAreaGestion_TipoExpediente_Pretension As New BeAreaGestion_TipoExpediente_Pretension
        Dim Dt As DataTable = oBeAreaGestion_TipoExpediente_Pretension.Listar(pIntAreaGestion_TipoExpediente)

        HelperWeb.LlenarCombo(Me.ddlPretension, Enumeradores.colAreaGestion_TipoExpediente_Pretension.agtpc_iIdAreaGestion_TipoExpediente_Pretension.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), Dt)
        HelperWeb.ComboAddItemTodos(Me.ddlPretension)
    End Sub

    Private Sub LlenarComboPrescripcion()
        HelperWeb.ComboValidacionSiNo(Me.ddlPrescripcion)
        HelperWeb.ComboAddItemTodos(Me.ddlPrescripcion)
    End Sub

    Private Function FormatCadenaFecha() As String
        Dim Cadena As String = Nothing

        If Me.calFechaInicio.SelectedValue.HasValue Then
            Cadena = Mid(Me.calFechaInicio.SelectedValue.Value.ToString(), 1, 10)
        End If

        If Me.calFechaFin.SelectedValue.HasValue Then
            Cadena += " del al " + Mid(Me.calFechaFin.SelectedValue.Value.ToString(), 1, 10)
        End If

        Return Cadena
    End Function

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("Tipo Reporte", GetType(String))
        DtParametros.Columns.Add("Estudio Abogados", GetType(String))
        DtParametros.Columns.Add("Pretension", GetType(String))
        DtParametros.Columns.Add("Localidad", GetType(String))
        DtParametros.Columns.Add("Prescripcion", GetType(String))
        DtParametros.Columns.Add("Fecha Sentencia", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        row("Tipo Reporte") = Convert.ToString(IIf(Me.rbConsolidadoDetallado.Items(0).Selected = True, "Consolidado", "Detallado"))
        row("Estudio Abogados") = Convert.ToString(IIf(Me.rbSiNo.Items(0).Selected = True, "Si", "No"))
        row("Pretension") = Me.ddlPretension.SelectedItem.Text
        row("Localidad") = HelperWeb.CadenaConcatenada(Me.listLocalidad, ",")
        row("Prescripcion") = Me.ddlPrescripcion.SelectedItem.Text
        row("Fecha Sentencia") = Me.FormatCadenaFecha()
        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Function ListarDatos() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer
        Dim agtpc_iIdAreaGestion_TipoExpediente_Pretension, eappc_iIndPrescripcion As Nullable(Of Integer)
        Dim expec_vLocalidad As String
        Dim atarc_dFechaResolucionInicio, atarc_dFechaResolucionFin As Nullable(Of DateTime)

        agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
        If Me.ddlPretension.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then agtpc_iIdAreaGestion_TipoExpediente_Pretension = Convert.ToInt32(Me.ddlPretension.SelectedValue)
        If Me.ddlPrescripcion.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then eappc_iIndPrescripcion = Convert.ToInt32(Me.ddlPrescripcion.SelectedValue)
        expec_vLocalidad = HelperWeb.CadenaConcatenada(Me.listLocalidad)
        If Me.calFechaInicio.SelectedValue.HasValue Then atarc_dFechaResolucionInicio = Me.calFechaInicio.SelectedValue.Value
        If Me.calFechaFin.SelectedValue.HasValue Then atarc_dFechaResolucionFin = Me.calFechaFin.SelectedValue.Value

        Dim oBeReporteGeneral As New BeReporteGeneral()
        Return oBeReporteGeneral.Reporte_Pretensiones_Laborales_Pagadas(agtec_iIdAreaGestion_TipoExpediente, agtpc_iIdAreaGestion_TipoExpediente_Pretension, eappc_iIndPrescripcion, expec_vLocalidad, atarc_dFechaResolucionInicio, atarc_dFechaResolucionFin)
    End Function

    Private Sub Limpiar(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_SelectedIndexChanged(sender, e)
        Me.ddlTipoExpediente_SelectedIndexChanged(sender, e)
        Me.rbConsolidadoDetallado.Items(0).Selected = True
        Me.ddlPrescripcion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.rbSiNo.Items(0).Selected = True
        Me.listLocalidad.Items.Clear()
        Me.calFechaInicio.Clear()
        Me.calFechaFin.Clear()
        Me.ReportViewer1.Visible = False
    End Sub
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
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpedientes(Convert.ToInt32(IIf(Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno, "-2", Me.ddlArea.SelectedValue)))
        Me.LlenarComboPretension(Convert.ToInt32(IIf(Me.ddlTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno, "-2", Me.ddlArea.SelectedValue)))
        Me.LlenarComboPrescripcion()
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

        If Me.calFechaInicio.SelectedValue.HasValue = False And Me.calFechaFin.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de inicio")
            Return False
        End If

        If Me.calFechaFin.SelectedValue.HasValue = False And Me.calFechaInicio.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de fin")
            Return False
        End If

        If Me.calFechaInicio.SelectedValue.HasValue And Me.calFechaFin.SelectedValue.HasValue Then
            If Me.calFechaInicio.SelectedValue.Value > Me.calFechaFin.SelectedValue.Value Then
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

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.LlenarComboPretension(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue))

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

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If Me.ValidarFiltros() Then
                Dim DtParametros As DataTable = Me.CargarParametros()
                Dim DtDetalle As DataTable = Me.ListarDatos()

                Select Case Me.rbConsolidadoDetallado.Items(Me.rbConsolidadoDetallado.SelectedIndex).Value
                    Case "1"
                        Select Case Me.rbSiNo.Items(Me.rbSiNo.SelectedIndex).Value
                            Case "1"
                                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptPretensionesLaboralesPagadasConsolidadoSi.rdlc", "dsPretensionesLaboralesPagadas", DtParametros, DtDetalle)
                            Case "2"
                                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptPretensionesLaboralesPagadasConsolidadoNo.rdlc", "dsPretensionesLaboralesPagadas", DtParametros, DtDetalle)
                        End Select
                    Case "2"
                        Select Case Me.rbSiNo.Items(Me.rbSiNo.SelectedIndex).Value
                            Case "1"
                                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptPretensionesLaboralesPagadasDetalladoSi.rdlc", "dsPretensionesLaboralesPagadas", DtParametros, DtDetalle)
                            Case "2"
                                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptPretensionesLaboralesPagadasDetalladoNo.rdlc", "dsPretensionesLaboralesPagadas", DtParametros, DtDetalle)
                        End Select
                End Select

            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.Limpiar(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
End Class
