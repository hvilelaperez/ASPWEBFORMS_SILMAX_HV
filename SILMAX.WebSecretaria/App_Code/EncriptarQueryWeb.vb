Imports Microsoft.VisualBasic

Imports EFP.Seguridad.Cryptografia

Public NotInheritable Class EncriptarQueryWeb

#Region "Desencriptar"

    Public Shared Function DesEncriptarQueryString(ByVal oPage As System.Web.UI.Page) As String
        Return StringEncriptacion.DesEncriptarQueryString(oPage)

    End Function

    Public Shared Function DesEncriptarQueryString(ByVal QueryStringEncriptado As String) As String
        Return StringEncriptacion.DesEncriptarQueryString(QueryStringEncriptado)

    End Function

    Public Shared Function DesEncriptarParametros(ByVal oPage As System.Web.UI.Page) As String
        Return StringEncriptacion.DesEncriptarParametros(oPage)

    End Function

    Public Shared Function DesEncriptarParametros(ByVal QueryEncriptadoParametros As String) As String
        Return StringEncriptacion.DesEncriptarParametros(QueryEncriptadoParametros)

    End Function

#End Region

#Region "Encriptar"

    Public Shared Function EncriptarQueryParametros(ByVal QueryParametros As String) As String
        Return StringEncriptacion.EncriptarQueryParametros(QueryParametros)
    End Function

    Public Shared Function EncriptarQueryString(ByVal oPage As System.Web.UI.Page) As String
        Return StringEncriptacion.EncriptarQueryString(oPage)
    End Function

    Public Shared Function EncriptarQueryString(ByVal QueryString As String) As String
        Return StringEncriptacion.EncriptarQueryString(QueryString)
    End Function

    Public Shared Sub RedireccionarPaginaDES(ByVal oPage As System.Web.UI.Page, ByVal QueryStringNoEncriptado As String)
        Dim Query As String = StringEncriptacion.EncriptarQueryString(QueryStringNoEncriptado)
        oPage.Response.Redirect(Query)
    End Sub

    Public Shared Sub RedireccionarPaginaENC(ByVal oPage As System.Web.UI.Page, ByVal QueryStringEncriptado As String)
        oPage.Response.Redirect(QueryStringEncriptado)
    End Sub

#End Region

End Class
