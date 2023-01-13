Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucBandejaAdministracionProvisiones
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ColumnaOrdenamiento As String = "prefc_iIdPreFactura ASC"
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
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(1).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)
            Dim strJs As String = ConstantesWeb.VACIO
            Dim IDcodigo As String = ConstantesWeb.VACIO
            If Not IsDBNull(dr(Enumeradores.colProvisiones.expec_iIdExpediente.ToString())) Then
                IDcodigo = Convert.ToString(Convert.ToInt32(dr(Enumeradores.colProvisiones.expec_iIdExpediente.ToString())))
                e.Row.Cells(0).Enabled = True
            Else
                IDcodigo = ConstantesWeb.ValorConstanteMenosUno.ToString()
                e.Row.Cells(0).Enabled = True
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
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

    Protected Sub chkSeleccionarTodos_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim chkSeleccionarTodos As CheckBox = CType(sender, CheckBox)
        If chkSeleccionarTodos.Checked = True Then
            For k As Integer = 0 To gridv.Rows.Count - 1
                Dim drg As GridViewRow = gridv.Rows(k)
                Dim myCheckBox As CheckBox
                myCheckBox = CType(drg.FindControl(ControlCheckBox), CheckBox)
                If Convert.ToString(Me.gridv.DataKeys(k).Item("expec_iIdExpediente")).Trim().Length = 0 Then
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
        Try
            Me.ddlAsunto.SelectedIndex = 0
            Me.ddlAsesor.SelectedIndex = 0
            Me.gridv.DataSource = Nothing
            Me.gridv.DataBind()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

    Protected Sub ddlDepartamento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDepartamento.SelectedIndexChanged
        Try
            Me.LlenarComboProvincias(Me.ddlDepartamento.SelectedItem.Value)
        Catch ex As Exception
            Throw ex
        Finally
            Me.uppProvincia.Update()
        End Try
    End Sub

    Protected Sub ddlTipoProceso_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoProceso.SelectedIndexChanged
        Try
            Dim piIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlTipoProceso.SelectedValue)
            Dim piIdAreaGestion As Integer = Convert.ToInt32(Me.hIdAreaGestion.Value)
            Me.LlenarComboAsesor(piIdAreaGestion_TipoExpediente)
            Me.LlenarComboAsunto(piIdAreaGestion_TipoExpediente)
            Me.LlenarComboTipoPretension(piIdAreaGestion_TipoExpediente)
            Me.LlenarComboCompetencia(piIdAreaGestion_TipoExpediente, piIdAreaGestion)
        Catch ex As Exception
            Throw ex
        Finally
            Me.uppAsesor.Update()
            Me.uppCompetencia.Update()
            Me.uppAsunto.Update()
        End Try
    End Sub

#End Region

