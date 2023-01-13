Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucAreaGestionTipoExpedienteModalidadEgreso
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ColumnaOrdenamiento As String = "atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso ASC"
    Private Const ColumnaOrdenamiento2 As String = "tablc_iCodigo ASC"
    Private Const ControlCheckBox As String = "chkSeleccionar"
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
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)

            Dim IDcodigo As String = Convert.ToString(Convert.ToInt32(dr(Enumeradores.colAreaGestion_TipoExpediente_ModalidadEgreso.atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso.ToString())))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigo.ClientID, IDcodigo)

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub gridv_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gridv.Sorting
        Try
            Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
            Me.LlenarGrilla()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gridv2_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv2.PageIndexChanging
        Try
            Me.hGrillaIndicePagina2.Value = e.NewPageIndex.ToString()
            Me.LlenarGrilla2()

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
            Me.LlenarGrilla2()

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub chkSeleccionarTodos_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim chkSeleccionarTodos As CheckBox = CType(sender, CheckBox)
        If chkSeleccionarTodos.Checked = True Then
            For k As Integer = 0 To gridv2.Rows.Count - 1
                Dim drg As GridViewRow = gridv2.Rows(k)

                Dim myCheckBox As CheckBox
                myCheckBox = CType(drg.FindControl(ControlCheckBox), CheckBox)

                If Convert.ToString(Me.gridv2.DataKeys(k).Item("tablc_iCodigo")).Trim().Length > 0 Then
                    myCheckBox.Checked = True
                End If
            Next
        Else
            For k As Integer = 0 To gridv2.Rows.Count - 1
                Dim drg As GridViewRow = gridv2.Rows(k)

                Dim myCheckBox As CheckBox
                myCheckBox = CType(drg.FindControl(ControlCheckBox), CheckBox)
                myCheckBox.Checked = False

            Next
        End If

    End Sub

#End Region

