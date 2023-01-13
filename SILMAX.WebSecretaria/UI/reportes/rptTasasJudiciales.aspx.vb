Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptTasasJudiciales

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

        'Validacion de Fecha de Registro
        If Me.calFechaInicioRegistro.SelectedValue.HasValue = False And Me.calFechaFinRegistro.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de inicio de Registro")
            Return False
        End If

        If Me.calFechaFinRegistro.SelectedValue.HasValue = False And Me.calFechaInicioRegistro.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de fin de Registro")
            Return False
        End If

        If Me.calFechaInicioRegistro.SelectedValue.HasValue And Me.calFechaFinRegistro.SelectedValue.HasValue Then
            If Me.calFechaInicioRegistro.SelectedValue.Value > Me.calFechaFinRegistro.SelectedValue.Value Then
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("La fecha de inicio no puede ser mayor a la fecha fin de Registro")
                Return False
            End If
        End If

        'Validacion de Fecha Liquidacion
        If Me.calFechaInicioLiquidacion.SelectedValue.HasValue = False And Me.calFechaFinLiquidacion.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de inicio de Liquidacion")
            Return False
        End If

        If Me.calFechaFinLiquidacion.SelectedValue.HasValue = False And Me.calFechaInicioLiquidacion.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de fin de Liquidacion")
            Return False
        End If

        If Me.calFechaInicioLiquidacion.SelectedValue.HasValue And Me.calFechaFinLiquidacion.SelectedValue.HasValue Then
            If Me.calFechaInicioLiquidacion.SelectedValue.Value > Me.calFechaFinLiquidacion.SelectedValue.Value Then
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("La fecha de inicio no puede ser mayor a la fecha fin de Liquidacion")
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

                'Dim DtTasas As DataTable = Me.ListarTablasDatos()
                'DtTasas.TableName = "DtTasas"

                Dim DtTasas_Temp As DataTable = Me.ListarTablasDatos()
                Dim dw As DataView = DtTasas_Temp.DefaultView
                dw.Sort = Me.ddlOrdenarPor.SelectedValue.ToString + " DESC"
                
                Dim DtTasas As DataTable = dw.ToTable()
                DtTasas.TableName = "DtTasas"

                If Me.ddlAgruparPor.SelectedValue = 1 Then 'Agrupado por Provincia
                    HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptTasas.rdlc", "dsTasas", DtTasas, DtParametros)
                Else 'Agrupado por Instancia
                    HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptTasas_x_Instancia.rdlc", "dsTasas", DtTasas, DtParametros)
                End If

            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub
#End Region

