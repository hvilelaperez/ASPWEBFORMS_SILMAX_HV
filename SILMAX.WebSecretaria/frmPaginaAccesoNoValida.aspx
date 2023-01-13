<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmPaginaAccesoNoValida.aspx.vb"
    Inherits="frmPaginaAccesoNoValida" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>TdP - SILMAX</title>
    <link href="style/Estilos.css" type="text/css" rel="stylesheet" />
</head>
<body class="body">
    <form id="form1" runat="server">
        <div>
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr class="TablaColumnaDetalle">
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                            <tr style="height: 50px">
                                <td>
                                </td>
                            </tr>
                            <tr style="text-align: center; height: 70px">
                                <td>
                                    <asp:Label ID="lblMensaje" runat="server" Text="USTED NO TIENE ACCESO A LA PAGINA SOLICITADA. SU SESION ACTUAL FUE CANCELADA"
                                        Font-Bold="True" Font-Names="Arial" Font-Size="Medium" ForeColor="Red"></asp:Label></td>
                            </tr>
                            <tr style="text-align: center">
                                <td>
                                    <asp:Button ID="btnInciarSesion" runat="server" CssClass="BotonEstandar" Text="Ir a Iniciar Sesión"
                                        Width="120px" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
