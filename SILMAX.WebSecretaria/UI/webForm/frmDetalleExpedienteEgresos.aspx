<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedienteEgresos.aspx.vb"
    Inherits="UI_webForm_frmDetalleExpedienteEgresos" %>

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
                                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE EGRESOS</asp:Label></td>
                                    </tr>
                                    <tr align="center">
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="conditional">
                                                <ContentTemplate>
                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                        <tr id="filaViaPago" runat="server" visible="false">
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblViaPago" runat="server" CssClass="TextoEtiqueta" Text="Via Pago :"></asp:Label></td>
                                                            <td align="left" valign="top" class="TablaColumnaDetalle" colspan="3">
                                                                <asp:DropDownList ID="ddlViaPago" AutoPostBack="true" runat="server" CssClass="TextoDetalle"
                                                                    Width="50%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvViaPago" runat="server" ControlToValidate="ddlViaPago">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblTipoEgreso" runat="server" CssClass="TextoEtiqueta" Text="Tipo Egreso :"></asp:Label></td>
                                                            <td align="left" valign="top" class="TablaColumnaDetalle" colspan="3">
                                                                <asp:DropDownList ID="ddlTipoEgreso" AutoPostBack="true" runat="server" CssClass="TextoDetalle"
                                                                    Width="50%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvTipoEgreso" runat="server" ControlToValidate="ddlTipoEgreso">*</asp:RequiredFieldValidator>
                                                            </td>
                                                        </tr>
                                                        <tr id="filaDocumentoNumero" runat="server" visible="false">
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblDocumentoPago" runat="server" Text="Documento Pago :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlDocumentoPago" runat="server" CssClass="TextoDetalle" Width="80%">
                                                                </asp:DropDownList><asp:RequiredFieldValidator ID="rfvDocumentoPago" runat="server"
                                                                    ControlToValidate="ddlDocumentoPago">*</asp:RequiredFieldValidator></td>
                                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblNumeroDocumento" runat="server" Text="Nro. Documento :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:TextBox ID="txtNroDocumento" runat="server" CssClass="TextoDetalle" MaxLength="20"
                                                                    Width="20%"></asp:TextBox><asp:RequiredFieldValidator ID="rfvNroDocumento" runat="server"
                                                                        ControlToValidate="txtNroDocumento">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblTipoMoneda" runat="server" Text="Tipo Moneda :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlTipoMoneda" runat="server" CssClass="TextoDetalle" AutoPostBack="True"
                                                                    Width="35%">
                                                                </asp:DropDownList></td>
                                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblTipoCambio" runat="server" Text="Monto Tipo Cambio :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlMontoTipoCambio" runat="server" CssClass="TextoDetalle"
                                                                    Enabled="False" Width="35%">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblChequeEmitido" runat="server" CssClass="TextoEtiqueta" Text="Cheque Emitido A :"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:TextBox ID="txtChequeEmitido" runat="server" CssClass="TextoDetalle" Width="60%"
                                                                    MaxLength="150"></asp:TextBox></td>
                                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblEstadoPago" runat="server" CssClass="TextoEtiqueta" Text="Estado de Pago :"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlEstadoPago" runat="server" CssClass="TextoDetalle" Width="60%">
                                                                </asp:DropDownList><asp:RequiredFieldValidator ID="rfvEstadoPago" runat="server"
                                                                    ControlToValidate="ddlEstadoPago">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr id="filaChequeEmitidoA" runat="server" visible="false">
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaChequeEmitido" runat="server" Text="Fecha Cheque Emitido :"
                                                                    CssClass="TextoEtiqueta"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaChequeEmitido" runat="server" MaxLength="10" CssClass="TextoDetalle"
                                                                    Width="20%"></dc:DateControl></td>
                                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaLiquidacionPago" runat="server" CssClass="TextoEtiqueta" Text="Fecha Liquidacion Pago :"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaLiquidacionPago" runat="server" MaxLength="10" CssClass="TextoDetalle"
                                                                    Width="20%"></dc:DateControl></td>
                                                        </tr>
                                                        <tr id="filaUITPorcentaje" runat="server" visible="false">
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta" Text="UIT Vigente:"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlUIT" runat="server" CssClass="TextoDetalle" Width="35%">
                                                                </asp:DropDownList></td>
                                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta" Text="Porcentaje UIT :"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <ewc:NumericBox ID="nbPorcentaje" runat="server" CssClass="TextoDetalle" DecimalPlaces="2"
                                                                    MaxLength="20" PlacesBeforeDecimal="17" PositiveNumber="True" Width="20%"></ewc:NumericBox>
                                                                <asp:RequiredFieldValidator ID="rfvPorcentaje" runat="server" ControlToValidate="nbPorcentaje">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta" Text="Fecha de Egreso :"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaEgreso" runat="server" CssClass="TextoDetalle" MaxLength="10"
                                                                    Width="40%"></dc:DateControl></td>
                                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblMontoEgreso" runat="server" Text="Monto Egreso :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <ewc:NumericBox ID="nbMontoEgreso" runat="server" CssClass="TextoDetalle" MaxLength="20"
                                                                    DecimalPlaces="2" PlacesBeforeDecimal="17" PositiveNumber="True" Width="40%"></ewc:NumericBox><asp:RequiredFieldValidator
                                                                        ID="rfvMontoEgreso" runat="server" ControlToValidate="nbMontoEgreso">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr id="filaFormaPago" runat="server" visible="false">
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta" Text="Forma de Pago :"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlFormaPago" runat="server" CssClass="TextoDetalle" Width="35%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvFormaPago" runat="server" ControlToValidate="ddlFormaPago">*</asp:RequiredFieldValidator></td>
                                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                            </td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                            </td>
                                                        </tr>
                                                        <tr id="filaEntidad" runat="server" visible="false">
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta" Text="Entidad :"></asp:Label></td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlEntidadDependencia" runat="server" CssClass="TextoDetalle"
                                                                    Width="85%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvEntidadDependencia" runat="server" ControlToValidate="ddlEntidadDependencia">*</asp:RequiredFieldValidator></td>
                                                            <td align="right" style="width: 15%" valign="top" class="TablaColumnaEtiqueta">
                                                            </td>
                                                            <td align="left" style="width: 35%" valign="top" class="TablaColumnaDetalle">
                                                            </td>
                                                        </tr>
                                                        <tr id="filaGrupo" runat="server" visible="false">
                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta" Text="Grupo :"></asp:Label></td>
                                                            <td align="left" class="TablaColumnaDetalle" style="width: 35%" valign="top">
                                                                <asp:DropDownList ID="ddlGrupo" runat="server" CssClass="TextoDetalle" AutoPostBack="True"
                                                                    Width="85%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvGrupo" runat="server" ControlToValidate="ddlGrupo">*</asp:RequiredFieldValidator></td>
                                                            <td align="right" class="TablaColumnaEtiqueta" style="width: 15%" valign="top">
                                                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta" Text="Cuadro-Tasa :"></asp:Label></td>
                                                            <td align="left" class="TablaColumnaDetalle" style="width: 35%" valign="top">
                                                                <asp:DropDownList ID="ddlCuadroTasa" runat="server" CssClass="TextoDetalle" AutoPostBack="True"
                                                                    Width="85%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvCuadroTasa" runat="server" ControlToValidate="ddlCuadroTasa">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr id="filaCuadroConcepto" runat="server" visible="false">
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta" Text="Concepto :"></asp:Label></td>
                                                            <td align="left" valign="top" class="TablaColumnaDetalle" colspan="3">
                                                                <asp:DropDownList ID="ddlConcepto" runat="server" CssClass="TextoDetalle" Width="85%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvConcepto" runat="server" ControlToValidate="ddlConcepto">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblObservaciones" runat="server" Text="Observaciones :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                            <td align="left" colspan="3" valign="top" style="width: 35%" class="TablaColumnaDetalle">
                                                                <asp:TextBox ID="txtObservacionesEgreso" runat="server" TextMode="MultiLine" CssClass="TextoDetalle"
                                                                    Width="85%" MaxLength="2000" Height="45px"></asp:TextBox><asp:RequiredFieldValidator
                                                                        ID="rfvObservacionesEgreso" runat="server" ControlToValidate="txtObservacionesEgreso">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table cellpadding="0" style="width: 100%" cellspacing="0" border="0">
                                                <tr>
                                                    <td style="text-align: right; width: 300px;">
                                                        <asp:Button ID="btnGrabar" runat="server" Text="Grabar" CssClass="BotonEstandar" /></td>
                                                    <td style="width: 20px">
                                                    </td>
                                                    <td style="text-align: left">
                                                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="BotonEstandar" />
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