#Region "Metodos Privados"

    Public Sub CargarControlUsuario(ByVal idAreaGestion As Integer)
        Try
            Me.hIdAreaGestion.Value = idAreaGestion.ToString()
            'Me.CargarFiltros(idAreaGestion)
            Me.LlenarCombos()
            Me.CargarFormulario()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub CargarFiltros(ByVal idAreaGestion As Integer)
        Select Case idAreaGestion
            Case Convert.ToInt32(Enumeradores.AreaGestion.AREA_CIVIL)
                Me.ddlEntidadAdministrativa.Visible = False
                Me.lblEntidadAdministrativa.Visible = False
                Me.lblDelito.Visible = False
                Me.ddlPrescripcion.Visible = False
                Me.lblPretension.Visible = False
                Me.lblJuzgado.Visible = False
                Me.ddlJuzgado.Visible = False
            Case Convert.ToInt32(Enumeradores.AreaGestion.AREA_LABORAL)
                Me.ddlEntidadAdministrativa.Visible = False
                Me.lblEntidadAdministrativa.Visible = False
                Me.lblDelito.Visible = False
                'Me.ddlDelito.Visible = False
                Me.lblJuzgado.Visible = False
                Me.ddlJuzgado.Visible = False
                Me.rblTipoCompetencia.Visible = False
            Case Convert.ToInt32(Enumeradores.AreaGestion.AREA_PENAL)
                Me.ddlEntidadAdministrativa.Visible = False
                Me.lblEntidadAdministrativa.Visible = False
                Me.lblPretension.Visible = False
            Case Convert.ToInt32(Enumeradores.AreaGestion.AREA_ADMINISTRATIVO)
                Me.lblDepartamento.Visible = False
                Me.ddlDepartamento.Visible = False
                Me.lblProvincia.Visible = False
                Me.ddlProvincia.Visible = False
                Me.lblDelito.Visible = False
                Me.ddlPrescripcion.Visible = False
                Me.lblPretension.Visible = False
                Me.lblJuzgado.Visible = False
                Me.ddlJuzgado.Visible = False
                Me.ddlDependencia.Visible = False
                Me.lblNombre.Visible = False
                Me.txtNombre.Visible = False
                Me.rblTipoCompetencia.Visible = False
            Case Convert.ToInt32(Enumeradores.AreaGestion.AREA_TELECOMUNICACIONES)
                Me.ddlEntidadAdministrativa.Visible = False
                Me.lblEntidadAdministrativa.Visible = False
                Me.ddlAsesor.Visible = False
                Me.lblAsesor.Visible = False
                Me.lblDelito.Visible = False
                Me.ddlPrescripcion.Visible = False
                Me.lblJuzgado.Visible = False
                Me.ddlJuzgado.Visible = False
                Me.lblPretension.Visible = False
        End Select
    End Sub
    Private Sub LlenarJScript()
        'Dim JSbtnConfigurar As String = HelperWeb.JavaScriptVerificarSeleccionControl(Me.hCodigo.ClientID, ConstantesWeb.MensajeSeleccioneRegistro.ToString())
        'Me.btnModificar.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), JSbtnConfigurar)
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.ClientID)
        'Me.btnEliminar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

    End Sub

    Private Function ListarTablasDatos() As DataTable
        Dim TipoProceso As Nullable(Of Integer) = Nothing
        Dim Demandante As String = ""
        Dim Demandado As String = ""
        Dim peric_dFechaInicioPeriodo As Nullable(Of DateTime) = Nothing
        Dim peric_dFechaFinPeriodo As Nullable(Of DateTime) = Nothing
        Dim Asunto As Nullable(Of Integer) = Nothing
        Dim Asesor As Nullable(Of Integer) = Nothing
        Dim idEntidadAdm As Nullable(Of Integer) = Nothing
        Dim Departamento As String
        Dim Provincia As String
        Dim Dependencia As Nullable(Of Integer) = Nothing
        Dim TipoCompetencia As Nullable(Of Integer) = Nothing
        Dim NumExpediente As String = ""
        If Me.txtNumExpediente.Text <> "" Then NumExpediente = txtNumExpediente.Text
        If Me.ddlTipoProceso.SelectedValue <> "-1" Then TipoProceso = Convert.ToInt32(Trim(Me.ddlTipoProceso.SelectedValue)) Else TipoProceso = -1
        If Me.ddlAsunto.SelectedValue <> "-1" Then Asunto = Convert.ToInt32(Trim(Me.ddlAsunto.SelectedValue)) Else Asunto = -1
        If Me.ddlAsesor.SelectedValue <> "-1" Then Asesor = Convert.ToInt32(Trim(Me.ddlAsesor.SelectedValue)) Else Asesor = -1
        If Me.ddlDepartamento.SelectedValue <> "" Then Departamento = Trim(Me.ddlDepartamento.SelectedValue) Else Departamento = ""
        If Me.ddlProvincia.SelectedValue <> "" Then Provincia = Trim(Me.ddlProvincia.SelectedValue) Else Provincia = ""
        If Me.ddlDependencia.SelectedValue <> "-1" Then Dependencia = Convert.ToInt32(Trim(Me.ddlDependencia.SelectedValue)) Else Dependencia = -1
        If Me.rblTipoCompetencia.SelectedValue <> "-1" Then TipoCompetencia = Convert.ToInt32(Trim(Me.rblTipoCompetencia.SelectedValue)) Else TipoCompetencia = -1
        If CalFechaInicioNotificacion.SelectedValue.HasValue = True Then peric_dFechaInicioPeriodo = Me.CalFechaInicioNotificacion.SelectedDate 'Else peric_dFechaInicioPeriodo = Date.Now()
        If CalFechaFinNotificacion.SelectedValue.HasValue = True Then peric_dFechaFinPeriodo = Me.CalFechaFinNotificacion.SelectedDate 'Else peric_dFechaFinPeriodo = Date.Now()

        Select Case Me.rblTipoCompetencia.SelectedValue.ToString
            Case -1
                Demandante = txtNombre.Text
                Demandado = txtNombre.Text
            Case 31
                Demandante = txtNombre.Text
            Case 32
                Demandado = txtNombre.Text
        End Select


        Select Case Me.hIdAreaGestion.Value
            Case 1
                idEntidadAdm = -1
            Case 4
                idEntidadAdm = Convert.ToInt32(Trim(Me.ddlEntidadAdministrativa.SelectedValue))
            Case 3
                idEntidadAdm = Convert.ToInt32(Trim(Me.ddlJuzgado.SelectedValue))
        End Select


        Dim idPretension As Integer = Convert.ToInt32(Trim(Me.ddlPrescripcion.SelectedValue))
        Dim oBeProvisiones As New BeProvisiones
        Return oBeProvisiones.Listar(Me.hIdAreaGestion.Value, TipoProceso, peric_dFechaInicioPeriodo, peric_dFechaFinPeriodo, NumExpediente, Asunto, Asesor, Departamento, Provincia, Demandante, Demandado, idEntidadAdm, idPretension)
    End Function

    Private Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer)
        Me.ReiniciarControles()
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
        End Try
    End Sub

    Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
        Try
            Me.ReiniciarControles()
            Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.UpdatePanelGrilla.Update()
        End Try
    End Sub

    Private Sub ReiniciarControles()
        Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        Me.hCodigo.Value = ConstantesWeb.VACIO
    End Sub

    Private Sub CargarFormulario()
        Try
            Me.LlenarJScript()
            Me.LlenarDatos()
            Me.LlenarGrilla()
            If Not (Me.Page.IsPostBack) Then
                Me.HistorialWebRestablecerPagina()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub LlenarComboAreaGestion()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlAreaGestion)
    End Sub

    Private Sub LlenarCombos()

        'Me.LlenarComboTipoAreaGestionTipoProceso(Convert.ToInt32(Me.hIdAreaGestion.Value))

        Me.LlenarComboAreaGestion()

        Me.LlenarComboDepartamentos()
        Me.LlenarDependencia()
        Me.LlenarComboempresaGrupo()
        Me.LlenarComboPrescripcion()

        HelperWeb.ComboAddItemSeleccionar(Me.ddlAsunto)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAsesor)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoProceso)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlProvincia)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlJuzgado)
        HelperWeb.ComboAddItemTodos(Me.rblTipoCompetencia)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDelito)

        Me.rblTipoCompetencia.SelectedValue = Convert.ToInt32(ConstantesWeb.ValorConstanteMenosUno.ToString())
    End Sub

    Private Sub LlenarComboPrescripcion()
        HelperWeb.ComboLlenarDatosSiNo(Me.ddlPrescripcion)
        HelperWeb.ComboAddItemTodos(Me.ddlPrescripcion)
    End Sub

    Private Sub LlenarComboempresaGrupo()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersona(Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Empresa), Convert.ToInt32(Enumeradores.Tipo_Persona_Empresa.EmpresaDelGrupo))
        HelperWeb.LlenarCombo(Me.ddlEmpresaTdP, Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString(), Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEmpresaTdP)
    End Sub

    Private Sub LlenarComboEntidadAdministrativa(ByVal piIdAreaGestion_TipoExpediente As Integer)
        Dim oCBeEntidadAdministrativa As New BeEntidadAdministrativa
        Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(piIdAreaGestion_TipoExpediente)
        Dim oBeEntidadDependencia_AreaGestion_TipoExpediente As New BeEntidadDependencia_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeEntidadDependencia_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, IdAreaGestion_TipoExpediente, ConstantesWeb.ValorConstanteMenosUno)
        Dim CampoValor As String = Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString()
        Dim CampoMostrar As String = Enumeradores.colEntidadDependencia.entic_vNombreEntidadDependencia.ToString()
        HelperWeb.LlenarCombo(Me.ddlEntidadAdministrativa, CampoValor, CampoMostrar, dt)
        HelperWeb.ComboAddItemTodos(Me.ddlEntidadAdministrativa)
    End Sub

    Private Sub LlenarComboTipoPretension(ByVal piIdAreaGestion_TipoExpediente As Integer)
        Dim oBeAreaGestion_TipoExpediente_Pretension As New BeAreaGestion_TipoExpediente_Pretension
        Dim dt As DataTable
        dt = oBeAreaGestion_TipoExpediente_Pretension.Listar(piIdAreaGestion_TipoExpediente)
        HelperWeb.LlenarCombo(Me.ddlDelito, Enumeradores.colAreaGestion_TipoExpediente_Pretension.agtpc_iIdAreaGestion_TipoExpediente_Pretension.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDelito)
    End Sub

    Private Sub LlenarComboJuzgado(ByVal piIdAreaGestion_TipoExpediente As Integer)
        Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(piIdAreaGestion_TipoExpediente)
        Dim oBeEntidadDependencia_AreaGestion_TipoExpediente As New BeEntidadDependencia_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeEntidadDependencia_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, IdAreaGestion_TipoExpediente, ConstantesWeb.ValorConstanteMenosUno)
        Dim CampoValor As String = Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString()
        Dim CampoMostrar As String = Enumeradores.colEntidadDependencia.entic_vNombreEntidadDependencia.ToString()
        HelperWeb.LlenarCombo(Me.ddlJuzgado, CampoValor, CampoMostrar, dt)
        HelperWeb.ComboAddItemTodos(Me.ddlJuzgado)
    End Sub

    Private Sub LlenarDependencia()
        'Dependencia
        HelperWeb.LlenarComboTablaTablas(ddlDependencia, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Empresa)
        HelperWeb.ComboAddItemTodos(Me.ddlDependencia)
    End Sub

    Private Sub LlenarComboCompetencia(ByVal piIdAreaGestion_TipoExpediente As Integer, ByVal piIdAreaGestion As Integer)
        Me.rblTipoCompetencia.Items.Clear()
        Dim dt As New DataTable
        Dim oCBeCompetencia As New BeCompetencia
        dt = oCBeCompetencia.ListarCompetenciaAreaGestionTipoExpediente(piIdAreaGestion_TipoExpediente, piIdAreaGestion)
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Me.rblTipoCompetencia.DataSource = dt
            Me.rblTipoCompetencia.DataValueField = Enumeradores.colAreaGestion_TipoExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString()
            Me.rblTipoCompetencia.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.rblTipoCompetencia.DataBind()
        End If
        HelperWeb.ComboAddItemTodos(Me.rblTipoCompetencia)
        Me.rblTipoCompetencia.SelectedValue = Convert.ToInt32(ConstantesWeb.ValorConstanteMenosUno.ToString())
    End Sub

    Private Sub LlenarComboAsesor(ByVal piIdAreaGestion_TipoExpediente As Integer)
        Me.ddlAsesor.Items.Clear()
        Dim dt As New DataTable
        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        dt = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, piIdAreaGestion_TipoExpediente, ConstantesWeb.ValorConstanteMenosUno)
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Me.ddlAsesor.DataSource = dt
            Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
            Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
            Me.ddlAsesor.DataBind()
        End If
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAsesor)
    End Sub

    Private Sub LlenarComboAsunto(ByVal piIdAreaGestion_TipoExpediente As Integer)
        Me.ddlAsunto.Items.Clear()
        Dim oCBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim dt As DataTable = oCBeAsunto_AreaGestion_TipoExpediente.Listar(piIdAreaGestion_TipoExpediente)
        Me.ddlAsunto.DataSource = dt
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Me.ddlAsunto.DataValueField = Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString()
            Me.ddlAsunto.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.ddlAsunto.DataBind()
        End If
        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)
    End Sub

    Private Sub LlenarComboTipoAreaGestionTipoProceso(ByVal piIdAreaGestion As Integer)
        Me.ddlTipoProceso.Items.Clear()
        Dim dt As New DataTable
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        dt = oBeAreaGestion_TipoExpediente.Listar(piIdAreaGestion, ConstantesWeb.VACIO)
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Me.ddlTipoProceso.DataSource = dt
            Me.ddlTipoProceso.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
            Me.ddlTipoProceso.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.ddlTipoProceso.DataBind()
        End If
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoProceso)
    End Sub

    Private Sub LlenarComboDepartamentos()
        Me.ddlDepartamento.Items.Clear()
        Dim dt As New DataTable
        Dim oCBeUbigeo As New BeUbigeo
        dt = oCBeUbigeo.ListarDepartamentos(ConstantesWeb.VACIO.ToString())
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Me.ddlDepartamento.DataSource = dt
            Me.ddlDepartamento.DataValueField = Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString()
            Me.ddlDepartamento.DataTextField = Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString()
            Me.ddlDepartamento.DataBind()
        End If
        HelperWeb.ComboAddItemSeleccionarVacio(Me.ddlDepartamento)
    End Sub

    Private Sub LlenarComboProvincias(ByVal vIdDepartamento As String)
        Me.ddlProvincia.Items.Clear()
        Dim dt As New DataTable
        Dim oCBeUbigeo As New BeUbigeo
        dt = oCBeUbigeo.ListarProvincias(vIdDepartamento)
        Me.ddlProvincia.DataSource = dt
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Me.ddlProvincia.DataValueField = Enumeradores.colProvincias.vproc_vIdProvincia.ToString()
            Me.ddlProvincia.DataTextField = Enumeradores.colProvincias.vproc_vNombre.ToString()
            Me.ddlProvincia.DataBind()
        End If
        HelperWeb.ComboAddItemSeleccionarVacio(Me.ddlProvincia)
    End Sub

    Private Sub HistorialWebRestablecerPagina()
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Private Sub HistorialWebIrPaginaSiguiente()
        ' HistorialWeb.HistorialWebIrPaginaSiguiente(Me.Page, Me.hGrillaColumnaOrdenamiento, Me.hGrillaIndicePagina, Me.ddlAsunto, Me.ddlAsesor, Me.ddlEmpresa, Me.ddlTipoPrefactura, Me.calFechaInicio, Me.calFechaFin)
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

    Protected Sub ddlAreaGestion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAreaGestion.SelectedIndexChanged
        Try
            Dim piIdAreaGestion As Integer = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)
            Me.LlenarComboTipoAreaGestionTipoProceso(piIdAreaGestion)
        Catch ex As Exception
            Throw ex
        Finally

        End Try
    End Sub
End Class


