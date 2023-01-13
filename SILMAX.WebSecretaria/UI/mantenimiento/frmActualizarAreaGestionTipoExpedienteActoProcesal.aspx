<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmActualizarAreaGestionTipoExpedienteActoProcesal.aspx.vb" Inherits="UI_mantenimiento_frmActualizarAreaGestionTipoExpedienteActoProcesal" %>
<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />
    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center;
            vertical-align: text-top">
            <tr>
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
                                    <tr style="vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
                                                <tr class="TablaFilaTitulo">
                                                    <td align="center">
                                                        <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">Modificar Instancia Acto Procesal</asp:Label></td>
                                                </tr>
                                                <tr >
                                                    <td>
                                                  <input id="hiInstancia_ActoProcesal" runat="server"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                        <input id="hiInstancia" runat="server"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                        <input id="HiCodigoActoProcesal" runat="server"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" /></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 88px">
                                                        <table cellpadding="0" cellspacing="0" style="width: 100%" border="0">
                                                            <tr>
                                                                <td align="right" style="width: 127px">
                                                                    <asp:Label ID="Label1" runat="server" Text="ActoProcesal" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlbActoProcesal" runat="server" Width="350px" CssClass="TextoEstandar">
                                                                    </asp:DropDownList></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 127px; text-align: right; height: 30px;" align="left">
                                                                    <asp:Label ID="Label2" runat="server" Text="Tipo Acto Procesal" CssClass="TextoEtiqueta" Width="93px"></asp:Label></td>
                                                                <td style="width: 357px; height: 30px">
                                                                    <asp:DropDownList ID="ddlbTipoActoProcesal" runat="server" Width="350px" CssClass="TextoEstandar">
                                                                    </asp:DropDownList>
                                                                </td>
                                                                
                                                            </tr>
                                                            <tr>
                                                                <td align="right">
                                                                    <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta" Text="Resolución"
                                                                        Width="1px"></asp:Label></td>
                                                              <td>
                                                                  <asp:CheckBox ID="chkResolucion" runat="server" CssClass="TextoEstandar" Text="Si / No" /></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" style="width: 100%; height: 30px" cellspacing="0" border="0">
                                                            <tr>
                                                                <td style="text-align: right; width: 250px; height: 30px;">
                                                                    <asp:Button ID="btnAceptar" runat="server" CssClass="BotonEstandar" Text="Aceptar" /></td>
                                                                <td style="width: 20px; height: 30px;">
                                                                </td>
                                                                <td style="text-align: left; height: 30px;">
                                                                    &nbsp;<asp:Button ID="Button2" runat="server" CssClass="BotonEstandar" Text="Eliminar" /></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>

