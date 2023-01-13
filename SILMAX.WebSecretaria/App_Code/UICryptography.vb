Imports Microsoft.VisualBasic
Imports System.IO
Imports System.Web.UI
Imports System.Security.Cryptography


Public Class UICryptography
    Private Const gs_CLAVE_ENCRYPT As String = "$PdT2008TdP$"

#Region "Enumeraciones"
    Public Enum eSymmProv As Short
        DES = 1
        RC2 = 2
        Rijndael = 3
        TripleDES = 4
    End Enum
#End Region

#Region "Variables"
    Private oCryptoService As SymmetricAlgorithm
#End Region

#Region "Constructores"
    '// Constructor for using an instrinsic .Net SymmetricAlgorithm class
    Public Sub New(ByVal AlgorithmSelected As eSymmProv)
        Select Case AlgorithmSelected
            Case eSymmProv.DES
                oCryptoService = New DESCryptoServiceProvider
            Case eSymmProv.RC2
                oCryptoService = New RC2CryptoServiceProvider
            Case eSymmProv.Rijndael
                oCryptoService = New RijndaelManaged
            Case eSymmProv.TripleDES
                oCryptoService = New TripleDESCryptoServiceProvider
        End Select
    End Sub

    '// Construct for using a customized SymmetricAlgorithm class
    Public Sub New(ByVal ServiceProvider As SymmetricAlgorithm)
        oCryptoService = ServiceProvider
    End Sub

#End Region

#Region "Metodos"

    Public Function EncriptarCadena(ByVal pisCadena As String) As String
        Dim oCrypto As New UICryptography(UICryptography.eSymmProv.TripleDES)

        Return oCrypto.Encrypting(pisCadena, gs_CLAVE_ENCRYPT)
    End Function

    Private Function GetLegalKey(ByVal strKey As String) As Byte()
        oCryptoService.GenerateKey()
        Dim sTemp As String = strKey
        Dim bytTemp() As Byte = oCryptoService.Key
        Dim keyLength As Int32 = bytTemp.Length
        If sTemp.Length > keyLength Then
            sTemp = sTemp.Substring(0, keyLength)
        ElseIf sTemp.Length < keyLength Then
            sTemp = sTemp.PadRight(keyLength, Chr(32))
        End If
        GetLegalKey = ASCIIEncoding.ASCII.GetBytes(sTemp)
    End Function

    Private Function GetLegalIV(ByVal strKey As String) As Byte()
        oCryptoService.GenerateIV()
        Dim sTemp As String = strKey
        Dim bytTemp() As Byte = oCryptoService.IV
        Dim IVLength As Int32 = bytTemp.Length
        If sTemp.Length > IVLength Then
            sTemp = sTemp.Substring(0, IVLength)
        ElseIf sTemp.Length < IVLength Then
            sTemp = sTemp.PadRight(IVLength, Chr(32))
        End If
        GetLegalIV = ASCIIEncoding.ASCII.GetBytes(sTemp)
    End Function

    Public Function Encrypting(ByVal source As String, ByVal strKey As String) As String
        Dim bytIn As Byte() = UTF8Encoding.UTF8.GetBytes(source)
        '// create a MemoryStream so that the process can be without I/O files
        Dim ms As System.IO.MemoryStream = New System.IO.MemoryStream
        '// set the private key
        oCryptoService.Key = GetLegalKey(strKey)
        oCryptoService.IV = GetLegalIV(strKey)
        '// create an Encryptor from the Provider Service instance
        Dim encrypto As ICryptoTransform = oCryptoService.CreateEncryptor
        '// create a Crypto Stream that transforms a stream using the encryption
        Dim cs As CryptoStream = New CryptoStream(ms, encrypto, CryptoStreamMode.Write)
        '// write out encrypted content into MemoryStream
        cs.Write(bytIn, 0, bytIn.Length)
        cs.FlushFinalBlock()
        ms.Close()
        '// get the ouput and trim the '\0' bytes
        Dim bytOut As Byte() = ms.ToArray
        '// convert into Base64 so that result can be used in xml
        Return System.Convert.ToBase64String(bytOut)
    End Function

    Public Function Desencrypting(ByVal source As String, ByVal strKey As String) As String
        '// convert from Base64 to binary
        Dim bytIn As Byte() = System.Convert.FromBase64String(source)
        '// create a MemoryStream with the input
        Dim ms As MemoryStream = New MemoryStream(bytIn, 0, bytIn.Length)
        '// set the private key
        oCryptoService.Key = GetLegalKey(strKey)
        oCryptoService.IV = GetLegalIV(strKey)
        '// create a Decryptor from the Provider Service instance
        Dim encrypto As ICryptoTransform = oCryptoService.CreateDecryptor()
        '// create a Crypto Stream that transforms a stream using the decryption
        Dim cs As CryptoStream = New CryptoStream(ms, encrypto, CryptoStreamMode.Read)
        '// read out the result from the Crypto Stream
        Dim sr As StreamReader = New StreamReader(cs)
        Return sr.ReadToEnd
    End Function
#End Region


End Class
