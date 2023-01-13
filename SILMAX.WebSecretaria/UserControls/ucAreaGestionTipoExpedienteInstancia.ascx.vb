Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UserControls_ucAreaGestionTipoExpedienteInstancia
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ColumnaOrdenamiento As String = "vInstancia ASC"
    Private Const ColumnaOrdenamiento2 As String = "tablc_iCodigo ASC"
    Private Const ControlCheckBox As String = "chkSeleccionar"
    Private Const ControlCheckboxNivelInstancia As String = "ChkNivelInstancia"
#End Region
#Region "Metodos Privados"
    Private Function ListarAreaGestionTipoExpedienteInstancia() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlAreaGestion_Instancia.SelectedValue())
        Dim descripcionAsunto As String = Nothing

        If Len(Trim(Me.txtInstancia.Text)) > 0 Then descripcionAsunto = Trim(Me.txtInstancia.Text)
        Dim oBeAreaGestion_TipoExpediente_Instancia As New BeAreaGestion_TipoExpediente_Instancia
        Return oBeAreaGestion_TipoExpediente_Instancia.Listar_Detalle(agtec_iIdAreaGestion_TipoExpediente, descripcionAsunto, 1)
    End Function

    Private Sub OrdenamientoPaginacionAreaGestionTipoExpedienteInstancia(ByVal columnaOrdenar As String, ByVal indicePagina As Integer)
        Me.ReiniciarControles()
        Dim dt As DataTable = Me.ListarAreaGestionTipoExpedienteInstancia()
        Me.lblResultado.Visible = False

        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            dw.Sort = columnaOrdenar
            Me.gridv.DataSource = dw
            indicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dw.Count, Me.gridv.PageSize, indicePagina)
            Me.gridv.PageIndex = indicePagina
            Me.lblTotalBdRegistro.Text = dw.Count.ToString()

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

        Catch ex As Exception
            Me.gridv.DataSource = Nothing
            Me.gridv.PageIndex = 0
            Me.gridv.DataBind()
            Me.lblTotalBdRegistro.Text = "0"
        End Try
    End Sub

    Private Sub LlenarGrillaAreaGestionTipoExpedienteInstancia()
        Me.OrdenamientoPaginacionAreaGestionTipoExpedienteInstancia(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
    End Sub

    Private Function ListarAreaGestionTipoExpedienteInstanciaDisponibles() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlAreaGestion_Instancia.SelectedValue)
        Dim descripcionAsunto As String = Nothing

        If Len(Trim(Me.txtInstanciaDescripcion.Text)) > 0 Then descripcionAsunto = Trim(Me.txtInstanciaDescripcion.Text)
        Dim oBeAreaGestion_TipoExpediente_Instancia As New BeAreaGestion_TipoExpediente_Instancia
        Return oBeAreaGestion_TipoExpediente_Instancia.Listar_Detalle(agtec_iIdAreaGestion_TipoExpediente, descripcionAsunto, 2)
    End Function

    Private Sub OrdenamientoPaginacionAreaGestionTipoExpedienteInstanciaDisponible(ByVal columnaOrdenar As String, ByVal indicePagina As Integer)
        Me.ReiniciarControles()
        Dim dt As DataTable = Me.ListarAreaGestionTipoExpedienteInstanciaDisponibles()
        Me.lblResultado2.Visible = False

        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            dw.Sort = columnaOrdenar
            Me.gridv2.DataSource = dw
            indicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dw.Count, Me.gridv2.PageSize, indicePagina)
            Me.gridv2.PageIndex = indicePagina
            Me.lblTotalBdRegistro2.Text = dw.Count.ToString()

            Me.lblTotalRegistros2.Visible = True
            Me.lblTotalBdRegistro2.Visible = True
        Else
            Me.gridv2.DataSource = dt
            Me.lblResultado2.Text = GRILLAVACIA
            Me.lblResultado2.Visible = True
            Me.lblTotalRegistros2.Visible = False
            Me.lblTotalBdRegistro2.Visible = False
        End If

        Try
            Me.gridv2.DataBind()

        Catch ex As Exception
            Me.gridv2.DataSource = Nothing
            Me.gridv2.PageIndex = 0
            Me.gridv2.DataBind()
            Me.lblTotalBdRegistro2.Text = "0"
        End Try
    End Sub

    Private Sub LlenarGrillaAreaGestionTipoExpedienteInstanciaDisponible()
        Me.OrdenamientoPaginacionAreaGestionTipoExpedienteInstanciaDisponible(Me.hGrillaColumnaOrdenamiento2.Value, Convert.ToInt32(Me.hGrillaIndicePagina2.Value))
    End Sub

    Private Sub InsertarAreaGestionTipoExpedienteInstancia()
        Dim oAreaGestion_TipoExpediente_InstanciaBE As New System.Collections.Generic.List(Of AreaGestion_TipoExpediente_InstanciaBE)
        Dim j As Integer

        For j = 0 To Me.gridv2.Rows.Count - 1
            Dim e As New System.Web.UI.WebControls.GridViewRowEventArgs(Me.gridv2.Rows(j))
            Dim isChecked As Boolean = CType(e.Row.FindControl(ControlCheckBox), CheckBox).Checked
            Dim ischekedNivel As Boolean = CType(e.Row.FindControl(ControlCheckboxNivelInstancia), CheckBox).Checked
            Dim oBE As AreaGestion_TipoExpediente_InstanciaBE = Nothing

            If isChecked Then
                oBE = New AreaGestion_TipoExpediente_InstanciaBE

                oBE.Agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAreaGestion_Instancia.SelectedValue)
                oBE.Tablc_iIdCodigoInstancia = Convert.ToInt32(Me.gridv2.DataKeys(j).Item("tablc_iCodigo"))
                oBE.Ateic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession
                If ischekedNivel Then 'oe web cambia esta linea
                    oBE.Tablc_iIdTablaCodigoNivelInstancia = Types.ConvertNullInt32(Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Nivel_Instancia))
                    oBE.Tablc_iIdCodigoNivelInstancia = Types.ConvertNullInt32(ConstantesWeb.ValorConstanteUno)
                Else
                    oBE.Tablc_iIdTablaCodigoNivelInstancia = Types.ConvertNullInt32(Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Nivel_Instancia))
                    oBE.Tablc_iIdCodigoNivelInstancia = Types.ConvertNullInt32(ConstantesWeb.ValorConstanteDos)
                End If
                oAreaGestion_TipoExpediente_InstanciaBE.Add(oBE)
            End If
        Next

        Dim retorno As Integer = 0
        Dim oBeAreaGestion_TipoExpediente_Instancia As New BeAreaGestion_TipoExpediente_Instancia
        retorno = oBeAreaGestion_TipoExpediente_Instancia.Insertar(oAreaGestion_TipoExpediente_InstanciaBE)
        'oBeAreaGestion_TipoExpediente_TipoIngreso.Insertar(oAreaGestion_TipoExpediente_TipoIngresoBE)
        Select Case retorno
            Case -1
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Case Is >= 0
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
                Me.LlenarGrillaAreaGestionTipoExpedienteInstanciaDisponible()
                Me.LlenarGrillaAreaGestionTipoExpedienteInstancia()
        End Select

    End Sub

    Private Function ValidarCamposPrincipal() As Boolean
        If Me.ddlAreaGestion_Instancia.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvAreaGestion_Instancia.ErrorMessage)
            Return False
        End If

        Return True
    End Function

    Private Sub ReiniciarControles()
        Me.hGrillaIndicePagina.Value = 0
        Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        Me.hCodigo.Value = ""

        Me.hGrillaIndicePagina2.Value = 0
        Me.hGrillaColumnaOrdenamiento2.Value = ColumnaOrdenamiento2
        Me.hCodigo2.Value = ""
    End Sub

    Private Sub LlenarAreaGestionTipoExpediente()
        Me.ddlAreaGestion_Instancia.Items.Clear()
        If (Me.ddlAreaGestion.Items.Count > 0) AndAlso (Convert.ToInt32(Me.ddlAreaGestion.SelectedValue) > 0) Then
            Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
            Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(Convert.ToInt32(Me.hIdAreaGestion.Value), Nothing)

            Me.ddlAreaGestion_Instancia.DataSource = dt
            Me.ddlAreaGestion_Instancia.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
            Me.ddlAreaGestion_Instancia.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.ddlAreaGestion_Instancia.DataBind()
        End If
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAreaGestion_Instancia)
    End Sub

    Private Sub LlenarCombos()
        Me.LlenarComboAreaGestionPorUsuario()
        Me.LlenarAreaGestionTipoExpediente()
    End Sub
    Private Sub LlenarComboAreaGestionPorUsuario()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlAreaGestion)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAreaGestion)
    End Sub

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.ClientID)
        Me.btnQuitar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Me.rfvAreaGestion_Instancia.ErrorMessage = "Falta Seleccionar el Area de Gestion del Tipo Expediente"
        Me.rfvAreaGestion_Instancia.ToolTip = Me.rfvAreaGestion_Instancia.ErrorMessage
        Me.rfvAreaGestion_Instancia.InitialValue = ConstantesWeb.ValorConstanteMenosUno
    End Sub

    Private Sub LlenarDatos()
        If Me.hGrillaIndicePagina.Value.Length = 0 Then
            Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hGrillaColumnaOrdenamiento.Value.Length = 0 Then
            Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        End If

        If Me.hGrillaIndicePagina2.Value.Length = 0 Then
            Me.hGrillaIndicePagina2.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hGrillaColumnaOrdenamiento2.Value.Length = 0 Then
            Me.hGrillaColumnaOrdenamiento2.Value = ColumnaOrdenamiento2
        End If
    End Sub

    Private Sub HistorialWebRestablecerPagina()
        'HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Private Sub EliminarAreaGestionTipoExpedienteInstancia()
        Dim oAreaGestion_TipoExpediente_InstanciaBE As New AreaGestion_TipoExpediente_InstanciaBE
        Dim oBeAreaGestion_TipoExpediente_Instancia As New BeAreaGestion_TipoExpediente_Instancia
        oAreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia = Convert.ToInt32(Trim(Me.hCodigo.Value))
        oAreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdUsuarioElimina = HelperWeb.CuIdUsuarioInicioSession

        Dim retorno As Integer = oBeAreaGestion_TipoExpediente_Instancia.Eliminar(oAreaGestion_TipoExpediente_InstanciaBE)

        Select Case retorno
            Case Is < 0
                NetAjax.JsMensajeAlert(Me.Page, "No se pudo Eliminar el Asunto por estar asociado a un Expediente")
            Case Is >= 1
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
                Me.hCodigo.Value = ""
                Me.LlenarGrillaAreaGestionTipoExpedienteInstancia()
        End Select
    End Sub

    Private Sub CargarFormulario()
        Try
            Me.LlenarJScript()
            Me.LlenarCombos()
            Me.LlenarDatos()

            If Not (Me.Page.IsPostBack) Then
                Me.HistorialWebRestablecerPagina()
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Sub ActivaDesactivasControlesFiltroPrincipal(ByVal ActivarControles As Boolean)
        Me.ddlAreaGestion_Instancia.Enabled = ActivarControles
        Me.ddlAreaGestion.Enabled = ActivarControles
        Me.txtInstancia.Enabled = ActivarControles
        Me.btnConsultar.Enabled = ActivarControles
    End Sub

    Private Sub ProcesoTabIndex(ByVal index As Integer)
        Dim IdExpediente As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
        Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()))
        Dim strNumeroExpediente As String = Convert.ToString(Me.Page.Request.Params(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()))

        Select Case index
            Case 0
                Me.ActivaDesactivasControlesFiltroPrincipal(True)
            Case 1
                If Me.ValidarCamposPrincipal() Then
                    Me.ActivaDesactivasControlesFiltroPrincipal(False)
                    Me.Panel1.Visible = True
                    Me.lblTituloSecundario.Text = Me.ddlAreaGestion_Instancia.SelectedItem.ToString
                    Me.LlenarGrillaAreaGestionTipoExpedienteInstanciaDisponible()
                Else
                    Me.mvTAB.ActiveViewIndex = 0
                End If
        End Select
        Me.UpdatePanelFiltroPrincipal.Update()
    End Sub
    Private Sub LimpiarGrilla()
        Me.gridv.DataSource = Nothing
        Me.gridv.DataBind()
        Me.lblTotalBdRegistro.Text = ""
        Me.lblTotalRegistros.Visible = False
    End Sub
    Private Sub LlenarJScript2()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(hCodigo.ClientID)
        Me.btnQuitar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)
    End Sub
