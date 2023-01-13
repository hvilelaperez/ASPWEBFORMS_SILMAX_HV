Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Imports Microsoft.Reporting.WebForms


Partial Class UI_reportes_frmReporteComite
    Inherits System.Web.UI.Page


#Region "Eventos Formulario"

    Protected Sub btnGenerarReporte_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerarReporte.Click
        Try
            'Dim iIAreaGestion As Integer = 2 'Convert.ToInt32(Me.hiIdAreaGestion.Value)
           
        
            'Dim oBeReporteComite = New BeReporteGeneral
            'Dim dt As DataTable = 
            Dim c As New BeReporteGeneral
            Dim dt As DataTable = c.Reporte_Excepciones(Nothing, Nothing, Nothing, Nothing, Nothing, Nothing)
            dt.TableName = "DtDetalle"
            HelperWeb.MostrarMicrosoftReporte(Me.ReportViewer1, "Prueba.rdlc", "dsExcepciones", dt)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
           
            If Not (Me.IsPostBack) Then

            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

   

#End Region

End Class
