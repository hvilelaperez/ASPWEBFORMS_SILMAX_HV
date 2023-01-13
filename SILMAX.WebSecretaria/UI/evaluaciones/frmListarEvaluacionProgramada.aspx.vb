Imports System.Data

Imports SILMAX.Entity
Imports SILMAX.BusinessLayer
Imports SILMAX.Common.Enumeradores

Partial Class UI_evaluaciones_frmListarEvaluacionProgramada
  Inherits WebPaginaBase

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


    If Not Page.IsPostBack Then
      ucComboArea.Combo_AutoPostBack = True
      CargaInicial()
    End If
  End Sub

  Private Sub CargaInicial()
    ucComboArea.Bind(TablasCabecera.AREAS, TipoCombo.ComboSeleccion)
  End Sub

  Protected Sub ucComboArea_Combo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ucComboArea.Combo_SelectedIndexChanged
    LlenarPeriodo()
  End Sub

  Private Sub LlenarPeriodo()
    ''  Dim dt As New DataTable
    Dim oCBePeriodo As New BePeriodo
    Dim oEntidad As New PeriodoBE
    Try
      oEntidad = oCBePeriodo.ObtenerPeriodoPorArea(ucComboArea.Combo_SelectedValue)
      If Not oEntidad.Peric_vNombrePeriodo Is Nothing Then
        lblPeriodoDes.Text = oEntidad.Peric_vNombrePeriodo.ToString()
        lblFIniPeriodo.Text = oEntidad.Peric_dFechaInicioPeriodo.ToShortDateString()
        lblFFinPeriodo.Text = oEntidad.Peric_dFechaFinPeriodo.ToShortDateString()
        txthIdPeriodo.Value = oEntidad.Peric_iIdPeriodo.ToString()
      Else
        lblPeriodoDes.Text = String.Empty
        lblFIniPeriodo.Text = String.Empty
        lblFFinPeriodo.Text = String.Empty
        txthIdPeriodo.Value = String.Empty
      End If

    Catch ex As Exception
      Throw ex
    End Try
  End Sub

  Private Sub CargarGrilla()
    Dim dt As New DataTable
    Dim oCBEvaluador As New BEAreaGestion_TipoExpediente_Evaluador()

    Dim numArea As Nullable(Of Integer) = IIf(ucComboArea.Combo_SelectedValue = -1, Nothing, Convert.ToInt32(ucComboArea.Combo_SelectedValue))
    Dim numPeriodo As Nullable(Of Integer) = SILMAX.Common.Types.ConvertNullInt32(txthIdPeriodo.Value)

    Try

      dt = oCBEvaluador.ListarEvaluacionesProgramadas(numArea, numPeriodo)
      gvResultado.DataSource = dt
      gvResultado.DataBind()

    Catch ex As Exception
      Throw ex
    End Try
  End Sub

  Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscar.Click
    CargarGrilla()

  End Sub

  Protected Sub gvResultado_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvResultado.RowCommand
    If e.CommandName = "iBtnEditarEvaluador" Then
      Dim iCodigo As Integer = -1
      iCodigo = Convert.ToInt32(e.CommandArgument)
      Response.Redirect("frmEvaluacionGeneralAsesoresExt.aspx?Cod=" & iCodigo)
    End If
  End Sub

  Protected Sub gvResultado_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvResultado.RowDataBound

    Dim dl As DataList = CType(e.Row.FindControl("dtDistribucionRol"), DataList)
    Dim lbl As Label = CType(e.Row.FindControl("lblCodigo"), Label)
    If dl Is Nothing Or lbl Is Nothing Then
      Exit Sub
    End If

    Dim objAter As New BEAreaGestion_TipoExpediente_Evaluador_Rol
    Try
      Dim dt As DataTable
      dt = objAter.ListarDistribuciondeRoles(lbl.Text.Trim)
      dl.DataSource = dt
      dl.DataBind()
    Catch ex As Exception
      Throw ex
    End Try


  End Sub


End Class
