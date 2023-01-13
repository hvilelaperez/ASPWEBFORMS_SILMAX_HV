Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucPreFacturaHonoracionTarifadosTabla
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()
    Private Const ColumnaOrdenamiento As String = "prefc_iIdPreFactura DESC"
    Private Const ControlCheckBox As String = "chkSeleccionar"
    Private Const UrlDetalle As String = "frmDetallePrefacturacionExpedienteCivilCivil.aspx?"
#End Region

#Region "Metodos Formulario"

    Protected Sub gridv_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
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

            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgBtnModificar"), ImageButton)
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetallePrefacturacionExpedienteCivilCivil.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colPrefactura.prefc_iIdPrefactura.ToString() + ConstantesWeb.SignoIGUAL + IDcodigo.ToString

            'Validacion de mostrar detalle de solo los registos generados
            If (IDcodigo.ToString.Length > 0) AndAlso (IDcodigo.ToString <> "-1") Then
                strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
                strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 460, 240, 50, 200, False, False)
            Else
                imgBtn.Visible = False
                imgBtn.ToolTip = "Solo puede modificar los registros Prefacturados"
                'e.Row.Cells(20).Text = "Por Prefacturar"
            End If
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)

        End If

    End Sub

    Protected Sub gridv_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gridv.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()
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

    Protected Sub btnGenerar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerar.Click
        Try
            If (Me.ddlAreaGestion.Items.Count > 0) AndAlso (Convert.ToInt32(Me.ddlAreaGestion.SelectedValue) > 0) Then
                Dim contador As Integer = 0
                For i As Integer = 0 To Me.gridv.Rows.Count - 1
                    Dim row As GridViewRow = gridv.Rows(i)
                    Dim isChecked As Boolean = CType(row.FindControl(ControlCheckBox), CheckBox).Checked
                    If isChecked = True Then
                        contador = contador + 1
                    End If
                Next
                If contador > 0 Then
                    Me.Agregar()
                Else
                    NetAjax.JsMensajeAlert(Me.Page, "Debe activar el registro para Prefacturar")
                End If
            Else
                NetAjax.JsMensajeAlert(Me.Page, "Falta Seleccionar el Area de Gestión... ")
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub


    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        Try
            If Me.hCodigo.Value <> "" Then
                Me.Eliminar()
            Else
                NetAjax.JsMensajeAlert(Me.Page, "Solo puede ANULAR los registros PreFacturados")
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub


    Private Sub LimpiarControles()
        Me.LlenarCombos()
        Me.calFechaInicio.Clear()
        Me.calFechaFin.Clear()

        Me.LimpiarGrilla()

    End Sub

    Private Sub LimpiarGrilla()
        Me.gridv.DataSource = Nothing
        Me.gridv.DataBind()

        lblTotalRegistros.Visible = False
        lblTotalBdRegistro.Visible = False

        Me.UpdatePanelGrilla.Update()
    End Sub


    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.LimpiarControles()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpdatePanelFiltros.Update()
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

#End Region

