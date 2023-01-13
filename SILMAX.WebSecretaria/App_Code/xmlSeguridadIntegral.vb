Imports Microsoft.VisualBasic
Imports System
Imports System.Data
Imports System.Configuration

Public Class xmlSeguridadIntegral

    Private Function CodigoSistema() As String
        Dim codigoSistemas As String = System.Configuration.ConfigurationManager.AppSettings("CodigoSistemaWeb").ToString()
        Return codigoSistemas

    End Function

    Private Function CodigoAsignacionArea() As Integer
        Dim codigoAsignacion As String = System.Configuration.ConfigurationManager.AppSettings("CodigoAsignacionAreaSistemaSeguridad").ToString()
        Return codigoAsignacion

    End Function

    Public Function ValidarCuentaUsuario(ByVal varCuentaUsuario As String, ByVal varClaveUsuario As String) As Integer
        Dim sw As New localhost.XMLSevicioAcceso()
        'Dim sw As New WebReference.XMLSevicioAcceso()        
        Dim retorno As Integer = sw.ValidarCuentaUsuarioPorSistema(Me.CodigoSistema(), varCuentaUsuario, varClaveUsuario)
        Return retorno
    End Function

    Public Function ValidarDominioUsuario(ByVal varCuentaUsuario As String)
        'Dim sw As New WebReference.XMLSevicioAcceso()
        Dim sw As New localhost.XMLSevicioAcceso()
        Dim retorno As Integer = sw.ValidarCuentaUsuarioPorSistemaDominio(Me.CodigoSistema(), varCuentaUsuario)
        Return retorno
    End Function

    Public Function ListarOpcionesUsuarioPerfiles(ByVal IdUsuario As Integer) As DataTable
        'Dim sw As New WebReference.XMLSevicioAcceso()
        Dim sw As New localhost.XMLSevicioAcceso()
        Dim ds As DataSet = sw.ListaOpcionesPerfilUsuarioSistemaDataSet(Me.CodigoSistema(), IdUsuario)
        If ((Not (ds Is Nothing)) AndAlso (ds.Tables.Count > 0) AndAlso (ds.Tables(0).Rows.Count > 0)) Then
            Return ds.Tables(0)
        End If
        Return Nothing
    End Function

    Public Function ListarAccionesPorOpcionPorPerfil(ByVal IdUsuario As Integer, ByVal NombrePagina As String) As DataTable
        'Dim sw As New WebReference.XMLSevicioAcceso()
        Dim sw As New localhost.XMLSevicioAcceso()
        Dim ds As DataSet = sw.ListaOpcionPerfilAccionEntidadDataSet(Me.CodigoSistema(), IdUsuario, NombrePagina)
        If ((Not (ds Is Nothing)) AndAlso (ds.Tables.Count > 0) AndAlso (ds.Tables(0).Rows.Count > 0)) Then
            Return ds.Tables(0)
        End If
        Return Nothing

    End Function

    Public Function ListarAreaAsignadasPorUsuario(ByVal IdUsuario As Integer) As datatable
        'Dim sw As New WebReference.XMLSevicioAcceso()
        Dim sw As New localhost.XMLSevicioAcceso()
        Dim ds As DataSet = sw.LISTA_ASIGNACIONES_POR_SISTEMA_POR_USUARIO_DataSet(Me.CodigoAsignacionArea(), Me.CodigoSistema(), IdUsuario)
        If ((Not (ds Is Nothing)) AndAlso (ds.Tables.Count > 0) AndAlso (ds.Tables(0).Rows.Count > 0)) Then
            Return ds.Tables(0)
        End If
        Return Nothing
    End Function

    Public Function ValidarOpcionFormularioPorUsuarioPor(ByVal IdUsuario As Integer, ByVal NombrePagina As String) As Integer
        'Dim sw As New WebReference.XMLSevicioAcceso()
        Dim sw As New localhost.XMLSevicioAcceso()
        Dim retorno As Integer = sw.ValidarOpcionComponentePorUsuarioPorSistema(Me.CodigoSistema(), IdUsuario, NombrePagina)
        Return retorno

    End Function

End Class
