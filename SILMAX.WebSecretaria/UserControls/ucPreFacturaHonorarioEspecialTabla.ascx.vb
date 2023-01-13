Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucPreFacturaHonorarioEspecialTabla
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO.ToString()
    Private Const ColumnaOrdenamiento As String = "expec_vNumeroExpediente ASC"
    Private Const ControlCheckBox As String = "chkSeleccionar"
    Private Const UrlDetalle As String = "frmDetallePrefacturacionExpedienteCivilCivil.aspx?"

    Private oHonorarioBE As New System.Collections.Generic.List(Of Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE)
    Private aLista As New ArrayList

#End Region

#Region "Metodos Formulario"

    Protected Sub gridv_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

    Protected Sub chkSeleccionar_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim oHonorarioBE As New System.Collections.Generic.List(Of Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE)
        Dim aLista As New ArrayList
        Dim contador As Integer = 0
        oHonorarioBE.Clear()
        For i As Integer = 0 To Me.gridv.Rows.Count - 1
            Dim row As GridViewRow = gridv.Rows(i)
            Dim isChecked As Boolean = CType(row.FindControl(ControlCheckBox), CheckBox).Checked
            Dim oBe As Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE = Nothing

            If isChecked = True Then
                oBe = New Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE

                'oBe.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = Convert.ToInt32(gridv.Rows(i).Cells(1).Text)
                oBe.Expec_iIdExpediente = Convert.ToInt32(Me.gridv.DataKeys(i).Item("expec_iIdExpediente")) 'Convert.ToInt32(Me.gridv.DataKeys(j).Item("idPrefacturaTipo"))
                oBe.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = Convert.ToInt32(Me.gridv.DataKeys(i).Item("eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente"))
                'oBe.Eahec_iIdTablaCodigoHonorarioEspecial = Convert.ToInt32(Me.gridv.DataKeys(i).Item("eahec_iIdTablaCodigoHonorarioEspecial"))
                'contador = contador + 1
                oHonorarioBE.Add(oBe)

            End If
        Next
        If oHonorarioBE.Count = 0 Then
            Me.hCodigoCheckSelecccion.Value = ConstantesWeb.VACIO
            Me.btnGenerar.Visible = False
            Me.btnGenerarP.Visible = True
        Else
            Me.hCodigoCheckSelecccion.Value = ConstantesWeb.ValorConstanteUno.ToString()
            Me.btnGenerar.Visible = True
            Me.btnGenerarP.Visible = False
        End If
        Me.uppBotones.Update()
        Me.LlenarJScript()
        Session("oHonorarioBE_") = oHonorarioBE
    End Sub

    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound

        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim Chk As CheckBox
            Chk = CType(e.Row.Cells(1).FindControl("chkSeleccionar"), CheckBox)
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row

            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(1).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)

            Dim IDcodigo As String = Convert.ToString(Convert.ToInt32(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.eahfc_nMontoPago.ToString())))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigo.ClientID, IDcodigo)

            If (Convert.ToInt32(IDcodigo) > 0) Then
                Chk.Enabled = False
            End If

            strJs = HelperWeb.AsignarDatoControlHtml(Me.hCodigo.ClientID, IDcodigo)

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)

        End If
    End Sub
    Protected Sub gridv_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gridv.Sorting
        Try
            Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
            Me.LlenarGrilla()

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub
    Protected Sub btnGenerar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerar.Click
        Try
            Dim contador As Integer = 0
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

    Private Sub LimpiarControles()
        Me.btnGenerar.Attributes.Remove(ConstantesWeb.JsEventoOnClick)
        Me.hidAreaGestion_TipoExpediente.Value = ""
        Me.hCodigo.Value = ""
        Me.calFechaInicio.Clear()
        Me.calFechaFin.Clear()
        Me.LlenarCombos()
    End Sub

    Private Sub LimpiarGrilla()
        Me.gridv.DataSource = Nothing
        Me.gridv.DataBind()
        Me.UpdatePanelGrilla.Update()
    End Sub

    Protected Sub btnLimpiar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            Me.LimpiarControles()
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.uppBotones.Update()
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

