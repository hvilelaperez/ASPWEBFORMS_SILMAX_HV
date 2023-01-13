Imports System.Data
Imports System.Collections.Generic

Imports SILMAX.Entity
Imports SILMAX.BusinessLayer
Imports SILMAX.Common.Enumeradores

Partial Class UI_evaluaciones_frmProgramarIndicadores
    Inherits WebPaginaBase

    Private NotInheritable Class VariablesLocales
        Public Shared ReadOnly ViewStateDataIndCualitativo As String = "dataCualitativo"
        Public Shared ReadOnly ViewStateDataIndCuantitvo As String = "dataCuantitativo"

        Public Shared ReadOnly grillaIndCualitativo As String = "cualitativo"
        Public Shared ReadOnly grillaIndCuantitativo As String = "cuantitativo"

        Public Shared ReadOnly ViewStateTab As String = "tab"
    End Class

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        ''If Request.QueryString("cod") Is Nothing Then
        ''  txthPeriodoAreaGestionTipoExpediente.Value = Request.QueryString("cod").ToString()
        ''End If
        ucComboArea.Combo_AutoPostBack = True
        ddlTipoExp.AutoPostBack = True
        If Not Page.IsPostBack Then
            ViewState.Add(VariablesLocales.ViewStateTab, VariablesLocales.grillaIndCualitativo)
            CargaInicial()
        End If

    End Sub

    Private Sub CargaInicial()
        ucComboArea.Bind(SILMAX.Common.Enumeradores.TablasCabecera.AREAS, SILMAX.Common.Enumeradores.TipoCombo.ComboSeleccion)
    End Sub

    Private Sub FillCuant()
        Dim oBeIndCuant As BeAreaGestion_TipoExpediente_Indicador_Periodo
        Dim dt2 As DataTable = Nothing

        Dim dFechaIni As Nullable(Of DateTime) = Nothing
        Dim dFechaFin As Nullable(Of DateTime) = Nothing
        Dim nArea As Nullable(Of Integer) = Nothing
        Dim nTipoExp As Nullable(Of Integer) = Nothing

        Try
            oBeIndCuant = New BeAreaGestion_TipoExpediente_Indicador_Periodo()

            dFechaIni = SILMAX.Common.Types.ConvertNullDateTime(calFechaInicio.SelectedValue)
            dFechaFin = SILMAX.Common.Types.ConvertNullDateTime(calFechaFin.SelectedValue)
            nArea = IIf(ucComboArea.Combo_SelectedValue.ToString() = "-1", Nothing, SILMAX.Common.Types.ConvertNullInt32(ucComboArea.Combo_SelectedValue.ToString()))
            nTipoExp = SILMAX.Common.Types.ConvertNullInt32(ddlTipoExp.SelectedValue)

            ViewState.Remove(VariablesLocales.ViewStateDataIndCuantitvo)
            If dFechaIni.HasValue And dFechaFin.HasValue And nArea.HasValue And nTipoExp.HasValue Then
                dt2 = oBeIndCuant.ListarAreaGestionTipoExpedienteIndicadorPeriodo_PorAreaTipoExpediente(dFechaIni, dFechaFin, nArea, nTipoExp, Nothing, 2)
                ViewState.Add(VariablesLocales.ViewStateDataIndCuantitvo, dt2)
                CargarGrillaCuant()
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub FillCuali()
        Dim oBeIndCuali As BeAreaGestion_TipoExpediente_Indicador_Periodo
        Dim dt1 As DataTable = Nothing

        Dim dFechaIni As Nullable(Of DateTime) = Nothing
        Dim dFechaFin As Nullable(Of DateTime) = Nothing
        Dim nArea As Nullable(Of Integer) = Nothing
        Dim nTipoExp As Nullable(Of Integer) = Nothing

        Try
            oBeIndCuali = New BeAreaGestion_TipoExpediente_Indicador_Periodo()

            dFechaIni = SILMAX.Common.Types.ConvertNullDateTime(calFechaInicio.SelectedValue)
            dFechaFin = SILMAX.Common.Types.ConvertNullDateTime(calFechaFin.SelectedValue)
            nArea = IIf(ucComboArea.Combo_SelectedValue.ToString() = "-1", Nothing, SILMAX.Common.Types.ConvertNullInt32(ucComboArea.Combo_SelectedValue.ToString()))
            nTipoExp = SILMAX.Common.Types.ConvertNullInt32(ddlTipoExp.SelectedValue)


            ViewState.Remove(VariablesLocales.ViewStateDataIndCualitativo)
            If dFechaIni.HasValue And dFechaFin.HasValue And nArea.HasValue And nTipoExp.HasValue Then
                dt1 = oBeIndCuali.ListarAreaGestionTipoExpedienteIndicadorPeriodo_PorAreaTipoExpediente(dFechaIni, dFechaFin, nArea, nTipoExp, Nothing, 1)
                ViewState.Add(VariablesLocales.ViewStateDataIndCualitativo, dt1)
                CargarGrillaCuali()
            End If

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Private Sub CargarGrillaCuant()
        Try
            gvRIndCuantitativo.DataSource = CType(ViewState.Item(VariablesLocales.ViewStateDataIndCuantitvo), DataTable)
            gvRIndCuantitativo.DataBind()
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Private Sub CargarGrillaCuali()
        Try
            gvRIndCualitativo.DataSource = CType(ViewState.Item(VariablesLocales.ViewStateDataIndCualitativo), DataTable)
            gvRIndCualitativo.DataBind()
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Protected Sub BotonesTipo_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim btn As Button = CType(sender, Button)
        ' gvRIndCualitativo.EditIndex = -1
        ' gvRIndCuantitativo.EditIndex = -1
        If btn.CommandName = VariablesLocales.grillaIndCualitativo Then
            pnlGrilla1.Visible = True
            pnlGrilla2.Visible = False
            btnIndCualitativo.CssClass = "BotonEstandarTabActivo"
            btnIndCuantitativo.CssClass = "BotonEstandarTabInactivo"
            '  CargarGrillaCuali()
        ElseIf btn.CommandName = VariablesLocales.grillaIndCuantitativo Then
            pnlGrilla1.Visible = False
            pnlGrilla2.Visible = True
            btnIndCualitativo.CssClass = "BotonEstandarTabInactivo"
            btnIndCuantitativo.CssClass = "BotonEstandarTabActivo"
            ' CargarGrillaCuant()
        End If
        ViewState.Add(VariablesLocales.ViewStateTab, btn.CommandName)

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
            ''ddlTipoExp.Items.Add(New ListItem(ConstantesWeb.TextoSeleccionar, ""))
            ddlTipoExp.Items.Insert(0, New ListItem(ConstantesWeb.TextoSeleccionar, ""))

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub btnProcesar_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        gvRIndCualitativo.EditIndex = -1
        gvRIndCuantitativo.EditIndex = -1
        FillCuant()
        FillCuali()
    End Sub

    Protected Sub gvGrilla_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs)
        CType(sender, GridView).EditIndex = e.NewEditIndex
        Try
            If (CType(sender, GridView).ID = "gvRIndCualitativo") Then
                CargarGrillaCuali()
            ElseIf (CType(sender, GridView).ID = "gvRIndCuantitativo") Then
                CargarGrillaCuant()
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub gvGrilla_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs)
        CType(sender, GridView).EditIndex = -1
        CargarGrillaCuali()
        CargarGrillaCuant()
    End Sub

    Protected Sub gvRIndCualitativo_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs)

        Try
            '   If (ValidarIngresos(gvRIndCuantitativo.Rows(e.RowIndex), VariablesLocales.grillaIndCualitativo)) Then
            Dim dt As DataTable = CType(ViewState.Item(VariablesLocales.ViewStateDataIndCualitativo), DataTable)
            Dim dr As DataRow = dt.Rows(gvRIndCualitativo.EditIndex)


            ''Controles de la Grilla
            Dim lblTipoExpedienteIndPer As Label = CType(gvRIndCualitativo.Rows(e.RowIndex).FindControl("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo1"), Label)
            Dim lblTipoExpedienteInd As Label = CType(gvRIndCualitativo.Rows(e.RowIndex).FindControl("aatic_iIdAreaGestion_TipoExpediente_Indicador1"), Label)
            Dim lblAreaGestionTipoExp As Label = CType(gvRIndCualitativo.Rows(e.RowIndex).FindControl("peatc_iIdPeriodo_AreaGestion_TipoExpediente1"), Label)
            Dim lblFechaVigIni As Label = CType(gvRIndCualitativo.Rows(e.RowIndex).FindControl("atipc_dFechaInicioVigencia1"), Label)
            Dim lblFechaVigFin As Label = CType(gvRIndCualitativo.Rows(e.RowIndex).FindControl("atipc_dFechaFinVigencia1"), Label)

            Dim txtPeso As TextBox = CType(gvRIndCualitativo.Rows(e.RowIndex).FindControl("txtPesoIndCuali"), TextBox)
            Dim txtDesc As TextBox = CType(gvRIndCualitativo.Rows(e.RowIndex).FindControl("txtDesIndCuali"), TextBox)
            ''  Dim txthCodigoInd As TextBox = CType(gvRIndCualitativo.Rows(e.RowIndex).FindControl("txtDesIndCuali"), TextBox)
            Dim combo As DropDownList = CType(gvRIndCualitativo.Rows(e.RowIndex).FindControl("ddlIndCuali"), DropDownList)

            If lblTipoExpedienteIndPer.Text = "" Then
                dr("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo") = 0 ''= IIf(lblTipoExpedienteIndPer.Text = "", 0, Convert.ToInt32(lblTipoExpedienteIndPer.Text))
            Else
                dr("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo") = Convert.ToInt32(lblTipoExpedienteIndPer.Text)
            End If

            dr("aatic_iIdAreaGestion_TipoExpediente_Indicador") = Convert.ToInt32(combo.SelectedValue.ToString())   ''lblTipoExpedienteInd.Text
            dr("peatc_iIdPeriodo_AreaGestion_TipoExpediente") = 0 ''lblAreaGestionTipoExp.Text
            '' ''dr("peric_iIdPeriodo") = "" 
            dr("agtec_iIdAreaGestion_TipoExpediente") = Convert.ToInt32(ddlTipoExp.SelectedValue.ToString())
            dr("tablc_iIdCodigoAreaGestion") = Convert.ToInt32(ucComboArea.Combo_SelectedValue)
            ''dr("tablc_iIdTablaCodigoTipoExpediente") = ""
            ''dr("tablc_iIdCodigoTipoExpediente") = ""
            dr("indic_iIdIndicador") = Convert.ToInt32(combo.SelectedValue.ToString())
            dr("indic_vNombreIndicador") = combo.SelectedItem.Text.ToString()
            dr("tablc_iIdCodigoTipoIndicador") = 1
            ''dr("tablc_iIdTablaCodigoEstadoRegistro") = ""
            dr("tablc_iIdCodigoEstadoRegistro") = 1
            dr("atipc_iIdUsuarioRegistra") = 1
            ''dr("atipc_dFechaRegistra") = ""
            dr("atipc_iIdUsuarioModifica") = 1
            ''dr("atipc_dFechaModifica") = ""
            dr("atipc_iIdUsuarioElimina") = 1
            ''dr("atipc_dFechaElimina") = ""
            dr("atipc_iPesoEvaluacion") = Convert.ToInt32(txtPeso.Text.ToString())
            dr("atipc_vDescripcionEvaluacion") = txtDesc.Text.ToString()
            ''dr("atipc_nPorcentaje") = ""
            ''dr("tablc_iIdTablaCodigoUnidadMedida") = ""
            ''dr("tablc_iIdCodigoUnidadMedida") = ""
            ''dr("tablc_vDescripcionUnidadMedida") = ""
            dr("atipc_dFechaInicioVigencia") = calFechaInicio.SelectedValue
            dr("atipc_dFechaFinVigencia") = calFechaFin.SelectedValue
            ''dr("atipc_iParametroInicial") = ""
            ''dr("atipc_iParametroFinal") = ""

            dr.AcceptChanges()
            ViewState.Add(VariablesLocales.ViewStateDataIndCualitativo, dt)

            '' string strIndicador = 
            ''dr.Item("") = ""

            '  End If
        Catch ex As Exception
            Throw ex
        Finally
            gvRIndCualitativo.EditIndex = -1
            CargarGrillaCuali()
        End Try


    End Sub

    Protected Sub gvRIndCuantitativo_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs)

        Try
            '   If (ValidarIngresos(gvRIndCuantitativo.Rows(e.RowIndex), VariablesLocales.grillaIndCualitativo)) Then
            Dim dt As DataTable = CType(ViewState.Item(VariablesLocales.ViewStateDataIndCuantitvo), DataTable)
            Dim dr As DataRow = dt.Rows(gvRIndCuantitativo.EditIndex)


            ''Controles de la Grilla
            Dim lblTipoExpedienteIndPer As Label = CType(gvRIndCuantitativo.Rows(e.RowIndex).FindControl("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo3"), Label)
            Dim lblTipoExpedienteInd As Label = CType(gvRIndCuantitativo.Rows(e.RowIndex).FindControl("aatic_iIdAreaGestion_TipoExpediente_Indicador3"), Label)
            Dim lblAreaGestionTipoExp As Label = CType(gvRIndCuantitativo.Rows(e.RowIndex).FindControl("peatc_iIdPeriodo_AreaGestion_TipoExpediente3"), Label)
            Dim lblFechaVigIni As Label = CType(gvRIndCuantitativo.Rows(e.RowIndex).FindControl("atipc_dFechaInicioVigencia3"), Label)
            Dim lblFechaVigFin As Label = CType(gvRIndCuantitativo.Rows(e.RowIndex).FindControl("atipc_dFechaFinVigencia3"), Label)

            Dim txtPeso As TextBox = CType(gvRIndCuantitativo.Rows(e.RowIndex).FindControl("txtPesoIndCuant"), TextBox)
            Dim txtDesc As TextBox = CType(gvRIndCuantitativo.Rows(e.RowIndex).FindControl("txtDesIndCuant"), TextBox)
            ''  Dim txthCodigoInd As TextBox = CType(gvRIndCualitativo.Rows(e.RowIndex).FindControl("txtDesIndCuali"), TextBox)
            Dim combo As DropDownList = CType(gvRIndCuantitativo.Rows(e.RowIndex).FindControl("ddlIndCuant"), DropDownList)

            Dim combo2 As DropDownList = CType(gvRIndCuantitativo.Rows(e.RowIndex).FindControl("ddlUMIndCuant"), DropDownList)
            Dim txtParam1 As TextBox = CType(gvRIndCuantitativo.Rows(e.RowIndex).FindControl("txtParmIndCuant1"), TextBox)
            Dim txtParam2 As TextBox = CType(gvRIndCuantitativo.Rows(e.RowIndex).FindControl("txtParmIndCuant2"), TextBox)


            If lblTipoExpedienteIndPer.Text = "" Then
                dr("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo") = 0 ''= IIf(lblTipoExpedienteIndPer.Text = "", 0, Convert.ToInt32(lblTipoExpedienteIndPer.Text))
            Else
                dr("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo") = Convert.ToInt32(lblTipoExpedienteIndPer.Text)
            End If

            dr("aatic_iIdAreaGestion_TipoExpediente_Indicador") = Convert.ToInt32(combo.SelectedValue.ToString())   ''lblTipoExpedienteInd.Text
            dr("peatc_iIdPeriodo_AreaGestion_TipoExpediente") = 0 ''lblAreaGestionTipoExp.Text
            '' ''dr("peric_iIdPeriodo") = "" 
            dr("agtec_iIdAreaGestion_TipoExpediente") = Convert.ToInt32(ddlTipoExp.SelectedValue.ToString())
            dr("tablc_iIdCodigoAreaGestion") = Convert.ToInt32(ucComboArea.Combo_SelectedValue)
            ''dr("tablc_iIdTablaCodigoTipoExpediente") = ""
            ''dr("tablc_iIdCodigoTipoExpediente") = ""
            dr("indic_iIdIndicador") = Convert.ToInt32(combo.SelectedValue.ToString())
            dr("indic_vNombreIndicador") = combo.SelectedItem.Text.ToString()
            dr("tablc_iIdCodigoTipoIndicador") = 1
            ''dr("tablc_iIdTablaCodigoEstadoRegistro") = ""
            dr("tablc_iIdCodigoEstadoRegistro") = 1
            dr("atipc_iIdUsuarioRegistra") = 1
            ''dr("atipc_dFechaRegistra") = ""
            dr("atipc_iIdUsuarioModifica") = 1
            ''dr("atipc_dFechaModifica") = ""
            dr("atipc_iIdUsuarioElimina") = 1
            ''dr("atipc_dFechaElimina") = ""
            dr("atipc_iPesoEvaluacion") = Convert.ToInt32(txtPeso.Text.ToString())
            dr("atipc_vDescripcionEvaluacion") = txtDesc.Text.ToString()
            ''dr("atipc_nPorcentaje") = ""
            dr("tablc_iIdTablaCodigoUnidadMedida") = 73
            dr("tablc_iIdCodigoUnidadMedida") = Convert.ToInt32(combo2.SelectedValue.ToString())
            dr("tablc_vDescripcionUnidadMedida") = combo2.SelectedItem.Text
            dr("atipc_dFechaInicioVigencia") = calFechaInicio.SelectedValue
            dr("atipc_dFechaFinVigencia") = calFechaFin.SelectedValue
            dr("atipc_iParametroInicial") = Convert.ToInt32(txtParam1.Text.ToString())
            dr("atipc_iParametroFinal") = Convert.ToInt32(txtParam2.Text.ToString())

            dr.AcceptChanges()
            ViewState.Add(VariablesLocales.ViewStateDataIndCualitativo, dt)

            '' string strIndicador = 
            ''dr.Item("") = ""

            '  End If
        Catch ex As Exception
            Throw ex
        Finally
            gvRIndCuantitativo.EditIndex = -1
            CargarGrillaCuant()
        End Try

    End Sub

    Private Function ValidarIngresos(ByVal gvr As GridViewRow, ByVal TipoIndicador As String) As Boolean
        Return True
    End Function

    Protected Sub gvGrilla_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        Dim objCombo As DropDownList = Nothing
        Dim objCombo2 As DropDownList = Nothing
        Dim objTxth As TextBox = Nothing
        Dim objTxth2 As TextBox = Nothing
        Dim oBeIndicador As New BeIndicadores

        Dim strNombreControl As String = ""
        Dim strNombreControl2 As String = ""
        Dim numTipoInd As Int16
        Dim strNombreDT As String = ""

        If CType(sender, GridView).ID = "gvRIndCualitativo" Then
            strNombreControl = "ddlIndCuali"
            strNombreControl2 = "txthInd1"
            numTipoInd = 1
        ElseIf CType(sender, GridView).ID = "gvRIndCuantitativo" Then
            strNombreControl = "ddlIndCuant"
            strNombreControl2 = "txthInd2"
            numTipoInd = 2

            objCombo2 = CType(e.Row.FindControl("ddlUMIndCuant"), DropDownList)
            objTxth2 = CType(e.Row.FindControl("objTxth2"), TextBox)
        End If

        Try
            objCombo = CType(e.Row.FindControl(strNombreControl), DropDownList)
            objTxth = CType(e.Row.FindControl(strNombreControl2), TextBox)
            If Not objCombo Is Nothing Then
                Dim dt As DataTable = oBeIndicador.ListarIndicadoresPorArea(1, numTipoInd)
                HelperWeb.LlenarCombo(objCombo, "indic_iIdIndicador", "indic_vNombreIndicador", dt)
                objCombo.SelectedValue = objTxth.text
            End If

            If Not objCombo2 Is Nothing Then
                Dim oBeTablas As New BeTablaTablas
                HelperWeb.LlenarCombo(objCombo2, "tablc_iCodigo", "tablc_vDescripcion", oBeTablas.ListarTablaTablasTotal(73))
                objCombo2.SelectedValue = objTxth2.text
            End If


        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Private Function InicializarEsquemaIndicadores() As DataTable

        Dim dt As DataTable = New DataTable()

        dt.Columns.Add(New DataColumn("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("aatic_iIdAreaGestion_TipoExpediente_Indicador", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("peatc_iIdPeriodo_AreaGestion_TipoExpediente", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("peric_iIdPeriodo", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("tablc_iIdCodigoAreaGestion", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("tablc_iIdTablaCodigoTipoExpediente", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("tablc_iIdCodigoTipoExpediente", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("indic_iIdIndicador", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("indic_vNombreIndicador", Type.GetType("System.String")))
        dt.Columns.Add(New DataColumn("tablc_iIdCodigoTipoIndicador", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("tablc_iIdTablaCodigoEstadoRegistro", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("tablc_iIdCodigoEstadoRegistro", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("atipc_iIdUsuarioRegistra", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("atipc_dFechaRegistra", Type.GetType("System.DateTime")))
        dt.Columns.Add(New DataColumn("atipc_iIdUsuarioModifica", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("atipc_dFechaModifica", Type.GetType("System.DateTime")))
        dt.Columns.Add(New DataColumn("atipc_iIdUsuarioElimina", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("atipc_dFechaElimina", Type.GetType("System.DateTime")))
        dt.Columns.Add(New DataColumn("atipc_iPesoEvaluacion", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("atipc_vDescripcionEvaluacion", Type.GetType("System.String")))
        dt.Columns.Add(New DataColumn("atipc_nPorcentaje", Type.GetType("System.Decimal")))
        dt.Columns.Add(New DataColumn("tablc_iIdTablaCodigoUnidadMedida", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("tablc_iIdCodigoUnidadMedida", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("tablc_vDescripcionUnidadMedida", Type.GetType("System.String")))
        dt.Columns.Add(New DataColumn("atipc_dFechaInicioVigencia", Type.GetType("System.DateTime")))
        dt.Columns.Add(New DataColumn("atipc_dFechaFinVigencia", Type.GetType("System.DateTime")))
        dt.Columns.Add(New DataColumn("atipc_iParametroInicial", Type.GetType("System.Int32")))
        dt.Columns.Add(New DataColumn("atipc_iParametroFinal", Type.GetType("System.Int32")))
        Return dt

    End Function

    Protected Sub ddlTipoExp_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoExp.SelectedIndexChanged
        txtTipoExpediente.Text = ddlTipoExp.SelectedValue.ToString()
    End Sub

    Protected Sub gvRIndCualitativo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.ddlTipoExp.SelectedIndex = -1
    End Sub

    Protected Sub gvRIndCualitativo_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        ' ''If e.Row.RowType = DataControlRowType.DataRow Then
        ' ''    Dim combo As DropDownList = gvRIndCualitativo.FindControl("ddlIndCuali")
        ' ''    Dim txt As TextBox = gvRIndCualitativo.FindControl("txthInd1")

        ' ''    combo.Attributes.Add("onChange", "alert('may')")

        ' ''End If
    End Sub

    Protected Sub btnGuardarEvaluacion_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim dtDatos As DataTable
        Dim strInd As String = ViewState.Item(VariablesLocales.ViewStateTab).ToString()
        Dim strDatos As String = ""
        Dim objGrilla As GridView = Nothing

        If (strInd = VariablesLocales.grillaIndCualitativo) Then
            strDatos = VariablesLocales.ViewStateDataIndCualitativo
            objGrilla = gvRIndCualitativo
        ElseIf (strInd = VariablesLocales.grillaIndCuantitativo) Then
            strDatos = VariablesLocales.ViewStateDataIndCuantitvo
            objGrilla = gvRIndCuantitativo
        End If
        dtDatos = CType(ViewState(strDatos), DataTable)
        If dtDatos Is Nothing OrElse dtDatos.Rows.Count < 1 Then
            dtDatos = InicializarEsquemaIndicadores()
        End If

        Dim dr As DataRow = dtDatos.NewRow

        dtDatos.Rows.Add(dr)
        objGrilla.DataSource = dtDatos
        objGrilla.DataBind()

        objGrilla.EditIndex = objGrilla.Rows.Count - 1
        objGrilla.DataSource = dtDatos
        objGrilla.DataBind()
    End Sub

    Protected Sub btnGuardar_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim dt1 As DataTable
        'Dim dt2 As DataTable
        Dim drDato As DataRow

        Dim lblCodigo As Label = Nothing
        Dim lstEntidad As New List(Of AreaGestion_TipoExpediente_Indicador_PeriodoBE)
        ''Cualitativo
        dt1 = CType(ViewState(VariablesLocales.ViewStateDataIndCualitativo), DataTable)
        If (Not dt1 Is Nothing AndAlso dt1.Rows.Count > 0) Then
            For i As Integer = 0 To dt1.Rows.Count - 1
                Dim oEntidad As New AreaGestion_TipoExpediente_Indicador_PeriodoBE
                drDato = dt1.Rows(i)

                oEntidad.atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo = drDato("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo")
                oEntidad.peatc_iIdPeriodo_AreaGestion_TipoExpediente = drDato("peatc_iIdPeriodo_AreaGestion_TipoExpediente")
                oEntidad.aatic_iIdAreaGestion_TipoExpediente_Indicador = drDato("indic_iIdIndicador")
                oEntidad.tablc_iIdTablaCodigoEstadoRegistro = 1
                oEntidad.tablc_iIdCodigoEstadoRegistro = 1
                oEntidad.tablc_iIdTablaCodigoUnidadMedida = 73
                oEntidad.tablc_iIdCodigoUnidadMedida = drDato("tablc_iIdCodigoUnidadMedida")
                oEntidad.atipc_vDescripcionEvaluacion = drDato("atipc_vDescripcionEvaluacion")
                oEntidad.atipc_nPorcentaje = 0
                oEntidad.atipc_iPesoEvaluacion = drDato("atipc_iPesoEvaluacion")
                oEntidad.atipc_iParametroInicial = drDato("atipc_iParametroInicial")
                oEntidad.atipc_iParametroFinal = drDato("atipc_iParametroFinal")
                oEntidad.atipc_dFechaInicioVigencia = drDato("atipc_dFechaInicioVigencia")
                oEntidad.atipc_dFechaFinVigencia = drDato("atipc_dFechaFinVigencia")

                If drDato("atipc_iIdUsuarioRegistra") > 0 Then
                End If

                If drDato("atipc_iIdUsuarioRegistra") > 0 Then
                End If

                oEntidad.atipc_iIdUsuarioRegistra = 1
                oEntidad.atipc_iIdUsuarioModifica = 1
                oEntidad.atipc_iIdUsuarioElimina = 1



            Next


        End If


    End Sub
End Class
