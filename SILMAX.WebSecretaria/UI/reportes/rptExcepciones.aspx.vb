Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_reportes_rptExcepciones
    Inherits WebPaginaBase
    Implements IPaginaBase

#Region "Constantes"
    Private Const ConstAreaGestion As Integer = Enumeradores.AreaGestion.AREA_LABORAL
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

    Private Sub LlenarComboTipoExpecion(ByVal piIdAreaGestion_TipoExpediente As Integer)
        Me.listTipoExcepcion.Items.Clear()
        Me.ddlTipoExcepcion.Items.Clear()
        Dim oBeAreaGestion_TipoExpediente_Excepcion As New BeAreaGestion_TipoExpediente_Excepcion
        Dim Dt As DataTable = oBeAreaGestion_TipoExpediente_Excepcion.Listar(piIdAreaGestion_TipoExpediente)

        Me.ddlTipoExcepcion.DataSource = Dt
        Me.ddlTipoExcepcion.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_Excepcion.ateec_iIdAreaGestion_TipoExpediente_Excepcion.ToString()
        Me.ddlTipoExcepcion.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoExcepcion.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlTipoExcepcion)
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

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("Materia", GetType(String))
        DtParametros.Columns.Add("TipoExcepcion", GetType(String))
        DtParametros.Columns.Add("Fechas", GetType(String))
        DtParametros.Columns.Add("Localidad", GetType(String))
        DtParametros.Columns.Add("Empresa", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        row("Materia") = Me.ddlTipoExpediente.SelectedItem.Text
        row("TipoExcepcion") = HelperWeb.CadenaConcatenada(Me.listTipoExcepcion, ",")
        row("Fechas") = Me.FormatCadenaFecha()
        row("Localidad") = HelperWeb.CadenaConcatenada(Me.listLocalidad, ",")
        row("Empresa") = HelperWeb.CadenaConcatenada(Me.listEmpresa, ",")
        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Function ListarDatos() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Nullable(Of Integer)
        Dim ateec_iIdAreaGestion_TipoExpediente_Excepcion, peemc_iIdPersonaEmpresa, expec_vLocalidad As String
        Dim eatec_dFechaExcepcionInicio, eatec_dFechaExcepcionFin As Nullable(Of DateTime)

        If Me.ddlTipoExpediente.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
        ateec_iIdAreaGestion_TipoExpediente_Excepcion = HelperWeb.CadenaConcatenada(Me.listTipoExcepcion)
        peemc_iIdPersonaEmpresa = HelperWeb.CadenaConcatenada(Me.listEmpresa)
        expec_vLocalidad = HelperWeb.CadenaConcatenada(Me.listLocalidad)
        If Me.calFechaInicio.SelectedValue.HasValue Then eatec_dFechaExcepcionInicio = Me.calFechaInicio.SelectedDate
        If Me.calFechaFin.SelectedValue.HasValue Then eatec_dFechaExcepcionFin = Me.calFechaFin.SelectedDate

        Dim oBeReporteGeneral As New BeReporteGeneral()
        Return oBeReporteGeneral.Reporte_Excepciones(agtec_iIdAreaGestion_TipoExpediente, ateec_iIdAreaGestion_TipoExpediente_Excepcion, peemc_iIdPersonaEmpresa, expec_vLocalidad, eatec_dFechaExcepcionInicio, eatec_dFechaExcepcionFin)
    End Function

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

    Private Sub LimpiarFiltros(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_SelectedIndexChanged(sender, e)
        Me.ddlEmpresa.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.listEmpresa.Items.Clear()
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
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpedientes(Convert.ToInt32(IIf(Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno, "-2", Me.ddlArea.SelectedValue)))
        Me.LlenarComboTipoExpecion(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue))
        Me.LlenarComboEmpresa()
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
            Me.ddlTipoExpediente_SelectedIndexChanged(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.LlenarComboTipoExpecion(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue))

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub bntAdicionarExcepcion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntAdicionarExcepcion.Click
        Try
            If Me.ddlTipoExcepcion.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.listTipoExcepcion.Items.FindByValue(Me.ddlTipoExcepcion.SelectedValue)
                If oListItem Is Nothing Then
                    Dim Item As New ListItem(Me.ddlTipoExcepcion.SelectedItem.Text, Me.ddlTipoExcepcion.SelectedValue)
                    Me.listTipoExcepcion.Items.Add(Item)
                Else
                    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
                End If
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub bntQuitarExcepcion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntQuitarExcepcion.Click
        If ((Me.listTipoExcepcion.Items.Count > 0) AndAlso (Me.listTipoExcepcion.SelectedIndex > -1)) Then
            Me.listTipoExcepcion.Items.RemoveAt(Me.listTipoExcepcion.SelectedIndex)
        End If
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
        If ((Me.listEmpresa.Items.Count > 0) AndAlso (Me.listEmpresa.SelectedIndex > -1)) Then
            Me.listEmpresa.Items.RemoveAt(Me.listEmpresa.SelectedIndex)
        End If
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
                Dim Dv As New DataView(DtDetalle)

                Select Case Me.ddlOrdenado.SelectedValue
                    Case "1"
                        Dv.Sort = "vTipoExcepcion Asc"
                    Case "2"
                        Dv.Sort = "expec_vNumeroExpediente Asc"
                    Case "3"
                        Dv.Sort = "vDemandante Asc"
                End Select

                DtDetalle = Dv.ToTable()
                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptExcepciones.rdlc", "dsExcepciones", DtParametros, DtDetalle)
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
