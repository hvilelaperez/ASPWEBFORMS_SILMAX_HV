
Imports System.Data
'Imports WebReference.XMLSevicioAcceso
Imports localhost.XMLSevicioAcceso
Imports System.Configuration
Imports SILMAX.Common

Partial Class UserControls_ucCabecera
    Inherits System.Web.UI.UserControl

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            'Dim dt As DataTable
            'Dim ws As New WebReference.XMLSevicioAcceso

            'Dim vCodigoSistema As String = ConfigurationManager.AppSettings("CodigoSistemaWeb")
            'Dim iUsuarioLogueado As Integer = 0
            'iUsuarioLogueado = 28
            'dt = ws.ListaOpcionesPerfilUsuarioSistemaDataSet(vCodigoSistema, iUsuarioLogueado).Tables(0)
            'Me.ConstruirMenu(dt)
            Me.CargarMenu()
        End If
    End Sub


    Protected dtOpcion As DataTable = Nothing

    Private Sub CargarMenu()
        'Me.Menu1.Orientation = Orientation.Horizontal
        Me.skmMenu1.Layout = skmMenu.MenuLayout.Horizontal
        'Dim IdUsuario As Integer = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings("IdUsuarioPruebaDesarrollo")) 'HelperWeb.CuIdUsuarioInicioSession()  
        Dim IdUsuario As Integer = HelperWeb.CuIdUsuarioInicioSession() ''Id del Usuario.

        'Dim varCodigoSistema As String = System.Configuration.ConfigurationManager.AppSettings("CodigoSistemaWeb")

        Dim ws As New xmlSeguridadIntegral
        dtOpcion = ws.ListarOpcionesUsuarioPerfiles(IdUsuario)
        If Not (dtOpcion Is Nothing) Then
            'Dim ItemMenu As MenuItem = Nothing
            Dim ItemMenu As skmMenu.MenuItem = Nothing
            Dim dt As DataTable = Helper.ConvertToDataTable(Me.RetornarMenuDataView(0))
            For Each dr As DataRow In dt.Rows
                Dim sEtiqueta As String = Convert.ToString(dr("opcic_vEtiqueta"))
                ItemMenu = New skmMenu.MenuItem(sEtiqueta)
                'Me.Menu1.Items.Add(ItemMenu)
                ItemMenu.HorizontalAlign = HorizontalAlign.Justify
                Me.skmMenu1.Items.Add(ItemMenu)
                Dim IdPadre As Integer = Convert.ToInt32(dr("opcic_iIdOpcion"))
                Me.CargarMenuItem(IdPadre, ItemMenu)
            Next

        End If

    End Sub

    Private Sub CargarMenuItem(ByVal IdPadre As Integer, ByVal subMenu As skmMenu.MenuItem)
        'ByVal varCodigoSistema As Integer,
        Dim dt As DataTable = Nothing
        Dim dw As DataView = Me.RetornarMenuDataView(IdPadre)
        dt = SILMAX.Common.Helper.ConvertToDataTable(dw)
        'Helper.CartePrincipalSistemaCamaraWeb
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            'Dim SubMenuItem As MenuItem
            Dim SubMenuItem As skmMenu.MenuItem
            For Each dr As DataRow In dt.Rows
                Dim sEtiqueta As String = Convert.ToString(dr("opcic_vEtiqueta"))
                Dim sUrl As String = Convert.ToString(dr("opcic_vRuta_url_pagina"))
                If sUrl.Trim().Length > 0 Then
                    sUrl = Me.Page.Request.ApplicationPath + sUrl
                    'sUrl = sUrl
                    'Dim IndexSigno As Integer = sUrl.Value.IndexOf(Utilitario.Constantes.SIGNOINTERROGACION)
                    'Dim sPagInicioMenu As String = Helper.PaginaWebIniciadoPorMenuUsuario()
                    'Dim UrlParte1 As String = ""
                    'Dim UrlParte2 As String = ""
                    'Dim Url As String = ""
                    'If (IndexSigno > -1) Then
                    '    UrlParte1 = sUrl.Value.Substring(0, IndexSigno)
                    '    UrlParte2 = sUrl.Value.Substring(IndexSigno + 1)
                    '    Url = UrlParte1 + Utilitario.Constantes.SIGNOINTERROGACION + sPagInicioMenu
                    '    If Not NullableString.Parse(UrlParte2).IsNull Then
                    '        Url += Utilitario.Constantes.SIGNOAMPERSON + UrlParte2
                    '    End If
                    'Else
                    '    Url = sUrl.Value + Utilitario.Constantes.SIGNOINTERROGACION + sPagInicioMenu
                    'End If
                    'Url = EncriptarQuery.EncriptarQueryString(Url)
                    SubMenuItem = New skmMenu.MenuItem(sEtiqueta, sUrl)
                Else
                    SubMenuItem = New skmMenu.MenuItem(sEtiqueta)
                End If

                subMenu.SubItems.Add(SubMenuItem)
                'subMenu.ChildItems.Add(SubMenuItem)
                Dim _IdPadre As Integer = Convert.ToInt32(dr("opcic_iIdOpcion"))
                Me.CargarMenuItem(_IdPadre, SubMenuItem)
            Next
        End If
    End Sub

    Private Function RetornarMenuDataView(ByVal IdModulo As Integer, ByVal IdPadre As Integer) As DataView
        Dim dt As DataTable = dtOpcion
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            Dim CadenaFiltro As String = "modc_iIdModulo=" + IdModulo.ToString() + " and opcic_iId_Opcion_Padre=" + IdPadre.ToString()
            Dim CadenaOrdenamiento As String = "opcic_iNum_orden ASC"
            dw.RowFilter = CadenaFiltro
            dw.Sort = CadenaOrdenamiento
            Return dw
        Else
            Return Nothing
        End If
    End Function

    Private Function RetornarMenuDataView(ByVal IdPadre As Integer) As DataView
        Dim dt As DataTable = dtOpcion
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            Dim dw As DataView = dt.DefaultView
            Dim CadenaFiltro As String = "opcic_iId_Opcion_Padre=" + IdPadre.ToString()
            Dim CadenaOrdenamiento As String = "opcic_iNum_orden ASC"
            dw.RowFilter = CadenaFiltro
            dw.Sort = CadenaOrdenamiento
            Return dw
        Else
            Return Nothing
        End If
    End Function

    'Public Sub ConstruirMenu(ByVal dt As DataTable)
    '    Dim DtModuloPadres As DataTable
    '    Try
    '        DtModuloPadres = dt
    '        If DtModuloPadres.Rows.Count > 1 Then
    '            Dim urlPadre As String = String.Empty
    '            Dim submenuA As MenuItem = Nothing
    '            Dim dvModulos As New DataView(DtModuloPadres)
    '            dvModulos.Sort = "opcic_iIdOpcion ASC"
    '            For intRowIndex As Int32 = 0 To dvModulos.Count - 1 'LEVEL 1
    '                If dvModulos.Item(intRowIndex)("opcic_iId_Opcion_Padre") = 0 Then
    '                    urlPadre = String.Empty
    '                    If Convert.ToString(dvModulos.Item(intRowIndex)("opcic_vRuta_url_pagina").ToString <> String.Empty) Then
    '                        urlPadre = Request.ApplicationPath & Convert.ToString(dvModulos.Item(intRowIndex)("opcic_vRuta_url_pagina"))
    '                    End If
    '                    submenuA = New MenuItem(Convert.ToString(dvModulos.Item(intRowIndex)("opcic_vEtiqueta")))
    '                    Dim dvItem As New DataView(dvModulos.Table)
    '                    dvItem.RowFilter = "opcic_iId_Opcion_Padre='" + Convert.ToString(dvModulos.Item(intRowIndex)("opcic_iIdOpcion")) + "'"
    '                    dvItem.Sort = "opcic_iId_Opcion_Padre ASC"
    '                    For intRowIndexItem As Int32 = 0 To dvItem.Count - 1  'LEVEL 2
    '                        Dim submenuB As New MenuItem(Convert.ToString(dvItem(intRowIndexItem)("opcic_vEtiqueta")), Request.ApplicationPath & Convert.ToString(dvItem(intRowIndexItem)("opcic_vRuta_url_pagina")), "", Request.ApplicationPath & Convert.ToString(dvItem(intRowIndexItem)("opcic_vRuta_url_pagina")))
    '                        submenuA.ChildItems.Add(submenuB)
    '                    Next
    '                    Menu1.Items.Add(submenuA)
    '                End If
    '            Next
    '        End If
    '    Catch ex As Exception
    '        Response.Write(ex.Message)
    '    End Try
    'End Sub

    Protected Sub ibtnPaginaAnterior_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ibtnPaginaAnterior.Click
        HistorialWeb.HistorialWebIrPaginaAnterior(Me.Page)
    End Sub

    Public Sub RegistrarBotonAtrasAsigcAjax(ByVal oScriptManager As System.Web.UI.ScriptManager)
        NetAjax.RegistroControlPostBackControlAsync(oScriptManager, Me.ibtnPaginaAnterior)
        'NetAjax.RegistroControlPostBackControlAsync(oScriptManager, Me.Menu1)
    End Sub
    
    'Protected Sub Menu1_MenuItemClick(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.MenuEventArgs)
    '    Dim url As String = e.Item.Value
    '    If (e.Item.Value.Length > 0) Then
    '        Me.Page.Response.Redirect(url)
    '    End If
    'End Sub

    Protected Sub btnCerrarSession_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkbtnCerrarSession.Click
        System.Web.HttpContext.Current.Session.RemoveAll()
        System.Web.Security.FormsAuthentication.SignOut()
        Me.Page.Response.Redirect("~/frmlogin.aspx")
    End Sub
End Class
