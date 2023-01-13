Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_reportes_frmReporteGerencialDistribucionHistoricaProcesosVigentesAsesorExterno
    Inherits System.Web.UI.Page

    Private Sub LlenarJScript()
        Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "../webForm/frmSeleccionLocalidad.aspx", Me.btnActualizarLista, ConstantesWeb.ModoPagina.Nuevo)
        strUrl = EncriptarQueryWeb.EncriptarQueryString(strUrl)
        strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 380, 170, 80, 300, False, False)

        Me.btnAdicionarLocalidad.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)
    End Sub

    Private Sub RegistrarJScript()
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBoton(Me.btnActualizarLista)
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

        HelperWeb.LlenarComboWebAnosPeriodo(1980, Date.Today.Year - 1980, Me.ddlAnioFinNotificacion)
        Me.ddlAnioFinNotificacion.Items.RemoveAt(0)
    End Sub

    Private Sub LlenarComboAnioIngreso()
        HelperWeb.LlenarComboWebAnosPeriodo(1980, Date.Today.Year - 1980, Me.ddlAnioInicioIngreso)
        Me.ddlAnioInicioIngreso.Items.RemoveAt(0)

        HelperWeb.LlenarComboWebAnosPeriodo(1980, Date.Today.Year - 1980, Me.ddlAnioFinIngreso)
        Me.ddlAnioFinIngreso.Items.RemoveAt(0)
    End Sub

    Private Sub LlenarComboTipoLitigante()
        Dim oBeTablaTablas As New BeTablaTablas
        Dim Dt As DataTable = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Litigante, ConstantesWeb.ValorConstanteMenosUno, "")
        Dim Fila() As DataRow = Dt.Select("tablc_iCodigo=3")
        Fila(0).Delete()
        HelperWeb.LlenarCombo(Me.ddlTipoLitigante, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), Dt)

        'HelperWeb.LlenarComboTablaTablas(Me.ddlTipoLitigante, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Litigante)
    End Sub

    Private Sub LlenarCombos()
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpediente()
        Me.LlenarComboAnioNotificacion()
        Me.LlenarComboAnioIngreso()
        Me.LlenarComboTipoLitigante()
        HelperWeb.SeleccionarItemComboWeb(Me.ddlAnioFinNotificacion, Date.Today.Year.ToString)
        HelperWeb.SeleccionarItemComboWeb(Me.ddlAnioFinIngreso, Date.Today.Year.ToString)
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

    Protected Sub btnActualizarLista_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnActualizarLista.Click
        Dim retorno As Integer = HelperWeb.AddItemListBoxSeleccionarLocalidad(Me.listLocalidad)
        If (retorno < 0) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Ya se encuentra registrado el Item seleccionado")
        End If
    End Sub

    Protected Sub btnQuitarLocalidad_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnQuitarLocalidad.Click
        If ((Me.listLocalidad.Items.Count > 0) AndAlso (Me.listLocalidad.SelectedIndex > -1)) Then
            Me.listLocalidad.Items.RemoveAt(Me.listLocalidad.SelectedIndex)
        End If
    End Sub

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.LlenarComboTipoExpediente()
            Me.LlenarAsuntoExpediente()
            Me.lstAsunto.Items.Clear()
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
            Dim TextoLocalidad As String = ""

            Dim Area As Integer = Me.ddlArea.SelectedItem.Value
            Dim TipoExp As Integer = Me.ddlTipoExpediente.SelectedItem.Value
            Dim AnioInicioNotificacion As Integer = Me.ddlAnioInicioNotificacion.SelectedItem.Value
            Dim AnioFinNotificacion As Integer = Me.ddlAnioFinNotificacion.SelectedItem.Value
            Dim AnioInicioIngreso As Integer = Me.ddlAnioInicioIngreso.SelectedItem.Value
            Dim AnioFinIngreso As Integer = Me.ddlAnioFinIngreso.SelectedItem.Value
            Dim ValuesAsunto As String = Me.Concatenar(Me.lstAsunto.Items, TextoAsunto)
            Dim ValuesLocalidad As String = Me.Concatenar(Me.listLocalidad.Items, TextoLocalidad)
            Dim TipoLitigante As Integer = Me.ddlTipoLitigante.SelectedItem.Value

            Dim Dt As DataTable = oBeReporteGerenciales.Reporte_Distribuido_Historica_Procesos_Vigentes_Asesor_Externo(Area, TipoExp, AnioInicioNotificacion, AnioFinNotificacion, AnioInicioIngreso, AnioFinIngreso, ValuesLocalidad, ValuesAsunto, 1, TextoAsunto, TextoLocalidad)
            If (Not (Dt Is Nothing)) AndAlso (Dt.Rows.Count > 0) Then
                Dt.TableName = "DtDistribucionHistoricaProcesosVigentesAsesorExterno"
                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptGerencialDistribucionHistoricaProcesosVigentesAsesorExterno.rdlc", "dsGerencialProcesosAnio", Dt)
                Me.ReportViewer1.Visible = True
            Else
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("No hay datos para mostrar.")
                Me.ReportViewer1.Visible = False
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try

    End Sub
End Class
