Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity


Partial Class UI_indicadores_frmIndicadoresConfiguracion
    Inherits WebPaginaBase
    Implements IPaginaBase

#Region "Constantes - Variables"

    Private Const ColumnaOrdenamiento As String = "atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo ASC"
    Private Const ConstGrillaVacia As String = "NO SE ENCONTRO REGISTROS..."
    Private Const ControlLinkBoton As String = "hlkbId"
    Private Const UrlDetalle As String = "frmIndicadoresTablerodeMando.aspx?"

    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ConstantesWeb.VACIO

    ' Reemplazar
    Private Const ConstAreaGestion_TipoExpediente As Integer = Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_CIVIL
    Private Const ConstAreaGestion As Integer = Enumeradores.AreaGestion.AREA_CIVIL

    Private Const ControlCheckBox As String = "chkSeleccionar"

#End Region


    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            Me.hGrillaColumnaOrdenamiento.Value = "atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo ASC"
            Me.hGrillaIndicePagina.Value = "0"
            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                Me.LlenarJScript()
                Me.HistorialWebRestablecerPagina()
                Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            End If
        Catch ex As Exception
            HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub


#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub
    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        NetAjax.StyleUpdateProgressPaginaCentral(Me.upgProcesando)
    End Sub

#End Region

#Region "Metodos Privados"


    Private Sub ReiniciarControles()
        Me.hCodigo.Value = ConstantesWeb.VACIO.ToString()
        Me.hCodigoAreaGestionTipoExpediente.Value = ConstantesWeb.VACIO.ToString()
    End Sub

    Private Sub LimpiarCajaTextoConJava()
        Dim Js As String = ConstantesWeb.VACIO.ToString() 'Limpia los controles TextBox que no estan en 
        NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.gridv, Me.gridv.GetType(), "LimpiarTextBox", Js, True)
    End Sub

    Private Function ListarTablasDatos() As DataTable

        Dim expec_dFechaNotificacion_inicio As DateTime = Convert.ToDateTime(ConstantesWeb.FechaInicioBusqueda.ToString())
        Dim expec_dFechaNotificacion_fin As DateTime = Convert.ToDateTime(ConstantesWeb.FechaFinBusqueda.ToString())
        Dim oCIndicadores As New BeIndicadores
        Return oCIndicadores.Listar()

    End Function

#End Region

#Region "Metodos Formulario"

    Protected Sub gridv_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv.PageIndexChanging
        Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
    End Sub

    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound
        If (e.Row.RowType = DataControlRowType.DataRow) Then

            Dim Chk As CheckBox
            Chk = CType(e.Row.Cells(1).FindControl("chkSeleccionar"), CheckBox)
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)
            e.Row.Cells(3).Text = "Z" + HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)
            Dim IdExpediente As Integer = Convert.ToString(dr(Enumeradores.colIndicadores.atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo.ToString()))
            Dim indic_vNombreIndicador As String = Convert.ToString(dr(Enumeradores.colIndicadores.indic_vNombreIndicador.ToString()))
            Dim atipc_vDescripcionEvaluacion As String = Convert.ToString(dr(Enumeradores.colIndicadores.atipc_vDescripcionEvaluacion.ToString()))

            Dim Cadena As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigo.ID, IdExpediente.ToString())
            Cadena += HelperWeb.AsignarDatoControlHtml(Me.hCodigoAreaGestionTipoExpediente.ID, indic_vNombreIndicador.ToString())
            Cadena += HelperWeb.AsignarDatoControlHtml(Me.hNumeroExpediente.ID, atipc_vDescripcionEvaluacion.ToString())

            Dim IDcodigo As String = Convert.ToString(Convert.ToInt32(dr(Enumeradores.colIndicadores.tablc_iIdCodigoEstadoRegistro.ToString())))
            If (Convert.ToInt32(IDcodigo) = 1) Then
                Chk.Checked = True
            End If

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, Cadena)

        End If
    End Sub

    Protected Sub gridv_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gridv.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()
    End Sub
    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla
        Try
            Me.LimpiarCajaTextoConJava()
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub
    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion
        Me.ReiniciarControles()
        Dim dt As DataTable = Me.ListarTablasDatos()
        If Not (dt Is Nothing) Then
            Dim dw As DataView = dt.DefaultView
            dw.Sort = columnaOrdenar
            Me.gridv.DataSource = dw
            indicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dw.Count, Me.gridv.PageSize, indicePagina)
            Me.gridv.PageIndex = indicePagina
            Me.lblResultado.Visible = False
        Else
            Me.gridv.DataSource = dt
            Me.lblResultado.Text = ConstGrillaVacia
            Me.lblResultado.Visible = True
        End If
        Try
            Me.gridv.DataBind()
            Me.UpdatePanel1.Update()
        Catch ex As Exception
            Me.gridv.PageIndex = 0
            Me.gridv.DataBind()
        End Try
    End Sub
    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente
       
    End Sub
    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        'Me.LlenarComboTablas()
    End Sub
    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos
        If Me.hGrillaIndicePagina.Value.Length = 0 Then
            Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hGrillaColumnaOrdenamiento.Value.Length = 0 Then
            Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento.ToString()
        End If
    End Sub
    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function
#End Region

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnGrabar)
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnTMando)
    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub
    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript
        Dim JSbtnConfigurar As String = HelperWeb.JavaScriptVerificarSeleccionControl(Me.hCodigo.ID, ConstantesWeb.MensajeSeleccioneRegistro.ToString())
    End Sub
    Public Sub Modificar()

        Dim oIndicadorBE As New System.Collections.Generic.List(Of IndicadorBE)
        Dim aLista As New ArrayList
        Dim contador As Integer = 0
        oIndicadorBE.Clear()
        For i As Integer = 0 To Me.gridv.Rows.Count - 1
            Dim row As GridViewRow = gridv.Rows(i)
            Dim isChecked As Boolean = CType(row.FindControl(ControlCheckBox), CheckBox).Checked
            Dim oBe As IndicadorBE = Nothing
            oBe = New IndicadorBE
            oBe.Indic_iIdIndicador = Convert.ToInt32(Me.gridv.DataKeys(i).Item("indic_iIdIndicador"))
            If isChecked = True Then
                oBe.Tablc_iIdCodigoEstadoRegistro = 1
            Else
                oBe.Tablc_iIdCodigoEstadoRegistro = 2
            End If
            oIndicadorBE.Add(oBe)
        Next
        Dim oBeIndicadores As BeIndicadores
        oBeIndicadores = New BeIndicadores
        Dim retorno As Integer = 0
        retorno = oBeIndicadores.Modificar(oIndicadorBE)
        If (retorno > 0) Then
            Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
        End If

    End Sub
    Protected Sub btnGrabar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGrabar.Click
        Try
            Me.Modificar()
        Catch ex As Exception
            'Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
            NetAjax.JsMensajeAlert(Me.Page, ex.Message)
        End Try
    End Sub

    Protected Sub btnTMando_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnTMando.Click
        
        Dim Url As String = UrlDetalle + ConstantesWeb.KEYMODOPAGINA + ConstantesWeb.SignoIGUAL + ConstantesWeb.ModoPagina.Modificar.ToString() & _
        ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value.ToString() & _
        ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestionTipoExpediente.Value.ToString() & _
        ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_vNumeroExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hNumeroExpediente.Value.ToString()
        EncriptarQueryWeb.RedireccionarPaginaDES(Me, Url)
        
    End Sub
End Class

