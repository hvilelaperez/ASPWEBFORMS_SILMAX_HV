<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedienteIngresos.aspx.vb"
    Inherits="UI_webForm_frmDetalleExpedienteIngresos" %>

<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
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
                                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE INGRESOS</asp:Label></td>
                                    </tr>
                                    
                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                                                <ContentTemplate>
                                                    <table border="0" cellpadding="1" cellspacing="1" width="100%">
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblTiposIngreso" runat="server" CssClass="TextoEtiqueta" Text="Tipo Ingreso :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlTiposIngreso" runat="server" CssClass="TextoDetalle" Width="80%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvTipoIngreso" runat="server" ControlToValidate="ddlTiposIngreso">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblTipoDocumentoPago" runat="server" CssClass="TextoEtiqueta" Text="Tipo Documento Pago :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlTipoDocumentoPago" runat="server" CssClass="TextoDetalle"
                                                                    Width="80%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvTipoDocumentoPago" runat="server" ControlToValidate="ddlTipoDocumentoPago">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblNumeroDocumentoPago" runat="server" CssClass="TextoEtiqueta" Text="Numero Documento Pago :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:TextBox ID="txtNroDocumentoPago" runat="server" CssClass="TextoDetalle" MaxLength="20"
                                                                    Width="40%"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvNroDocumentoPago" runat="server" ControlToValidate="txtNroDocumentoPago">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblMoneda" runat="server" CssClass="TextoEtiqueta" Text="Moneda :"></asp:Label></td>
                                                            <td align="left" style="width: 70%; height: 22px" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="true" CssClass="TextoDetalle"
                                                                    Width="40%">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblTipoCambio" runat="server" CssClass="TextoEtiqueta" Text="Tipo Cambio :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlMontoTipoCambio" runat="server" CssClass="TextoDetalle"
                                                                    Enabled="False">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblMontoIngreso" runat="server" CssClass="TextoEtiqueta" Text="Monto Ingreso :"></asp:Label></td>
                                                            <td align="left" style="width: 70%;" valign="top" class="TablaColumnaDetalle">
                                                                <ewc:NumericBox ID="nbMontoIngreso" runat="server" CssClass="TextoDetalle" DecimalPlaces="2"
                                                                    MaxLength="20" PlacesBeforeDecimal="17" PositiveNumber="True" Width="30%">
                                                                </ewc:NumericBox>
                                                                <asp:RequiredFieldValidator ID="rfvMontoIngreso" runat="server" ControlToValidate="nbMontoIngreso">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaIngreso" runat="server" CssClass="TextoEtiqueta" Text="Fecha del Ingreso :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaIngreso" runat="server" CssClass="TextoDetalle" MaxLength="10"
                                                                    >
                                                                </dc:DateControl>
                                                                <asp:RequiredFieldValidator ID="rfvFechaIngreso" runat="server" ControlToValidate="calFechaIngreso">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaConsignacion" runat="server" CssClass="TextoEtiqueta" Text="Fecha Consignacion  / Pago :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaConsignacion" runat="server" CssClass="TextoDetalle"
                                                                    MaxLength="10" ></dc:DateControl></td>
                                                        </tr>
                                                        <tr id="filaEndose" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaEndose" runat="server" CssClass="TextoEtiqueta" Text="Fecha Endose :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaEndose" runat="server" CssClass="TextoDetalle" MaxLength="10"
                                                                    ></dc:DateControl></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaRecojoCertificado" runat="server" CssClass="TextoEtiqueta"
                                                                    Text="Fecha Recojo Certificado :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaRecojoCertificado" runat="server" CssClass="TextoDetalle"
                                                                    MaxLength="10" ></dc:DateControl></td>
                                                        </tr>
                                                        <tr id="filaDeposito" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaDeposito" runat="server" CssClass="TextoEtiqueta" Text="Fecha Deposito :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaDeposito" runat="server" CssClass="TextoDetalle" MaxLength="10"
                                                                    ></dc:DateControl></td>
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
