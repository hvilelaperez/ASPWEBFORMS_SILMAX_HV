Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_reportes_frmReporteGerencialProcesosEmpresaAreaEstado
    Inherits System.Web.UI.Page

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

    Private Sub LlenarComboAnioNotificacion()
        HelperWeb.LlenarComboWebAnosPeriodo(1980, Date.Today.Year - 1980, Me.ddlAnioInicioNotificacion)
        Me.ddlAnioInicioNotificacion.Items.RemoveAt(0)

        HelperWeb.LlenarComboWebAnosPeriodo(1980, Date.Today.Year - 1980, Me.ddlAnioFinNotificacion)
        Me.ddlAnioFinNotificacion.Items.RemoveAt(0)
    End Sub

    Private Sub LlenarComboMesNotificacion()
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesInicioNotificacion)
        HelperWeb.LlenarComboWebMesesPeriodo(Me.ddlMesFinNotificacion)
        Me.ddlMesFinNotificacion.SelectedIndex = 11

    End Sub

    Private Sub LlenarComboTipoLitigante()
        Dim oBeTablaTablas As New BeTablaTablas
        Dim Dt As DataTable = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Litigante, ConstantesWeb.ValorConstanteMenosUno, "")
        Dim Fila() As DataRow = Dt.Select("tablc_iCodigo=3")
        Fila(0).Delete()
        HelperWeb.LlenarCombo(Me.ddlTipoLitigante, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), Dt)
        'HelperWeb.ComboAddItemTodos(Me.ddlTipoLitigante)
    End Sub

    Private Sub LlenarComboEstadoExpediente()
        Dim oBeTablaTablas As New BeTablaTablas
        Dim Dt As DataTable = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente, ConstantesWeb.ValorConstanteMenosUno, "")
        HelperWeb.LlenarCombo(Me.ddlEstadoExpediente, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), Dt)
        HelperWeb.ComboAddItemTodos(Me.ddlEstadoExpediente)
    End Sub

    Private Sub LlenarComboPersonaEmpresa()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersona(Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Empresa), Convert.ToInt32(Enumeradores.Tipo_Persona_Empresa.EmpresaDelGrupo))
        HelperWeb.LlenarCombo(Me.ddlPersonaEmpresa, Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString(), Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString(), dt)
        HelperWeb.ComboAddItemTodos(Me.ddlPersonaEmpresa)
    End Sub

    Private Sub LlenarCombos()
        Me.LlenarComboAreas()
        Me.LlenarComboTipoExpediente()
        Me.LlenarComboAnioNotificacion()
        Me.LlenarComboMesNotificacion()
        Me.LlenarComboTipoLitigante()
        Me.LlenarComboEstadoExpediente()
        Me.LlenarComboPersonaEmpresa()
        HelperWeb.SeleccionarItemComboWeb(Me.ddlAnioFinNotificacion, Date.Today.Year.ToString)
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not (Me.IsPostBack) Then
                Me.LlenarCombos()
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
        End Try
    End Sub

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            Dim oBeReporteGerenciales As New BeReporteGerenciales

            Dim Area As Integer = Me.ddlArea.SelectedItem.Value
            Dim TipoExp As Integer = Me.ddlTipoExpediente.SelectedItem.Value
            Dim AnioInicioNotificacion As Integer = Me.ddlAnioInicioNotificacion.SelectedItem.Value
            Dim AnioFinNotificacion As Integer = Me.ddlAnioFinNotificacion.SelectedItem.Value
            Dim MesInicioNotificacion As Integer = Me.ddlMesInicioNotificacion.SelectedItem.Value
            Dim MesFinNotificacion As Integer = Me.ddlMesFinNotificacion.SelectedItem.Value
            Dim EstadoExpediente As Integer = Me.ddlEstadoExpediente.SelectedItem.Value
            Dim PersonaEmpresa As Integer = Me.ddlPersonaEmpresa.SelectedItem.Value
            Dim TipoLitigante As Integer = Me.ddlTipoLitigante.SelectedItem.Value

            Dim Dt As DataTable = oBeReporteGerenciales.Reporte_Procesos_Empresa_Area_Estado(TipoLitigante, AnioInicioNotificacion, AnioFinNotificacion, MesInicioNotificacion, MesFinNotificacion, PersonaEmpresa, EstadoExpediente, Area, TipoExp)
            If (Not (Dt Is Nothing)) AndAlso (Dt.Rows.Count > 0) Then
                Dt.TableName = "DtProcesosEmpresaAreaEstado"
                HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "RptGerencialProcesosEmpresaAreaEstado.rdlc", "dsGerencialProcesosAnio", Dt)
                Me.ReportViewer1.Visible = True
            Else
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("No hay datos para mostrar.")
                Me.ReportViewer1.Visible = False
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub ddlArea_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlArea.SelectedIndexChanged
        Try
            Me.LlenarComboTipoExpediente()
            Me.ReportViewer1.Visible = False
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
End Class
