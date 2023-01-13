#Region "Imports"

Imports System.Collections.Specialized
Imports System.Configuration.ConfigurationSettings
Imports System.Diagnostics
Imports System.IO
Imports System.Reflection
Imports System.Security.Cryptography
Imports System.Security.Permissions
Imports System.Text.RegularExpressions
Imports System.Text.Encoding
Imports System.Web
Imports System.Web.HttpUtility

Imports EFP.Seguridad.Cryptografia

#End Region

Public Class WebPageBaseEncriptarUrl
    Inherits System.Web.UI.Page

    Private Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        OnPreRequestHandlerExecute(Me.Context.ApplicationInstance, e)
    End Sub

    <ReflectionPermission(SecurityAction.Assert, Flags:=ReflectionPermissionFlag.AllFlags)> _
    Private Sub OnPreRequestHandlerExecute(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim app As HttpApplication = CType(sender, HttpApplication)
        'Dim app As System.Web.UI.Page = Me.Page
        Dim queryCollection As NameValueCollection = app.Request.QueryString
        Dim isReadOnly As PropertyInfo = queryCollection.GetType.GetProperty("IsReadOnly", BindingFlags.Instance Or BindingFlags.NonPublic)
        '************************************
        Dim tempContador As Integer = queryCollection.Count
        '************************************
        isReadOnly.SetValue(queryCollection, False, Nothing)

        Dim encQuery As String = queryCollection.Item(StringEncriptacion.SEGNombreQuery())
        If (Not encQuery Is Nothing) Then
            Try
                Dim query As String = StringEncriptacion.DesEncriptar(encQuery)
                Dim fillFromString As MethodInfo
                fillFromString = queryCollection.GetType().GetMethod("FillFromString", BindingFlags.Instance Or BindingFlags.NonPublic, Nothing, New System.Type() {GetType(String), GetType(Boolean), GetType(System.Text.Encoding)}, Nothing)
                fillFromString.Invoke(queryCollection, New Object() {query, False, System.Text.Encoding.UTF8})
                queryCollection.Remove(StringEncriptacion.SEGNombreQuery())

            Catch ex As System.Exception
                Dim strUrlError As String = app.Request.ApplicationPath + "/" + StringEncriptacion.EncriptarQueryString(StringEncriptacion.SEGUrlPaginaError())
                app.Response.Redirect(strUrlError)

            End Try
        End If
        isReadOnly.SetValue(queryCollection, True, Nothing)
    End Sub



    Private Sub OnPostRequestHandlerExecute(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim app As HttpApplication = CType(sender, HttpApplication)
        'Dim app As System.Web.UI.Page = Me.Page
        If app.Response.ContentType.ToLower = "text/html" And Not app.Request.Path.ToLower.EndsWith(".asmx") Then
            app.Response.Filter = New QueryStringEncryptionResponseFilter(app.Response.Filter)
        End If
    End Sub

    Protected Shared ReadOnly Property QueryStringName() As String
        Get
            Return StringEncriptacion.SEGNombreQuery()
        End Get

    End Property


    Private Class QueryStringEncryptionResponseFilter
        Inherits Stream

#Region " Stream Members "
        Public Overrides ReadOnly Property CanRead() As Boolean
            Get
                Return _stream.CanRead
            End Get
        End Property

        Public Overrides ReadOnly Property CanSeek() As Boolean
            Get
                Return _stream.CanSeek
            End Get
        End Property

        Public Overrides ReadOnly Property CanWrite() As Boolean
            Get
                Return _stream.CanWrite
            End Get
        End Property

        Public Overrides ReadOnly Property Length() As Long
            Get
                Return _stream.Length
            End Get
        End Property

        Public Overrides Property Position() As Long
            Get
                Return _stream.Position
            End Get
            Set(ByVal value As Long)
                _stream.Position = value
            End Set
        End Property

        Public Overrides Function Read(ByVal buffer() As Byte, ByVal offset As Integer, ByVal count As Integer) As Integer
            Return _stream.Read(buffer, offset, count)
        End Function

        Public Overrides Function Seek(ByVal offset As Long, ByVal origin As System.IO.SeekOrigin) As Long
            Return _stream.Seek(offset, origin)
        End Function

        Public Overrides Sub Flush()
            _stream.Flush()
        End Sub

        Public Overrides Sub SetLength(ByVal value As Long)
            _stream.SetLength(value)
        End Sub

#End Region

        Private Shared _regexUrl As New Regex("(action|href|src)=[""']?([^""'>]*)", RegexOptions.Singleline Or RegexOptions.IgnoreCase Or RegexOptions.Compiled)
        Private _qsName As String
        Private _stream As Stream

        Public Sub New(ByVal baseStream As System.IO.Stream)
            _stream = baseStream
            _qsName = WebPageBaseEncriptarUrl.QueryStringName
        End Sub

        Private Function QueryStringMatchEvaluator(ByVal match As System.Text.RegularExpressions.Match) As String
            Try
                ' Get the url
                Dim url As String = match.Groups(2).Value
                ' Get the position of the ? sign
                Dim paramPos As Integer = url.IndexOf("?"c)

                ' Has parameters?
                If paramPos <> -1 Then

                    ' Get the parameters
                    Dim params As String = url.Substring(paramPos + 1)

                    ' Check if the parameters don't start with 
                    ' the encrypter parameter name
                    If params.Length > 0 AndAlso Not params.StartsWith(_qsName) Then

                        ' Check if there's an &amp; in the string
                        Dim QueryEncrip As String = StringEncriptacion.EncriptarQueryParametros(params)

                        If params.IndexOf("&amp") <> -1 Then

                            ' Replace the parameters in the match and return it
                            Return match.Value.Replace(params, QueryEncrip.Replace("?", ""))

                        Else

                            ' Replace the parameters in the match and return it
                            Return match.Value.Replace(params, QueryEncrip.Replace("?", ""))

                        End If
                    End If
                End If

                ' The URL didn't have parameters so 
                ' return the match without changes
                Return match.Value

            Catch

                ' If there was an error return the
                ' match unchanged
                Return match.Value

            End Try

        End Function

        Public Overrides Sub Write(ByVal buffer() As Byte, ByVal offset As Integer, ByVal count As Integer)
            ' Get the HTML from the buffer
            Dim html As String = UTF8.GetString(buffer, offset, count)

            ' Usa la expresion regular hasta reemplazar la URL
            ' por el Query String Encryptado
            html = _regexUrl.Replace(html, AddressOf QueryStringMatchEvaluator)

            ' Write the new response to the base stream
            Dim buffer2() As Byte = UTF8.GetBytes(html)
            _stream.Write(buffer2, 0, buffer2.Length)
        End Sub

    End Class

  
  
  
End Class
