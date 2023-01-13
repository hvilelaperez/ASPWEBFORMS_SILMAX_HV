Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptIngresos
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
        LlenarComboAreas()
        LlenarComboTipoExpedientes()
        LlenarComboEmpresa()
        LlenarComboAsesor()
        LlenarComboTipoIngreso()
        LlenarAsunto()
        LlenarComboMoneda()
        LlenarComboTipoDocumento()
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

    End Function

#End Region

#Region "Metodos Formulario"

    Private Sub LlenarControlesFormulario()

    End Sub

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            MostrarFilas()

            Me.ddlEmpresa.Items.Clear()
            LlenarComboEmpresa()

            Me.ddlTipoExpediente.Items.Clear()
            LlenarComboTipoExpedientes()

            Me.ddlAsunto.Items.Clear()
            LlenarAsunto()

            Me.ddlAsesor.Items.Clear()
            LlenarComboAsesor()

            Me.ddlTipoIngreso.Items.Clear()
            LlenarComboTipoIngreso()

            LlenarComboMoneda()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.ddlEmpresa.Items.Clear()
            LlenarComboEmpresa()

            Me.ddlAsesor.Items.Clear()
            LlenarComboAsesor()

            Me.ddlAsunto.Items.Clear()
            LlenarAsunto()

            Me.ddlTipoIngreso.Items.Clear()
            LlenarComboTipoIngreso()

            Me.ddlTipoDocumento.Items.Clear()
            LlenarComboTipoDocumento()

            LlenarComboMoneda()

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
                Dim oListItem As ListItem = Me.listAsesor.Items.FindByValue(Me.ddlAsesor.SelectedValue)
                If oListItem Is Nothing Then
                    Item = New ListItem(Me.ddlAsesor.SelectedItem.Text, Me.ddlAsesor.SelectedValue)
                    Me.listAsesor.Items.Add(Item)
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

    Protected Sub bntAdicionarActoProcesal_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdicionarTipoIngreso.Click
        Dim Item As ListItem
        Try
            If Me.ddlTipoIngreso.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.ListTipoIngreso.Items.FindByValue(Me.ddlTipoIngreso.SelectedValue)
                If oListItem Is Nothing Then
                    Item = New ListItem(Me.ddlTipoIngreso.SelectedItem.Text, Me.ddlTipoIngreso.SelectedValue)
                    Me.ListTipoIngreso.Items.Add(Item)
                Else
                    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
                End If
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub bntQuitarActoProcesal_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnQuitarTipoIngreso.Click
        If ((Me.ListTipoIngreso.Items.Count > 0) AndAlso (Me.ListTipoIngreso.SelectedIndex > -1)) Then
            Me.ListTipoIngreso.Items.RemoveAt(Me.ListTipoIngreso.SelectedIndex)
        End If
    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.LimpiarFiltros(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If ValidarCampos() Then
                Dim DtParametros As DataTable = Me.CargarParametros()
                DtParametros.TableName = "DtParametros"

                Dim DtIngreso As DataTable = Me.ListarTablasDatos()
                DtIngreso.TableName = "DIngreso"

                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptIngreso.rdlc", "dsIngreso", DtIngreso, DtParametros)
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub
#End Region

#Region "Métodos Privados"

    Private Sub LimpiarFiltros(ByVal sender As Object, ByVal e As System.EventArgs)

        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_SelectedIndexChanged(sender, e)
        Me.txtNroExpediente.Text = ""
        Me.ddlAsunto.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlEmpresa.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ListEmpresa.Items.Clear()
        Me.ddlAsesor.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ListAsesor.Items.Clear()
        Me.ddlTipoIngreso.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ListTipoIngreso.Items.Clear()
        Me.ddlTipoDocumento.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.txtNroDocumento.Text = ""
        Me.calFechaInicio.Clear()
        Me.calFechaFin.Clear()

        Me.ReportViewer1.Visible = False
    End Sub


    Private Sub LlenarComboAreas()
        'HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        'HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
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

    Private Sub LlenarAsunto()
        Dim oCBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim dt As DataTable = oCBeAsunto_AreaGestion_TipoExpediente.Listar(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue))
        Me.ddlAsunto.DataSource = dt
        Me.ddlAsunto.DataValueField = Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsunto.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlAsunto.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)

    End Sub

    Private Sub LlenarComboTipoIngreso()
        Dim oBeAreaGestion_TipoExpediente_TipoIngreso As New BeAreaGestion_TipoExpediente_TipoIngreso

        'Dim dt As DataTable = oBeAreaGestion_TipoExpediente_Instancia_ActoProcesal.Listar(ConstantesWeb.ValorConstanteMenosUno, Convert.ToInt32(Me.ddlInstancia.SelectedValue))
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_TipoIngreso.Listar(IIf(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)))

        Me.ddlTipoIngreso.DataSource = dt
        Me.ddlTipoIngreso.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_TipoIngreso.attic_iIdAreaGestion_TipoExpediente_TipoIngreso.ToString()
        Me.ddlTipoIngreso.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoIngreso.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlTipoIngreso)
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

    Private Sub LlenarComboTipoDocumento()
        ddlTipoDocumento.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoDocumento, Enumeradores.Cabecera_Tabla_Tablas.Documento_Pago)
        HelperWeb.ComboAddItemTodos(Me.ddlTipoDocumento)
    End Sub


    Private Function ListarTablasDatos() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer
        Dim expec_vNumeroExpediente As String = Nothing
        Dim tablc_iIdCodigoLitigante As Integer
        Dim aatec_iIdAsunto_AreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim peemc_iIdPersonaEmpresa As String = Nothing
        Dim aagtc_iIdAsesor_AreaGestion_TipoExpediente As String = Nothing
        Dim attic_iIdAreaGestion_TipoExpediente_TipoIngreso As String = Nothing
        Dim tablc_iIdCodigoDocumentoPago As Nullable(Of Integer) = Nothing
        Dim ettic_vNumeroDocumento As String = Nothing
        Dim ettic_dFechaRegistra_Inicio As Nullable(Of DateTime) = Nothing
        Dim ettic_dFechaRegistra_Fin As Nullable(Of DateTime) = Nothing
        Dim tablc_iIdCodigoMoneda As Integer

        agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
        expec_vNumeroExpediente = Me.txtNroExpediente.Text.Trim

        If Me.rbDemandado.Checked = True Then
            tablc_iIdCodigoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado)
        ElseIf Me.rbDemandante.Checked = True Then
            tablc_iIdCodigoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante)
        End If

        If Len(Trim(Me.ddlAsunto.SelectedValue)) > 0 And Me.ddlAsunto.SelectedValue <> "-1" Then aatec_iIdAsunto_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAsunto.SelectedValue)
        If Me.ListEmpresa.Items.Count > 0 Then peemc_iIdPersonaEmpresa = HelperWeb.CadenaConcatenada(Me.ListEmpresa)
        If Me.ListAsesor.Items.Count > 0 Then aagtc_iIdAsesor_AreaGestion_TipoExpediente = HelperWeb.CadenaConcatenada(Me.ListAsesor)
        If Me.ListTipoIngreso.Items.Count > 0 Then attic_iIdAreaGestion_TipoExpediente_TipoIngreso = HelperWeb.CadenaConcatenada(Me.ListTipoIngreso)
        If Len(Trim(Me.ddlTipoDocumento.SelectedValue)) > 0 And Me.ddlTipoDocumento.SelectedValue <> "-1" Then tablc_iIdCodigoDocumentoPago = Convert.ToInt32(Me.ddlTipoDocumento.SelectedValue)
        ettic_vNumeroDocumento = Me.txtNroDocumento.Text.Trim
        If (Me.calFechaInicio.SelectedValue.HasValue) Then ettic_dFechaRegistra_Inicio = Me.calFechaInicio.SelectedValue.Value
        If (Me.calFechaFin.SelectedValue.HasValue) Then ettic_dFechaRegistra_Fin = Me.calFechaFin.SelectedValue.Value
        tablc_iIdCodigoMoneda = Convert.ToInt32(Me.ddlMoneda.SelectedValue)

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Ingreso(agtec_iIdAreaGestion_TipoExpediente, expec_vNumeroExpediente, tablc_iIdCodigoLitigante, aatec_iIdAsunto_AreaGestion_TipoExpediente, peemc_iIdPersonaEmpresa, aagtc_iIdAsesor_AreaGestion_TipoExpediente, attic_iIdAreaGestion_TipoExpediente_TipoIngreso, tablc_iIdCodigoDocumentoPago, ettic_vNumeroDocumento, ettic_dFechaRegistra_Inicio, ettic_dFechaRegistra_Fin, tablc_iIdCodigoMoneda)

    End Function

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("NroExpediente", GetType(String))
        DtParametros.Columns.Add("Asunto", GetType(String))
        DtParametros.Columns.Add("Empresa", GetType(String))
        DtParametros.Columns.Add("Asesor", GetType(String))
        DtParametros.Columns.Add("TipoIngreso", GetType(String))
        DtParametros.Columns.Add("TipoDocumento", GetType(String))
        DtParametros.Columns.Add("NroDocumento", GetType(String))
        DtParametros.Columns.Add("Moneda", GetType(String))
        DtParametros.Columns.Add("RangoFechaRegistro", GetType(String))
        DtParametros.Columns.Add("Litigante", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        Dim FechaInicio As Nullable(Of DateTime) = Nothing
        Dim FechaFin As Nullable(Of DateTime) = Nothing
        Dim litigante As String

        row("TipoExpediente") = Me.ddlTipoExpediente.SelectedItem.Text
        row("NroExpediente") = Me.txtNroExpediente.Text.Trim
        row("Asunto") = Me.ddlAsunto.SelectedItem.Text
        row("Empresa") = IIf(Me.ListEmpresa.Items.Count = 0, Me.ddlEmpresa.SelectedItem.Text, HelperWeb.CadenaConcatenada(Me.ListEmpresa, ","))
        row("Asesor") = IIf(Me.ListAsesor.Items.Count = 0, Me.ddlAsesor.SelectedItem.Text, HelperWeb.CadenaConcatenada(Me.ListAsesor, ","))
        row("TipoIngreso") = IIf(Me.ListTipoIngreso.Items.Count = 0, Me.ddlTipoIngreso.SelectedItem.Text, HelperWeb.CadenaConcatenada(Me.ListTipoIngreso, ","))
        row("TipoDocumento") = Me.ddlTipoDocumento.SelectedItem.Text
        row("NroDocumento") = Me.txtNroDocumento.Text.Trim
        row("Moneda") = Me.ddlMoneda.SelectedItem.Text

        row("RangoFechaRegistro") = FormatCadenaFecha()
        If Me.rbDemandado.Checked = True Then
            litigante = Me.rbDemandado.Text
        Else
            litigante = Me.rbDemandante.Text
        End If
        row("Litigante") = litigante

        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Sub MostrarFilas()
        'Dim AreaGestion As Integer = Convert.ToInt32(Me.ddlArea.SelectedValue)
        'Select Case AreaGestion
        '    Case Enumeradores.AreaGestion.AREA_ADMINISTRATIVO
        '        Me.FilaEntidad_Etiqueta.Visible = True
        '        Me.FilaEntidad_Combo.Visible = True
        '    Case Else
        '        Me.FilaEntidad_Etiqueta.Visible = False
        '        Me.FilaEntidad_Combo.Visible = False
        'End Select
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

    Private Sub LlenarComboMoneda()
        ddlMoneda.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)        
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



