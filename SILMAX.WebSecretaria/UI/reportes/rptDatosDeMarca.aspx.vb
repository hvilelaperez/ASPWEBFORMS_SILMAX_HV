Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms
Partial Class UI_reportes_rptDatosDeMarca
    Inherits WebPaginaBase
    Implements IPaginaBase

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Private Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpedientes(Convert.ToInt32(IIf(Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno, "-2", Me.ddlArea.SelectedValue)))
        Me.LlenarComboAsuntos(Convert.ToInt32(IIf(Me.ddlTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno, "-2", Me.ddlArea.SelectedValue)))
        Me.LlenarComboEmpresa()
        Me.LlenarComboAsesor()
        Me.LlenarComboMarca()
        Me.LlenarComboClase()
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
        Me.rfvAreaExpediente.ErrorMessage = "Falta Seleccionar el Area de Gestion"
        Me.rfvAreaExpediente.ToolTip = Me.rfvAreaExpediente.ErrorMessage
        Me.rfvAreaExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvTipoExpediente.ErrorMessage = "Falta Seleccionar el Tipo de Expediente"
        Me.rfvTipoExpediente.ToolTip = Me.rfvTipoExpediente.ErrorMessage
        Me.rfvTipoExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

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

#Region "Metodos Formulario"
    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.LlenarComboTipoExpedientes(Convert.ToInt32(IIf(Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno, "-2", Me.ddlArea.SelectedValue)))
            Me.LlenarComboAsuntos(Convert.ToInt32(IIf(Me.ddlTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno, "-2", Me.ddlArea.SelectedValue)))
            Me.LlenarComboAsesor()

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.LlenarComboAsuntos(Convert.ToInt32(IIf(Me.ddlTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno, "-2", Me.ddlArea.SelectedValue)))
            Me.LlenarComboAsesor()

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub bntAdicionarEmpresa_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntAdicionarEmpresa.Click
        Dim Item As ListItem
        Try
            If Me.ddlEmpresa.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.listEmpresa.Items.FindByValue(Me.ddlEmpresa.SelectedValue)
                If oListItem Is Nothing Then
                    Item = New ListItem(Me.ddlEmpresa.SelectedItem.Text, Me.ddlEmpresa.SelectedValue)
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

    Protected Sub bntAdicionarAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntAdicionarAsesor.Click
        Dim Item As ListItem
        Try
            If Me.ddlAsesor.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.listAsesor.Items.FindByValue(Me.ddlAsesor.SelectedValue)
                If oListItem Is Nothing Then
                    Item = New ListItem(Me.ddlAsesor.SelectedItem.Text, Me.ddlAsesor.SelectedValue)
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
        If ((Me.listAsesor.Items.Count > 0) AndAlso (Me.listAsesor.SelectedIndex > -1)) Then
            Me.listAsesor.Items.RemoveAt(Me.listAsesor.SelectedIndex)
        End If
    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Me.LimpiarFiltros(sender, e)
    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If Me.ValidarFiltros() Then
                Dim DtParametros As DataTable = Me.CargarParametros()
                Dim Dt As DataTable = Me.ListarTablasDatos()
                Dim Dv As New DataView(Dt)

                Select Case Me.ddlOrdenado.SelectedValue
                    Case "1"
                        Dv.Sort = "expec_vNumeroExpediente Asc"
                    Case "2"
                        Dv.Sort = "vMarca Asc"
                    Case "3"
                        Dv.Sort = "vClase Asc"
                End Select

                Dt = Dv.ToTable
                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptDatosMarca.rdlc", "dsDatosMarca", DtParametros, Dt)
            End If
            
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
#End Region

