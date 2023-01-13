Imports System

Namespace EFP.Web.SecurityQueryString

    <Serializable()> _
    Public Class QueryStringEncriptacionException
        Inherits System.Exception

        Private Const _defaultMessage As String = "No se puede desifrar el QueryString"

        Public Sub New()
            Me.New(_defaultMessage)
        End Sub

        Public Sub New(ByVal message As String)
            MyBase.New(message)
        End Sub

        Public Sub New(ByVal message As String, ByVal innerException As Exception)
            MyBase.New(message, innerException)
        End Sub

        Public Sub New(ByVal innerException As Exception)
            MyBase.New(_defaultMessage, innerException)
        End Sub

        Protected Sub New(ByVal info As System.Runtime.Serialization.SerializationInfo, ByVal context As System.Runtime.Serialization.StreamingContext)
            MyBase.New(info, context)
        End Sub

    End Class

End Namespace
