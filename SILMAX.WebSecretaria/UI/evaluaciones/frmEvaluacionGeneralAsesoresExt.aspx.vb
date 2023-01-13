Imports System.Data
Imports SILMAX.Entity
Imports SILMAX.BusinessLayer
Imports SILMAX.Common.Enumeradores

Partial Class UI_evaluaciones_frmEvaluacionGeneralAsesoresExt
  Inherits WebPaginaBase

  Private NotInheritable Class VariablesLocales
    Public Shared ReadOnly ViewStateData As String = "dtData"
  End Class

  Private _atevc_iIdAreaGestion_TipoExpediente_Evaluador As Integer

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    ''Me.ScriptManager1.RegisterAsyncPostBackControl(ddlDepartamento)     ''RegisterAsyncPostBackControl(oControl)

    If Not Request.QueryString("Cod") Is Nothing Then
      _atevc_iIdAreaGestion_TipoExpediente_Evaluador = Convert.ToInt32(Request.QueryString("Cod").ToString())
    Else
      _atevc_iIdAreaGestion_TipoExpediente_Evaluador = -1
    End If

    If Not Page.IsPostBack Then
      ucComboArea.Combo_AutoPostBack = True
      CargaInicial()
      CargarDatos()
    End If

  End Sub

  Private Sub CargaInicial()
    ucComboArea.Bind(TablasCabecera.AREAS, TipoCombo.ComboSeleccion)
    ddlTipoExp.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))
    ddlDepartamento.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))
    ddlProvincia.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))
    ddlDistrito.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))
    Me.LlenarRegion()

  End Sub

  Private Sub LlenarRegion()
    Dim dt As New DataTable
    Dim oCBeUbigeo As New BeUbigeo

    Try
      ddlRegion.Items.Clear()
      dt = oCBeUbigeo.ListarRegiones()
            HelperWeb.LlenarCombo(ddlRegion, colRegion.regic_vIdRegion.ToString(), colRegion.regic_vNombre_Region.ToString(), dt)
            ddlRegion.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VACIO.ToString()))
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Protected Sub ddlRegion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRegion.SelectedIndexChanged
        Try
            Me.LlenarDepartamento(Me.ddlRegion.SelectedItem.Value)
            Me.LlenarProvincia(Me.ddlDepartamento.SelectedItem.Value)
            ''Me.LlenarDistrito(Me.ddlDepartamento.SelectedItem.Value, Me.ddlProvincia.SelectedItem.Value)
        Catch ex As Exception
            Throw ex
            ''   NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarDepartamento(ByVal psIdRegion As String)
        Dim dt As New DataTable
        Dim oCBeUbigeo As New BeUbigeo

        Try
            ddlDepartamento.Items.Clear()
            dt = oCBeUbigeo.ListarDepartamentos(ddlRegion.SelectedItem.Value)
            HelperWeb.LlenarCombo(ddlDepartamento, colUbigeo.ubigc_vIdUbigeo.ToString(), colUbigeo.ubigc_vNombre_Ubigeo.ToString(), dt)
            ddlDepartamento.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VACIO.ToString()))

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Protected Sub ddlDepartamento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDepartamento.SelectedIndexChanged
        Me.LlenarProvincia(Me.ddlDepartamento.SelectedItem.Value)
        Me.LlenarDistrito(Me.ddlDepartamento.SelectedItem.Value, ddlProvincia.SelectedItem.Value)
        ''Me.upAjaxProvincia.Update()
    End Sub

    Private Sub LlenarProvincia(ByVal psIddepartamento As String)

        Dim dt As New DataTable
        Dim oCBeUbigeo As New BeUbigeo

        Try
            ddlProvincia.Items.Clear()
            If psIddepartamento.Trim() <> "" Then
                dt = oCBeUbigeo.ListarProvincias(psIddepartamento)
                HelperWeb.LlenarCombo(ddlProvincia, colProvincias.vproc_vIdProvincia.ToString(), colProvincias.vproc_vNombre.ToString(), dt)
                ddlProvincia.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))

            End If
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Protected Sub ddlProvincia_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProvincia.SelectedIndexChanged
        Me.LlenarDistrito(Me.ddlDepartamento.SelectedItem.Value, ddlProvincia.SelectedItem.Value)
    End Sub

    Private Sub LlenarDistrito(ByVal psIddepartamento As String, ByVal psIdProvincia As String)

        Dim dt As New DataTable
        Dim oCBeUbigeo As New BeUbigeo

        Try
            ddlDistrito.Items.Clear()
            If psIddepartamento.Trim() <> "" Or psIdProvincia <> "" Then
                dt = oCBeUbigeo.ListarDistritos(psIddepartamento, psIdProvincia)
                HelperWeb.LlenarCombo(ddlDistrito, colDistritos.vdisc_vIdDistrito.ToString(), colDistritos.vdisc_vNombre.ToString(), dt)
                ddlDistrito.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))

            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub CargarDatos()

        If _atevc_iIdAreaGestion_TipoExpediente_Evaluador > -1 Then
            Dim oEntidad As New AreaGestion_TipoExpediente_EvaluadorBE()
            Dim oData As New BeAreaGestion_TipoExpediente_Evaluador()

            Try
                oEntidad = oData.ObtenerTipoExpedienteEvaluador(_atevc_iIdAreaGestion_TipoExpediente_Evaluador)

                If Not oEntidad Is Nothing Then

                    'ddlRegion.SelectedValue = oEntidad.regic_vIdRegion.ToString()
                    'ddlDepartamento.SelectedValue = oEntidad.ubigc_vIdUbigeoAsesor.Substring(1, 2)
                    'ddlProvincia.SelectedValue = oEntidad.ubigc_vIdUbigeoAsesor.Substring(1, 4)
                    'ddlDistrito.SelectedValue = oEntidad.ubigc_vIdUbigeoAsesor.Substring(1, 6)

                    Me.txtComentario.Text = oEntidad.atevc_vComentarios.ToString()

                    Try
                        Me.chkIndCual.Checked = Convert.ToBoolean(oEntidad.atevc_iIndParticipaIndicadorCualitativo.ToString())
                    Catch ex As Exception
                        Me.chkIndCual.Checked = False
                    End Try
                    Try
                        Me.chkIndCuan.Checked = Convert.ToBoolean(oEntidad.taevc_iIndParticipaIndicadorCuantitativo.ToString())
                    Catch ex As Exception
                        Me.chkIndCuan.Checked = False
                    End Try

                    Me.txtPorcIndCualitativo.Text = oEntidad.atevc_nPorcentajeValoracionIndicadorCaulitativo.ToString()
                    Me.txtPorcIndCuantiativo.Text = oEntidad.atevc_nPorcentajeValoracionIndicadorCauntitativo.ToString()

                    '' Cargar Grilla de Distribucion de perfiles
                    Fill()
                    CargarGrillaDistribucionPorPerfil()

                End If

            Catch ex As Exception
                Throw ex
            End Try

        End If
    End Sub

    Private Sub CargarGrillaDistribucionPorPerfil()
        Try

            gvDistribucionPerfil.DataSource = CType(ViewState.Item(VariablesLocales.ViewStateData), DataTable)
            gvDistribucionPerfil.DataBind()

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub Fill()
        Dim objAter As New BEAreaGestion_TipoExpediente_Evaluador_Rol
        Try

            Dim dt As DataTable
            dt = objAter.ListarDistribuciondeRoles(_atevc_iIdAreaGestion_TipoExpediente_Evaluador)
            ViewState.Add(VariablesLocales.ViewStateData, dt)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub ucComboArea_Combo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ucComboArea.Combo_SelectedIndexChanged
        CargaComboTipoExpediente()
    End Sub

    Protected Sub gvDistribucionPerfil_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles gvDistribucionPerfil.RowCancelingEdit
        gvDistribucionPerfil.EditIndex = -1
    End Sub

    Protected Sub gvDistribucionPerfil_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvDistribucionPerfil.RowEditing
        gvDistribucionPerfil.EditIndex = e.NewEditIndex
        CargarGrillaDistribucionPorPerfil()
    End Sub

    Protected Sub gvDistribucionPerfil_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles gvDistribucionPerfil.RowUpdating
        gvDistribucionPerfil.EditIndex = -1
        CargarGrillaDistribucionPorPerfil()
    End Sub

    Private Sub CargaComboTipoExpediente()

        Dim oBeTipoExp As BeAreaGestion_TipoExpediente
        Dim dt As DataTable = Nothing
        Dim nArea As Nullable(Of Integer)

        Try
            oBeTipoExp = New BeAreaGestion_TipoExpediente()
            nArea = SILMAX.Common.Types.ConvertNullInt32(ucComboArea.Combo_SelectedValue)
            dt = oBeTipoExp.ListarAreaGestionTipoExpedientePorArea_Activos(nArea)

            ddlTipoExp.Items.Clear()
            If nArea.HasValue Then
                HelperWeb.LlenarCombo(ddlTipoExp, "agtec_iIdAreaGestion_TipoExpediente", "tablc_vDescripcionTipoExpediente", dt)
            End If
            ''ddlTipoExp.Items.Add(New ListItem(ConstantesWeb.TextoSeleccionar, ""))
            ddlTipoExp.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub gvDistribucionPerfil_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        Dim objCombo As DropDownList
        Dim objTxth As TextBox
        Dim oBeData As New BEAreaGestion_TipoExpediente_Evaluador_Rol
        Dim objTxtRol As TextBox

        objCombo = CType(e.Row.FindControl("ddlPersona"), DropDownList)
        objTxth = CType(e.Row.FindControl("txtCodigoPersona2"), TextBox)
        objTxtRol = CType(e.Row.FindControl("txtCodRol"), TextBox)

        If Not objCombo Is Nothing Then
            Dim dt As DataTable = oBeData.ListarPersonasPorRol(Convert.ToInt32(objTxtRol.Text))
            HelperWeb.LlenarCombo(objCombo, "peemc_iIdPersonaEmpresa", "peemc_vFullNombre", dt)
            objCombo.SelectedValue = objTxth.Text
        End If

    End Sub
End Class
