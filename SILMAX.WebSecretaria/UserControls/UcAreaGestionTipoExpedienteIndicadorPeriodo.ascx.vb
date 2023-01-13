Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity
Partial Class UserControls_UcAreaGestionTipoExpedienteIndicadorPeriodo
    Inherits System.Web.UI.UserControl
#Region "Metodos Privados"
    Private Sub LlenarComboTipoPeriodo()
        Me.ddlAreaGestion_IndicadorPeriodo.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlAreaGestion_IndicadorPeriodo, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Periodo)
        HelperWeb.ComboAddItemTodos(Me.ddlAreaGestion_IndicadorPeriodo)
    End Sub

    Private Sub LlenarComboEstadoPeriodo()
        Me.ddlAreaGestion_IndicadorEstado.Items.Clear()
        HelperWeb.LlenarComboTablaTablas(Me.ddlAreaGestion_IndicadorEstado, Enumeradores.Cabecera_Tabla_Tablas.Estado_Periodo)
        HelperWeb.ComboAddItemTodos(Me.ddlAreaGestion_IndicadorEstado)
    End Sub
   
#End Region
#Region "Eventos de Controles"
    Protected Sub btnConsultar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConsultar.Click
        Try
            Me.OrdenamientoListarPeriodo()

        Catch ex As Exception
            'NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre)
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        End Try

    End Sub
#End Region
#Region "Funciones"
    ''' <summary>
    ''' Esta funcion constantesWeb.ValorMenosUno Identifica si mi combo
    ''' trae como valor del selected value menos uno si es true entra
    ''' </summary>
    ''' <returns>cualquier valor menos -1</returns>
    ''' <remarks></remarks>
    Private Function ValidarCamposPrincipales() As Boolean
        If Me.ddlAreaGestion_IndicadorPeriodo.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            NetAjax.JsMensajeAlert(Me.Page, rfvAreaGestion_IndicadorPeriodo.ErrorMessage)
            Return False
        End If
        If Me.ddlAreaGestion_IndicadorEstado.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            NetAjax.JsMensajeAlert(Me.Page, rfvAreaGestion_Estado.ErrorMessage)
            Return False
        End If
        Return True
    End Function
    Private Function LlamadoListarPeriodos() As DataTable
        Dim tablc_iIdCodigoPeriodo As Nullable(Of Integer) = Nothing
        Dim tablc_iIdCodigoEstadoPeriodo As Nullable(Of Integer) = Nothing

        If ddlAreaGestion_IndicadorPeriodo.SelectedValue <> "-1" Then
            tablc_iIdCodigoPeriodo = Convert.ToInt32(Me.ddlAreaGestion_IndicadorPeriodo.SelectedValue())
        End If

        If ddlAreaGestion_IndicadorEstado.SelectedValue <> "-1" Then
            tablc_iIdCodigoEstadoPeriodo = Convert.ToInt32(Me.ddlAreaGestion_IndicadorEstado.SelectedValue())
        End If

        Dim oBePeriodo As New BePeriodo
        Return oBePeriodo.Listar(tablc_iIdCodigoPeriodo, tablc_iIdCodigoEstadoPeriodo)
        Return Nothing
    End Function

    Private Sub OrdenamientoListarPeriodo()
        Dim dt As DataTable = Me.LlamadoListarPeriodos()
        If Not (dt Is Nothing) Then
            gridv.Visible = True
            Dim dw As DataView = dt.DefaultView
            Me.gridv.DataSource = dw
            gridv.DataBind()
            Me.lblTotalBdRegistro.Visible = True
            Me.lblTotalBdRegistro.Text = dw.Count.ToString()
        Else
            Me.lblTotalBdRegistro.Text = "No hay Registros"
        End If
    End Sub
    Public Sub CargarControlUsuario(ByVal IdAreaGestion As Integer)
        Try
            Me.hIdAreaGestion.Value = IdAreaGestion.ToString()
            Me.LlenarComboTipoPeriodo()
            Me.LlenarComboEstadoPeriodo()

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

#End Region

    
   
    


    
    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            Dim Peric_iIdPeriodo As String
            Peric_iIdPeriodo = dr("peric_iIdPeriodo").ToString()
            hPeric_iIdPeriodo.Value = Peric_iIdPeriodo

            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hPeric_iIdPeriodo.ClientID, Peric_iIdPeriodo)
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
            Dim imgBtn As ImageButton = CType(e.Row.FindControl("imgButton"), ImageButton)
            Dim VPhIdAreaGestion As String = Nothing
            Dim VPhPeric_iIdPeriodo As String = Nothing


            'Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleIndicadoresPorPeriodo.aspx?VPhIdAreaGestion=" & hIdAreaGestion.Value() & "&VPhPeric_iIdPeriodo=" & hPeric_iIdPeriodo.Value(), Me.btnConsultar, ConstantesWeb.ModoPagina.Consultar)
            'strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 370, 50, 200, False, False)
            'imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)


          
            Dim strUrl As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmDetalleIndicadoresPorPeriodo.aspx", Me.btnConsultar, ConstantesWeb.ModoPagina.Modificar)
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value

            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdAreaGestion.Value
            strUrl += ConstantesWeb.SignoAMPERSON + Enumeradores.colPeriodo_AreaGestion_TipoExpediente.peatc_iIdPeriodo_AreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hPeric_iIdPeriodo.Value

            strUrl = HelperWeb.AbrirVentanaWinPopup(strUrl, ConstantesWeb.SimaxVentaPupup, 520, 370, 50, 200, False, False)
            imgBtn.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl)


        End If
    End Sub
End Class
