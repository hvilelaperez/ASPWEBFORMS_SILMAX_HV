Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucConsultaGeneralPrefactura
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()
    Private Const ColumnaOrdenamiento As String = "prefc_iIdPreFactura ASC"
    Private Const ControlCheckBox As String = "chkSeleccionar"
    Private Const UrlDetalle As String = "frmDetallePrefacturacionExpedienteCivilCivil.aspx?"
#End Region

#Region "Metodos Formulario"

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.LLenarComboTipoExpediente()
            'Me.LimpiarFormulario()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.LlenarAsunto()
            Me.LLenarAsesor()
            Me.LlenarEmpresa()
            Me.LlenarTipoFacturada()
            Me.LlenarEstadoPrefactura()
            'Me.LimpiarFormulario()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End Try
    End Sub

    Protected Sub gridv_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End Try
    End Sub

    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row

            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(1).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)

            Dim strJs As String = ""
            Dim IDcodigo As String = ""
            If Not IsDBNull(dr(Enumeradores.colPrefactura.prefc_iIdPrefactura.ToString())) Then
                IDcodigo = Convert.ToString(Convert.ToInt32(dr(Enumeradores.colPrefactura.prefc_iIdPrefactura.ToString())))
                e.Row.Cells(0).Enabled = False
            Else
                IDcodigo = "-1"
                e.Row.Cells(0).Enabled = True
            End If

            strJs = HelperWeb.AsignarDatoControlHtml(Me.hCodigo.ClientID, IDcodigo)

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If

        'If ((e.Row.RowType = ListItemType.Header)) Then 'OrElse (e.Row.RowType = ListItemType.)) Then
        'End If
    End Sub

    Protected Sub chkSeleccionarTodos_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim chkSeleccionarTodos As CheckBox = CType(sender, CheckBox)
        If chkSeleccionarTodos.Checked = True Then
            For k As Integer = 0 To gridv.Rows.Count - 1
                Dim drg As GridViewRow = gridv.Rows(k)

                Dim myCheckBox As CheckBox
                myCheckBox = CType(drg.FindControl(ControlCheckBox), CheckBox)

                If Convert.ToString(Me.gridv.DataKeys(k).Item("prefc_iIdPrefactura")).Trim().Length = 0 Then
                    myCheckBox.Checked = True
                End If
            Next
        Else
            For k As Integer = 0 To gridv.Rows.Count - 1
                Dim drg As GridViewRow = gridv.Rows(k)

                Dim myCheckBox As CheckBox
                myCheckBox = CType(drg.FindControl(ControlCheckBox), CheckBox)
                myCheckBox.Checked = False

            Next
        End If

    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Me.LimpiarFormulario()
    End Sub

#End Region

