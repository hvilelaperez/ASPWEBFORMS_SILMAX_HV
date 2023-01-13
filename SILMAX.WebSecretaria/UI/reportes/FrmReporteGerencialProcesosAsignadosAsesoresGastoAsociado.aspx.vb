Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_reportes_FrmReporteGerencialProcesosAsignadosAsesoresGastoAsociado
    Inherits System.Web.UI.Page

    Private Sub LlenarJScript()

    End Sub

    Private Sub RegistrarJScript()

    End Sub

    Private Sub LlenarComboMesNotificacion()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesInicioNotificacion)
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesFinNotificacion)
        Me.ddlMesFinNotificacion.SelectedIndex = 11

    End Sub

    Private Sub LlenarComboAreas()
        HelperWeb.LlenarComboTablaTablas(Me.ddlArea, Enumeradores.Cabecera_Tabla_Tablas.Area_Gestion)
        HelperWeb.ComboAddItemTodos(Me.ddlArea)
    End Sub

    Private Sub LlenarComboTipoExpediente()
        Me.ddlTipoExpediente.Items.Clear()

        Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        Dim Dt As DataTable = oBeAreaGestion_TipoExpediente.Listar(IIf(Me.ddlArea.SelectedValue = "-1", "-2", Convert.ToInt32(Me.ddlArea.SelectedValue)), Nothing)

        Me.ddlTipoExpediente.DataSource = Dt
        Me.ddlTipoExpediente.DataValueField = Enumeradores.colAreaGestion_TipoExpediente.tablc_iIdCodigoTipoExpediente.ToString()
        Me.ddlTipoExpediente.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlTipoExpediente.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlTipoExpediente)
    End Sub

    Private Sub LlenarAsesorExpediente()
        Me.ddlAsesor.Items.Clear()

        Dim oBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim Area As Integer = IIf(Me.ddlArea.SelectedValue = "-1", "-2", Convert.ToInt32(Me.ddlArea.SelectedValue))
        Dim Dt As DataTable = oBeAsesor_AreaGestion_TipoExpediente.Listar(-1, Area, -1)

        Me.ddlAsesor.DataSource = Dt
        Me.ddlAsesor.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        Me.ddlAsesor.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsesor)
    End Sub

    Private Sub LlenarAsuntoExpediente()
        Me.ddlAsunto.Items.Clear()

        Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim Dt As DataTable = oBeAsunto_AreaGestion_TipoExpediente.Listar(IIf(Me.ddlArea.SelectedValue = "-1", "-2", Convert.ToInt32(Me.ddlArea.SelectedValue)))

        Me.ddlAsunto.DataSource = Dt
        Me.ddlAsunto.DataValueField = Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString()
        Me.ddlAsunto.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlAsunto.DataBind()

        HelperWeb.ComboAddItemTodos(Me.ddlAsunto)
    End Sub

    Private Sub LlenarComboAnioNotificacion()
        HelperWeb.LlenarComboWebAnosPeriodo(1980, Date.Today.Year - 1980, Me.ddlAnioInicioNotificacion)
        Me.ddlAnioInicioNotificacion.Items.RemoveAt(0)
    End Sub

    Private Sub LlenarCombos()
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpediente()
        Me.LlenarComboAnioNotificacion()
        Me.LlenarComboMesNotificacion()
        HelperWeb.SeleccionarItemComboWeb(Me.ddlAnioInicioNotificacion, Date.Today.Year.ToString)
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.RegistrarJScript()

            If Not (Me.IsPostBack) Then
                Me.LlenarJScript()
                Me.LlenarCombos()
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub bntAdicionarAsunto_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntAdicionarAsunto.Click
        Dim Item As ListItem

        Try
            If Me.ddlAsunto.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.lstAsunto.Items.FindByValue(Me.ddlAsunto.SelectedValue)
                If oListItem Is Nothing Then
                    Item = New ListItem(Me.ddlAsunto.SelectedItem.Text, Me.ddlAsunto.SelectedValue)
                    Me.lstAsunto.Items.Add(Item)
                Else
                    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
                End If
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub bntQuitarAsunto_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntQuitarAsunto.Click
        If ((Me.lstAsunto.Items.Count > 0) AndAlso (Me.lstAsunto.SelectedIndex > -1)) Then
            Me.lstAsunto.Items.RemoveAt(Me.lstAsunto.SelectedIndex)
        End If
    End Sub

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.LlenarComboTipoExpediente()
            Me.LlenarAsuntoExpediente()
            Me.LlenarAsesorExpediente()
            Me.lstAsunto.Items.Clear()
            Me.lstAsesor.Items.Clear()
            Me.ReportViewer1.Visible = False
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Private Function Concatenar(ByVal Elementos As ListItemCollection, ByRef TextoElementos As String) As String
        Dim ConCatValuesAsunto As String = ""

        For Each Elem As ListItem In Elementos
            ConCatValuesAsunto += Elem.Value.ToString() + "@"
            TextoElementos += Elem.Text.ToString() + " / "
        Next
        If ConCatValuesAsunto.Length > 0 Then ConCatValuesAsunto = ConCatValuesAsunto.Substring(0, ConCatValuesAsunto.Length - 1)
        If TextoElementos.Length > 0 Then TextoElementos = TextoElementos.Substring(0, TextoElementos.Length - 2)

        Return ConCatValuesAsunto
    End Function

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Dim oBeReporteGerenciales As New BeReporteGerenciales
        Try
            Dim TextoAsunto As String = ""
            Dim TextoAsesor As String = ""

            Dim Area As Integer = Me.ddlArea.SelectedItem.Value
            Dim TipoExp As Integer = Me.ddlTipoExpediente.SelectedItem.Value
            Dim AnioInicioNotificacion As Integer = Me.ddlAnioInicioNotificacion.SelectedItem.Value
            Dim MesInicio As Integer = Me.ddlMesInicioNotificacion.SelectedItem.Value
            Dim MesFin As Integer = Me.ddlMesFinNotificacion.SelectedItem.Value
            Dim ValuesAsunto As String = Me.Concatenar(Me.lstAsunto.Items, TextoAsunto)
            Dim ValuesAsesor As String = Me.Concatenar(Me.lstAsesor.Items, TextoAsesor)

            Dim Dt As DataTable = oBeReporteGerenciales.Reporte_Cantidad_Procesos_Asignados_Asesores_GastoAsociado(Area, TipoExp, AnioInicioNotificacion, MesInicio, MesFin, ValuesAsunto, TextoAsunto, ValuesAsesor, TextoAsesor)
            If (Not (Dt Is Nothing)) AndAlso (Dt.Rows.Count > 0) Then
                Dt.TableName = "DtProcesosAsignadosAsesores"
                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptGerencialProcesosAsignadosAsesoresGastoAsociado.rdlc", "dsGerencialProcesosAnio", Dt)
                Me.ReportViewer1.Visible = True
            Else
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("No hay datos para mostrar.")
                Me.ReportViewer1.Visible = False
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try

    End Sub

    Protected Sub bntAdicionarAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntAdicionarAsesor.Click
        Dim Item As ListItem

        Try
            If Me.ddlAsesor.SelectedValue <> "-1" Then
                Dim oListItem As ListItem = Me.lstAsesor.Items.FindByValue(Me.ddlAsesor.SelectedValue)
                If oListItem Is Nothing Then
                    Item = New ListItem(Me.ddlAsesor.SelectedItem.Text, Me.ddlAsesor.SelectedValue)
                    Me.lstAsesor.Items.Add(Item)
                Else
                    Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
                End If
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub bntQuitarAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles bntQuitarAsesor.Click
        If ((Me.lstAsesor.Items.Count > 0) AndAlso (Me.lstAsesor.SelectedIndex > -1)) Then
            Me.lstAsesor.Items.RemoveAt(Me.lstAsesor.SelectedIndex)
        End If
    End Sub

End Class