#Region "Métodos Privados"
    Private Sub LlenarComboAreas()
        'HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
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

    Private Sub LlenarComboAsuntos(ByVal IdTipoExpediente As Integer)
        Me.ddlAsunto.Items.Clear()

        Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAsunto_AreaGestion_TipoExpediente.Listar(Convert.ToInt32(IdTipoExpediente))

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
        Me.ddlAsesor.Items.Clear()

        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim Dt As DataTable = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, IIf(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) = ConstantesWeb.ValorConstanteMenosUno, "-2", Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)), ConstantesWeb.ValorConstanteMenosUno)

        Me.ddlAsesor.DataSource = Dt
        Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
    End Sub

    Private Sub LlenarComboMarca()
        Me.ddlMarca.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlMarca, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Marca)
        HelperWeb.ComboAddItemTodos(Me.ddlMarca)
    End Sub

    Private Sub LlenarComboClase()
        Me.ddlClase.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlClase, Enumeradores.Cabecera_Tabla_Tablas.Clase_Marca)
        HelperWeb.ComboAddItemTodos(Me.ddlClase)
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

        DtParametros.Columns.Add("Fechas", GetType(String))
        DtParametros.Columns.Add("Marca", GetType(String))
        DtParametros.Columns.Add("Empresa", GetType(String))
        DtParametros.Columns.Add("Rol", GetType(String))
        DtParametros.Columns.Add("Clase", GetType(String))
        DtParametros.Columns.Add("Asesor", GetType(String))
        DtParametros.Columns.Add("Expediente", GetType(String))
        DtParametros.Columns.Add("Asunto", GetType(String))
        DtParametros.Columns.Add("Denominacion", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        row("Fechas") = Me.FormatCadenaFecha()
        row("Marca") = Me.ddlMarca.SelectedItem.Text
        row("Empresa") = HelperWeb.CadenaConcatenada(Me.listEmpresa, ",")
        row("Rol") = Convert.ToString(IIf(Me.rbDemandante.Checked = True, "Demandante", "Demandado"))
        row("Clase") = Me.ddlClase.SelectedItem.Text
        row("Asesor") = HelperWeb.CadenaConcatenada(Me.listAsesor, ",")
        row("Expediente") = Trim(Me.txtNroExpediente.Text)
        row("Asunto") = Me.ddlAsunto.SelectedItem.Text
        row("Denominacion") = Trim(Me.txtDenominacion.Text)
        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Function ListarTablasDatos() As DataTable
        Dim expec_vNumeroExpediente As String
        Dim aatec_iIdAsunto_AreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim tablc_iIdCodigoLitigante As Integer
        Dim peemc_iIdPersonaEmpresa As String = Nothing
        Dim asesc_iIdAsesor As String = Nothing
        Dim tablc_iIdCodigoTipoMarca As Nullable(Of Integer) = Nothing
        Dim tablc_iIdCodigoClaseMarca As Nullable(Of Integer) = Nothing
        Dim denominacion As String = Nothing
        Dim expec_dFechaVigenciaRegistroInicio As Nullable(Of DateTime) = Nothing
        Dim expec_dFechaVigenciaRegistroFin As Nullable(Of DateTime) = Nothing
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer

        agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
        expec_vNumeroExpediente = Trim(Me.txtNroExpediente.Text)
        If Len(Trim(Me.ddlAsunto.SelectedValue)) > 0 And Me.ddlAsunto.SelectedValue <> "-1" Then aatec_iIdAsunto_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAsunto.SelectedValue)
        If Me.rbDemandado.Checked = True Then
            tablc_iIdCodigoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado)
        ElseIf Me.rbDemandante.Checked = True Then
            tablc_iIdCodigoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante)
        End If

        If Me.listEmpresa.Items.Count > 0 Then peemc_iIdPersonaEmpresa = HelperWeb.CadenaConcatenada(Me.listEmpresa)
        If Me.listAsesor.Items.Count > 0 Then asesc_iIdAsesor = HelperWeb.CadenaConcatenada(Me.listAsesor)
        If Me.ddlMarca.SelectedValue <> "-1" Then tablc_iIdCodigoTipoMarca = Convert.ToInt32(Me.ddlMarca.SelectedValue)
        If Me.ddlClase.SelectedValue <> "-1" Then tablc_iIdCodigoClaseMarca = Convert.ToInt32(Me.ddlClase.SelectedValue)
        If Len(Trim(Me.txtDenominacion.Text)) > 0 Then denominacion = Trim(Me.txtDenominacion.Text)

        If (Me.calFechaInicio.SelectedValue.HasValue) Then
            expec_dFechaVigenciaRegistroInicio = Me.calFechaInicio.SelectedValue.Value
        End If

        If (Me.calFechaFin.SelectedValue.HasValue) Then
            expec_dFechaVigenciaRegistroFin = Me.calFechaFin.SelectedValue.Value
        End If

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Datos_Marca(expec_vNumeroExpediente, aatec_iIdAsunto_AreaGestion_TipoExpediente, tablc_iIdCodigoLitigante, peemc_iIdPersonaEmpresa, asesc_iIdAsesor, tablc_iIdCodigoTipoMarca, tablc_iIdCodigoClaseMarca, denominacion, expec_dFechaVigenciaRegistroInicio, expec_dFechaVigenciaRegistroFin, agtec_iIdAreaGestion_TipoExpediente)
    End Function

    Private Sub LimpiarFiltros(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_SelectedIndexChanged(sender, e)
        Me.txtNroExpediente.Text = ""
        Me.ddlEmpresa.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.listEmpresa.Items.Clear()
        Me.ddlMarca.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.txtDenominacion.Text = ConstantesWeb.VACIO
        Me.listAsesor.Items.Clear()
        Me.ddlClase.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.calFechaInicio.Clear()
        Me.calFechaFin.Clear()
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
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
End Class

