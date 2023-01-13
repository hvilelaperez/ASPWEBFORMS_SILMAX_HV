Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmAdministrarIngresoCobros
    Inherits System.Web.UI.Page

#Region "Metodos Privados"

    'Public Sub HistorialWebRestablecerPagina()
    '    HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    'End Sub

#End Region

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not (Me.IsPostBack) Then
                'HelperWeb.ReiniciarSession()
                Dim Codigo_Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso As Integer = 1
                Me.UcExpedienteIngresosCobros1.CargarFormulario(Codigo_Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso)
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

End Class