#Region "Metodos Privados"

    

    Public Sub CargarControlUsuario()
        Try
            If Not (Me.Page.IsPostBack) Then
                Me.CargarFormulario()
            End If
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarAnulaPrefactura(Me.hCodigo.ClientID)
        Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)
        Me.RegistrarJScript()

        Me.rfvAreaGestion.ErrorMessage = "Falta seleccionar el Area de Gestión"
        Me.rfvAreaGestion.ToolTip = Me.rfvAreaGestion.ErrorMessage
        Me.rfvAreaGestion.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

    End Sub

    Private Function ListarTablasDatos() As DataTable
        Dim peric_dFechaInicioPeriodo As Nullable(Of DateTime) = Nothing
        Dim peric_dFechaFinPeriodo As Nullable(Of DateTime) = Nothing
        Dim TipoPrefactura As Nullable(Of Integer) = Nothing
        Dim aatec_iIdAsunto_AreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim aagtc_iIdAsesor_AreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim peemc_iIdPersonaEmpresa As Nullable(Of Integer) = Nothing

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

        If Me.ddlAsunto.SelectedValue <> "-1" Then aatec_iIdAsunto_AreaGestion_TipoExpediente = Convert.ToInt32(Trim(Me.ddlAsunto.SelectedValue))
        If Me.ddlAsesor.SelectedValue <> "-1" Then aagtc_iIdAsesor_AreaGestion_TipoExpediente = Convert.ToInt32(Trim(Me.ddlAsesor.SelectedValue))
        If Me.ddlEmpresa.SelectedValue <> "-1" Then peemc_iIdPersonaEmpresa = Convert.ToInt32(Trim(Me.ddlEmpresa.SelectedValue))
        If calFechaInicio.SelectedValue.HasValue = True Then peric_dFechaInicioPeriodo = Me.calFechaInicio.SelectedDate
        If calFechaFin.SelectedValue.HasValue = True Then peric_dFechaFinPeriodo = Me.calFechaFin.SelectedDate

        Dim oBePreFacturada As New BePreFacturada
        Return oBePreFacturada.Listar(Convert.ToInt32(Me.hidAreaGestion_TipoExpediente.Value), TipoPrefactura, aatec_iIdAsunto_AreaGestion_TipoExpediente, aagtc_iIdAsesor_AreaGestion_TipoExpediente, peemc_iIdPersonaEmpresa, peric_dFechaInicioPeriodo, peric_dFechaFinPeriodo, Tipo_honorario)

    End Function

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
            Me.lblTotalBdRegistro.Text = v_Total.ToString(ConstantesWeb.FormatoNumerico3)
            Me.lblTotalRegistros.Visible = True
            Me.lblTotalBdRegistro.Visible = True
        Else
            Me.gridv.DataSource = dt
            Me.lblResultado.Text = GRILLAVACIA
            Me.lblResultado.Visible = True
            Me.lblTotalRegistros.Visible = False
            Me.lblTotalBdRegistro.Visible = False
        End If
        Try
            Me.gridv.DataBind()
            'Me.UpdatePanel1.Update()
        Catch ex As Exception
            Me.gridv.DataSource = Nothing
            Me.gridv.PageIndex = 0
            Me.gridv.DataBind()
            Me.lblTotalBdRegistro.Text = "0"
        End Try
    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        Try
            If (Me.ddlAreaGestion.Items.Count > 0) AndAlso (Convert.ToInt32(Me.ddlAreaGestion.SelectedValue) > 0) Then
                Me.ReiniciarControles()
                Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            Else
                NetAjax.JsMensajeAlert(Me.Page, "Falta Seleccionar el Area de Gestión y el Tipo de Expediente... ")
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

    Private Sub ReiniciarControles()
        Me.hGrillaIndicePagina.Value = 0
        Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        Me.hCodigo.Value = ""

    End Sub

    Private Sub CargarFormulario()
        Try
            Me.LlenarJScript()
            Me.LlenarCombos()
            Me.LlenarDatos()
            Me.HistorialWebRestablecerPagina()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub LlenarCombos()
        Me.LlenarComboAreaGestionPorUsuario()
        Me.LlenarComboTipoExpediente()
        Me.LLenarComboAsesor()
        Me.LlenarComboAsunto()
        Me.LlenarComboEmpresa()
        Me.LlenarComboTipoFacturada()
    End Sub

    Private Sub LlenarComboAreaGestionPorUsuario()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlAreaGestion)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAreaGestion)
    End Sub

    Private Sub LlenarComboTipoExpediente()
        Me.ddlTipoExpediente.Items.Clear()
        If (Me.ddlAreaGestion.Items.Count > 0) AndAlso (Convert.ToInt32(Me.ddlAreaGestion.SelectedValue) > 0) Then
            Dim IdCodigoAreaGestion As Integer = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)
            Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
            Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IdCodigoAreaGestion, Nothing)
            Me.ddlTipoExpediente.DataSource = dt
            Me.ddlTipoExpediente.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
            Me.ddlTipoExpediente.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.ddlTipoExpediente.DataBind()
        End If
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoExpediente)
    End Sub


    Private Sub LLenarComboAsesor()
        Me.ddlAsesor.Items.Clear()
        If (Me.ddlTipoExpediente.Items.Count > 0) AndAlso (Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) > 0) Then
            Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
            Dim dt As DataTable = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, Convert.ToInt32(Me.hidAreaGestion_TipoExpediente.Value), ConstantesWeb.ValorConstanteMenosUno)
            Me.ddlAsesor.DataSource = dt
            Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
            Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
            Me.ddlAsesor.DataBind()
        End If

        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
    End Sub

    Private Sub LlenarComboAsunto()
        Me.ddlAsunto.Items.Clear()
        If (Me.ddlTipoExpediente.Items.Count > 0) AndAlso (Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) > 0) Then
            Dim oCBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
            Dim dt As DataTable = oCBeAsunto_AreaGestion_TipoExpediente.Listar(Convert.ToInt32(Me.hidAreaGestion_TipoExpediente.Value))
            Me.ddlAsunto.DataSource = dt
            Me.ddlAsunto.DataValueField = Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString()
            Me.ddlAsunto.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.ddlAsunto.DataBind()
        End If

        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)

    End Sub

    Private Sub LlenarComboEmpresa()
        Me.ddlEmpresa.Items.Clear()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersonaFacturada()
        Me.ddlEmpresa.DataSource = dt
        Me.ddlEmpresa.DataValueField = Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()
        Me.ddlEmpresa.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()
        Me.ddlEmpresa.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlEmpresa)

    End Sub

    Private Sub LlenarComboTipoFacturada()
        Me.ddlTipoPrefactura.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoPrefactura, Enumeradores.Cabecera_Tabla_Tablas.Prefactura)
        HelperWeb.ComboAddItemTodos(Me.ddlTipoPrefactura)

    End Sub

    Private Sub HistorialWebRestablecerPagina()
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Private Sub HistorialWebIrPaginaSiguiente()
        HistorialWeb.HistorialWebIrPaginaSiguiente(Me.Page, Me.hGrillaColumnaOrdenamiento, Me.hGrillaIndicePagina, Me.ddlAsunto, Me.ddlAsesor, Me.ddlEmpresa, Me.ddlTipoPrefactura, Me.calFechaInicio, Me.calFechaFin)
    End Sub

