Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_reportes_rptSituacionExpediente    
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

        'Validar la Fecha de Acto
        If Me.calFechaInicioActo.SelectedValue.HasValue = False And Me.calFechaFinActo.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de inicio de Acto")
            Return False
        End If

        If Me.calFechaFinActo.SelectedValue.HasValue = False And Me.calFechaInicioActo.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de fin de Acto")
            Return False
        End If

        If Me.calFechaInicioActo.SelectedValue.HasValue And Me.calFechaFinActo.SelectedValue.HasValue Then
            If Me.calFechaInicioActo.SelectedValue.Value > Me.calFechaFinActo.SelectedValue.Value Then
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("La fecha de inicio no puede ser mayor a la fecha fin del Acto")
                Return False
            End If
        End If

        'Validar la Fecha de Resolucion
        If Me.calFechaInicioResolucion.SelectedValue.HasValue = False And Me.calFechaFinResolucion.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de inicio de Resolucion")
            Return False
        End If

        If Me.calFechaFinResolucion.SelectedValue.HasValue = False And Me.calFechaInicioResolucion.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de fin de Resolucion")
            Return False
        End If

        If Me.calFechaInicioResolucion.SelectedValue.HasValue And Me.calFechaFinResolucion.SelectedValue.HasValue Then
            If Me.calFechaInicioResolucion.SelectedValue.Value > Me.calFechaFinResolucion.SelectedValue.Value Then
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("La fecha de inicio no puede ser mayor a la fecha fin de Resolucion")
                Return False
            End If
        End If


        'Validar la Fecha de Apelacion
        If Me.calFechaInicioApelacion.SelectedValue.HasValue = False And Me.calFechaFinApelacion.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de inicio de Apelacion")
            Return False
        End If

        If Me.calFechaFinApelacion.SelectedValue.HasValue = False And Me.calFechaInicioApelacion.SelectedValue.HasValue Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ingrese la fecha de fin de Apelacion")
            Return False
        End If

        If Me.calFechaInicioApelacion.SelectedValue.HasValue And Me.calFechaFinApelacion.SelectedValue.HasValue Then
            If Me.calFechaInicioApelacion.SelectedValue.Value > Me.calFechaFinApelacion.SelectedValue.Value Then
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("La fecha de inicio no puede ser mayor a la fecha fin de Apelacion")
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
        Me.ddlArea.Items.Clear()
        Me.LlenarComboAreas()

        Me.ddlTipoExpediente.Items.Clear()
        Me.LlenarComboTipoExpedientes()

        Me.ddlInstancia.Items.Clear()
        Me.LlenarComboInstancia()

        Me.ddlActoProcesal.Items.Clear()
        Me.LlenarComboActoProcesal()

        Me.ddlEstadoPrefactura.Items.Clear()
        Me.LlenarComboEstadoPrefactura()

        Me.ddlTipoResolucion.Items.Clear()
        Me.LlenarComboTipoResolucion()

        Me.ddlApelacion.Items.Clear()
        Me.LlenarComboApelacion()

        Me.ddlConsentida.Items.Clear()
        Me.LlenarComboConsentida()

        Me.ddlResultadoReal.Items.Clear()
        Me.LlenarComboResultadoReal()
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
        'Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "../webForm/frmSeleccionLocalidad.aspx", Me.btnActualizarLista, ConstantesWeb.ModoPagina.Nuevo)
        'strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 380, 170, 80, 300, False, False)

        'Me.btnAdicionarLocalidad.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

        Me.rfvAreaExpediente.ErrorMessage = "Falta Seleccionar el Area de Gestion"
        Me.rfvAreaExpediente.ToolTip = Me.rfvAreaExpediente.ErrorMessage
        Me.rfvAreaExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvTipoExpediente.ErrorMessage = "Falta Seleccionar el Tipo de Expediente"
        Me.rfvTipoExpediente.ToolTip = Me.rfvTipoExpediente.ErrorMessage
        Me.rfvTipoExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        'HelperWeb.RefresRegistrarJS_PaginaPadreComandoBoton(Me.btnActualizarLista)
    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "Metodos Formulario"

    Protected Sub chkInstanciaActoProcesal_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkInstanciaActoProcesal.CheckedChanged
        If chkInstanciaActoProcesal.Checked Then
            FilaActoProcesal_1.Visible = True
            FilaActoProcesal_2.Visible = True
        Else
            FilaActoProcesal_1.Visible = False
            FilaActoProcesal_2.Visible = False
        End If
    End Sub

    Protected Sub chkResoluciones_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkResoluciones.CheckedChanged
        If chkResoluciones.Checked Then
            FilaResolucion_1.Visible = True
            FilaResolucion_2.Visible = True
            FilaResolucion_3.Visible = True
        Else
            FilaResolucion_1.Visible = False
            FilaResolucion_2.Visible = False
            FilaResolucion_3.Visible = False
        End If
    End Sub

    Protected Sub chkIncidencias_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkIncidencias.CheckedChanged
        If chkIncidencias.Checked Then
            FilaIncidencia_1.Visible = True
            FilaIncidencia_2.Visible = True
        Else
            FilaIncidencia_1.Visible = False
            FilaIncidencia_2.Visible = False
        End If
    End Sub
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
            Me.ddlInstancia.Items.Clear()
            Me.LlenarComboInstancia()

            Me.ddlActoProcesal.Items.Clear()
            Me.LlenarComboActoProcesal()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub ddlInstancia_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlInstancia.SelectedIndexChanged
        Try
            Me.ddlActoProcesal.Items.Clear()
            Me.LlenarComboActoProcesal()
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
                Dim DtParametros As DataTable = Me.CargarParametros()
                DtParametros.TableName = "Dt_Parametros"
                Dim dt As DataTable = Me.ListarTablasDatos()
                dt.TableName = "Dt_SituacionExpediente"

                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptSituacionExpediente.rdlc", "dsSituacionExpediente", dt, DtParametros)
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub
#End Region