#Region "Metodos Privados"

    Private Sub LimpiarFormulario()
        Try
            Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
            Me.ddlTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno

            Me.ddlAsunto.SelectedValue = ConstantesWeb.ValorTodos
            Me.ddlAsesor.SelectedValue = ConstantesWeb.ValorTodos
            Me.ddlTipoPrefactura.SelectedValue = ConstantesWeb.ValorTodos
            Me.ddlEmpresa.SelectedValue = ConstantesWeb.ValorTodos
            Me.ddlEstadoPrefactura.SelectedValue = ConstantesWeb.ValorTodos
            Me.calFechaInicio.Clear()
            Me.calFechaFin.Clear()
            Me.Calendarpopup1.Clear()
            Me.Calendarpopup2.Clear()
            Me.gridv.DataSource = Nothing
            Me.gridv.DataBind()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End Try
    End Sub

    Public Sub CargarControlUsuario(ByVal idAreaGestion As Integer, ByVal idAreaGestion_TipoExpediente As Integer)
        Try

            Me.hIdAreaGestion.Value = idAreaGestion.ToString()
            Me.hidAreaGestion_TipoExpediente.Value = idAreaGestion_TipoExpediente.ToString()
            Me.CargarFormulario()

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Private Sub LlenarJScript()
        'Dim JSbtnConfigurar As String = HelperWeb.JavaScriptVerificarSeleccionControl(Me.hCodigo.ClientID, ConstantesWeb.MensajeSeleccioneRegistro.ToString())
        'Me.btnModificar.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), JSbtnConfigurar)

        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.ClientID)
        'Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

    End Sub

    Private Function ListarTablasDatos() As DataTable
        Dim peric_dFechaInicioPeriodo As Nullable(Of DateTime) = Nothing
        Dim peric_dFechaFinPeriodo As Nullable(Of DateTime) = Nothing
        Dim TipoPrefactura As Nullable(Of Integer) = ConstantesWeb.ValorConstanteMenosUno
        Dim aatec_iIdAsunto_AreaGestion_TipoExpediente As Nullable(Of Integer) = ConstantesWeb.ValorConstanteMenosUno
        Dim aagtc_iIdAsesor_AreaGestion_TipoExpediente As Nullable(Of Integer) = ConstantesWeb.ValorConstanteMenosUno
        Dim peemc_iIdPersonaEmpresa As Nullable(Of Integer) = ConstantesWeb.ValorConstanteMenosUno
        Dim tablc_iIdCodigoEstadoPrefactura As Nullable(Of Integer) = ConstantesWeb.ValorConstanteMenosUno

        Dim Tipo_honorario As Integer

        If Me.ddlTipoPrefactura.SelectedValue <> "-1" Then
            TipoPrefactura = Convert.ToInt32(Trim(Me.ddlTipoPrefactura.SelectedValue))
            'POR HONORARIOS ESPECIALES
            If TipoPrefactura.Value = 3 Then : Tipo_honorario = 1 'CONCEPTO                         3-3
            ElseIf TipoPrefactura.Value = 4 Then : Tipo_honorario = 2 'COMPLEJIDAD DE EXPEDIENTE    3-4
            ElseIf TipoPrefactura.Value = 5 Then : Tipo_honorario = 3 'PROCESOS INICIADOS EN EL MES 3-5
            ElseIf TipoPrefactura.Value = 6 Then : Tipo_honorario = 4 'PROCESOS EN GIRO EN EL MES   3-6
            End If
        End If

        If Me.ddlAsunto.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then aatec_iIdAsunto_AreaGestion_TipoExpediente = Convert.ToInt32(Trim(Me.ddlAsunto.SelectedValue))
        If Me.ddlAsesor.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then aagtc_iIdAsesor_AreaGestion_TipoExpediente = Convert.ToInt32(Trim(Me.ddlAsesor.SelectedValue))
        If Me.ddlEmpresa.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then peemc_iIdPersonaEmpresa = Convert.ToInt32(Trim(Me.ddlEmpresa.SelectedValue))
        peric_dFechaInicioPeriodo = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
        If Me.calFechaInicio.SelectedValue.HasValue Then
            peric_dFechaInicioPeriodo = Types.ConvertNullDateTime(Me.calFechaInicio.SelectedValue.Value)
        End If
        peric_dFechaFinPeriodo = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
        If Me.calFechaFin.SelectedValue.HasValue Then
            peric_dFechaFinPeriodo = Types.ConvertNullDateTime(Me.calFechaFin.SelectedValue.Value)
        End If
        If Me.ddlEstadoPrefactura.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then tablc_iIdCodigoEstadoPrefactura = Convert.ToInt32(Trim(Me.ddlEstadoPrefactura.SelectedValue))

        Dim oBeConsultasGenerales As New BeConsultasGenerales
        Return oBeConsultasGenerales.ListarConsultaPrefactura(Me.ddlTipoExpediente.SelectedValue, TipoPrefactura, aatec_iIdAsunto_AreaGestion_TipoExpediente, aagtc_iIdAsesor_AreaGestion_TipoExpediente, peemc_iIdPersonaEmpresa, peric_dFechaInicioPeriodo, peric_dFechaFinPeriodo, Tipo_honorario, tablc_iIdCodigoEstadoPrefactura)

    End Function

    Private Sub LlenarMensajeValidadores()
        Me.rfvArea.ErrorMessage = "Falta Area de Gestion"
        Me.rfvArea.ToolTip = Me.rfvArea.ErrorMessage
        Me.rfvArea.InitialValue = ConstantesWeb.ValorConstanteMenosUno

        Me.rfvTipoExpediente.ErrorMessage = "Falta Tipo de Expediente"
        Me.rfvTipoExpediente.ToolTip = Me.rfvTipoExpediente.ErrorMessage
        Me.rfvTipoExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno
    End Sub

    Private Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer)
        Me.ReiniciarControles()
        Dim i As Integer
        Dim v_Total As Decimal = 0
        Dim dt As DataTable = Me.ListarTablasDatos()
        Me.lblResultado.Visible = False

        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            dw.Sort = columnaOrdenar
            Me.gridv.DataSource = dw
            indicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dw.Count, Me.gridv.PageSize, indicePagina)
            Me.gridv.PageIndex = indicePagina
            'Me.lblTotalBdRegistro.Text = dw.Count.ToString()

            For i = 0 To dt.Rows.Count - 1
                If dt.Rows(i).Item("prefc_iIdPreFactura").ToString.Length > 0 Then
                    If Not (Convert.IsDBNull(dt.Rows(i).Item("MontoPrefactura"))) Then
                        v_Total += Convert.ToDecimal(dt.Rows(i).Item("MontoPrefactura"))
                    End If
                End If
            Next
            'Me.lblTotalBdRegistro.Text = v_Total.ToString(ConstantesWeb.FormatoNumerico3)

            'Me.lblTotalRegistros.Visible = True
            'Me.lblTotalBdRegistro.Visible = True
        Else
            Me.gridv.DataSource = dt
            Me.lblResultado.Text = GRILLAVACIA
            Me.lblResultado.Visible = True
            'Me.lblTotalRegistros.Visible = False
            ' Me.lblTotalBdRegistro.Visible = False
        End If


        Try
            Me.gridv.DataBind()
            'Me.UpdatePanel1.Update()
        Catch ex As Exception
            Me.gridv.DataSource = Nothing
            Me.gridv.PageIndex = 0
            Me.gridv.DataBind()
            'Me.lblTotalBdRegistro.Text = "0"
        End Try
    End Sub

    Private Sub LlenarGrillaPreFactura()
        If Me.ValidarFiltros Then
            Me.ReiniciarControles()
            Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
        End If
    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        Try
            If Me.ValidarFiltros Then
                Me.LlenarGrillaPreFactura()
            End If

        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
        End Try
    End Sub

    Private Function ValidarFiltros() As Boolean
        If Me.ddlArea.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
            Return False
        End If
        If Me.ddlTipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
            Return False
        End If

        Return True
    End Function

    Private Sub ReiniciarControles()
        Me.hGrillaIndicePagina.Value = 0
        Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        Me.hCodigo.Value = ""

    End Sub

    Private Sub CargarFormulario()
        Try
            Me.LlenarMensajeValidadores()
            Me.LlenarJScript()
            Me.LlenarCombos()
            Me.LlenarDatos()
            'Me.LlenarGrilla()
            If Not (Me.Page.IsPostBack) Then
                Me.HistorialWebRestablecerPagina()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub LlenarCombos()
        Me.LlenarComboAreaGestion()
    End Sub

    Private Sub LlenarEstadoPrefactura()
        Dim oTablaTablas As New BeTablaTablas
        Dim dt As DataTable = oTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Estado_Prefactura, -1, "")
        HelperWeb.LlenarCombo(Me.ddlEstadoPrefactura, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlEstadoPrefactura)
    End Sub

    Private Sub LLenarAsesor()
        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim IdTipoExpedienteSeleccionado As Integer = 0
        If ConstantesWeb.ValorSeleccionar <> Me.ddlTipoExpediente.SelectedValue Then IdTipoExpedienteSeleccionado = Me.ddlTipoExpediente.SelectedValue
        Dim dt As DataTable = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, IdTipoExpedienteSeleccionado, ConstantesWeb.ValorConstanteMenosUno)
        Me.ddlAsesor.DataSource = dt
        Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
    End Sub

    Private Sub LLenarComboTipoExpediente()
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim IdAreaSeleccionada As Integer = 0
        If Me.ddlArea.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then IdAreaSeleccionada = Me.ddlArea.SelectedValue
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IdAreaSeleccionada, ConstantesWeb.VACIO)

        HelperWeb.LlenarCombo(Me.ddlTipoExpediente, Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExpediente)
    End Sub

    Private Sub LlenarComboAreaGestion()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlArea)
    End Sub

    Private Sub LlenarAsunto()
        Dim oCBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim IdTipoExpedienteSeleccionado As Integer = 0
        If Me.ddlTipoExpediente.SelectedValue <> ConstantesWeb.ValorConstanteMenosUno Then IdTipoExpedienteSeleccionado = ConstantesWeb.ValorConstanteMenosUno

        Dim dt As DataTable = oCBeAsunto_AreaGestion_TipoExpediente.Listar(Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue))
        Me.ddlAsunto.DataSource = dt
        Me.ddlAsunto.DataValueField = Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsunto.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlAsunto.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)
    End Sub

    Private Sub LlenarEmpresa()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersonaFacturada()
        Me.ddlEmpresa.DataSource = dt
        Me.ddlEmpresa.DataValueField = Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()
        Me.ddlEmpresa.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()
        Me.ddlEmpresa.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlEmpresa)
    End Sub

    Private Sub LlenarTipoFacturada()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoPrefactura, Enumeradores.Cabecera_Tabla_Tablas.Prefactura)
        HelperWeb.ComboAddItemTodos(Me.ddlTipoPrefactura)
    End Sub

    Private Sub HistorialWebRestablecerPagina()
        'HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Private Sub HistorialWebIrPaginaSiguiente()
        'HistorialWeb.HistorialWebIrPaginaSiguiente(Me.Page, Me.hGrillaColumnaOrdenamiento, Me.hGrillaIndicePagina, Me.ddlAsunto, Me.ddlAsesor, Me.ddlEmpresa, Me.ddlTipoPrefactura, Me.calFechaInicio, Me.calFechaFin)
    End Sub