#End Region

#Region "IPaginaMantenimiento"

    Private Sub Agregar()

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
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Case Is >= 0
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
                'Actualizar la data
                Me.LlenarGrilla()
        End Select
    End Sub

    Private Sub Eliminar()
        Dim oBePreFacturada As New BePreFacturada
        Dim retorno As Integer = 0
        Dim iPrefc_iIdPrefactura As Integer = Convert.ToInt32(Me.hCodigo.Value) 'Convert.ToInt32(Me.gridv.DataKeys(j).Item("prefc_iIdPrefactura"))
        Dim iPrefc_iIdUsuarioElimina As Integer = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession)

        retorno = oBePreFacturada.Eliminar(iPrefc_iIdPrefactura, iPrefc_iIdUsuarioElimina)

        Select Case retorno
            Case -101
                NetAjax.JsMensajeAlert(Me.Page, "No se pudo ANULAR LA PREFACTURA por que su estado es Pagado")
            Case -102
                NetAjax.JsMensajeAlert(Me.Page, "No se pudo ANULAR LA PREFACTURA por que No esta Prefacturado")
            Case Is >= 1
                NetAjax.JsMensajeAlert(Me.Page, "Se ANULO la Prefactura con exito...", ConstantesWeb.MensajeNombre.ToString())
                'Actualizar la data
                Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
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

    Protected Sub btnActualizarGrilla_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarGrilla.Click
        Try
            Me.CargarFormulario()
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrilla)
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.RegistrarJScript()
    End Sub



    Protected Sub ddlAreaGestion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAreaGestion.SelectedIndexChanged
        Try
            Me.hidAreaGestion_TipoExpediente.Value = ""
            Me.LimpiarGrilla()
            Me.LlenarComboTipoExpediente()
            Me.LLenarComboAsesor()
            Me.LlenarComboAsunto()
            Me.LlenarComboEmpresa()
            Me.LlenarComboTipoFacturada()
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.UpdatePanelFiltros.Update()
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Me.LimpiarGrilla()
            If (Me.ddlTipoExpediente.Items.Count > 0) AndAlso (Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) > 0) Then
                Me.hidAreaGestion_TipoExpediente.Value = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
            End If
            Me.LLenarComboAsesor()
            Me.LlenarComboAsunto()
            Me.LlenarComboEmpresa()
            Me.LlenarComboTipoFacturada()
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.UpdatePanelFiltros.Update()
        End Try
    End Sub
End Class


