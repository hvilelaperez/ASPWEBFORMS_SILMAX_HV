
Public Class WebPaginaBase
    Inherits WebPageBaseEncriptarUrl


#Region "Definicion de Constantes y Variables"

#Region "Contantes"
    'SILMAX_6787_
    Private Const ConstKeyCodigoUsuario As String = "SILMAX_137HttpSessionUserCodigoUsuarioXyzW"
    Private Const ConstKeyLoginUsuario As String = "SILMAX_137HttpSessionUserLoginUsuarioXyzW"
    Private Const ConstKeyNombreCompleto As String = "SILMAX_137HttpSessionUserNombreCompletoUsuarioXyzW"

#End Region

#End Region

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If (PAG_IdUsuario_InicioSesion <= 0) Then
            ClearSession()
            System.Web.Security.FormsAuthentication.SignOut()  'Matamos la Utentificacion
            Me.Page.Response.Redirect("~/default.aspx")
            'Else
            '    If Not Me.Page.IsPostBack Then
            '        Dim oPage As Page = Me.Page
            '        Dim strNombrePagina As String = oPage.AppRelativeVirtualPath.Replace(oPage.AppRelativeTemplateSourceDirectory, "")
            '        Dim oSG As New xmlSeguridadIntegral()
            '        Dim retorno As Integer = oSG.ValidarOpcionFormularioPorUsuarioPor(Me.PAG_IdUsuario_InicioSesion(), strNombrePagina)
            '        If retorno <= 0 Then
            '            Me.Page.Response.Redirect("~/frmPaginaAccesoNoValida.aspx")
            '        End If
            '    End If
        End If
    End Sub

    Public ReadOnly Property PAG_IdUsuario_InicioSesion() As Integer
        Get
            Return Me.IdUsuario_InicioSesion()
        End Get
    End Property

    Private Shared Sub ClearSession()
        System.Web.HttpContext.Current.Session.Remove(ConstKeyCodigoUsuario)
        System.Web.HttpContext.Current.Session.Remove(ConstKeyLoginUsuario)
        System.Web.HttpContext.Current.Session.Remove(ConstKeyNombreCompleto)

        System.Web.HttpContext.Current.Session(ConstKeyCodigoUsuario) = Nothing
        System.Web.HttpContext.Current.Session(ConstKeyLoginUsuario) = Nothing
        System.Web.HttpContext.Current.Session(ConstKeyNombreCompleto) = Nothing

    End Sub

    Public Shared Sub AsignarVarolesSesionUsuario(ByVal IdUsuario As Integer, ByVal LoginUsuario As String, ByVal NombreUsuario As String)
        ClearSession()
        System.Web.HttpContext.Current.Session(ConstKeyCodigoUsuario) = IdUsuario
        System.Web.HttpContext.Current.Session(ConstKeyLoginUsuario) = LoginUsuario
        System.Web.HttpContext.Current.Session(ConstKeyNombreCompleto) = NombreUsuario
    End Sub

    Private Function ValidarVariableSession(ByVal KeyValiable As String) As Boolean
        If Not (System.Web.HttpContext.Current.Session(KeyValiable) Is Nothing) Then
            Return True
        End If

        Return False

    End Function

    Private ReadOnly Property IdUsuario_InicioSesion() As Integer
        Get
            If (ValidarVariableSession(ConstKeyCodigoUsuario) = True) Then
                Return Convert.ToInt32(System.Web.HttpContext.Current.Session(ConstKeyCodigoUsuario))
            Else
                Return 0
            End If

        End Get
    End Property

    Public ReadOnly Property LoginUsuario() As String
        Get
            If (ValidarVariableSession(ConstKeyLoginUsuario) = True) Then
                Return Convert.ToString(System.Web.HttpContext.Current.Session(ConstKeyLoginUsuario))
            End If
            Return Nothing
        End Get

    End Property

    Public ReadOnly Property NombreCompleto() As String
        Get
            If (ValidarVariableSession(ConstKeyNombreCompleto) = True) Then
                Return Convert.ToString(System.Web.HttpContext.Current.Session(ConstKeyNombreCompleto))
            End If
            Return Nothing
        End Get

    End Property

End Class