#Region "Metodos Privados"

    Public Sub CargarControlUsuario(ByVal idAreaGestion As Integer)
        Try

            Me.hIdAreaGestion.Value = idAreaGestion.ToString()
            Me.CargarFormulario()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub LlenarJScript()
        Dim js As String = HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.ClientID)
        Me.btnQuitar.Attributes.Add(ConstantesWeb.JsEventoOnClick, js)

        Me.rfvAreaGestion_TipoExpediente.ErrorMessage = "Falta seleccionar el Tipo Expediente"
        Me.rfvAreaGestion_TipoExpediente.ToolTip = Me.rfvAreaGestion_TipoExpediente.ErrorMessage
        Me.rfvAreaGestion_TipoExpediente.InitialValue = ConstantesWeb.ValorConstanteMenosUno

    End Sub

    Private Function ListarTablasDatos() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim descripcion As String = Nothing
        Dim opcion As Integer = 1

        If Me.ddlAreaGestion_TipoExpediente.SelectedValue <> "-1" Then agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Trim(Me.ddlAreaGestion_TipoExpediente.SelectedValue))
        If Me.txtDescripcionPrincipal.Text.Trim.Length > 0 Then descripcion = Convert.ToString(Trim(Me.txtDescripcionPrincipal.Text.Trim))

        Dim oBeBeAreaGestion_TipoExpediente_ModalidadEgreso As New BeAreaGestion_TipoExpediente_ModalidadEgreso
        Return oBeBeAreaGestion_TipoExpediente_ModalidadEgreso.Listar(Convert.ToInt32(agtec_iIdAreaGestion_TipoExpediente), descripcion, opcion)

    End Function

    Private Function ListarTablasDatos2() As DataTable
        Dim agtec_iIdAreaGestion_TipoExpediente As Nullable(Of Integer) = Nothing
        Dim descripcion As String = Nothing
        Dim opcion As Integer = 2

        If Me.ddlAreaGestion_TipoExpediente.SelectedValue <> "-1" Then agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Trim(Me.ddlAreaGestion_TipoExpediente.SelectedValue))
        If Me.txtDescripcionSecundario.Text.Trim.Length > 0 Then descripcion = Convert.ToString(Trim(Me.txtDescripcionSecundario.Text.Trim))

        Dim oBeAreaGestion_TipoExpediente_ModalidadEgreso As New BeAreaGestion_TipoExpediente_ModalidadEgreso
        Return oBeAreaGestion_TipoExpediente_ModalidadEgreso.Listar(Convert.ToInt32(agtec_iIdAreaGestion_TipoExpediente), descripcion, opcion)

    End Function

    Private Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer)
        Me.ReiniciarControles()

        Dim v_Total As Decimal = 0
        Dim dt As DataTable = Me.ListarTablasDatos()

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
            'Me.UpdatePanel1.Update()
        Catch ex As Exception
            Me.gridv.DataSource = Nothing
            Me.gridv.PageIndex = 0
            Me.gridv.DataBind()
            Me.lblTotalBdRegistro.Text = "0"
        End Try
    End Sub

    Private Sub LlenarGrillaOrdenamientoPaginacion2(ByVal columnaOrdenar As String, ByVal indicePagina As Integer)
        Me.ReiniciarControles()
        Dim v_Total As Decimal = 0
        Dim dt As DataTable = Me.ListarTablasDatos2()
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
            'Me.UpdatePanel1.Update()
        Catch ex As Exception
            Me.gridv2.DataSource = Nothing
            Me.gridv2.PageIndex = 0
            Me.gridv2.DataBind()
            Me.lblTotalBdRegistro2.Text = "0"
        End Try
    End Sub

    Protected Sub btnConsultar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConsultar.Click
        Try
            Me.ConsultarAsuntosAsignados()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub

    Private Sub ConsultarAsuntosAsignados()
        If Me.ValidarCamposPrincipal() Then
            Me.ReiniciarControles()
            Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
        End If
    End Sub

    Protected Sub btnConsultar2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConsultar2.Click
        Try
            Me.ReiniciarControles()
            Me.LlenarGrillaOrdenamientoPaginacion2(Me.hGrillaColumnaOrdenamiento2.Value, Convert.ToInt32(Me.hGrillaIndicePagina2.Value))
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub

    Private Sub ReiniciarControles()
        Me.hGrillaIndicePagina.Value = 0
        Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        Me.hCodigo.Value = ConstantesWeb.VACIO.ToString()

        Me.hGrillaIndicePagina2.Value = 0
        Me.hGrillaColumnaOrdenamiento2.Value = ColumnaOrdenamiento2
        Me.hCodigo2.Value = ConstantesWeb.VACIO.ToString()
    End Sub

    Protected Sub btnQuitar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnQuitar.Click
        Try
            If Me.hCodigo.Value <> "" Then
                Me.Eliminar()
            Else
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try
    End Sub

    Protected Sub btnAsignarAsunto_Click(ByVal sender As Object, ByVal e As System.EventArgs)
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
                Me.Agregar()
            Else
                NetAjax.JsMensajeAlert(Me.Page, "Debe activar el registro para Asignar")
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        Finally
            Me.UpTAB.Update()
        End Try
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

    Private Sub LlenarCombos()
        Me.LlenarAreaGestion_TipoExpediente()
    End Sub

    Private Sub LlenarAreaGestion_TipoExpediente()
        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(Convert.ToInt32(Me.hIdAreaGestion.Value), Nothing)

        Me.ddlAreaGestion_TipoExpediente.DataSource = dt
        Me.ddlAreaGestion_TipoExpediente.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Me.ddlAreaGestion_TipoExpediente.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlAreaGestion_TipoExpediente.DataBind()

        HelperWeb.ComboAddItemSeleccionar(Me.ddlAreaGestion_TipoExpediente)

    End Sub


    Private Sub HistorialWebRestablecerPagina()
        'HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Private Sub HistorialWebIrPaginaSiguiente()
        'HistorialWeb.HistorialWebIrPaginaSiguiente(Me.Page, Me.hGrillaColumnaOrdenamiento, Me.hGrillaIndicePagina, Me.ddlAsunto, Me.ddlAsesor, Me.ddlEmpresa, Me.ddlTipoPrefactura, Me.calFechaInicio, Me.calFechaFin)
    End Sub

#End Region

