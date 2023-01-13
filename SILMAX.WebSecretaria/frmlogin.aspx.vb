
Partial Class frmLogin
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not (Me.IsPostBack) Then
            SetMaskForm()
            SetTipoLogin()
        End If
    End Sub

    Protected Sub cboTipoAutenticacion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboTipoAutenticacion.SelectedIndexChanged
        SetTipoLogin()
    End Sub

    Protected Sub btnIniciar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnIniciar.Click
        ValidarLogin()
    End Sub

    Protected Sub btnCambiarClave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCambiarClave.Click
        CambiarClave()
    End Sub

    Private Sub SetMaskForm()
        Dim iTipoIngreso As Integer = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings("FormaIngresoSistemaDominioUsuarioClave"))
        With cboTipoAutenticacion
            .Items.Add("Usuario de Windows")
            .Items.Add("Usuario y Contraseña")
            .SelectedIndex = (iTipoIngreso - 1)
        End With
        txtIPEstacion.Text = Request.ServerVariables("REMOTE_ADDR")
    End Sub

    Private Sub SetTipoLogin()
        Select Case cboTipoAutenticacion.SelectedIndex
            Case 0
                txtUsuario.Text = Request.ServerVariables("LOGON_USER")
                txtUsuario.ReadOnly = True
                txtContrasena.Text = ""
                trContrasenia.Visible = False
                trIPEstacion.Visible = True
                btnCambiarClave.Visible = False
            Case 1
                txtUsuario.Text = ""
                txtUsuario.ReadOnly = False
                trContrasenia.Visible = True
                trIPEstacion.Visible = False
                btnCambiarClave.Visible = True
        End Select
    End Sub

    Private Sub ValidarLogin()
        Dim retorno As Integer = 0
        Try
            Dim sUsuario As String = Me.txtUsuario.Text
            Dim sClave As String = Me.txtContrasena.Text
            Dim iTipoLogin As Integer = Me.cboTipoAutenticacion.SelectedIndex

            Dim oSg As New xmlSeguridadIntegral
            If iTipoLogin = 0 Then
                retorno = oSg.ValidarDominioUsuario(sUsuario)
            End If
            If iTipoLogin = 1 Then
                retorno = oSg.ValidarCuentaUsuario(sUsuario, sClave)
            End If

            If (retorno > 0) Then
                WebPaginaBase.AsignarVarolesSesionUsuario(retorno, sUsuario, sClave)
                System.Web.Security.FormsAuthentication.RedirectFromLoginPage(retorno.ToString(), True)
                Me.Page.Response.Redirect("~/UI/Default.aspx", False)
            Else
                Dim mensaje As String = ""
                Select Case retorno
                    Case -1
                        mensaje = "Su clave he expirado. Cambie su clave"
                    Case -2
                        mensaje = "Su cuenta de usuario esta bloqueada. Comuniquese con el administrador"
                    Case -3
                        mensaje = "Turno no valido. Usted esta fuera de turno."
                    Case -4
                        mensaje = "Usted no tiene acceso al sistema"
                    Case -5
                        mensaje = "Su cuenta de usuario esta bloqueda."
                    Case -6, -7
                        mensaje = "Usuario y Clave no son validos"
                    Case -8
                        mensaje = "El Sistema no esta activo"
                    Case -9
                        mensaje = "El sistema no existe"
                End Select
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(mensaje)
            End If

        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try

    End Sub

    Private Sub CambiarClave()
        Const ConstUrlPaginaRetorno As String = "urlPaginaRetorno"
        Const ConstVarUsuarioCambioClave As String = "varUsuarioCambioClave"

        Dim strUrlCambioClave As String = System.Configuration.ConfigurationManager.AppSettings("RutaUrlHttpFormularioCambioClave").ToString()
        strUrlCambioClave += ConstantesWeb.SignoINTERROGACION + ConstVarUsuarioCambioClave + ConstantesWeb.SignoIGUAL + Me.txtUsuario.Text
        strUrlCambioClave += ConstantesWeb.SignoAMPERSON + ConstUrlPaginaRetorno + ConstantesWeb.SignoIGUAL + Me.Page.Request.Url.AbsoluteUri

        Me.Page.Response.Redirect(strUrlCambioClave)
    End Sub

End Class