#Region "Métodos Privados"

    Private Sub LlenarComboAreas()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
        'HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        'HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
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

    Private Function ListarTablasDatos() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer
        Dim tablc_iIdCodigoLitigante As Integer
        Dim peemc_iIdPersonaEmpresa As String = Nothing
        Dim localidad As String = Nothing
        Dim expec_vNumeroExpediente As String = Nothing
        Dim monto As Nullable(Of Decimal) = Nothing
        Dim fecha_inicio_registro As Nullable(Of DateTime) = Nothing
        Dim fecha_fin_registro As Nullable(Of DateTime) = Nothing
        Dim fecha_inicio_liquidacion As Nullable(Of DateTime) = Nothing
        Dim fecha_fin_liquidacion As Nullable(Of DateTime) = Nothing
        Dim agrupado As String = Nothing
        Dim ordenado As String = Nothing

        agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
        If Me.rbDemandado.Checked = True Then
            tablc_iIdCodigoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado)
        ElseIf Me.rbDemandante.Checked = True Then
            tablc_iIdCodigoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante)
        End If

        If Me.ListEmpresa.Items.Count > 0 Then peemc_iIdPersonaEmpresa = HelperWeb.CadenaConcatenada(Me.ListEmpresa)
        If Me.ListLocalidad.Items.Count > 0 Then localidad = HelperWeb.CadenaConcatenada(Me.ListLocalidad)
        expec_vNumeroExpediente = Me.txtNroExpediente.Text.Trim
        monto = Types.ConvertNullDecimal(Me.nbMonto.Text)

        If Me.calFechaInicioRegistro.SelectedValue.HasValue Then fecha_inicio_registro = Me.calFechaInicioRegistro.SelectedDate
        If Me.calFechaFinRegistro.SelectedValue.HasValue Then fecha_fin_registro = Me.calFechaFinRegistro.SelectedDate

        If Me.calFechaInicioLiquidacion.SelectedValue.HasValue Then fecha_inicio_liquidacion = Me.calFechaInicioLiquidacion.SelectedDate
        If Me.calFechaFinLiquidacion.SelectedValue.HasValue Then fecha_fin_liquidacion = Me.calFechaFinLiquidacion.SelectedDate
        'agrupado
        'ordenado

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Tasa(agtec_iIdAreaGestion_TipoExpediente, tablc_iIdCodigoLitigante, peemc_iIdPersonaEmpresa, localidad, expec_vNumeroExpediente, monto, fecha_inicio_registro, fecha_fin_registro, fecha_inicio_liquidacion, fecha_fin_liquidacion, agrupado, ordenado)

    End Function

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("Area", GetType(String))
        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("Litigante", GetType(String))
        DtParametros.Columns.Add("Empresa", GetType(String))
        DtParametros.Columns.Add("Localidad", GetType(String))
        DtParametros.Columns.Add("NroExpediente", GetType(String))
        DtParametros.Columns.Add("Monto", GetType(String))
        DtParametros.Columns.Add("RangoFechaRegistra", GetType(String))
        DtParametros.Columns.Add("RangoFechaLiquidacion", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        row("Area") = Me.ddlArea.SelectedItem.Text
        row("TipoExpediente") = Me.ddlTipoExpediente.SelectedItem.Text
        Dim litigante As String
        If Me.rbDemandado.Checked = True Then
            litigante = Me.rbDemandado.Text
        Else : litigante = Me.rbDemandante.Text
        End If
        row("Litigante") = litigante

        row("Empresa") = IIf(Me.ListEmpresa.Items.Count = 0, Me.ddlEmpresa.SelectedItem.Text, HelperWeb.CadenaConcatenada(Me.ListEmpresa, ","))
        row("Localidad") = ""
        row("NroExpediente") = Me.txtNroExpediente.Text.Trim
        row("Monto") = IIf(Len(Trim(Me.nbMonto.Text)) > 0, Trim(Me.nbMonto.Text), DBNull.Value)
        row("RangoFechaRegistra") = Me.FormatCadenaFechaRegistra()
        row("RangoFechaLiquidacion") = Me.FormatCadenaFechaLiquidacion()

        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function

    Private Function FormatCadenaFechaRegistra() As String
        Dim Cadena As String = Nothing

        If Me.calFechaInicioRegistro.SelectedValue.HasValue Then
            Cadena = Mid(Me.calFechaInicioRegistro.SelectedValue.Value.ToString(), 1, 10)
        End If

        If Me.calFechaFinRegistro.SelectedValue.HasValue Then
            Cadena += " del al " + Mid(Me.calFechaFinRegistro.SelectedValue.Value.ToString(), 1, 10)
        End If

        Return Cadena
    End Function

    Private Function FormatCadenaFechaLiquidacion() As String
        Dim Cadena As String = Nothing

        If Me.calFechaInicioLiquidacion.SelectedValue.HasValue Then
            Cadena = Mid(Me.calFechaInicioLiquidacion.SelectedValue.Value.ToString(), 1, 10)
        End If

        If Me.calFechaFinLiquidacion.SelectedValue.HasValue Then
            Cadena += " del al " + Mid(Me.calFechaFinLiquidacion.SelectedValue.Value.ToString(), 1, 10)
        End If

        Return Cadena
    End Function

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
        Me.txtNroExpediente.Text = ""

        Me.ddlEmpresa.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ListEmpresa.Items.Clear()
        Me.ListLocalidad.Items.Clear()
        Me.nbMonto.Text = ""

        Me.calFechaInicioRegistro.Clear()
        Me.calFechaFinRegistro.Clear()

        Me.calFechaInicioLiquidacion.Clear()
        Me.calFechaFinLiquidacion.Clear()
        
        Me.ReportViewer1.Visible = False
    End Sub

End Class