#Region "Métodos Privados"

    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("TipoExpediente", GetType(String))
        DtParametros.Columns.Add("NroExpediente", GetType(String))
        DtParametros.Columns.Add("Instancia", GetType(String))
        DtParametros.Columns.Add("ActoProcesal", GetType(String))
        DtParametros.Columns.Add("RangoFechaActo", GetType(String))
        DtParametros.Columns.Add("EstadoPrefactura", GetType(String))
        DtParametros.Columns.Add("TipoResolucion", GetType(String))
        DtParametros.Columns.Add("Apelacion", GetType(String))
        DtParametros.Columns.Add("ResultadoReal", GetType(String))
        DtParametros.Columns.Add("RangoFechaResolucion", GetType(String))
        DtParametros.Columns.Add("RangoFechaApelacion", GetType(String))
        DtParametros.Columns.Add("Consentida", GetType(String))

        Dim row As DataRow = DtParametros.NewRow()
        row("TipoExpediente") = Me.ddlTipoExpediente.SelectedItem.Text
        row("NroExpediente") = Me.txtNroExpediente.Text.Trim
        row("Instancia") = Me.ddlInstancia.SelectedItem.Text
        row("ActoProcesal") = Me.ddlActoProcesal.SelectedItem.Text
        row("RangoFechaActo") = FormatCadenaFechaActo()
        row("EstadoPrefactura") = Me.ddlEstadoPrefactura.SelectedItem.Text
        row("TipoResolucion") = Me.ddlTipoResolucion.SelectedItem.Text
        row("Apelacion") = Me.ddlApelacion.SelectedItem.Text
        row("ResultadoReal") = Me.ddlResultadoReal.SelectedItem.Text
        row("RangoFechaResolucion") = FormatCadenaFechaResolucion()
        row("RangoFechaApelacion") = FormatCadenaFechaApelacion()
        row("Consentida") = Me.ddlConsentida.SelectedItem.Text

        DtParametros.Rows.Add(row)
        Return DtParametros
    End Function

    Private Function FormatCadenaFechaActo() As String
        Dim Cadena As String = Nothing

        If Me.calFechaInicioActo.SelectedValue.HasValue Then
            Cadena = Mid(Me.calFechaInicioActo.SelectedValue.Value.ToString(), 1, 10)
        End If

        If Me.calFechaFinActo.SelectedValue.HasValue Then
            Cadena += " del al " + Mid(Me.calFechaFinActo.SelectedValue.Value.ToString(), 1, 10)
        End If

        Return Cadena
    End Function

    Private Function FormatCadenaFechaResolucion() As String
        Dim Cadena As String = Nothing

        If Me.calFechaInicioResolucion.SelectedValue.HasValue Then
            Cadena = Mid(Me.calFechaInicioResolucion.SelectedValue.Value.ToString(), 1, 10)
        End If

        If Me.calFechaFinResolucion.SelectedValue.HasValue Then
            Cadena += " del al " + Mid(Me.calFechaFinResolucion.SelectedValue.Value.ToString(), 1, 10)
        End If

        Return Cadena
    End Function

    Private Function FormatCadenaFechaApelacion() As String
        Dim Cadena As String = Nothing

        If Me.calFechaInicioApelacion.SelectedValue.HasValue Then
            Cadena = Mid(Me.calFechaInicioApelacion.SelectedValue.Value.ToString(), 1, 10)
        End If

        If Me.calFechaFinApelacion.SelectedValue.HasValue Then
            Cadena += " del al " + Mid(Me.calFechaFinApelacion.SelectedValue.Value.ToString(), 1, 10)
        End If

        Return Cadena
    End Function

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

        HelperWeb.ComboAddItemTodos(Me.ddlTipoExpediente)
    End Sub

    Private Sub LlenarComboInstancia()
        Dim oBeAreaGestion_TipoExpediente_Instancia As New BeAreaGestion_TipoExpediente_Instancia

        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_Instancia.Listar(IIf(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)))

        Me.ddlInstancia.DataSource = dt
        Me.ddlInstancia.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_Instancia.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString()
        Me.ddlInstancia.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlInstancia.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlInstancia)
    End Sub

    Private Sub LlenarComboActoProcesal()
        Dim oBeAreaGestion_TipoExpediente_Instancia_ActoProcesal As New BeAreaGestion_TipoExpediente_Instancia_ActoProcesal

        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_Instancia_ActoProcesal.Listar("-1", IIf(Convert.ToInt32(Me.ddlInstancia.SelectedValue) = "-1", "-2", Convert.ToInt32(Me.ddlInstancia.SelectedValue)))

        Me.ddlActoProcesal.DataSource = dt
        Me.ddlActoProcesal.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal.ToString()
        Me.ddlActoProcesal.DataTextField = Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.ActoProcesal.ToString()
        Me.ddlActoProcesal.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlActoProcesal)
    End Sub

    Private Function ListarTablasDatos() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer
        Dim expec_vNumeroExpediente As String
        Dim ateic_iIdAreaGestion_TipoExpediente_Instancia As Nullable(Of Integer) = Nothing
        Dim atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal As Nullable(Of Integer) = Nothing
        Dim eatac_dFechaActoProcesal_Inicio As Nullable(Of DateTime) = Nothing
        Dim eatac_dFechaActoProcesal_Fin As Nullable(Of DateTime) = Nothing
        Dim tablc_iIdCodigoEstadoPrefactura As Nullable(Of Integer) = Nothing
        Dim attrc_iIdAreaGestion_TipoExpediente_TipoResolucion As Nullable(Of Integer) = Nothing
        Dim atarc_dFechaResolucion_Inicio As Nullable(Of DateTime) = Nothing
        Dim atarc_dFechaResolucion_Fin As Nullable(Of DateTime) = Nothing
        Dim etarc_iIndApelacion As Nullable(Of Integer) = Nothing
        Dim etarc_dFechaApelacion_Inicio As Nullable(Of DateTime) = Nothing

        Dim etarc_dFechaApelacion_Fin As Nullable(Of DateTime) = Nothing
        Dim tablc_iIdCodigoResultadoReal As Nullable(Of Integer) = Nothing
        Dim etarc_iIndResolucionConsentida As Nullable(Of Integer) = Nothing

        agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
        expec_vNumeroExpediente = Trim(Me.txtNroExpediente.Text)

        If Me.ddlInstancia.SelectedValue <> "-1" Then ateic_iIdAreaGestion_TipoExpediente_Instancia = Convert.ToInt32(Me.ddlInstancia.SelectedValue)
        If Me.ddlActoProcesal.SelectedValue <> "-1" Then atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal = Convert.ToInt32(Me.ddlActoProcesal.SelectedValue)       
        If (Me.calFechaInicioActo.SelectedValue.HasValue) Then eatac_dFechaActoProcesal_Inicio = Me.calFechaInicioActo.SelectedValue.Value
        If (Me.calFechaFinActo.SelectedValue.HasValue) Then eatac_dFechaActoProcesal_Fin = Me.calFechaFinActo.SelectedValue.Value
        If Me.ddlEstadoPrefactura.SelectedValue <> "-1" Then tablc_iIdCodigoEstadoPrefactura = Convert.ToInt32(Me.ddlEstadoPrefactura.SelectedValue)
        If Me.ddlTipoResolucion.SelectedValue <> "-1" Then attrc_iIdAreaGestion_TipoExpediente_TipoResolucion = Convert.ToInt32(Me.ddlTipoResolucion.SelectedValue)
        If (Me.calFechaInicioResolucion.SelectedValue.HasValue) Then atarc_dFechaResolucion_Inicio = Me.calFechaInicioResolucion.SelectedValue.Value
        If (Me.calFechaFinResolucion.SelectedValue.HasValue) Then atarc_dFechaResolucion_Fin = Me.calFechaFinResolucion.SelectedValue.Value
        If Me.ddlApelacion.SelectedValue <> "-1" Then etarc_iIndApelacion = Convert.ToInt32(Me.ddlApelacion.SelectedValue)
        If (Me.calFechaInicioApelacion.SelectedValue.HasValue) Then etarc_dFechaApelacion_Inicio = Me.calFechaInicioApelacion.SelectedValue.Value
        If (Me.calFechaFinApelacion.SelectedValue.HasValue) Then etarc_dFechaApelacion_Fin = Me.calFechaFinApelacion.SelectedValue.Value
        If Me.ddlResultadoReal.SelectedValue <> "-1" Then tablc_iIdCodigoResultadoReal = Convert.ToInt32(Me.ddlResultadoReal.SelectedValue)
        If Me.ddlConsentida.SelectedValue <> "-1" Then etarc_iIndResolucionConsentida = Convert.ToInt32(Me.ddlConsentida.SelectedValue)

        Dim oBeReporteGeneral As New BeReporteGeneral
        Return oBeReporteGeneral.Reporte_Situacion_Expediente(agtec_iIdAreaGestion_TipoExpediente, expec_vNumeroExpediente, ateic_iIdAreaGestion_TipoExpediente_Instancia, atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal, eatac_dFechaActoProcesal_Inicio, eatac_dFechaActoProcesal_Fin, tablc_iIdCodigoEstadoPrefactura, attrc_iIdAreaGestion_TipoExpediente_TipoResolucion, atarc_dFechaResolucion_Inicio, atarc_dFechaResolucion_Fin, etarc_iIndApelacion, etarc_dFechaApelacion_Inicio, etarc_dFechaApelacion_Fin, tablc_iIdCodigoResultadoReal, etarc_iIndResolucionConsentida)
    End Function

    Private Sub LlenarComboEstadoPrefactura()
        HelperWeb.LlenarComboTablaTablas(Me.ddlEstadoPrefactura, Enumeradores.Cabecera_Tabla_Tablas.Estado_Prefactura)
        HelperWeb.ComboAddItemTodos(Me.ddlEstadoPrefactura)
    End Sub

    Private Sub LlenarComboTipoResolucion()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoResolucion, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Resolucion)
        HelperWeb.ComboAddItemTodos(Me.ddlTipoResolucion)
    End Sub

    Private Sub LlenarComboApelacion()
        HelperWeb.ComboValidacionSiNo(Me.ddlApelacion)
        HelperWeb.ComboAddItemTodos(Me.ddlApelacion)
    End Sub

    Private Sub LlenarComboConsentida()
        HelperWeb.ComboValidacionSiNo(Me.ddlConsentida)
        HelperWeb.ComboAddItemTodos(Me.ddlConsentida)
    End Sub

    Private Sub LlenarComboResultadoReal()
        HelperWeb.LlenarComboTablaTablas(Me.ddlResultadoReal, Enumeradores.Cabecera_Tabla_Tablas.Resultado_Real)
        HelperWeb.ComboAddItemTodos(Me.ddlResultadoReal)
    End Sub

    Private Sub LimpiarFiltros(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlArea_SelectedIndexChanged(sender, e)
        Me.txtNroExpediente.Text = ""

        Me.ddlInstancia.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlActoProcesal.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.calFechaInicioActo.Clear()
        Me.calFechaFinActo.Clear()
        Me.ddlEstadoPrefactura.SelectedValue = ConstantesWeb.ValorConstanteMenosUno

        Me.ddlTipoResolucion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlApelacion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlResultadoReal.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.calFechaInicioResolucion.Clear()
        Me.calFechaFinResolucion.Clear()
        Me.calFechaInicioApelacion.Clear()
        Me.calFechaFinApelacion.Clear()

        Me.chkInstanciaActoProcesal.Checked = ConstantesWeb.VALORFALSO
        Me.chkResoluciones.Checked = ConstantesWeb.VALORFALSO
        Me.chkIncidencias.Checked = ConstantesWeb.VALORFALSO

        FilaActoProcesal_1.Visible = False
        FilaActoProcesal_2.Visible = False

        FilaResolucion_1.Visible = False
        FilaResolucion_2.Visible = False
        FilaResolucion_3.Visible = False

        FilaIncidencia_1.Visible = False
        FilaIncidencia_2.Visible = False

        Me.ddlConsentida.SelectedValue = ConstantesWeb.ValorConstanteMenosUno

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
