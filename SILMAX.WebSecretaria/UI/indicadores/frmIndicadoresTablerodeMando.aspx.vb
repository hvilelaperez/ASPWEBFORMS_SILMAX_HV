Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms

Partial Class UI_indicadores_frmIndicadoresTablerodeMando

    Inherits System.Web.UI.Page
#Region "Constantes - Variables"

    Private dta As DataTable
    Private oIndicadorBE As New System.Collections.Generic.List(Of IndicadorBE)

#End Region

    Private Sub LlenarComboAnio()
        HelperWeb.LlenarComboWebAnosPeriodo(1980, Date.Today.Year - 1980, Me.ddlanio)
        HelperWeb.ComboAddItemTodos(Me.ddlanio)
        'Me.ddlanio.Items.RemoveAt(0)
    End Sub

    Private Sub LlenarComboMeses()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesInicio)
        HelperWeb.ComboAddItemTodos(Me.ddlMesInicio)
    End Sub
    Private Sub LLenarAsesor(ByVal piIdAreaGestion As Integer)
        Me.ddlAsesor.Items.Clear()
        Dim oCBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim dt As DataTable = oCBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, piIdAreaGestion, ConstantesWeb.ValorConstanteMenosUno)
        Me.ddlAsesor.DataSource = dt
        Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor.DataBind()
        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
    End Sub
    
    Private Sub LlenarComboAreas()
        HelperWeb.AsignacionLlenarComboAreasGestion(Me.ddlArea)
        'HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        HelperWeb.ComboAddItemTodos(Me.ddlArea)
    End Sub

    Private Sub LlenarCombos()
        Me.LlenarComboAreas()
        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
        Me.LlenarComboAnio()
        Me.LlenarComboMeses()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not (Me.IsPostBack) Then
                Me.LlenarCombos()
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.LLenarAsesor(CInt(Me.ddlArea.SelectedValue))
            Me.ReportViewer1.Visible = False
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            Dim oIndicadoresBE As New BeIndicadores

            Dim DtParametros As DataTable = Me.CargarParametros()
            DtParametros.TableName = "DtCTMando"

            Dim DtIndicadores As DataTable = Me.ListarIndicadores()
            DtIndicadores.TableName = "DtIndicadores"

            Dim c As New BeIndicadores
            Dim dt As DataTable = c.Reporte_Tabla_Mando(CInt(Me.ddlArea.SelectedValue), CInt(Me.ddlanio.SelectedValue), CInt(Me.ddlMesInicio.SelectedValue), CInt(Me.ddlAsesor.SelectedValue))

            For i As Integer = 0 To dta.Rows.Count - 1

                Dim oBe As IndicadorBE = Nothing

                oBe = New IndicadorBE

                If Not IsDBNull(dta.Rows(i)("atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo")) Then
                    oBe.Atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo = dta.Rows(i)("atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo")
                Else
                    oBe.Atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo = 1
                End If

                'oBe.Atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo = dta.Rows(i)("atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo")
                oBe.Atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo = dta.Rows(i)("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo")
                oBe.Atipc_iPesoEvaluacion = dta.Rows(i)("Menor")
                oBe.Tablc_iIdCodigoEstadoRegistro = dta.Rows(i)("tablc_iIdCodigoEstadoRegistro")
                oBe.Tablc_iIdTablaCodigoEstadoRegistro = dta.Rows(i)("Tablc_iIdTablaCodigoEstadoRegistro")
                oBe.Aagtc_iIdAsesor_AreaGestion_TipoExpediente = dta.Rows(i)("Aagtc_iIdAsesor_AreaGestion_TipoExpediente")

                Select Case i
                    Case 0
                        If Not IsDBNull(dt.Rows(0)("Monto1")) Then
                            oBe.Monto = dt.Rows(0)("Monto1")
                        Else
                            oBe.Monto = 1
                        End If
                    Case 1
                        If Not IsDBNull(dt.Rows(0)("Monto2")) Then
                            oBe.Monto = dt.Rows(0)("Monto2")
                        Else
                            oBe.Monto = 1
                        End If

                    Case 2
                        If Not IsDBNull(dt.Rows(0)("Monto3")) Then
                            oBe.Monto = dt.Rows(0)("Monto3")
                        Else
                            oBe.Monto = 1
                        End If

                    Case 3
                        If Not IsDBNull(dt.Rows(0)("Monto4")) Then
                            oBe.Monto = dt.Rows(0)("Monto4")
                        Else
                            oBe.Monto = 1
                        End If

                    Case 4
                        If Not IsDBNull(dt.Rows(0)("Monto5")) Then
                            oBe.Monto = dt.Rows(0)("Monto5")
                        Else
                            oBe.Monto = 1
                        End If

                    Case 5
                        If Not IsDBNull(dt.Rows(0)("Monto6")) Then
                            oBe.Monto = dt.Rows(0)("Monto6")
                        Else
                            oBe.Monto = 1
                        End If

                End Select

                oIndicadorBE.Add(oBe)

            Next

            Dim retorno As Integer = 0
            retorno = oIndicadoresBE.Insertar(oIndicadorBE)

            Dim DtGrafico As DataTable = Me.CargarParametrosG()
            DtGrafico.TableName = "DtGrafico"

            dt.TableName = "DtTableroMando"
            HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptIndicadoresTableroMando.rdlc", "dsIndicadoresTableroMando", dt, DtParametros, DtIndicadores, DtGrafico)

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
    Private Function ListarIndicadores() As DataTable

        Dim DtIndicadores As New DataTable("DtIndicadores")
        Dim row As DataRow = DtIndicadores.NewRow()
        Dim oCIndicadores As New BeIndicadores
        DtIndicadores.Columns.Add("Min1", GetType(String))
        DtIndicadores.Columns.Add("Max1", GetType(String))
        DtIndicadores.Columns.Add("Min2", GetType(String))
        DtIndicadores.Columns.Add("Max2", GetType(String))
        DtIndicadores.Columns.Add("Min3", GetType(String))
        DtIndicadores.Columns.Add("Max3", GetType(String))
        DtIndicadores.Columns.Add("Min4", GetType(String))
        DtIndicadores.Columns.Add("Max4", GetType(String))
        DtIndicadores.Columns.Add("Min5", GetType(String))
        DtIndicadores.Columns.Add("Max5", GetType(String))
        DtIndicadores.Columns.Add("Min6", GetType(String))
        DtIndicadores.Columns.Add("Max6", GetType(String))
   
        dta = oCIndicadores.Listar()

        For i As Integer = 0 To dta.Rows.Count - 1

            Select Case i
                Case 0
                    row("Min1") = dta.Rows(i)("Menor")
                    row("Max1") = dta.Rows(i)("Mayor")
                Case 1
                    row("Min2") = dta.Rows(i)("Menor")
                    row("Max2") = dta.Rows(i)("Mayor")
                Case 2
                    row("Min3") = dta.Rows(i)("Menor")
                    row("Max3") = dta.Rows(i)("Mayor")
                Case 3
                    row("Min4") = dta.Rows(i)("Menor")
                    row("Max4") = dta.Rows(i)("Mayor")
                Case 4
                    row("Min5") = dta.Rows(i)("Menor")
                    row("Max5") = dta.Rows(i)("Mayor")
                Case 5
                    row("Min6") = dta.Rows(i)("Menor")
                    row("Max6") = dta.Rows(i)("Mayor")
            End Select

        Next

        DtIndicadores.Rows.Add(row)

        Return DtIndicadores

    End Function
    Private Function CargarParametros() As DataTable
        Dim DtParametros As New DataTable("DtParametros")

        DtParametros.Columns.Add("Area", GetType(String))
        DtParametros.Columns.Add("Anio", GetType(String))
        DtParametros.Columns.Add("Mes", GetType(String))
        

        Dim row As DataRow = DtParametros.NewRow()
        
        row("Area") = Me.ddlArea.SelectedItem.Text
        row("Anio") = Me.ddlanio.SelectedItem.Text
        row("Mes") = Me.ddlMesInicio.SelectedItem.Text

        DtParametros.Rows.Add(row)

        Return DtParametros
    End Function
    Private Function CargarParametrosG() As DataTable

        Dim DtGrafico As New DataTable("DtGrafico")
        Dim row As DataRow

        DtGrafico.Columns.Add("tablc_iIdTablaCodigoValorEvaluacion", GetType(Integer))
        DtGrafico.Columns.Add("tablc_iIdCodigoValorEvaluacion", GetType(Integer))
        DtGrafico.Columns.Add("atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo", GetType(Integer))
        DtGrafico.Columns.Add("Indicador", GetType(String))

        For i As Integer = 0 To oIndicadorBE.Count - 1
            row = DtGrafico.NewRow
            If Not IsDBNull(oIndicadorBE.Item(i).Monto) Then
                row(0) = oIndicadorBE.Item(i).Monto
            Else
                row(0) = 0
            End If
            If Not IsDBNull(oIndicadorBE.Item(i).Monto) Then
                row(1) = oIndicadorBE.Item(i).Atipc_iPesoEvaluacion
            Else
                row(1) = 0
            End If
            If Not IsDBNull(oIndicadorBE.Item(i).Monto) Then
                row(2) = oIndicadorBE.Item(i).Atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo
            Else
                row(2) = 0
            End If

            row(3) = "Indicador" + Str(i + 1)

            DtGrafico.Rows.Add(row)
        Next

        Return DtGrafico

    End Function
    Protected Sub ddlanio_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlanio.SelectedIndexChanged
        Me.ReportViewer1.Visible = False
    End Sub

    Protected Sub ddlMesInicio_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMesInicio.SelectedIndexChanged ', ddlMesFin.SelectedIndexChanged
        Me.ReportViewer1.Visible = False
    End Sub
End Class
