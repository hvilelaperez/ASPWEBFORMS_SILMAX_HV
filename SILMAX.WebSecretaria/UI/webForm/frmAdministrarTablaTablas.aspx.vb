Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_frmAdministrarTablaTablas
    Inherits WebPaginaBase
    Implements IPaginaBase

#Region "Constantes"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProceso As String = ""

    Private Const ColumnaOrdenamiento As String = "tablc_iIdTablaCodigo DESC"
    Private Const ConstGrillaVacia As String = "NO SE ENCONTRO REGISTROS..."
    Private Const ControlLinkBoton As String = "hlkbId"
    Private Const UrlDetalle As String = "frmDetalleTablaTablas.aspx?"
#End Region

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.HistorialWebRestablecerPagina()
                Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.jsMensajeAlert(ex.Message)
        End Try
    End Sub

#Region "IPaginaBase"

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente
        HistorialWeb.HistorialWebIrPaginaSiguiente(Me, Me.hGrillaColumnaOrdenamiento, Me.hGrillaIndicePagina, Me.txtDescripcion, Me.ddlbTablas)
    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina
        HistorialWeb.HistorialWebRestablecerPagina(Me.Page)
    End Sub

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboTablas()
    End Sub

    Public Sub LlenarComboTablas()
        Dim dt As New DataTable
        'Dim oListItem As ListItem
        Dim oBeTablaTablas As New BeTablaTablas

        dt = oBeTablaTablas.ListarTablaTablasCabecera()
        Me.ddlbTablas.DataSource = dt
        Me.ddlbTablas.DataValueField = Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString()
        Me.ddlbTablas.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
        Me.ddlbTablas.DataBind()
        'oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VALORMENOSUNO.ToString())
        'Me.ddlbTablas.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos
        'CAMBIAR SI NO FUNCIONA
        If Me.hGrillaIndicePagina.Value.Length = 0 Then
            Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hGrillaColumnaOrdenamiento.Value.Length = 0 Then
            Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        End If
    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla
        Try
            Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))

        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.jsMensajeAlert(ex.Message)
        End Try
    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal columnaOrdenar As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion
        Me.ReiniciarControles()
        Dim dt As DataTable = Me.ListarTablasDatos
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            dw.Sort = columnaOrdenar
            Me.gridv.DataSource = dw
            indicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dw.Count, Me.gridv.PageSize, indicePagina)
            Me.gridv.PageIndex = indicePagina
            Me.lblTotalBdRegistro.Text = dw.Count.ToString()
            Me.lblResultado.Visible = False
        Else
            Me.gridv.DataSource = dt
            Me.lblResultado.Text = ConstGrillaVacia
            Me.lblResultado.Visible = True
            Me.lblTotalBdRegistro.Text = "0"
        End If
        Try
            Me.gridv.DataBind()
        Catch ex As Exception
            Me.gridv.PageIndex = 0
            Me.gridv.DataBind()
            Me.lblTotalBdRegistro.Text = "0"
        End Try
    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript
        Dim JSbtnConfigurar As String = HelperWeb.JavaScriptVerificarSeleccionControl(Me.hCodigo.ID, "FALTA SELECCIONAR UN REGISTRO...")
        Me.btnEliminar.Attributes.Add(ConstantesWeb.EventosJavaScript.OnClick.ToString(), HelperWeb.JavaScriptConfirmarEliminacionRegistro(Me.hCodigo.ID))

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        NetAjax.StyleUpdateProgressPaginaCentral(Me.upgProcesando)
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

    Private Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.ibtnConsultar)
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnAgregar)
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnEliminar)
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.btnModificar)
        NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.ddlbTablas)
    End Sub

#End Region

#Region "Metodos Privados"


    Private Function ListarTablasDatos() As DataTable
        Dim tablc_iIdTablaCodigo As Integer = Convert.ToInt32(Me.ddlbTablas.SelectedValue)
        Dim tablc_iCodigo As Integer = -1
        Dim tablc_vDescripcion As String = Convert.ToString(Me.txtDescripcion.Text)
        Dim oBeTablaTablas As New BeTablaTablas

        Return oBeTablaTablas.ListarTablaTablas(tablc_iIdTablaCodigo, tablc_iCodigo, tablc_vDescripcion)
    End Function


    Private Sub ReiniciarControles()
        Me.hCodigo.Value = ""
    End Sub

#End Region

