<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmEncriptar.aspx.vb" Inherits="frmEncriptar" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Enriptar</title>
    <link href="style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="Script/jscript.js"></script>

</head>
<body class="body">
    <form id="form1" runat="server">
        <div>
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr>
                    <td style="width: 100%">
                    </td>
                </tr>
                <tr>
                    <td align="center" style="width: 100%; height: 215px" valign="middle">
                        <table border="0" cellpadding="0" cellspacing="0" style="width: 400px">
                            <tr style="height: 39px">
                                <td colspan="2" align="center" valign="middle">
                                    <asp:Label ID="lblEncriptar" runat="server" Text="ENCRIPTAR" CssClass="normaldetalle"
                                        Font-Bold="True" Height="21px" Width="200px"></asp:Label></td>
                            </tr>
                            <tr style="height: 8px">
                                <td colspan="2">
                                    &nbsp;</td>
                            </tr>
                            <tr style="height: 20px;">
                                <td align="right" style="width: 20%;" valign="top">
                                    <asp:Label ID="lblTexto" runat="server" Text="Texto a encriptar:" CssClass="normaldetalleEtiqueta"
                                        Width="150px"></asp:Label></td>
                                <td align="left" style="width: 80%;" valign="top">
                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr>
                                            <td style="width: 90%">
                                                <asp:TextBox ID="txtTexto" runat="server" CssClass="InputTexto" MaxLength="800" Width="280px"></asp:TextBox></td>
                                            <td style="width: 10%">
                                                <asp:RequiredFieldValidator ID="rfvTexto" runat="server" ControlToValidate="txtTexto"
                                                    SetFocusOnError="True">*</asp:RequiredFieldValidator></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr style="height: 20px;">
                                <td align="right" style="width: 20%">
                                    <asp:Label ID="lblResultado" runat="server" Text="Resultado:" CssClass="normaldetalleEtiqueta"></asp:Label></td>
                                <td align="left" style="width: 80%">
                                    <asp:TextBox ID="txtResultado" runat="server" CssClass="InputTexto" ReadOnly="True"
                                        Width="280px"></asp:TextBox></td>
                            </tr>
                            <tr style="height: 8px">
                                <td colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 50%">
                                        <tr>
                                            <td style="width: 100px">
                                                <asp:Button ID="btnEncriptar" runat="server" Text="Encriptar" CssClass="InputBoton" /></td>
                                            <td style="width: 100px">
                                            </td>
                                            <td style="width: 100px">
                                                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="InputBoton"
                                                    CausesValidation="False" /></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                            ShowSummary="False" />
                    </td>
                </tr>
                <tr>
                    <td style="width: 100%">
                    </td>
                </tr>
            </table>
        </div>
    </form>

    <script type="text/jscript">		    
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
