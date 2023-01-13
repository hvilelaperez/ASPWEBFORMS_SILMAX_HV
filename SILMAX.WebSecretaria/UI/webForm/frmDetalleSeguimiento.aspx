<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleSeguimiento.aspx.vb"
    Inherits="UI_webForm_frmDetalleSeguimiento" %>
    <%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head runat="server">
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
                                                    <td align="center" style="height: 24px">
                                                        <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE SEGUIMIENTOS</asp:Label></td>
                                                </tr>
                                                
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" cellspacing="0" style="width: 100%" border="0">
                                                            <tr>
                                                                <td style="width: 80px; text-align: right" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblDescripcion" CssClass="TextoEtiqueta" runat="server" Text="Descripcion :"></asp:Label></td>
                                                                <td class="TablaColumnaDetalle">
                                                                    <asp:TextBox ID="txDescripcion" runat="server" TextMode="MultiLine" CssClass="TextoDetalle"
                                                                        Width="420px" Height="50px" MaxLength="2000"></asp:TextBox><asp:RequiredFieldValidator
                                                                            ID="rfvValidaDescripcion" runat="server" ControlToValidate="txDescripcion" Width="7px">*</asp:RequiredFieldValidator></td>
                                                            </tr>
                                                            <tr style="height: 30px">
                                                                <td style="width: 80px; text-align: right" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lbFecha" CssClass="TextoEtiqueta" runat="server" Text="Fecha :"></asp:Label></td>
                                                                <td class="TablaColumnaDetalle">
                                                                    <dc:DateControl ID="calFechaSeguimiento" runat="server" MaxLength="10" CssClass="TextoDetalle"
                                                                        Width="110px"></dc:DateControl>
                                                                    <asp:RequiredFieldValidator ID="rfvFechaSeguimiento" runat="server" ControlToValidate="calFechaSeguimiento"
                                                                        Width="7px">*</asp:RequiredFieldValidator></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" style="width: 100%; height: 30px" cellspacing="0" border="0">
                                                            <tr>
                                                                <td style="text-align: right; width: 250px;">
                                                                    <asp:Button ID="btnGrabar" runat="server" Text="Grabar" CssClass="BotonEstandar"
                                                                         /></td>
                                                                <td style="width: 20px">
                                                                </td>
                                                                <td style="text-align: left">
                                                                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="BotonEstandar"
                                                                        CausesValidation="False"  />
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
                </td>
            </tr>
        </table>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