#End Region

#Region "Metodos Publicos"
    Public Sub CargarControlUsuario()
        Try

            Me.CargarFormulario()
            Me.LlenarJScript2()
            Me.LlenarJScript()


        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region "Metodos de Controles"


    Protected Sub btnConsultar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConsultar.Click
        Try
            If Me.ValidarCamposPrincipal() Then
                Me.LlenarGrillaAreaGestionTipoExpedienteInstancia()
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub

    Protected Sub btnPrincipal_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrincipal.Click, btnSecundario.Click
        Try
            For Each cot As System.Web.UI.Control In Me.pnControlTAB.Controls
                If (System.Type.Equals(cot.GetType(), CType(sender, Button).GetType())) Then
                    Dim btn As Button = CType(cot, Button)
                    Dim btnSelect As Button = CType(sender, Button)

                    btn.CssClass = "BotonEstandarTabInactivo"
                    If (btn.Equals(btnSelect)) Then
                        btnSelect.CssClass = "BotonEstandarTabActivo"
                        Dim index As Integer = Convert.ToInt32(btnSelect.CommandArgument)
                        Me.mvTAB.ActiveViewIndex = index
                        Me.ProcesoTabIndex(index)
                    End If
                End If
            Next
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException.ToString(), ConstantesWeb.MensajeNombre.ToString())
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub

    Protected Sub btnSecundario_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Me.Panel1.Visible = True
            If Me.ValidarCamposPrincipal() Then
                Me.lblTituloSecundario.Text = Me.ddlAreaGestion_Instancia.SelectedItem.ToString
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub gridv_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            Me.ListarAreaGestionTipoExpedienteInstancia()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gridv_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gridv.Sorting
        Try
            Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
            Me.LlenarGrillaAreaGestionTipoExpedienteInstancia()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row

            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)

            Dim IDcodigo As String = Convert.ToString(Convert.ToInt32(dr(Enumeradores.colAreaGestion_TipoExpediente_Instancia.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString())))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigo.ClientID, IDcodigo)
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub btnQuitar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnQuitar.Click
        Try
            If Len(Trim(Me.hCodigo.Value)) > 0 Then
                Me.EliminarAreaGestionTipoExpedienteInstancia()
            Else
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub

    Protected Sub btnConsultar2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConsultar2.Click
        Try
            Me.LlenarGrillaAreaGestionTipoExpedienteInstanciaDisponible()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub

    Protected Sub gridv2_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv2.PageIndexChanging
        Try
            Me.hGrillaIndicePagina2.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaAreaGestionTipoExpedienteInstanciaDisponible()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gridv2_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv2.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row

            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv2, e)

            Dim IDcodigo2 As String = Convert.ToString(Convert.ToInt32(dr(Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString())))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigo2.ClientID, IDcodigo2)

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub gridv2_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gridv2.Sorting
        Try
            Me.hGrillaColumnaOrdenamiento2.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
            Me.LlenarGrillaAreaGestionTipoExpedienteInstanciaDisponible()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub
    

    Protected Sub btnAsignarInstancia_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim contador As Integer = 0
            For i As Integer = 0 To Me.gridv2.Rows.Count - 1
                Dim row As GridViewRow = gridv2.Rows(i)
                Dim isChecked As Boolean = CType(row.FindControl(ControlCheckBox), CheckBox).Checked
                If isChecked = True Then
                    contador = contador + 1
                End If
            Next
            If contador > 0 Then
                Me.InsertarAreaGestionTipoExpedienteInstancia()
            Else
                NetAjax.JsMensajeAlert(Me.Page, "Debe activar el registro para Asignar")
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub
#End Region
    Protected Sub ddlAreaGestion_Instancia_SelectedIndexChanged1(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            If Me.ValidarCamposPrincipal() Then
                Me.LlenarGrillaAreaGestionTipoExpedienteInstancia()
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub

    Protected Sub ddlAreaGestion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Me.hIdAreaGestion.Value = Convert.ToInt32(Me.ddlAreaGestion.SelectedValue)
            Me.LimpiarGrilla()
            Me.LlenarAreaGestionTipoExpediente()
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            Me.UpdatePanelFiltroPrincipal.Update()
            Me.UpTAB.Update()

        End Try
    End Sub
End Class





