Imports System.Data

Imports SILMAX.Entity
Imports SILMAX.BusinessLayer
Imports SILMAX.Common.Enumeradores

Partial Class UI_evaluaciones_frmEvaluacionAsesor
  Inherits WebPaginaBase

  Private NotInheritable Class VariablesLocales
    Public Shared ReadOnly ViewStateDataEval As String = "dataEval"
   
  End Class

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    ucComboArea.Combo_AutoPostBack = True
    ddlTipoExp.AutoPostBack = True
    ddlEvaluador.AutoPostBack = True

    If Not Page.IsPostBack Then
      ''ViewState.Add(VariablesLocales.ViewStateTab, VariablesLocales.grillaIndCualitativo)
      CargaInicial()
    End If

  End Sub

  Private Sub CargaInicial()
    ucComboArea.Bind(SILMAX.Common.Enumeradores.TablasCabecera.AREAS, SILMAX.Common.Enumeradores.TipoCombo.ComboSeleccion)
    ddlTipoExp.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))
    ddlEvaluador.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))
    ddlAsesor.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))
  End Sub

  Protected Sub ucComboArea_Combo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ucComboArea.Combo_SelectedIndexChanged
    CargaComboTipoExpediente()
    txtCodigoArea.Text = IIf(ucComboArea.Combo_SelectedValue.ToString() = "-1", "", ucComboArea.Combo_SelectedValue.ToString())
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
            ddlTipoExp.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub ddlTipoExp_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExp.SelectedIndexChanged
        txtTipoExpediente.Text = ddlTipoExp.SelectedValue.ToString()
        CargarComboEvaluadores()
        CargarComboAsesor()
    End Sub

    Private Sub CargarComboEvaluadores()
        Dim oBeEval As New BeAreaGestion_TipoExpediente_Evaluador()
        Dim dt As DataTable = Nothing
        Dim nTipoExpediente As Nullable(Of Integer)

        Try
            nTipoExpediente = SILMAX.Common.Types.ConvertNullInt32(ddlTipoExp.SelectedValue)
            dt = oBeEval.ListarEvaluadoresPorTipoExpediente(nTipoExpediente)

            ddlEvaluador.Items.Clear()
            If nTipoExpediente.HasValue Then
                HelperWeb.LlenarCombo(ddlEvaluador, "atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo", "NombreCompleto", dt)
            End If
            ddlEvaluador.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub ddlEvaluador_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        txtCodigoEvaluador.Text = ddlEvaluador.SelectedValue.ToString()
    End Sub

    Private Sub CargarComboAsesor()
        Dim oBeAsesor As New BeAsesor
        Dim dt As DataTable = Nothing
        Dim nTipoExp As Nullable(Of Integer)

        Try
            nTipoExp = SILMAX.Common.Types.ConvertNullInt32(ddlTipoExp.SelectedValue)
            dt = oBeAsesor.ListarAsesorPorTipoExpediente(nTipoExp, Nothing)
            ddlAsesor.Items.Clear()
            If nTipoExp.HasValue Then
                HelperWeb.LlenarCombo(ddlAsesor, "aagtc_iIdAsesor_AreaGestion_TipoExpediente", "asesc_vNombreAsesor", dt)
            End If
            ddlAsesor.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))
        Catch ex As Exception
            Throw ex
        End Try


    End Sub

    Protected Sub ddlAsesor_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        txtCodigoAsesor.Text = ddlAsesor.SelectedValue.ToString()
    End Sub

    Protected Sub btnProcesar_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Fill()
        CargarGrilla()
    End Sub

    Private Sub CargarGrilla()
        Try
            gvResultado.DataSource = CType(ViewState(VariablesLocales.ViewStateDataEval), DataTable)
            gvResultado.DataBind()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub Fill()
        Dim oBeData As BeAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion
        Dim oBePuntos As BeTablaTablas

        Dim dtEvaluacion As DataTable
        Try

            oBeData = New BeAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion()
            oBePuntos = New BeTablaTablas()
            dtEvaluacion = oBeData.ListaEvaluacionAsesor(4, Convert.ToInt32(ddlAsesor.SelectedValue))
            ViewState.Add(VariablesLocales.ViewStateDataEval, dtEvaluacion)

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Protected Sub gvResultado_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        Dim oBeEval As BeTablaTablas
        Dim cbo As DropDownList
        Dim txt As TextBox
        Try
            oBeEval = New BeTablaTablas
            cbo = CType(e.Row.FindControl("ddlPuntaje"), DropDownList)
            txt = CType(e.Row.FindControl("txtCodigoPuntaje"), TextBox)
            If Not cbo Is Nothing Then
                Dim dt As DataTable = oBeEval.ListarTablaTablasTotal(76)
                HelperWeb.LlenarCombo(cbo, "tablc_iCodigo", "tablc_vDescripcion_Detalle", dt)
                cbo.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))
                cbo.SelectedValue = txt.Text
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

  Protected Sub gvResultado_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
    gvResultado.EditIndex = e.NewEditIndex
    CargarGrilla()
  End Sub

  Protected Sub gvResultado_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs)

    Dim dtDatos As DataTable = CType(ViewState(VariablesLocales.ViewStateDataEval), DataTable)
    Dim dr As DataRow = dtDatos.Rows(gvResultado.EditIndex)

    Dim nAsesor As Integer = Convert.ToInt32(ddlAsesor.SelectedValue)
    Dim nRol As Integer = Convert.ToInt32(ddlEvaluador.SelectedValue)
    Dim lbl As Label = CType(gvResultado.Rows(e.RowIndex).FindControl("lblIndicadorPeriodo"), Label)
    Dim txtDes As TextBox = CType(gvResultado.Rows(e.RowIndex).FindControl("txtDescripcion"), TextBox)
    Dim cboPunto As DropDownList = CType(gvResultado.Rows(e.RowIndex).FindControl("ddlPuntaje"), DropDownList)
    Dim txtPunto As TextBox = CType(gvResultado.Rows(e.RowIndex).FindControl("txtCodigoPuntaje"), TextBox)
    Dim lblCodigo As Label = CType(gvResultado.Rows(e.RowIndex).FindControl("lblCodigo2"), Label)

    If Not cboPunto Is Nothing Or Not txtDes Is Nothing Or Not lbl Is Nothing Then

      '' lblCodigo.Text 
      If dr("ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion") = nAsesor Then

      End If

      dr("aagtc_iIdAsesor_AreaGestion_TipoExpediente") = nAsesor
      dr("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo") = lbl.Text
      dr("ataec_vDescripcion") = txtDes.Text
      dr("tablc_iIdTablaCodigoValorEvaluacion") = 76
      dr("tablc_iIdCodigoValorEvaluacion") = cboPunto.SelectedValue
      dr("tablc_vDescripcionValorEvaluacion") = cboPunto.SelectedItem.Text
      dr("tablc_iIdTablaCodigoEstadoRegistro") = 1
      dr("tablc_iIdCodigoEstadoRegistro") = 1

      '' dr("atipc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo") = nRol
      txtPunto.Text = cboPunto.SelectedValue

      dr.AcceptChanges()
      ViewState.Add(VariablesLocales.ViewStateDataEval, dtDatos)

    End If

    gvResultado.EditIndex = -1
    CargarGrilla()

  End Sub

  Protected Sub gvResultado_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
    gvResultado.EditIndex = -1
    CargarGrilla()
  End Sub

  Protected Sub btnGuardarEvaluacion_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Insertar()
  End Sub

    Private Sub Insertar()

    Dim beAsesorEval As BeAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion
    Dim oEntidad As Asesor_AreaGestion_TipoExpediente_Asesor_EvaluacionBE
    Dim nFilas As Integer = -1
    Try

      beAsesorEval = New BeAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion
      For Each dr As DataRow In CType(ViewState.Item(VariablesLocales.ViewStateDataEval), DataTable).Rows

        oEntidad = New Asesor_AreaGestion_TipoExpediente_Asesor_EvaluacionBE
                oEntidad.Aagtc_iIdAsesor_AreaGestion_TipoExpediente = Convert.ToInt32(ddlAsesor.SelectedValue.ToString)
                oEntidad.Atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo = Convert.ToInt32(dr("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo").ToString())
                oEntidad.Atipc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo = Convert.ToInt32(ddlEvaluador.SelectedValue.ToString())
                oEntidad.Tablc_iIdTablaCodigoValorEvaluacion = 76
                oEntidad.Ataec_vDescripcion = dr("ataec_vDescripcion").ToString()
                oEntidad.Tablc_iIdCodigoValorEvaluacion = Convert.ToInt32(dr("tablc_iIdCodigoValorEvaluacion").ToString())
                oEntidad.Ataec_iIdUsuarioRegistra = 1
                oEntidad.Atae_iIdUsuarioModifica = 1

        If dr("ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion").ToString() = "" Then
          nFilas += beAsesorEval.InsertarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion(oEntidad)
        Else
          nFilas += beAsesorEval.ActualizarAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion(oEntidad)
        End If

      Next
    Catch ex As Exception
      Throw ex
    End Try

  End Sub

  Protected Sub btnVaciarEvaluacion_Click(ByVal sender As Object, ByVal e As System.EventArgs)

  End Sub
End Class

