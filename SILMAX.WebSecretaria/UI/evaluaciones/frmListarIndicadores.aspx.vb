Imports System.Data

Imports SILMAX.Entity
Imports SILMAX.BusinessLayer
Imports SILMAX.Common.Enumeradores

Partial Class UI_evaluaciones_frmListarIndicadores
  Inherits WebPaginaBase

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    If Not Page.IsPostBack Then
      ucComboArea.Combo_AutoPostBack = True
      CargaInicial()
    End If

  End Sub

  Private Sub CargaInicial()
    ucComboArea.Bind(TablasCabecera.AREAS, TipoCombo.ComboTodos)
    ucEstadoIndicador.Bind(TablasCabecera.ESTADO_REGISTRO, TipoCombo.ComboTodos)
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

  Protected Sub btnBuscar_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Fill()
    CargarGrilla()
  End Sub

  Private Sub CargarGrilla()

    Dim dt As DataTable = CType(ViewState.Item("dtData"), DataTable)
    gvBolsaIndicadores.DataSource = dt
    gvBolsaIndicadores.DataBind()

  End Sub

  Private Sub Fill()
    Dim objData As BeAreaGestion_TipoExpediente_Indicador_Periodo
    Dim dt As DataTable

    Dim nArea As Nullable(Of Integer) = Nothing
    Dim nEstado As Nullable(Of Integer) = Nothing
    Dim nPeriodo As Nullable(Of Integer) = Nothing

    Try

      If (ucComboArea.Combo_SelectedValue.ToString() = "-1" Or ucComboArea.Combo_SelectedIndex = -1) Then
        nArea = Nothing
      Else
        nArea = Convert.ToInt32(ucComboArea.Combo_SelectedValue)
      End If
      If (ucEstadoIndicador.Combo_SelectedValue.ToString() = "-1" Or ucEstadoIndicador.Combo_SelectedIndex = -1) Then
        nEstado = Nothing
      Else
        nEstado = Convert.ToInt32(ucEstadoIndicador.Combo_SelectedValue)
      End If
      nPeriodo = SILMAX.Common.Types.ConvertNullInt32(txthIdPeriodo.Value)


      objData = New BeAreaGestion_TipoExpediente_Indicador_Periodo()
      dt = objData.ListarAreaGestionTipoExpedinte_BolsaIndicadores(nArea, nPeriodo, nEstado)
      ViewState.Add("dtData", dt)

    Catch ex As Exception
      Throw ex
    End Try

  End Sub

  Protected Sub gvBolsaIndicadores_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
    If e.CommandName = "iBtnEditarIndicador" Then
      Dim iCodigo As Integer = -1
      iCodigo = Convert.ToInt32(e.CommandArgument)
      Response.Redirect("frmEvaluacionGeneralAsesoresExt.aspx?Cod=" & iCodigo)
    End If
  End Sub
End Class
