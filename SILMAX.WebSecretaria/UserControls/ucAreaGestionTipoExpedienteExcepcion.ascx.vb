Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UserControls_ucAreaGestionTipoExpedienteExcepcion
    Inherits System.Web.UI.UserControl


#Region "Constantes - Variables"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ColumnaOrdenamiento As String = "vExcepcion ASC"
    Private Const ColumnaOrdenamiento2 As String = "tablc_iCodigo ASC"
    Private Const ControlCheckBox As String = "chkSeleccionar"
#End Region

#Region "Metodos Privados"
    Private Function ListarAreaGestionTipoExpedienteExcepcion() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlAreaGestion_Excepcion.SelectedValue)
        Dim descripcionAsunto As String = Nothing

        If Len(Trim(Me.txtExcepcion.Text)) > 0 Then descripcionAsunto = Trim(Me.txtExcepcion.Text)
        Dim oBeAreaGestion_TipoExpediente_Excepcion As New BeAreaGestion_TipoExpediente_Excepcion
        Return oBeAreaGestion_TipoExpediente_Excepcion.Listar_Detalle(agtec_iIdAreaGestion_TipoExpediente, descripcionAsunto, 1)
        'Return oBeAreaGestion_TipoExpediente_Excepcion.Listar(agtec_iIdAreaGestion_TipoExpediente)
        'oBeAreaGestion_TipoExpediente_Pretension.Listar_Detalle(agtec_iIdAreaGestion_TipoExpediente, descripcionAsunto, 1)
    End Function

    Private Sub OrdenamientoPaginacionAreaGestionTipoExpedienteExcepcion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer)
        Me.ReiniciarControles()
        Dim dt As DataTable = Me.ListarAreaGestionTipoExpedienteExcepcion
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

    Private Sub LlenarGrillaAreaGestionTipoExpedienteExcepcion()
        Me.OrdenamientoPaginacionAreaGestionTipoExpedienteExcepcion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
    End Sub

    Private Function ListarAreaGestionTipoExpedienteExcepcionDisponibles() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.ddlAreaGestion_Excepcion.SelectedValue)
        Dim descripcionAsunto As String = Nothing

        If Len(Trim(Me.txtExcepcionDescripcion.Text)) > 0 Then descripcionAsunto = Trim(Me.txtExcepcionDescripcion.Text)
        Dim oBeAreaGestion_TipoExpediente_TipoIngreso As New BeAreaGestion_TipoExpediente_TipoIngreso
        Return oBeAreaGestion_TipoExpediente_TipoIngreso.Listar_Detalle(agtec_iIdAreaGestion_TipoExpediente, descripcionAsunto, 2)
    End Function

    Private Sub OrdenamientoPaginacionAreaGestionTipoExpedienteExcepcionDisponible(ByVal columnaOrdenar As String, ByVal indicePagina As Integer)
        Me.ReiniciarControles()
        Dim dt As DataTable = Me.ListarAreaGestionTipoExpedienteExcepcionDisponibles()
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

    Private Sub LlenarGrillaAreaGestionTipoExpedienteExcepcionDisponible()
        Me.OrdenamientoPaginacionAreaGestionTipoExpedienteExcepcionDisponible(Me.hGrillaColumnaOrdenamiento2.Value, Convert.ToInt32(Me.hGrillaIndicePagina2.Value))
    End Sub

    Private Sub InsertarAreaGestionTipoExpedienteExcepcion()
        Dim oAreaGestion_TipoExpediente_ExcepcionBE As New System.Collections.Generic.List(Of AreaGestion_TipoExpediente_ExcepcionBE)
        Dim j As Integer

        For j = 0 To Me.gridv2.Rows.Count - 1
            Dim e As New System.Web.UI.WebControls.GridViewRowEventArgs(Me.gridv2.Rows(j))
            Dim isChecked As Boolean = CType(e.Row.FindControl(ControlCheckBox), CheckBox).Checked
            Dim oBE As AreaGestion_TipoExpediente_ExcepcionBE = Nothing

            If isChecked Then
                oBE = New AreaGestion_TipoExpediente_ExcepcionBE


                oBE.Agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAreaGestion_Excepcion.SelectedValue)
                oBE.Tablc_iIdCodigoExcepcion = Convert.ToInt32(Me.gridv2.DataKeys(j).Item("tablc_iCodigo"))
                oBE.Ateec_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession
                oAreaGestion_TipoExpediente_ExcepcionBE.Add(oBE)

            End If
        Next

        Dim retorno As Integer = 0
        Dim oBeAreaGestion_TipoExpediente_Excepcion As New BeAreaGestion_TipoExpediente_Excepcion
        retorno = oBeAreaGestion_TipoExpediente_Excepcion.Insertar(oAreaGestion_TipoExpediente_ExcepcionBE)
        Select Case retorno
            Case -1
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Case Is >= 0
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
                Me.LlenarGrillaAreaGestionTipoExpedienteExcepcionDisponible()
                Me.LlenarGrillaAreaGestionTipoExpedienteExcepcion()
        End Select
    End Sub

    Private Function ValidarCamposPrincipal() As Boolean
        If Me.ddlAreaGestion_Excepcion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvAreaGestion_Excepcion.ErrorMessage)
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
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(Convert.ToInt32(Me.hIdAreaGestion.Value), Nothing)

        Me.ddlAreaGestion_Excepcion.DataSource = dt
        Me.ddlAreaGestion_Excepcion.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Me.ddlAreaGestion_Excepcion.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlAreaGestion_Excepcion.DataBind()

        HelperWeb.ComboAddItemSeleccionar(Me.ddlAreaGestion_Excepcion)
    End Sub

    Private Sub LlenarCombos()
        Me.LlenarAreaGestionTipoExpediente()
    End Sub

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.ClientID)
        Me.btnQuitar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Me.rfvAreaGestion_Excepcion.ErrorMessage = "Falta Seleccionar el Area de Gestion del Tipo Expediente"
        Me.rfvAreaGestion_Excepcion.ToolTip = Me.rfvAreaGestion_Excepcion.ErrorMessage
        Me.rfvAreaGestion_Excepcion.InitialValue = ConstantesWeb.ValorConstanteMenosUno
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
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Private Sub EliminarAreaGestionTipoExpedienteExcepcion()
        Dim oAreaGestion_TipoExpediente_ExcepcionBE As New AreaGestion_TipoExpediente_ExcepcionBE
        Dim oBeAreaGestion_TipoExpediente_ExcepcionBE As New BeAreaGestion_TipoExpediente_Excepcion
        oAreaGestion_TipoExpediente_ExcepcionBE.Ateec_iIdAreaGestion_TipoExpediente_Excepcion= Convert.ToInt32(Trim(Me.hCodigo.Value))
        oAreaGestion_TipoExpediente_ExcepcionBE.Ateec_iIdUsuarioElimina = HelperWeb.CuIdUsuarioInicioSession

        'Dim agtpc_iIdAreaGestion_TipoExpediente_Pretension As Integer = Convert.ToInt32(Trim(Me.hCodigo.Value))
        'Dim agtpc_iIdUsuarioElimina As Integer = HelperWeb.CuIdUsuarioInicioSession
        Dim retorno As Integer = oBeAreaGestion_TipoExpediente_ExcepcionBE.Eliminar(oAreaGestion_TipoExpediente_ExcepcionBE)

        Select Case retorno
            Case Is < 0
                NetAjax.JsMensajeAlert(Me.Page, "No se pudo Eliminar el Asunto por estar asociado a un Expediente")
            Case Is >= 1
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
                Me.hCodigo.Value = ""
                Me.LlenarGrillaAreaGestionTipoExpedienteExcepcion()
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
        Me.ddlAreaGestion_Excepcion.Enabled = ActivarControles
        Me.txtExcepcion.Enabled = ActivarControles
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
                    Me.lblTituloSecundario.Text = Me.ddlAreaGestion_Excepcion.SelectedItem.ToString
                    Me.ListarAreaGestionTipoExpedienteExcepcionDisponibles()
                Else
                    Me.mvTAB.ActiveViewIndex = 0
                End If
        End Select
        Me.UpdatePanelFiltroPrincipal.Update()
    End Sub
