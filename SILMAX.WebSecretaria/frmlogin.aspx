<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmLogin.aspx.vb" Inherits="frmLogin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>TdP - SILMAX</title>
    <link href="style/Estilos.css" type="text/css" rel="stylesheet" />
</head>
<body style="text-align: center; margin-bottom: 0; margin-left: 0; margin-right: 0;
    margin-top: 0; background-color: #f3f3ff">
    <table cellspacing="0" cellpadding="0" border="0" style="width: 800px; vertical-align: top;">
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" border="0" style="width: 100%;">
                    <tr style="height: 70px">
                        <td style="width: 116px; background-image: url(Images/Inicio/home_r1_c1.jpg);">
                            &nbsp;</td>
                        <td style="width: 684px; background-image: url(Images/Inicio/home_r1_c2.jpg);">
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" border="0" style="width: 100%;">
                    <tr style="height: 210px">
                        <td style="width: 321px; background-image: url(Images/Inicio/home_r2_c1.jpg);">
                            &nbsp;</td>
                        <td style="width: 156px; background-image: url(Images/Inicio/home_r2_c3.jpg);">
                            &nbsp;</td>
                        <td style="width: 323px; background-image: url(Images/Inicio/home_r2_c4.jpg);">
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" border="0" style="width: 100%;">
                    <tr style="height: 64px">
                        <td style="width: 321px; background-image: url(Images/Inicio/home_r3_c1.jpg);">
                            &nbsp;</td>
                        <td style="width: 156px; background-image: url(Images/Inicio/home_r3_c3.jpg);">
                            &nbsp;</td>
                        <td style="width: 323px; background-image: url(Images/Inicio/home_r3_c4.jpg);">
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" border="0" style="width: 100%;">
                    <tr style="height: 153px">
                        <td style="width: 321px; text-align: right; background-image: url(Images/Inicio/home_r4_c1.jpg);">
                            <form id="form1" runat="server" defaultbutton="btnIniciar">
                                <table cellspacing="1" cellpadding="0" border="0" style="vertical-align: top">
                                    <tr>
                                        <td class="TextoNormalNegrita" style="text-align: right;">
                                            Autenticación:&nbsp</td>
                                        <td style="text-align: left;">
                                            &nbsp;<asp:DropDownList CssClass="TextoDetalle" ID="cboTipoAutenticacion" runat="server"
                                                AutoPostBack="True" Width="150px" TabIndex="1">
                                            </asp:DropDownList>&nbsp;
                                            <asp:RequiredFieldValidator ID="valTipoAutenticacion" runat="server" ControlToValidate="cboTipoAutenticacion"
                                                ErrorMessage="Selecciones Tipo de Autenticación" SetFocusOnError="True">*</asp:RequiredFieldValidator></td>
                                    </tr>
                                    <tr>
                                        <td class="TextoNormalNegrita" style="text-align: right">
                                            Usuario:&nbsp</td>
                                        <td style="text-align: left;">
                                            &nbsp;<asp:TextBox CssClass="TextoDetalle" ID="txtUsuario" runat="server" Width="150px"
                                                TabIndex="2"></asp:TextBox>&nbsp;
                                            <asp:RequiredFieldValidator ID="valUsuario" runat="server" ControlToValidate="txtUsuario"
                                                ErrorMessage="Usuario en blanco" SetFocusOnError="True">*</asp:RequiredFieldValidator></td>
                                    </tr>
                                    <tr id="trContrasenia" runat="server">
                                        <td class="TextoNormalNegrita" style="text-align: right">
                                            Clave:&nbsp</td>
                                        <td style="text-align: left;">
                                            &nbsp;<asp:TextBox CssClass="TextoDetalle" ID="txtContrasena" runat="server" MaxLength="20"
                                                TextMode="Password" TabIndex="3" Width="150px"></asp:TextBox></td>
                                    </tr>
                                    <tr id="trIPEstacion" runat="server">
                                        <td class="TextoNormalNegrita" style="text-align: right">
                                            IP Estación:&nbsp</td>
                                        <td style="text-align: left;">
                                            &nbsp;<asp:TextBox CssClass="TextoDetalle" ID="txtIPEstacion" runat="server" ReadOnly="True"
                                                TabIndex="4" Width="150px"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="height: 10px">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="text-align: right;">
                                            &nbsp;
                                            <asp:Button CssClass="BotonEstandar" ID="btnCambiarClave" runat="server" Text="Cambiar de Clave"
                                                TabIndex="5" Width="120px" />&nbsp;
                                            <asp:Button CssClass="BotonEstandar" ID="btnIniciar" runat="server" Text="Iniciar"
                                                TabIndex="6" Width="100px" />&nbsp;</td>
                                    </tr>
                                </table>
                            </form>
                        </td>
                        <td style="width: 156px; background-image: url(Images/Inicio/home_r4_c3.jpg);">
                            &nbsp;</td>
                        <td style="width: 323px; background-image: url(Images/Inicio/home_r4_c4.jpg);">
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" border="0" style="width: 100%;">
                    <tr style="height: 43px">
                        <td style="width: 321px; background-image: url(Images/Inicio/home_r5_c1.jpg);">
                            &nbsp;</td>
                        <td style="width: 156px; background-image: url(Images/Inicio/home_r5_c3.jpg);">
                            &nbsp;</td>
                        <td style="width: 323px; background-image: url(Images/Inicio/home_r5_c4.jpg);">
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" border="0" style="width: 100%;">
                    <tr style="height: 30px">
                        <td style="width: 800px; background-image: url(Images/Inicio/home_r6_c1.jpg);">
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" border="0" style="width: 100%;">
                    <tr style="height: 30px">
                        <td style="width: 800px; background-image: url(Images/Inicio/home_r7_c1.jpg);">
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
