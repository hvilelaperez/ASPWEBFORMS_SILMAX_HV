<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedienteIngresosCobros.aspx.vb"
    Inherits="UI_webForm_frmDetalleExpedienteIngresosCobros" %>

<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility" TagPrefix="ewc" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center;
            vertical-align: text-top">
            <tr>
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
                        <tr style="vertical-align: top">
                            <!--Region de Trabajo del Desarrollador -->
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
                                    <tr class="TablaFilaTitulo">
                                        <td align="center">
                                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE INGRESOS COBROS</asp:Label></td>
                                    </tr>
                                   
                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                                                <ContentTemplate>
                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblMontoPago" runat="server" CssClass="TextoEtiqueta" Text="Monto Pago :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <ewc:NumericBox ID="nbMontoPago" runat="server" CssClass="TextoDetalle" MaxLength="20"></ewc:NumericBox>
                                                                <asp:RequiredFieldValidator ID="rfvMontoPago" runat="server" ControlToValidate="nbMontoPago"
                                                                    InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaPago" runat="server" CssClass="TextoEtiqueta" Text="Fecha Pago :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:datecontrol id="calFechaPago" runat="server" maxlength="10"  cssclass="TextoDetalle"></dc:datecontrol>
                                                                <asp:RequiredFieldValidator ID="rfvFechaPago" runat="server" ControlToValidate="calFechaPago"
                                                                    InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaVencimiento" runat="server" CssClass="TextoEtiqueta" Text="Fecha Vencimiento :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:datecontrol id="calFechaVencimiento" runat="server" maxlength="10" 
                                                                    cssclass="TextoDetalle"></dc:datecontrol>
                                                                <asp:RequiredFieldValidator ID="rfvFechaVencimiento" runat="server" ControlToValidate="calFechaVencimiento"
                                                                    InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblDocumentoPago" runat="server" CssClass="TextoEtiqueta" Text="Documento Pago :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlDocumentoPago" runat="server" CssClass="TextoDetalle" Width="80%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvDocumentoPago" runat="server" ControlToValidate="ddlDocumentoPago"
                                                                    InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblNumeroDocumentoPago" runat="server" CssClass="TextoEtiqueta" Text="Nro Documento Pago :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:TextBox ID="txtnrodocumentopago" runat="server" CssClass="TextoDetalle" MaxLength="20"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvNroDocumentoPago" runat="server" ControlToValidate="txtnrodocumentopago"
                                                                    InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%; height: 24px" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblMoneda" runat="server" CssClass="TextoEtiqueta" Text="Moneda :"></asp:Label></td>
                                                            <td align="left" style="width: 70%; height: 24px" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="True" CssClass="TextoDetalle"
                                                                    Width="40%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvMoneda" runat="server" ControlToValidate="ddlMoneda"
                                                                    InitialValue="-1" Width="4px">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblTipoCambio" runat="server" CssClass="TextoEtiqueta" Text="Tipo Cambio :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlTipoCambio" runat="server" CssClass="TextoDetalle" Enabled="False"
                                                                    Width="40%">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblNumeroAbono" runat="server" CssClass="TextoEtiqueta" Text="Numero Abono :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:TextBox ID="txNumeroAbono" runat="server" CssClass="TextoDetalle" MaxLength="20"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvNumeroAbono" runat="server" ControlToValidate="txNumeroAbono"
                                                                    InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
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
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
