<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedienteActoProcesal.aspx.vb"
    Inherits="UI_webForm_frmDetalleExpedienteActoProcesal" %>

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
                                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE ACTOS PROCESALES</asp:Label></td>
                                    </tr>
                                    
                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                                                <ContentTemplate>
                                                    <table id="tbDetalle" runat="server" border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta" Text="Asesor :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoDetalle" Enabled="False"
                                                                    Width="80%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvAsesor" runat="server" ControlToValidate="ddlAsesor">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblActoProcesal" runat="server" CssClass="TextoEtiqueta" Text="Acto Procesal :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlActoProcesal" runat="server" AutoPostBack="True" CssClass="TextoDetalle"
                                                                    Width="80%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvActoProcesal" runat="server" ControlToValidate="ddlActoProcesal">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr id="filaPerito" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblPerito" runat="server" CssClass="TextoEtiqueta" Text="Perito :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlPerito" runat="server" AutoPostBack="True" CssClass="TextoDetalle"
                                                                    Width="80%">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr id="filaPeritaje" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblPeritaje" runat="server" CssClass="TextoEtiqueta" Text="Peritaje :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlPeritaje" runat="server" CssClass="TextoDetalle" Width="80%">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr id="filaFechaPeritaje" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaPeritaje" runat="server" CssClass="TextoEtiqueta" Text="Fecha Peritaje :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaPeritaje" runat="server" CssClass="TextoDetalle" MaxLength="10"
                                                                    ></dc:DateControl></td>
                                                        </tr>
                                                        <tr id="filaUbicacion" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblUbicacion" runat="server" CssClass="TextoEtiqueta" Text="Ubicacion :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlUbicacion" runat="server" CssClass="TextoDetalle" Width="80%">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr id="filaResultadoPeritaje" runat="server" visible="false">
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblResultadoPeritaje" runat="server" CssClass="TextoEtiqueta" Text="Resultado Peritaje :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlResultadoPeritaje" runat="server" CssClass="TextoDetalle"
                                                                    Width="80%">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblEntidadDependencia" runat="server" CssClass="TextoEtiqueta" Text="Entidad / Dependencia :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlEntidadDependencia" runat="server" CssClass="TextoDetalle"
                                                                    Width="80%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvEntidadDependencia" runat="server" ControlToValidate="ddlEntidadDependencia">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblNumeroDependencia" runat="server" CssClass="TextoEtiqueta" Text="Nro. Dependencia :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlNumeroDependencia" runat="server" CssClass="TextoDetalle"
                                                                    Width="30%">
                                                                </asp:DropDownList></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblFechaVencimientoFianza" runat="server" CssClass="TextoEtiqueta"
                                                                    Text="Fecha de Acto Procesal :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <dc:DateControl ID="calFechaActoProcesal" runat="server" CssClass="TextoDetalle"
                                                                    MaxLength="10" ></dc:DateControl>
                                                                <asp:RequiredFieldValidator ID="rfvFechaActoProcesal" runat="server" ControlToValidate="calFechaActoProcesal">*</asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblInstancia" runat="server" CssClass="TextoEtiqueta" Text="Instancia :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:DropDownList ID="ddlInstancia" runat="server" CssClass="TextoDetalle" Enabled="False"
                                                                    Width="30%">
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="rfvInstancia" runat="server" ControlToValidate="ddlInstancia">*</asp:RequiredFieldValidator>
                                                                <asp:Label ID="lblNivelInstancia" runat="server" CssClass="TextoEtiqueta"></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                                                                <asp:Label ID="lblObservacionActoProcesal" runat="server" CssClass="TextoEtiqueta"
                                                                    Text="Observacion :"></asp:Label></td>
                                                            <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                                                                <asp:TextBox ID="txtObservacionActoProcesal" runat="server" CssClass="TextoDetalle"
                                                                    Height="40px" MaxLength="2000" TextMode="MultiLine" Width="80%"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfvObservacionActoProcesa" runat="server" ControlToValidate="txtObservacionActoProcesal">*</asp:RequiredFieldValidator></td>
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
