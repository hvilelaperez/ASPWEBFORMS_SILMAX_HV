Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptPrefacturaPorAsesor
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
        LLenarComboTipoAsesor()
        LLenarComboAsesor()
        LlenarComboEmpresa()
        LlenarComboeEstadoPrefactura()
        LlenarTipoFacturada()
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

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.ddlAsesor.Items.Clear()
            Me.LLenarComboAsesor()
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

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            If ValidarCampos() Then
                Dim dtParametro As DataTable = Me.CargarParametros()
                dtParametro.TableName = "DtParametro"

                Dim dtDtPrefactura As DataTable = Me.ListarTablasDatos()
                dtDtPrefactura.TableName = "DtPrefactura"

                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptPrefactura.rdlc", "dsPrefactura", dtDtPrefactura, dtParametro)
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
        Me.ddlEmpresa.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlAsesor.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlEstadoPrefactura.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlTipoAsesor.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.nbMontoPaquete.Text = ""
        Me.calFechaInicio.Clear()
        Me.calFechaFin.Clear()
        Me.ReportViewer1.Visible = False
    End Sub

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("dsPrefactura_DtParametro")

        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("Asesor", GetType(String))
        DtParametros.Columns.Add("Monto", GetType(String))
        DtParametros.Columns.Add("Periodo", GetType(String))
        DtParametros.Columns.Add("Empresa", GetType(String))
        DtParametros.Columns.Add("TotalPaquete", GetType(String))
        DtParametros.Columns.Add("EstadoPaquete", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()

        row("TipoExpediente") = Me.ddlTipoExpediente.SelectedItem.Text
        row("Asesor") = Me.ddlAsesor.SelectedItem.Text
        row("Monto") = Me.nbMontoPaquete.Text
        row("Periodo") = FormatCadenaFecha()
        row("Empresa") = Me.ddlEmpresa.SelectedItem.Text()
        row("TotalPaquete") = ""
        row("EstadoPaquete") = Me.ddlEstadoPrefactura.SelectedItem.Text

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

    Private Sub LlenarComboAreas()
        'HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        'HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
    End Sub

    Private Sub LlenarComboTipoExpedientes()
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IIf(Me.ddlArea.SelectedValue = "-1", "-2", Convert.ToInt32(Me.ddlArea.SelectedValue)), Nothing)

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

    Private Sub LLenarComboTipoAsesor()
        Me.ddlTipoAsesor.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoAsesor, Enumeradores.Cabecera_Tabla_Tablas.Expediente_Tipo_Asesor)
        HelperWeb.ComboAddItemTodos(Me.ddlTipoAsesor)
    End Sub

    Private Sub LLenarComboAsesor()
        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        'Dim dt As DataTable = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue), ConstantesWeb.ValorConstanteMenosUno)
        Dim dt As DataTable = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, IIf(Me.ddlTipoExpediente.SelectedValue = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)), ConstantesWeb.ValorConstanteMenosUno)

        Me.ddlAsesor.DataSource = dt
        Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
    End Sub

    Private Sub LlenarComboeEstadoPrefactura()
        Me.ddlEstadoPrefactura.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstadoPrefactura, Enumeradores.Cabecera_Tabla_Tablas.Estado_Prefactura)
        HelperWeb.ComboAddItemTodos(Me.ddlEstadoPrefactura)
    End Sub

    Private Sub LlenarTipoFacturada()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoPrefactura, Enumeradores.Cabecera_Tabla_Tablas.Prefactura)
        HelperWeb.ComboAddItemTodos(Me.ddlTipoPrefactura)
    End Sub

    Private Function ListarTablasDatos() As DataTable
        Dim TipoPrefactura As Nullable(Of Integer) = Nothing
        Dim aatec_iIdAsunto_AreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim aagtc_iIdAsesor_AreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim peemc_iIdPersonaEmpresa As Nullable(Of Integer) = Nothing
        Dim peric_dFechaInicioPeriodo As Nullable(Of DateTime) = Nothing
        Dim peric_dFechaFinPeriodo As Nullable(Of DateTime) = Nothing
        Dim agtec_iIdAreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim Tipo_honorario As Integer
        Dim tablc_iIdCodigoEstadoPrefactura As Nullable(Of Integer) = Nothing
        Dim tablc_iIdCodigoTipoAsesor As Nullable(Of Integer) = Nothing
        Dim MontoPaquetePrefactura As Nullable(Of Decimal) = Nothing


        If Me.ddlTipoPrefactura.SelectedValue <> "-1" Then
            TipoPrefactura = Convert.ToInt32(Trim(Me.ddlTipoPrefactura.SelectedValue))
            'POR HONORARIOS ESPECIALES
            If TipoPrefactura.Value = 3 Then : Tipo_honorario = 1 'CONCEPTO                         3-3
            ElseIf TipoPrefactura.Value = 4 Then : Tipo_honorario = 2 'COMPLEJIDAD DE EXPEDIENTE    3-4
            ElseIf TipoPrefactura.Value = 5 Then : Tipo_honorario = 3 'PROCESOS INICIADOS EN EL MES 3-5
            ElseIf TipoPrefactura.Value = 6 Then : Tipo_honorario = 4 'PROCESOS EN GIRO EN EL MES   3-6
            End If
        End If

        'If Me.ddlAsunto.SelectedValue <> "-1" Then aatec_iIdAsunto_AreaGestion_TipoExpediente = Convert.ToInt32(Trim(Me.ddlAsunto.SelectedValue))
        If Me.ddlAsesor.SelectedValue <> "-1" Then aagtc_iIdAsesor_AreaGestion_TipoExpediente = Convert.ToInt32(Trim(Me.ddlAsesor.SelectedValue))
        If Me.ddlEmpresa.SelectedValue <> "-1" Then peemc_iIdPersonaEmpresa = Convert.ToInt32(Trim(Me.ddlEmpresa.SelectedValue))
        If calFechaInicio.SelectedValue.HasValue = True Then peric_dFechaInicioPeriodo = Me.calFechaInicio.SelectedDate
        If calFechaFin.SelectedValue.HasValue = True Then peric_dFechaFinPeriodo = Me.calFechaFin.SelectedDate
        If Me.ddlTipoExpediente.SelectedValue <> "-1" Then agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Trim(Me.ddlTipoExpediente.SelectedValue))
        If Me.ddlEstadoPrefactura.SelectedValue <> "-1" Then tablc_iIdCodigoEstadoPrefactura = Convert.ToInt32(Trim(Me.ddlEstadoPrefactura.SelectedValue))
        If Me.ddlTipoAsesor.SelectedValue <> "-1" Then tablc_iIdCodigoTipoAsesor = Convert.ToInt32(Trim(Me.ddlTipoAsesor.SelectedValue))

        MontoPaquetePrefactura = Types.ConvertNullDecimal(Me.nbMontoPaquete.Text)

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Prefactura(TipoPrefactura, aatec_iIdAsunto_AreaGestion_TipoExpediente, aagtc_iIdAsesor_AreaGestion_TipoExpediente, peemc_iIdPersonaEmpresa, peric_dFechaInicioPeriodo, peric_dFechaFinPeriodo, agtec_iIdAreaGestion_TipoExpediente, Tipo_honorario, tablc_iIdCodigoEstadoPrefactura, tablc_iIdCodigoTipoAsesor, MontoPaquetePrefactura)

    End Function

#End Region

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            If Not (Me.IsPostBack) Then
                Me.LlenarCombos()
                Me.LlenarJScript()
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    
End Class