#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar()

        Dim oPrefacturaBE As New System.Collections.Generic.List(Of PrefacturaBE)
        Dim j As Integer

        For j = 0 To Me.gridv.Rows.Count - 1
            Dim e As New System.Web.UI.WebControls.GridViewRowEventArgs(Me.gridv.Rows(j))
            Dim isChecked As Boolean = CType(e.Row.FindControl(ControlCheckBox), CheckBox).Checked
            Dim oBE As PrefacturaBE = Nothing

            If isChecked Then
                oBE = New PrefacturaBE

                Dim iIdPrefacturaTipo As Integer = Convert.ToInt32(Me.gridv.DataKeys(j).Item("idPrefacturaTipo")) 'Convert.ToInt32(e.Row.Cells(2).Text)
                Dim iTipoPrefactura As Integer = Convert.ToInt32(Me.gridv.DataKeys(j).Item("TipoPrefactura")) 'Convert.ToInt32(e.Row.Cells(15).Text)

                Dim iPeatc_iIdPeriodo_AreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.gridv.DataKeys(j).Item("peatc_iIdPeriodo_AreaGestion_TipoExpediente")) 'Convert.ToInt32(e.Row.Cells(3).Text)
                Dim iTablc_iIdCodigoMoneda As Integer = Convert.ToInt32(Me.gridv.DataKeys(j).Item("tablc_iIdCodigoMoneda")) 'Convert.ToInt32(e.Row.Cells(12).Text)
                Dim dPrefc_nMontoPrefatura As Decimal = Convert.ToDecimal(e.Row.Cells(14).Text)

                Select Case iTipoPrefactura
                    Case 1 'PreFactura-Tabla(tb:Acto Procesal) 
                        oBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = iIdPrefacturaTipo
                        oBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = Nothing
                        oBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = Nothing
                    Case 2 'PreFactura-Recuperos(tb:Ingreso Cobros) 
                        oBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = Nothing
                        oBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = Nothing
                        oBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = iIdPrefacturaTipo
                    Case 3, 4, 5, 6 'PreFactura-Honorarios(tb:Honorarios Especiales) 
                        oBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = Nothing
                        oBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = iIdPrefacturaTipo
                        oBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = Nothing
                End Select

                oBE.Tablc_iIdCodigoPrefactura = iTipoPrefactura
                oBE.Peatc_iIdPeriodo_AreaGestion_TipoExpediente = iPeatc_iIdPeriodo_AreaGestion_TipoExpediente
                oBE.Prefc_nMontoPrefatura = dPrefc_nMontoPrefatura
                oBE.Tablc_iIdCodigoMoneda = iTablc_iIdCodigoMoneda
                oBE.Prefc_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession

                oPrefacturaBE.Add(oBE)

            End If
        Next

        Dim retorno As Integer = 0
        Dim oBePreFacturada As New BePreFacturada
        retorno = oBePreFacturada.Insertar(oPrefacturaBE)
        Select Case retorno
            Case -1
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
            Case Is >= 0
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ConstantesWeb.MensajeErrorException.ToString())
                Me.LlenarGrilla()
        End Select
    End Sub

#End Region

#Region "IPaginaBase"

    Private Sub LlenarDatos()
        If Me.hGrillaIndicePagina.Value.Length = 0 Then
            Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hGrillaColumnaOrdenamiento.Value.Length = 0 Then
            Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        End If
    End Sub

    Private Sub LlenarGrilla()
        Try
            Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

End Class