#End Region

#Region "Metodos Privados"



    Private Sub LlenarJScript()

        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.ClientID)
        Dim js1 As String = HelperWeb.JavaScriptVerificarSeleccionControl(Me.hCodigoCheckSelecccion.ClientID, "Falta Seleccionar registro")

        Me.btnGenerarP.Attributes.Add(ConstantesWeb.JsEventoOnClick, js1)

    End Sub
   
    Private Function ListarTablasDatos() As DataTable

        Dim pvIdCodigoSilmax As String = Me.nbCodigoSILMAX.Text
        Dim pvNumeroExpediente As String = Me.txtNumeroExpediente.Text

        Dim pdFechaInicio As Nullable(Of DateTime) = Nothing
        Dim pdFechaFin As Nullable(Of DateTime) = Nothing
        Dim piIdAsunto_AreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim piIdAsesor_AreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim piIdPersonaEmpresa As Nullable(Of Integer) = Nothing
        Dim piIdCodigoHonorarioEspecial As Nullable(Of Integer) = Nothing
        Dim piIdAreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing

        If Me.ddlTipoHonorario.SelectedValue <> "-1" Then piIdCodigoHonorarioEspecial = Convert.ToInt32(Trim(Me.ddlTipoHonorario.SelectedValue))
        If Me.ddlAsunto.SelectedValue <> "-1" Then piIdAsunto_AreaGestion_TipoExpediente = Convert.ToInt32(Trim(Me.ddlAsunto.SelectedValue))
        If Me.ddlAsesor.SelectedValue <> "-1" Then piIdAsesor_AreaGestion_TipoExpediente = Convert.ToInt32(Trim(Me.ddlAsesor.SelectedValue))
        If Me.ddlEmpresa.SelectedValue <> "-1" Then piIdPersonaEmpresa = Convert.ToInt32(Trim(Me.ddlEmpresa.SelectedValue))
        If calFechaInicio.SelectedValue.HasValue = True Then pdFechaInicio = Me.calFechaInicio.SelectedDate
        If calFechaFin.SelectedValue.HasValue = True Then pdFechaFin = Me.calFechaFin.SelectedDate
        If Me.hidAreaGestion_TipoExpediente.Value.Length > 0 Then piIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.hidAreaGestion_TipoExpediente.Value)

        Dim oBePreFacturadaHonorarioEspecial As New BePreFacturadaHonorarioEspecial

        Return oBePreFacturadaHonorarioEspecial.Listar(pvIdCodigoSilmax, pvNumeroExpediente, piIdAsunto_AreaGestion_TipoExpediente, _
                    piIdAsesor_AreaGestion_TipoExpediente, piIdPersonaEmpresa, pdFechaInicio, _
                    pdFechaFin, piIdAreaGestion_TipoExpediente, piIdCodigoHonorarioEspecial)

    End Function

    Private Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer)
        Me.ReiniciarControles()
        'Dim i As Integer
        Dim v_Total As Decimal = 0
        Dim dt As DataTable = Me.ListarTablasDatos()
        Me.lblResultado.Visible = False
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            dw.Sort = columnaOrdenar
            Me.gridv.DataSource = dw
            indicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dw.Count, Me.gridv.PageSize, indicePagina)
            Me.gridv.PageIndex = indicePagina
        Else
            Me.gridv.DataSource = dt
            Me.lblResultado.Text = GRILLAVACIA
            Me.lblResultado.Visible = True
        End If
        Try
            Me.gridv.DataBind()
        Catch ex As Exception
            Me.gridv.DataSource = Nothing
            Me.gridv.PageIndex = 0
            Me.gridv.DataBind()
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        Try
            Me.ReiniciarControles()
            If (Me.hidAreaGestion_TipoExpediente.Value.Trim().Length > 0) Then
                Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            Else
                NetAjax.JsMensajeAlert(Me.Page, "Falta seleccionar el Area Gestión y Tipo de Expediente")
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

    Private Sub ReiniciarControles()
        Me.hGrillaIndicePagina.Value = 0
        Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        Me.hCodigo.Value = ConstantesWeb.VACIO
        Me.hCodigoCheckSelecccion.Value = ConstantesWeb.VACIO
    End Sub

    Private Sub RegistrarJsScriptSeleccionarExpediente()

        Dim IdAreaGestion As Integer = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)

        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleExpedienteHonorariosEBandeja.aspx", Me.btnActualizarGrilla, ConstantesWeb.ModoPagina.Nuevo)
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + IdAreaGestion.ToString() ' Me.hIdAreaGestion.Value
        strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso.atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso.ToString() + ConstantesWeb.SignoIGUAL + Me.hidAreaGestion_TipoExpediente.Value
        strUrl += ConstantesWeb.SignoAMPERSON + "vModalidadEgreso".ToString() + ConstantesWeb.SignoIGUAL + IdAreaGestion.ToString()

        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 560, 500, 50, 200, False, False)

        Me.btnGenerar.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)

    End Sub

    Public Sub CargarFormularioPagina()
        Try
            If Not Me.Page.IsPostBack Then
                Me.CargarFormulario()
                Me.HistorialWebRestablecerPagina()
            End If
        Catch ex As Exception
            Throw ex
        End Try

    End Sub


    Private Sub CargarFormulario()
        Try
            Me.LlenarJScript()
            Me.LlenarCombos()
            Me.LlenarDatos()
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
        Me.LlenarComboTipoHonorario()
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
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                Me.ddlAsunto.DataValueField = Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString()
                Me.ddlAsunto.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
                Me.ddlAsunto.DataBind()
            End If
        End If
        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)

    End Sub

    Private Sub LlenarComboEmpresa()
        Me.ddlEmpresa.Items.Clear()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersonaFacturada()
        Me.ddlEmpresa.DataSource = dt
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Me.ddlEmpresa.DataValueField = Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()
            Me.ddlEmpresa.DataTextField = Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()
            Me.ddlEmpresa.DataBind()
        End If
        HelperWeb.ComboAddItemTodos(Me.ddlEmpresa)
    End Sub

    Private Sub LlenarComboTipoHonorario()
        HelperWeb.LlenarComboTablaTablas(Me.ddlTipoHonorario, Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.HonorarioEspecial))
        HelperWeb.ComboAddItemTodos(Me.ddlTipoHonorario)

    End Sub

    Private Sub HistorialWebRestablecerPagina()
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Private Sub HistorialWebIrPaginaSiguiente()
        HistorialWeb.HistorialWebIrPaginaSiguiente(Me.Page, Me.hGrillaColumnaOrdenamiento, Me.hGrillaIndicePagina, Me.ddlAsunto, Me.ddlAsesor, Me.ddlEmpresa, Me.ddlTipoHonorario, Me.calFechaInicio, Me.calFechaFin)
    End Sub