#End Region

#Region "Metodos Publicos"
    Public Sub CargarControlUsuario(ByVal idAreaGestion As Integer)
        Try

            Me.hIdAreaGestion.Value = idAreaGestion.ToString()
            Me.CargarFormulario()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region "Metodos de Controles"


    Protected Sub btnConsultar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConsultar.Click
        Try
            If Me.ValidarCamposPrincipal() Then
                ' Me.LlenarGrillaAreaGestionTipoExpedienteTipoIngreso()
                Me.LlenarGrillaAreaGestionTipoExpedienteExcepcion()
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
                Me.lblTituloSecundario.Text = Me.ddlAreaGestion_Excepcion.SelectedItem.ToString
                LlenarGrillaAreaGestionTipoExpedienteExcepcionDisponible()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub gridv_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv.PageIndexChanging
        Try
            Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
            'Me.ListarAreaGestionTipoExpedienteTipoIngreso()
            Me.ListarAreaGestionTipoExpedienteExcepcion()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gridv_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gridv.Sorting
        Try
            Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
            Me.LlenarGrillaAreaGestionTipoExpedienteExcepcion()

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

            Dim IDcodigo As String = Convert.ToString(Convert.ToInt32(dr(Enumeradores.colAreaGestion_TipoExpediente_Excepcion.ateec_iIdAreaGestion_TipoExpediente_Excepcion.ToString())))

            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigo.ClientID, IDcodigo)

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub btnQuitar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnQuitar.Click
        Try
            If Len(Trim(Me.hCodigo.Value)) > 0 Then
                Me.EliminarAreaGestionTipoExpedienteExcepcion()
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

            Me.LlenarGrillaAreaGestionTipoExpedienteExcepcionDisponible()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub

    Protected Sub btnAsignarExepcion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAsignarExepcion.Click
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
                Me.InsertarAreaGestionTipoExpedienteExcepcion()
            Else
                NetAjax.JsMensajeAlert(Me.Page, "Debe activar el registro para Asignar")
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub

    Protected Sub gridv2_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv2.PageIndexChanging
        Try
            Me.hGrillaIndicePagina2.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaAreaGestionTipoExpedienteExcepcionDisponible()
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
            Me.LlenarGrillaAreaGestionTipoExpedienteExcepcionDisponible()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub
#End Region

    Protected Sub ddlAreaGestion_TipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            If Me.ValidarCamposPrincipal() Then
                Me.LlenarGrillaAreaGestionTipoExpedienteExcepcion()
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try

    End Sub

    
  
End Class