#Region "IPaginaMantenimiento"

    Private Sub Agregar()

        Dim oAreaGetion_TipoExpediente_ModalidadEgresoBE As New System.Collections.Generic.List(Of AreaGetion_TipoExpediente_ModalidadEgresoBE)
        Dim j As Integer

        For j = 0 To Me.gridv2.Rows.Count - 1
            Dim e As New System.Web.UI.WebControls.GridViewRowEventArgs(Me.gridv2.Rows(j))
            Dim isChecked As Boolean = CType(e.Row.FindControl(ControlCheckBox), CheckBox).Checked
            Dim oBE As AreaGetion_TipoExpediente_ModalidadEgresoBE = Nothing

            If isChecked Then
                oBE = New AreaGetion_TipoExpediente_ModalidadEgresoBE

                oBE.Agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAreaGestion_TipoExpediente.SelectedValue)
                oBE.Tablc_iIdCodigoModalidadEgreso = Convert.ToInt32(Me.gridv2.DataKeys(j).Item("tablc_iCodigo"))
                oBE.Atmec_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession

                oAreaGetion_TipoExpediente_ModalidadEgresoBE.Add(oBE)
            End If
        Next

        Dim retorno As Integer = 0
        Dim oBeAreaGestion_TipoExpediente_ModalidadEgreso As New BeAreaGestion_TipoExpediente_ModalidadEgreso
        retorno = oBeAreaGestion_TipoExpediente_ModalidadEgreso.Insertar(oAreaGetion_TipoExpediente_ModalidadEgresoBE)
        Select Case retorno
            Case -1
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeErrorException.ToString(), ConstantesWeb.MensajeNombre.ToString())
            Case Is >= 0
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
                'Actualizar
                Me.LlenarGrilla2()
                Me.LlenarGrilla()
        End Select

    End Sub

    Private Sub Eliminar()
        Dim oBeAreaGestion_TipoExpediente_ModalidadEgreso As New BeAreaGestion_TipoExpediente_ModalidadEgreso
        Dim oEntAreaGetion_TipoExpediente_ModalidadEgresoBE As New AreaGetion_TipoExpediente_ModalidadEgresoBE

        Dim retorno As Integer = 0

        'Dim agtec_iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.hIdAreaGestion.Value)
        'Dim ategc_iIdAreaGestion_TipoExpediente_ModalidadEgreso As Integer = Convert.ToInt32(Me.hCodigo.Value)
        'Dim ategc_iIdUsuarioElimina As Integer = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession)

        oEntAreaGetion_TipoExpediente_ModalidadEgresoBE.Atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso = Convert.ToInt32(Me.hCodigo.Value)
        oEntAreaGetion_TipoExpediente_ModalidadEgresoBE.Atmec_iIdUsarioElimina = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession)

        retorno = oBeAreaGestion_TipoExpediente_ModalidadEgreso.Eliminar(oEntAreaGetion_TipoExpediente_ModalidadEgresoBE)

        Select Case retorno
            Case 0
                NetAjax.JsMensajeAlert(Me.Page, "No se pudo Eliminar la Garantia por estar asociado a un Expediente")
            Case Is >= 1
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeConfirmacionElimina.ToString(), ConstantesWeb.MensajeNombre.ToString())
                'Actualizar
                Me.LlenarGrilla()
        End Select

    End Sub

    Private Function ValidarCamposPrincipal() As Boolean 'Implements IPaginaMantenimiento.ValidarCampos
        If Me.ddlAreaGestion_TipoExpediente.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvAreaGestion_TipoExpediente.ErrorMessage)
            Return False
        End If
        Return True

    End Function

    Private Sub ActivaDesactivasControlesFiltroPrincipal(ByVal ActivarControles As Boolean)
        Me.ddlAreaGestion_TipoExpediente.Enabled = ActivarControles
        Me.txtDescripcionPrincipal.Enabled = ActivarControles
        Me.btnConsultar.Enabled = ActivarControles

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

        If Me.hGrillaIndicePagina2.Value.Length = 0 Then
            Me.hGrillaIndicePagina2.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hGrillaColumnaOrdenamiento2.Value.Length = 0 Then
            Me.hGrillaColumnaOrdenamiento2.Value = ColumnaOrdenamiento2
        End If
    End Sub

    Private Sub LlenarGrilla()
        Try
            Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub LlenarGrilla2()
        Try
            Me.LlenarGrillaOrdenamientoPaginacion2(Me.hGrillaColumnaOrdenamiento2.Value, Convert.ToInt32(Me.hGrillaIndicePagina2.Value))

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

    Protected Sub btnSecundario_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Me.Panel1.Visible = True
            If Me.ValidarCamposPrincipal() Then
                Me.lblTituloSecundario.Text = Me.ddlAreaGestion_TipoExpediente.SelectedItem.ToString
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btnPrincipal_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrincipal.Click, btnSecundario.Click
        Try
            For Each cot As System.Web.UI.Control In Me.pnControlTAB.Controls
                If (System.Type.Equals(cot.GetType(), CType(sender, Button).GetType())) Then
                    Dim btn As Button = CType(cot, Button)
                    Dim btnSelect As Button = CType(sender, Button)

                    'Dim varNombreImagen As String = ConstantesWeb.VACIO.ToString()
                    'varNombreImagen = btn.ID.ToString().Substring(4)

                    'btn.ImageUrl = ConstantesWeb.RutaImagenesTabs.ToString() + varNombreImagen + "_off.jpg"
                    btn.CssClass = "BotonEstandarTabInactivo"
                    If (btn.Equals(btnSelect)) Then
                        ' btnSelect.ImageUrl = ConstantesWeb.RutaImagenesTabs.ToString() + varNombreImagen + "_on.jpg"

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
            Me.UpdatePanelFiltroPrincipal.Update()
        End Try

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
                    Me.lblTituloSecundario.Text = Me.ddlAreaGestion_TipoExpediente.SelectedItem.ToString
                    Me.LlenarGrilla2()
                Else
                    Me.mvTAB.ActiveViewIndex = 0
                End If
        End Select
        Me.UpdatePanelFiltroPrincipal.Update()
    End Sub

    Protected Sub ddlAreaGestion_TipoExpediente_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlAreaGestion_TipoExpediente.SelectedIndexChanged
        Try
            Me.ConsultarAsuntosAsignados()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)

        Finally
            Me.UpTAB.Update()
        End Try

    End Sub

   
End Class