#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar()

        'Dim oPrefacturaBE As New System.Collections.Generic.List(Of PrefacturaBE)
        'Dim j As Integer

        'For j = 0 To Me.gridv.Rows.Count - 1
        '    Dim e As New System.Web.UI.WebControls.GridViewRowEventArgs(Me.gridv.Rows(j))
        '    Dim isChecked As Boolean = CType(e.Row.FindControl(ControlCheckBox), CheckBox).Checked
        '    Dim oBE As PrefacturaBE = Nothing

        '    If isChecked Then
        '        oBE = New PrefacturaBE

        '        Dim iIdPrefacturaTipo As Integer = Convert.ToInt32(Me.gridv.DataKeys(j).Item("idPrefacturaTipo")) 'Convert.ToInt32(e.Row.Cells(2).Text)
        '        Dim iTipoPrefactura As Integer = Convert.ToInt32(Me.gridv.DataKeys(j).Item("TipoPrefactura")) 'Convert.ToInt32(e.Row.Cells(15).Text)

        '        Dim iPeatc_iIdPeriodo_AreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.gridv.DataKeys(j).Item("peatc_iIdPeriodo_AreaGestion_TipoExpediente")) 'Convert.ToInt32(e.Row.Cells(3).Text)
        '        Dim iTablc_iIdCodigoMoneda As Integer = Convert.ToInt32(Me.gridv.DataKeys(j).Item("tablc_iIdCodigoMoneda")) 'Convert.ToInt32(e.Row.Cells(12).Text)
        '        Dim dPrefc_nMontoPrefatura As Decimal = Convert.ToDecimal(e.Row.Cells(14).Text)

        '        Select Case iTipoPrefactura
        '            Case 1 'PreFactura-Tabla(tb:Acto Procesal) 
        '                oBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = iIdPrefacturaTipo
        '                oBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = Nothing
        '                oBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = Nothing
        '            Case 2 'PreFactura-Recuperos(tb:Ingreso Cobros) 
        '                oBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = Nothing
        '                oBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = Nothing
        '                oBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = iIdPrefacturaTipo
        '            Case 3, 4, 5, 6 'PreFactura-Honorarios(tb:Honorarios Especiales) 
        '                oBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = Nothing
        '                oBE.Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = iIdPrefacturaTipo
        '                oBE.Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = Nothing
        '        End Select

        '        oBE.Tablc_iIdCodigoPrefactura = iTipoPrefactura
        '        oBE.Peatc_iIdPeriodo_AreaGestion_TipoExpediente = iPeatc_iIdPeriodo_AreaGestion_TipoExpediente
        '        oBE.Prefc_nMontoPrefatura = dPrefc_nMontoPrefatura
        '        oBE.Tablc_iIdCodigoMoneda = iTablc_iIdCodigoMoneda
        '        oBE.Prefc_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession

        '        oPrefacturaBE.Add(oBE)

        '    End If
        'Next

        'Dim retorno As Integer = 0
        'Dim oBePreFacturadaHonorarioEspecial As New BePreFacturadaHonorarioEspecial
        'retorno = oBePreFacturadaHonorarioEspecial.Insertar(oPrefacturaBE)
        'Select Case retorno
        '    Case -1
        '        NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException.ToString(), ConstantesWeb.MensajeNombre.ToString())
        '    Case Is >= 0
        '        NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        '        'Actualizar la data
        '        Me.LlenarGrilla()
        'End Select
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
            Me.LlenarGrilla()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.RegistrarJScript()
    End Sub

    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrilla)
    End Sub

    Protected Sub ddlAreaGestion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Me.hidAreaGestion_TipoExpediente.Value = ""
            Me.LimpiarGrilla()
            Me.LlenarComboTipoExpediente()
            Me.LLenarComboAsesor()
            Me.LlenarComboAsunto()
            Me.LlenarComboEmpresa()
            Me.LlenarComboTipoHonorario()
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.uppBotones.Update()
        End Try
    End Sub

    Protected Sub ddlTipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExpediente.SelectedIndexChanged
        Try
            Me.btnGenerar.Attributes.Remove(ConstantesWeb.JsEventoOnClick)
            If (Me.ddlTipoExpediente.Items.Count > 0) AndAlso (Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue) > 0) Then
                Me.RegistrarJsScriptSeleccionarExpediente()
                Me.hidAreaGestion_TipoExpediente.Value = Convert.ToInt32(Me.ddlTipoExpediente.SelectedValue)
            End If

            Me.LLenarComboAsesor()
            Me.LlenarComboAsunto()
            Me.LlenarComboEmpresa()
            Me.LlenarComboTipoHonorario()

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

End Class


