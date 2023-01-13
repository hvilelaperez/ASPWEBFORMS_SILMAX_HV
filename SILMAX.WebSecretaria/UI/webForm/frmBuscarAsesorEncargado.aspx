<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmBuscarAsesorEncargado.aspx.vb"
    Inherits="UI_webForm_frmBuscarAsesorEncargado" %>

<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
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
                                                        <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">ASIGNACION DE ASESORES</asp:Label></td>
                                                </tr>
                                                <tr style="height: 15px">
                                                    <td>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table id="tbDetalle" border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                            <tr>
                                                                <td align="right" style="width: 30%">
                                                                    <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta" Text="Forma de Pago Asesor:"></asp:Label></td>
                                                                <td align="left" style="width: 70%" valign="top">
                                                                    <asp:DropDownList ID="ddlFormaPagoAsesor" runat="server" CssClass="TextoDetalle"
                                                                        Width="80%">
                                                                    </asp:DropDownList>
                                                                    <asp:Label ID="lblFaltaFormaPago" runat="server" CssClass="TextoRojo" Text="*" Visible="False"></asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 30%">
                                                                    <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta" Text="Asesor :"></asp:Label></td>
                                                                <td align="left" style="width: 70%" valign="top">
                                                                    <asp:DropDownList ID="ddlAsesor" runat="server" AutoPostBack="False" CssClass="TextoDetalle"
                                                                        Width="80%">
                                                                    </asp:DropDownList>
                                                                    <asp:Label ID="lblFaltaAsesor" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                                                    </asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="trAsesor" runat="server" visible="false">
                                                                <td align="right" style="width: 30%">
                                                                    <asp:Label ID="lblEstadoAsesor" runat="server" CssClass="TextoEtiqueta" Text="Estado Asesor :"></asp:Label></td>
                                                                <td align="left" style="width: 70%" valign="top">
                                                                    <asp:DropDownList ID="ddlEstadoAsesor" runat="server" AutoPostBack="False" CssClass="TextoDetalle"
                                                                        Width="80%">
                                                                    </asp:DropDownList>
                                                                    <asp:Label ID="lblFaltaEstadoAsesor" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                                                    </asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 30%">
                                                                    <asp:Label ID="lblActoProcesal" runat="server" CssClass="TextoEtiqueta" Text="Abogado :"></asp:Label></td>
                                                                <td align="left" style="width: 70%" valign="top">
                                                                    <asp:TextBox ID="txtAbogado" runat="server" CssClass="TextoDetalle" Width="80%" MaxLength="100"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 30%">
                                                                    <asp:Label ID="lblFechaEncargo" runat="server" CssClass="TextoEtiqueta" Text="Fecha Encargo :"></asp:Label></td>
                                                                <td align="left" style="width: 70%" valign="top">
                                                                    <ewc:CalendarPopup ID="calFechaEncargo" runat="server" CssClass="TextoDetalleSinBorde" >
                                                                        <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                        <ButtonStyle CssClass="BotonCalendario" />
                                                                    </ewc:CalendarPopup>
                                                                    <asp:Label ID="lblFaltaFechaEncargo" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                                                    </asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" colspan="2">
                                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                        <tr style="height: 30px">
                                                                            <td align="right">
                                                                                <asp:Button ID="btnGrabarAsesores" runat="server" CssClass="BotonEstandar" Text="Agregar" Width="90px" /></td>
                                                                            <td style="width: 20px">
                                                                            </td>
                                                                            <td align="left">
                                                                                <asp:Button ID="btnCancelar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                                                    Text="Cerrar" Width="90px" /></td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                                            ShowSummary="False" />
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
