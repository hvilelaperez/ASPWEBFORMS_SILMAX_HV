Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptProvision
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
        Me.LlenarComboAnios()
        Me.LlenarComboMeses()
        Me.LlenarComboEmpresa()
        Me.LlenarComboMoneda()
        'Llenar - Parte Registrada
        Me.LlenarComboAnio_Registrada()
        Me.LlenarComboMes_Registrada()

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
            Me.ddlTipoExpediente.Items.Clear()
            LlenarComboTipoExpedientes()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.LimpiarFiltros(sender, e)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub rbGenerada_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rbGenerada.CheckedChanged
        MostrarFilasGeneradas()
        MostrarFilasRegistrada()
    End Sub

    Protected Sub rbRegistrada_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rbRegistrada.CheckedChanged
        MostrarFilasGeneradas()
        MostrarFilasRegistrada()
    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If Me.ValidarCampos() = True Then
                Dim DtParametros As DataTable = Me.CargarParametros()
                DtParametros.TableName = "DtParametro"

                Dim DtProvision As DataTable = Me.ListarTablasDatos()
                DtProvision.TableName = "DtProvision"

                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptProvision_Generada_Detalle.rdlc", "dsProvision", DtProvision, DtParametros)
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

#End Region

#Region "Métodos Privados"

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

    Private Sub LlenarComboMoneda()
        Me.ddlMoneda.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
    End Sub

    Private Sub LlenarComboAnios()
        HelperWeb.LlenarComboWebAnosPeriodo(2000, 20, Me.ddlPeriodoAnio)
        ddlPeriodoAnio.Items.RemoveAt(0)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlPeriodoAnio)
    End Sub

    Private Sub LlenarComboMeses()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlPeriodoMes)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlPeriodoMes)
    End Sub

    Private Sub LlenarComboAnio_Registrada()
        HelperWeb.LlenarComboWebAnosPeriodo(2000, 20, Me.ddlAnioRegistrado)
        ddlAnioRegistrado.Items.RemoveAt(0)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAnioRegistrado)
    End Sub

    Private Sub LlenarComboMes_Registrada()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesRegistrado)
        HelperWeb.ComboAddItemTodos(Me.ddlMesRegistrado)
    End Sub

    Private Function ListarTablasDatos() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer
        Dim periodo_anio As Nullable(Of Integer) = Nothing
        Dim periodo_mes As Nullable(Of Integer) = Nothing
        Dim tablc_iIdCodigoMoneda As Integer
        Dim empresa As Nullable(Of Integer) = Nothing
        Dim iTipoProvision As Integer
        agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)


        If Me.ddlPeriodoAnio.SelectedValue <> "-1" Then periodo_anio = Convert.ToInt32(Me.ddlPeriodoAnio.SelectedValue)
        If Me.ddlPeriodoMes.SelectedValue <> "-1" Then periodo_mes = Convert.ToInt32(Me.ddlEmpresa.SelectedValue)
        tablc_iIdCodigoMoneda = Me.ddlMoneda.SelectedValue
        If Me.ddlEmpresa.SelectedValue <> "-1" Then empresa = Convert.ToInt32(Me.ddlPeriodoMes.SelectedValue)
        iTipoProvision = IIf(Me.rbGenerada.Checked = True, 1, 2)

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Provision_Tipo_Generada_Opcion_Detalle(agtec_iIdAreaGestion_TipoExpediente, periodo_anio, periodo_mes, tablc_iIdCodigoMoneda, empresa, iTipoProvision)

    End Function

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("Empresa", GetType(String))
        DtParametros.Columns.Add("Moneda", GetType(String))
        DtParametros.Columns.Add("Periodo", GetType(String))
        DtParametros.Columns.Add("FechaRealizacion", GetType(String))
        DtParametros.Columns.Add("Realizador", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        row("TipoExpediente") = Me.ddlTipoExpediente.SelectedItem.Text
        row("Empresa") = Me.ddlEmpresa.SelectedItem.Text
        row("Moneda") = Me.ddlMoneda.SelectedItem.Text
        row("Periodo") = Me.ddlAnioRegistrado.SelectedItem.Text + " - " + Me.ddlMesRegistrado.SelectedItem.Text
        row("FechaRealizacion") = ""
        row("Realizador") = ""
        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Sub LimpiarFiltros(ByVal sender As Object, ByVal e As System.EventArgs)
        'Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        'Me.ddlArea_SelectedIndexChanged(sender, e)
        'Me.ddlEmpresa.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        'Me.ListEmpresa.Items.Clear()
        'Me.ListLocalidad.Items.Clear()
        'Me.ddlAsunto.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        'Me.ddlMoneda.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        'Me.ddlActoProcesal.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        'Me.ListActoProcesal.Items.Clear()
        'Me.ddlEntidad.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        'Me.ddlAsesor.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        'Me.ListAsesor.Items.Clear()
        'Me.ddlPeriodoAnio.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        'Me.ddlEstadoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        'Me.ddlResultadoReal.SelectedValue = ConstantesWeb.ValorConstanteMenosUno

        Me.ReportViewer1.Visible = False
    End Sub

    Private Sub MostrarFilasGeneradas()
        If Me.rbGenerada.Checked = True Then
            Me.filaGenerada1.Visible = True
            Me.filaGenerada2.Visible = True
            Me.filaGenerada3.Visible = True
            Me.filaGenerada4.Visible = True
        Else
            Me.filaGenerada1.Visible = False
            Me.filaGenerada2.Visible = False
            Me.filaGenerada3.Visible = False
            Me.filaGenerada4.Visible = False
        End If
    End Sub

    Private Sub MostrarFilasRegistrada()
        If Me.rbRegistrada.Checked = True Then
            Me.filaRegistrada1.Visible = True
            Me.filaRegistrada2.Visible = True
            Me.filaRegistrada3.Visible = True
        Else
            Me.filaRegistrada1.Visible = False
            Me.filaRegistrada2.Visible = False
            Me.filaRegistrada3.Visible = False
        End If
    End Sub

#End Region

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                Me.LlenarJScript()
                Me.LlenarCombos()

                Me.rbGenerada.Checked = True
                Me.rbDetalle.Checked = True

                Me.filaGenerada1.Visible = True
                Me.filaGenerada2.Visible = True
                Me.filaGenerada3.Visible = True
                Me.filaGenerada4.Visible = True
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    

End Class