#Region "Metodos Formulario"

    Private Sub ibtnConsultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ibtnConsultar.Click
        Me.hGrillaIndicePagina.Value = ConstantesWeb.ValorConstanteCero.ToString()
        Me.hGrillaColumnaOrdenamiento.Value = ColumnaOrdenamiento
        Me.LlenarGrilla()
    End Sub

    Private Sub btnAgregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAgregar.Click
        If (Me.ddlbTablas.SelectedValue).Length > 0 Then
            Dim varIdTablaCodigo As String = (Me.ddlbTablas.SelectedValue).ToString()
            Dim Url As String = UrlDetalle + ConstantesWeb.KEYMODOPAGINA + _
            ConstantesWeb.SignoIGUAL + ConstantesWeb.ModoPagina.Nuevo.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colTabla_Tablas.tablc_iIdTablaCodigo.ToString() + ConstantesWeb.SignoIGUAL + varIdTablaCodigo.ToString()
            HistorialWeb.HistorialWebIrPaginaSiguiente(Me, Me.ddlbTablas, Me.txtDescripcion, hGrillaIndicePagina, hGrillaColumnaOrdenamiento)
            EncriptarQueryWeb.RedireccionarPaginaDES(Me, Url)
            'EncriptarQuery.RedireccionarPaginaDES(Me, Url)
        Else
            Dim JSbtnConfigurar As String = HelperWeb.jsMensajeAlert("FALTA SELECCIONAR UNA TABLA DE LA APLICACION...")
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "FaltaSeleccionarRegistro", JSbtnConfigurar, True)
        End If
    End Sub

    Private Sub btnEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEliminar.Click
        If (Me.ddlbTablas.SelectedValue).Length > 0 Then
            If (Me.hCodigo.Value).Length > 0 Then
                Dim tablc_iIdTablaCodigo As Integer = Convert.ToInt32(Me.ddlbTablas.SelectedValue)
                Dim tablc_iCodigo As Integer = Convert.ToInt32(Me.hCodigo.Value)

                Dim tablc_iIdUsuarioElimina As Integer = Me.PAG_IdUsuario_InicioSesion.ToString()


                Try
                    Dim oBeTablaTablas As New BeTablaTablas
                    Dim retorno As Integer = 0
                    retorno = oBeTablaTablas.Eliminar(tablc_iIdTablaCodigo, tablc_iCodigo, tablc_iIdUsuarioElimina)

                    If retorno = 0 Then
                        NetAjax.JsMensajeAlert(Me.Page, "NO SE PUEDE ELIMINAR...")
                    Else
                        Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
                        NetAjax.JsMensajeAlert(Me.Page, "SE ELIMINO CORRECTAMENTE...")
                    End If
                Catch ex As Exception
                    NetAjax.JsMensajeAlert(Me.Page, ex.Message, ex.Message)
                End Try
            Else
                Dim JSbtnConfigurar As String = HelperWeb.jsMensajeAlert("FALTA SELECCIONAR UN REGISTRO...")
                NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "FaltaSeleccionarRegistro", JSbtnConfigurar, True)
            End If
        Else
            Dim JSbtnConfigurar As String = HelperWeb.jsMensajeAlert("FALTA SELECCIONAR UNA TABLA DE LA APLICACION...")
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "FaltaSeleccionarRegistro", JSbtnConfigurar, True)
        End If
    End Sub

    Protected Sub gridv_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gridv.PageIndexChanging
        Me.hGrillaIndicePagina.Value = e.NewPageIndex.ToString()
        Me.LlenarGrilla()
    End Sub


    Protected Sub gridv_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gridv.RowDataBound
        If (e.Row.RowType = DataControlRowType.DataRow) Then
            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            'Dim bhk As New System.Web.UI.WebControls.LinkButton
            'bhk = CType(e.Row.FindControl(ControlLinkBoton), LinkButton)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gridv, e)
            Dim tablc_iCodigo As String = Convert.ToString(dr(Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString()))
            Dim Cadena As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigo.ID, tablc_iCodigo.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, Cadena)
        End If

    End Sub

    Protected Sub gridv_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gridv.Sorting
        Me.hGrillaColumnaOrdenamiento.Value = HelperWeb.GenerarExpresionOrdenamiento(e.SortExpression, False)
        Me.LlenarGrilla()
    End Sub

    Protected Sub ddlbTipoTabla_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlbTablas.SelectedIndexChanged
        Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
    End Sub


    Protected Sub btnModificar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnModificar.Click
        If (Me.ddlbTablas.SelectedValue).Length > 0 Then
            If Me.hCodigo.Value.Length > 0 Then
                Dim varIdTablaCodigo As String = Me.ddlbTablas.SelectedValue.ToString()
                Dim Url As String = UrlDetalle + ConstantesWeb.KEYMODOPAGINA + ConstantesWeb.SignoIGUAL + ConstantesWeb.ModoPagina.Modificar.ToString() & _
                     ConstantesWeb.SignoAMPERSON + Enumeradores.colTabla_Tablas.tablc_iIdTablaCodigo.ToString() + ConstantesWeb.SignoIGUAL + varIdTablaCodigo.ToString() & _
                    ConstantesWeb.SignoAMPERSON + Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
                HistorialWeb.HistorialWebIrPaginaSiguiente(Me, Me.ddlbTablas, Me.txtDescripcion, hGrillaIndicePagina, hGrillaColumnaOrdenamiento)
                EncriptarQueryWeb.RedireccionarPaginaDES(Me, Url)
                'EncriptarQuery.RedireccionarPaginaDES(Me, Url)
            Else
                Dim JSbtnConfigurar As String = HelperWeb.jsMensajeAlert("FALTA SELECCIONAR UN REGISTRO...")
                NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "FaltaSeleccionarRegistro", JSbtnConfigurar, True)
            End If
        Else
            Dim JSbtnConfigurar As String = HelperWeb.jsMensajeAlert("FALTA SELECCIONAR UNA TABLA DE LA APLICACION...")
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "FaltaSeleccionarRegistro", JSbtnConfigurar, True)
        End If
    End Sub

#End Region

End Class
