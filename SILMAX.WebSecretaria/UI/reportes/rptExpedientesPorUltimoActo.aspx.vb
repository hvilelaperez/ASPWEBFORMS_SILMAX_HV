Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptExpedientesPorUltimoActo
    Inherits WebPaginaBase
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Controles"

#End Region

#Region "Constantes"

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

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Private Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpedientes()
        Me.LlenarComboEmpresa()
        Me.LlenarComboAsesor()
        Me.LlenarAsunto()
        Me.LlenarComboEstadoExpediente()
        Me.LlenarComboViaProcedimental()
        Me.LlenarComboResultadoReal()
        Me.LlenarComboResultadoProcesal()
        Me.LlenarComboMoneda()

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

    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "Metodos Formulario"

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.LimpiarFiltros(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Private Sub LimpiarFiltros(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_SelectedIndexChanged(sender, e)
        Me.ddlEmpresa.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.listEmpresa.Items.Clear()
        Me.ListLocalidad.Items.Clear()
        Me.ddlAsesor.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ListAsesor.Items.Clear()
        Me.ddlAsunto.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlViaProcedimental.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlResultadoProcesal.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlEstadoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlResultadoReal.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.nbMontoPretendido.Text = ""
        Me.calFechaInicio.Clear()
        Me.calFechaFin.Clear()

        Me.ReportViewer1.Visible = False
    End Sub

    Private Sub LlenarControlesFormulario()

    End Sub

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.ddlTipoExpediente.Items.Clear()
            LlenarComboTipoExpedientes()

            Me.ddlAsunto.Items.Clear()
            LlenarAsunto()

            Me.ddlAsesor.Items.Clear()
            LlenarComboAsesor()

            Me.ddlViaProcedimental.Items.Clear()
            LlenarComboViaProcedimental()

            LlenarComboEstadoExpediente()
            LlenarComboResultadoReal()
            LlenarComboResultadoProcesal()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.ddlAsesor.Items.Clear()
            LlenarComboAsesor()

            Me.ddlAsunto.Items.Clear()
            LlenarAsunto()

            Me.ddlViaProcedimental.Items.Clear()
            LlenarComboViaProcedimental()

            LlenarComboEstadoExpediente()
            LlenarComboResultadoReal()
            LlenarComboResultadoProcesal()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub


    Protected Sub bntAdicionarEmpresa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntAdicionarEmpresa.Click
        Dim Item As ListItem
        Try
            If Me.ddlEmpresa.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.ListEmpresa.Items.FindByValue(Me.ddlEmpresa.SelectedValue)
                If oListItem Is Nothing Then
                    Item = New ListItem(Me.ddlEmpresa.SelectedItem.Text, Me.ddlEmpresa.SelectedValue)
                    Me.ListEmpresa.Items.Add(Item)
                Else
                    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
                End If
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub bntQuitarEmpresa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntQuitarEmpresa.Click
        If ((Me.ListEmpresa.Items.Count > 0) AndAlso (Me.ListEmpresa.SelectedIndex > -1)) Then
            Me.ListEmpresa.Items.RemoveAt(Me.ListEmpresa.SelectedIndex)
        End If
    End Sub

    Protected Sub bntAdicionarAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdicionarAsesor.Click
        Dim Item As ListItem
        Try
            If Me.ddlAsesor.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.ListAsesor.Items.FindByValue(Me.ddlAsesor.SelectedValue)
                If oListItem Is Nothing Then
                    Item = New ListItem(Me.ddlAsesor.SelectedItem.Text, Me.ddlAsesor.SelectedValue)
                    Me.ListAsesor.Items.Add(Item)
                Else
                    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
                End If
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub bntQuitarAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnQuitarAsesor.Click
        If ((Me.ListAsesor.Items.Count > 0) AndAlso (Me.ListAsesor.SelectedIndex > -1)) Then
            Me.ListAsesor.Items.RemoveAt(Me.ListAsesor.SelectedIndex)
        End If
    End Sub

    Protected Sub btnActualizarLista_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarLista.Click
        Dim retorno As Integer = HelperWeb.AddItemListBoxSeleccionarLocalidad(Me.ListLocalidad)
        If (retorno < 0) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
        End If
    End Sub

    Protected Sub btnQuitarLocalidad_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnQuitarLocalidad.Click
        If ((Me.ListLocalidad.Items.Count > 0) AndAlso (Me.ListLocalidad.SelectedIndex > -1)) Then
            Me.ListLocalidad.Items.RemoveAt(Me.ListLocalidad.SelectedIndex)
        End If
    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If Me.ValidarCampos() Then

                Dim DtParametros As DataTable = Me.CargarParametros()
                DtParametros.TableName = "DtParametros"

                Dim DtExpedientesPorUltimoActo As DataTable = Me.ListarTablasDatos()
                DtExpedientesPorUltimoActo.TableName = "DtExpedientesPorUltimoActo"

                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptExpedientesPorUltimoActo.rdlc", "dsExpedientePorUltimoActo", DtExpedientesPorUltimoActo, DtParametros)
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub
#End Region

#Region "Métodos Privados"

    Private Sub LlenarComboAreas()
        HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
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

    Private Sub LlenarAsunto()
        Dim oCBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim dt As DataTable = oCBeAsunto_AreaGestion_TipoExpediente.Listar(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue))
        Me.ddlAsunto.DataSource = dt
        Me.ddlAsunto.DataValueField = Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsunto.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlAsunto.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)

    End Sub

    Private Sub LlenarComboEmpresa()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersonaFacturada()
        Me.ddlEmpresa.DataSource = dt

        Me.ddlEmpresa.Items.Clear()

        Me.ddlEmpresa.DataValueField = Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()
        Me.ddlEmpresa.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()
        Me.ddlEmpresa.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlEmpresa)
    End Sub

    Private Sub LlenarComboAsesor()
        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim dt As DataTable = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, IIf(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)), ConstantesWeb.ValorConstanteMenosUno)

        Me.ddlAsesor.DataSource = dt
        Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
    End Sub

    Private Sub LlenarComboMoneda()
        Me.ddlMoneda.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
    End Sub


    Private Function ListarTablasDatos() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer
        Dim tablc_iIdCodigoLitigante As Integer
        Dim peemc_iIdPersonaEmpresa As String = Nothing
        Dim localidad As String = Nothing
        Dim aagtc_iIdAsesor_AreaGestion_TipoExpediente As String = Nothing
        Dim aatec_iIdAsunto_AreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental As Nullable(Of Integer) = Nothing
        Dim tablc_iIdCodigoResultadoReal As Nullable(Of Integer) = Nothing
        Dim atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal As Nullable(Of Integer) = Nothing
        Dim fecha_inicio As Nullable(Of DateTime) = Nothing
        Dim fecha_fin As Nullable(Of DateTime) = Nothing
        Dim tablc_iIdCodigoEstadoExpediente As Nullable(Of Integer) = Nothing
        Dim eatpc_nMontoPretension As Nullable(Of Decimal) = Nothing
        Dim tablc_iIdCodigoMoneda As Nullable(Of Integer) = Nothing
        Dim agrupado As String = Nothing

        agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
        If Me.rbDemandado.Checked = True Then
            tablc_iIdCodigoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado)
        ElseIf Me.rbDemandante.Checked = True Then
            tablc_iIdCodigoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante)
        End If

        If Me.ListEmpresa.Items.Count > 0 Then peemc_iIdPersonaEmpresa = HelperWeb.CadenaConcatenada(Me.ListEmpresa)
        If Me.ListLocalidad.Items.Count > 0 Then localidad = HelperWeb.CadenaConcatenada(Me.ListLocalidad)
        If Me.ListAsesor.Items.Count > 0 Then aagtc_iIdAsesor_AreaGestion_TipoExpediente = HelperWeb.CadenaConcatenada(Me.ListAsesor)
        If Len(Trim(Me.ddlAsunto.SelectedValue)) > 0 And Me.ddlAsunto.SelectedValue <> "-1" Then aatec_iIdAsunto_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAsunto.SelectedValue)
        If Len(Trim(Me.ddlViaProcedimental.SelectedValue)) > 0 And Me.ddlViaProcedimental.SelectedValue <> "-1" Then agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental = Convert.ToInt32(Me.ddlViaProcedimental.SelectedValue)
        If Len(Trim(Me.ddlResultadoReal.SelectedValue)) > 0 And Me.ddlResultadoReal.SelectedValue <> "-1" Then tablc_iIdCodigoResultadoReal = Convert.ToInt32(Me.ddlResultadoReal.SelectedValue)
        If Len(Trim(Me.ddlResultadoProcesal.SelectedValue)) > 0 And Me.ddlResultadoProcesal.SelectedValue <> "-1" Then atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal = Convert.ToInt32(Me.ddlResultadoProcesal.SelectedValue)
        If Me.calFechaInicio.SelectedValue.HasValue Then fecha_inicio = Me.calFechaInicio.SelectedDate
        If Me.calFechaFin.SelectedValue.HasValue Then fecha_fin = Me.calFechaFin.SelectedDate
        If Len(Trim(Me.ddlEstadoExpediente.SelectedValue)) > 0 And Me.ddlEstadoExpediente.SelectedValue <> "-1" Then tablc_iIdCodigoEstadoExpediente = Convert.ToInt32(Me.ddlEstadoExpediente.SelectedValue)
        eatpc_nMontoPretension = Types.ConvertNullDecimal(Me.nbMontoPretendido.Text)
        If Len(Trim(Me.ddlMoneda.SelectedValue)) > 0 And Me.ddlMoneda.SelectedValue <> "-1" Then tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlMoneda.SelectedValue)        
        'agrupado

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_ExpedientesPorUltimoActo(agtec_iIdAreaGestion_TipoExpediente, tablc_iIdCodigoLitigante, peemc_iIdPersonaEmpresa, localidad, aagtc_iIdAsesor_AreaGestion_TipoExpediente, aatec_iIdAsunto_AreaGestion_TipoExpediente, agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental, tablc_iIdCodigoResultadoReal, atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal, fecha_inicio, fecha_fin, tablc_iIdCodigoEstadoExpediente, eatpc_nMontoPretension, tablc_iIdCodigoMoneda, agrupado)

    End Function

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("Litigante", GetType(String))
        DtParametros.Columns.Add("Empresa", GetType(String))
        DtParametros.Columns.Add("Asesor", GetType(String))
        DtParametros.Columns.Add("Localidad", GetType(String))
        DtParametros.Columns.Add("Asunto", GetType(String))
        DtParametros.Columns.Add("ViaProcedimental", GetType(String))
        DtParametros.Columns.Add("ResultadoReal", GetType(String))
        DtParametros.Columns.Add("ResultadoProcesal", GetType(String))
        DtParametros.Columns.Add("RangoFecha", GetType(String))
        DtParametros.Columns.Add("EstadoExpediente", GetType(String))
        DtParametros.Columns.Add("MontoPretendido", GetType(String))
        DtParametros.Columns.Add("Moneda", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        row("TipoExpediente") = Me.ddlTipoExpediente.SelectedItem.Text
        Dim litigante As String
        If Me.rbDemandado.Checked = True Then
            litigante = Me.rbDemandado.Text
        Else
            litigante = Me.rbDemandante.Text
        End If
        row("Litigante") = litigante

        row("Empresa") = IIf(Me.ListEmpresa.Items.Count = 0, Me.ddlEmpresa.SelectedItem.Text, HelperWeb.CadenaConcatenada(Me.ListEmpresa, ","))
        row("Asesor") = IIf(Me.ListAsesor.Items.Count = 0, Me.ddlAsesor.SelectedItem.Text, HelperWeb.CadenaConcatenada(Me.ListAsesor, ","))
        row("Localidad") = ""
        row("Asunto") = Me.ddlAsunto.SelectedItem.Text
        row("ViaProcedimental") = Me.ddlViaProcedimental.SelectedItem.Text
        row("ResultadoReal") = Me.ddlResultadoReal.SelectedItem.Text
        row("ResultadoProcesal") = Me.ddlResultadoProcesal.SelectedItem.Text
        row("RangoFecha") = Me.FormatCadenaFecha()
        row("EstadoExpediente") = Me.ddlEstadoExpediente.SelectedItem.Text
        row("MontoPretendido") = IIf(Len(Trim(Me.nbMontoPretendido.Text)) > 0, Trim(Me.nbMontoPretendido.Text), DBNull.Value)
        row("Moneda") = Me.ddlMoneda.SelectedItem.Text

        DtParametros.Rows.Add(row)

        Return DtParametros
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

    Private Sub LlenarComboEstadoExpediente()
        ddlEstadoExpediente.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstadoExpediente, Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente)
        HelperWeb.ComboAddItemTodos(Me.ddlEstadoExpediente)
    End Sub

    Private Sub LlenarComboViaProcedimental()
        Dim oBeAreaGestion_TipoExpediente_ViaProcedimental As New BeAreaGestion_TipoExpediente_ViaProcedimental
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_ViaProcedimental.Listar(IIf(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)))

        Me.ddlViaProcedimental.Items.Clear()
        Me.ddlViaProcedimental.DataSource = dt
        Me.ddlViaProcedimental.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_ViaProcedimental.agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental.ToString()
        Me.ddlViaProcedimental.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlViaProcedimental.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlViaProcedimental)
    End Sub

    Private Sub LlenarComboResultadoReal()
        Me.ddlResultadoReal.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlResultadoReal, Enumeradores.Cabecera_Tabla_Tablas.Resultado_Real)
        HelperWeb.ComboAddItemTodos(Me.ddlResultadoReal)
    End Sub

    Private Sub LlenarComboResultadoProcesal()
        Dim oBeAreaGestion_TipoExpediente_ResultadoProcesal As New BeAreaGestion_TipoExpediente_ResultadoProcesal
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_ResultadoProcesal.Listar(IIf(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)))

        Me.ddlResultadoProcesal.Items.Clear()
        Me.ddlResultadoProcesal.DataSource = dt
        Me.ddlResultadoProcesal.DataValueField = Enumeradores.colAreagestion_Tipoexpediente_Resultadoprocesal.atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal.ToString()
        Me.ddlResultadoProcesal.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlResultadoProcesal.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlResultadoProcesal)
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


