Imports System
Imports System.Security.Cryptography
Imports System.Text.Encoding
Imports System.Web


Namespace EFP.Seguridad.Cryptografia

    Public NotInheritable Class StringEncriptacion
        Public Sub New()

        End Sub

#Region "FuncionesEncriptacion"

        Private Shared Function Decrypt(ByVal encryptedText As String, ByVal password As String) As String

            ' Create the 3DES provider object
            Dim tdes As New TripleDESCryptoServiceProvider

            ' Convert the Base-64 string to a byte array
            Dim data() As Byte = System.Convert.FromBase64String(encryptedText)  'UTF8.GetBytes(encryptedText)
            'Dim data() As Byte = UTF8.GetBytes(encryptedText)

            ' Derive the key from the password
            Dim iv() As Byte = {0, 0, 0, 0, 0, 0, 0, 0}
            Dim keyb() As Byte = (New PasswordDeriveBytes(password, iv).CryptDeriveKey("TripleDES", "MD5", tdes.KeySize, iv))

            ' Create a decryptor object
            Dim transform As ICryptoTransform = tdes.CreateDecryptor(keyb, iv)

            ' Decrypt the data and convert it to a string
            'Return UTF8.GetString(transform.TransformFinalBlock(data, 0, data.Length))
            Return UTF8.GetString(transform.TransformFinalBlock(data, 0, data.Length))

        End Function

        ''' -----------------------------------------------------------------------------
        ''' <summary>
        ''' Encrypts a string using 3DES and a key derived from password using MD5.
        ''' </summary>
        ''' -----------------------------------------------------------------------------
        Private Shared Function Encrypt(ByVal text As String, ByVal password As String) As String

            ' Create the 3DES provider object
            Dim tdes As New TripleDESCryptoServiceProvider

            ' Convert the string to a byte array
            Dim data() As Byte = UTF8.GetBytes(text)

            ' Derive the key from the password
            Dim iv() As Byte = {0, 0, 0, 0, 0, 0, 0, 0}
            Dim keyb() As Byte = (New PasswordDeriveBytes(password, iv).CryptDeriveKey("TripleDES", "MD5", tdes.KeySize, iv))

            ' Create an encryptor object
            Dim transform As ICryptoTransform = tdes.CreateEncryptor(keyb, iv)

            ' Encrypt the string and convert the result to Base64 
            Return System.Web.HttpUtility.UrlEncode(System.Convert.ToBase64String(transform.TransformFinalBlock(data, 0, data.Length)))

        End Function

#End Region


        Protected Friend Const SignoIgual As String = "="
        Protected Friend Const SignoInterrogacionCerrar As String = "?"

        Protected Friend Const KeyQClaveEncriptacionQueryString As String = "ClaveEncriptacionQueryString"
        Protected Friend Const KeyQNombreParametroQueryStringEncriptado As String = "NombreParametroQueryStringEncriptado"
        Protected Friend Const KeyQUrlQueryStringErrorViolacionEncryptacion As String = "UrlQueryStringErrorViolacionEncryptacion"

        Private Shared Function TraerValorWebConfig(ByVal KeyConfi As String) As String
            Dim ConfigValue As New System.Collections.Specialized.NameValueCollection
            ConfigValue = System.Configuration.ConfigurationManager.AppSettings
            Dim retornar As String = ""
            If Not (ConfigValue Is Nothing) Then
                retornar = ConfigValue(KeyConfi)
            End If

            Return retornar

        End Function

        Protected Friend Shared Function SEGPassword() As String
            Try
                Dim retornar As String
                retornar = TraerValorWebConfig(KeyQClaveEncriptacionQueryString)
                Return retornar
            Catch ex As Exception
                Dim mensaje As String = ex.Message
                Return "EFP"
            End Try

        End Function

        Protected Friend Shared Function SEGNombreQuery() As String
            Try
                Dim retornar As String
                retornar = TraerValorWebConfig(KeyQNombreParametroQueryStringEncriptado)
                Return retornar
            Catch ex As Exception
                Dim mensaje As String = ex.Message
                Return "EFP"
            End Try
        End Function

        Protected Friend Shared Function SEGUrlPaginaError() As String
            Try
                Dim retornar As String
                retornar = TraerValorWebConfig(KeyQUrlQueryStringErrorViolacionEncryptacion)
                Return retornar
            Catch ex As Exception
                Dim mensaje As String = ex.Message
                Return "EFP"
            End Try
        End Function

        Private Shared Sub DesdoblarQueryString(ByVal QueryString As String, ByRef UrlPage As String, ByRef QueryParametros As String)
            Dim ParaPosi As Integer = QueryString.IndexOf(SignoInterrogacionCerrar)
            If ParaPosi <> -1 Then
                UrlPage = QueryString.Substring(0, ParaPosi)
                QueryParametros = QueryString.Substring(ParaPosi + 1)
            Else
                UrlPage = QueryString
                QueryParametros = ""
            End If
        End Sub

        Private Shared Function EncriptarQuery(ByVal QueryString As String) As String
            Dim QueryEncriptado As String = Encrypt(QueryString.Replace("&amp;", "&"), SEGPassword())
            Return QueryEncriptado
        End Function

        Protected Friend Shared Function DesEncriptar(ByVal QueryEncriptado As String) As String
            Dim QueryDesEncriptado As String = Decrypt(QueryEncriptado, SEGPassword())
            Return QueryDesEncriptado
        End Function

        Protected Shared Function DesEncriptarQuery(ByVal QueryEncriptado As String) As String
            QueryEncriptado = System.Web.HttpUtility.UrlDecode(QueryEncriptado)
            Dim QueryDesEncriptado As String = DesEncriptar(QueryEncriptado)
            Return QueryDesEncriptado
        End Function

        Private Shared Function AdicionarSEGNombreQuery(ByVal QueryStringEncriptado As String) As String
            Return SEGNombreQuery() + SignoIgual + QueryStringEncriptado
        End Function


        Public Shared Function EncriptarQueryString(ByVal QueryString As String) As String
            Dim UrlPage As String = ""
            Dim QueryParametros As String = ""
            Dim QueryEncriptado As String = ""
            DesdoblarQueryString(QueryString, UrlPage, QueryParametros)
            If QueryParametros <> "" Then
                QueryEncriptado = EncriptarQuery(QueryParametros)
                QueryEncriptado = SignoInterrogacionCerrar + AdicionarSEGNombreQuery(QueryEncriptado)
            End If

            Dim NuevoQuery As String = UrlPage + QueryEncriptado

            Return NuevoQuery

        End Function

        Public Shared Function EncriptarQueryString(ByVal oPage As System.Web.UI.Page) As String
            Dim QueryString As String = oPage.Request.Url.AbsoluteUri
            Return EncriptarQueryString(QueryString)
        End Function

        Public Shared Function EncriptarQueryParametros(ByVal QueryParametros As String) As String
            Dim ParaPosi As Integer = QueryParametros.IndexOf(SignoInterrogacionCerrar)
            Dim strParametros As String = QueryParametros
            Dim StrSignoInterrogacionCerrar As String = ""
            If ParaPosi <> -1 Then
                strParametros = QueryParametros.Substring(ParaPosi + 1)
                StrSignoInterrogacionCerrar = SignoInterrogacionCerrar
            End If

            If strParametros <> "" Then
                strParametros = EncriptarQuery(strParametros)
                strParametros = StrSignoInterrogacionCerrar + AdicionarSEGNombreQuery(strParametros)
            End If

            Return strParametros

        End Function

        Public Shared Function DesEncriptarParametros(ByVal QueryEncriptadoParametros As String) As String
            Dim QueryDesEncriptado As String = ""

            If QueryEncriptadoParametros <> "" Then
                QueryEncriptadoParametros = QueryEncriptadoParametros.Replace(SignoInterrogacionCerrar, "")
                QueryEncriptadoParametros = QueryEncriptadoParametros.Replace(SEGNombreQuery() + SignoIgual, "")
                If QueryEncriptadoParametros <> "" Then
                    QueryDesEncriptado = DesEncriptarQuery(QueryEncriptadoParametros)
                End If
            End If

            Return QueryDesEncriptado

        End Function

        Public Shared Function DesEncriptarParametros(ByVal oPage As System.Web.UI.Page) As String
            Dim QueryString As String = oPage.Request.Url.Query
            Return DesEncriptarQueryString(QueryString)
        End Function

        Public Shared Function DesEncriptarQueryString(ByVal QueryStringEncriptado As String) As String
            Dim UrlPage As String = ""
            Dim QueryParametros As String = ""
            Dim QueryDesEncriptado As String = ""
            DesdoblarQueryString(QueryStringEncriptado, UrlPage, QueryParametros)
            If QueryParametros <> "" Then
                Dim CadenaSubsTraer As String = SEGNombreQuery() + SignoIgual
                Dim ParaPosi As Integer = QueryParametros.IndexOf(CadenaSubsTraer)
                If ParaPosi <> -1 Then
                    QueryParametros = QueryParametros.Replace(CadenaSubsTraer, "")
                    QueryDesEncriptado = SignoInterrogacionCerrar + DesEncriptarQuery(QueryParametros)
                End If
            End If

            Return (UrlPage + QueryDesEncriptado)

        End Function

        Public Shared Function DesEncriptarQueryString(ByVal oPage As System.Web.UI.Page) As String
            Dim QueryString As String = oPage.Request.Url.AbsoluteUri
            Return DesEncriptarQueryString(QueryString)
        End Function


    End Class

End Namespace


