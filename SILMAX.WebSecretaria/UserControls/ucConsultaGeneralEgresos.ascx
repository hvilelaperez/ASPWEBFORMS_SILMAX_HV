<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucConsultaGeneralEgresos.ascx.vb" Inherits="UserControls_ucConsultaGeneralEgresos" %>
<%@ Register Src="ucRegiones.ascx" TagName="ucRegiones" TagPrefix="uc1" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ew" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
    <tr>
        <td style="width: 100%">
            <table border="0" cellpadding="1" cellspacing="2" style="width: 100%">
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%; height: 15px" valign="top">
                        <asp:Label ID="lblMateria" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%; height: 15px" valign="top">
                        <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                             Width="300px">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvArea" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%; height: 15px" valign="top">
                        <asp:Label ID="lblDemandanteDemandado" runat="server" CssClass="TextoEtiqueta" Text="Numero Expediente:"></asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%; height: 15px" valign="top">
                        <asp:TextBox ID="txtNumeroExpediente" runat="server" CssClass="TextoEstandar" MaxLength="20"
                            Width="300px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%; height: 15px" valign="top">
                        <asp:Label ID="lblTipoExpediente" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%; height: 15px" valign="top">
                        <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            OnSelectedIndexChanged="ddlTipoExpediente_SelectedIndexChanged" Width="300px">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente">*</asp:RequiredFieldValidator></td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%; height: 15px" valign="top">
                        <asp:Label ID="lblFechaRegistro" runat="server" CssClass="TextoEtiqueta">Fecha Registro:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%; height: 15px" valign="top">
                        <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label><ew:calendarpopup
                            id="calFechaInicio" runat="server" buttonstyle-cssclass="BotonCalendario" cleardatetext="Limpiar Fecha"
                            gototodaytext="Hoy:" nullable="True" nullablelabeltext="Seleccione fecha inicio"
                            showcleardate="True" showgototoday="True" text="..." textboxlabelstyle-cssclass="TextoEstandar"
                            width="25%"> <CLEARDATESTYLE CssClass="TextoDetalle" /><TEXTBOXLABELSTYLE CssClass="TextoEstandar" /><BUTTONSTYLE CssClass="BotonCalendario" /></ew:calendarpopup><asp:Label
                                ID="Label3" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label><ew:calendarpopup
                                    id="calFechaFin" runat="server" buttonstyle-cssclass="BotonCalendario" cleardatetext="Limpiar Fecha"
                                    gototodaytext="Hoy:" nullable="True" nullablelabeltext="Seleccione fecha inicio"
                                    showcleardate="True" showgototoday="True" text="..." textboxlabelstyle-cssclass="TextoEstandar"
                                    width="25%"> <CLEARDATESTYLE CssClass="TextoDetalle" /><TEXTBOXLABELSTYLE CssClass="TextoEstandar" /><BUTTONSTYLE CssClass="BotonCalendario" /></ew:calendarpopup></td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" rowspan="1" style="width: 15%; height: 17px"
                        valign="top">
                        <asp:Label ID="lblModalidad" runat="server" CssClass="TextoEtiqueta" Text="Modalidad:"></asp:Label></td>
                    <td class="TablaColumnaDetalle" rowspan="1" style="width: 35%; height: 17px" valign="top">
                        <asp:DropDownList ID="ddlModalidad" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            OnSelectedIndexChanged="ddlModalidad_SelectedIndexChanged" Width="300px">
                        </asp:DropDownList></td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%; height: 17px" valign="top">
                        <asp:Label ID="lblTipo" runat="server" CssClass="TextoEtiqueta" Text="Tipo:"></asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%; height: 17px" valign="top">
                        <asp:DropDownList ID="ddlTipo" runat="server" CssClass="TextoEstandar" Width="306px">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%" valign="top">
                        <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                    <td class="TablaColumnaDetalle" colspan="3" style="width: 85%" valign="top">
                        <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="805px">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%" valign="top">
                        <asp:Label ID="lblEstado" runat="server" CssClass="TextoEtiqueta">Estado:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%" valign="top">
                        <asp:DropDownList ID="ddlEstado" runat="server" CssClass="TextoEstandar" Width="300px">
                        </asp:DropDownList></td>
                    <td align="right" class="TablaColumnaDetalle" style="width: 15%" valign="top">
                    </td>
                    <td align="right" class="TablaColumnaDetalle" style="width: 35%" valign="top">
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="4" valign="top">
                                    <asp:Button ID="btnConsultar" runat="server" CssClass="BotonEstandarPrincipal" OnClick="btnConsultar_Click"
                                        Text="Consultar" Width="80px" />
                        <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                        OnClick="btnLimpiar_Click" Text="Limpiar" Width="80px" /></td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td style="width: 100%">
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr>
                    <td style="width: 100%" valign="top">
                        <!-- Grilla -->
                        <table id="Table3" border="0" cellpadding="0" cellspacing="0" width="100%">
                            <tr align="center" valign="top">
                                <td style="width: 100%">
                                    <asp:GridView ID="gridConsultaEgresos" runat="server" AllowPaging="True"
                                        AutoGenerateColumns="False" OnPageIndexChanging="gridConsultaEgresos_PageIndexChanging"
                                        OnRowDataBound="gridConsultaEgresos_RowDataBound" Width="100%">
                                        <PagerSettings PageButtonCount="15" />
                                        <RowStyle CssClass="ItemGrilla" />
                                        <PagerStyle CssClass="PagerGrilla" />
                                        <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                        <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                        <Columns>
                                            <asp:BoundField HeaderText="NRO">
                                                <ItemStyle Width="2%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="expec_vIdCodigoSilmax" HeaderText="COD. SILMAX" SortExpression="expec_vIdCodigoSilmax">
                                                <ItemStyle Height="20px" HorizontalAlign="Left" Width="10%" />
                                            </asp:BoundField>
                                            <asp:TemplateField HeaderText="NRO. EXPEDIENTE" SortExpression="expec_vNumeroExpediente">
                                                <ItemStyle Height="20px" HorizontalAlign="Left" Width="10%" />
                                                <ItemTemplate>
                                                    <asp:HyperLink ID="LinkVerExpediente" runat="server" Target="_blank"></asp:HyperLink>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="tablc_vDescripcion_Modalidad" HeaderText="MODALIDAD" SortExpression="tablc_vDescripcion_Modalidad">
                                                <ItemStyle Height="20px" HorizontalAlign="Left" Width="20%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="tablc_vDescripcion_TipoEgreso" HeaderText="TIPO EGRESO"
                                                SortExpression="tablc_vDescripcion_TipoEgreso">
                                                <ItemStyle Height="20px" HorizontalAlign="Left" Width="18%" />
                                            </asp:BoundField>
                                            <asp:BoundField ApplyFormatInEditMode="True" DataField="eamec_dFechaRegistra" DataFormatString="{0:dd/MM/yyyy}"
                                                HeaderText="FECHA REGISTRO" HtmlEncode="False" SortExpression="eamec_dFechaRegistra">
                                                <ItemStyle Height="20px" HorizontalAlign="Left" Width="10%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="eamec_nMontoEgreso" HeaderText="MONTO" SortExpression="eamec_nMontoEgreso">
                                                <ItemStyle Height="20px" HorizontalAlign="Left" Width="12%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="tablc_vDescripcion_EstadoPago" HeaderText="ESTADO" SortExpression="tablc_vDescripcion_EstadoPago" />
                                            <asp:BoundField ApplyFormatInEditMode="True" DataField="eamec_dFechaLiquidacionPago"
                                                DataFormatString="{0:dd/MM/yyyy}" HeaderText="FECHA LIQUIDACION" HtmlEncode="False"
                                                SortExpression="eamec_dFechaLiquidacionPago" />
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" style="width: 100%">
                                    <input id="hCodigo" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                        size: 1" type="hidden" />
                                    <input id="hCodigoAreaGestionTipoExpediente" runat="server" name="hCodigoAreaGestionTipoExpediente"
                                        style="width: 16px; height: 16px; size: 1" type="hidden" />
                                    <input id="hNumeroExpediente" runat="server" name="hNumeroExpediente" style="width: 16px;
                                        height: 16px; size: 1" type="hidden" />
                                    <input id="hGrillaIndicePagina" runat="server" name="hGrillaIndicePagina" style="width: 16px;
                                        height: 16px; size: 1" type="hidden" />
                                    <input id="hGrillaColumnaOrdenamiento" runat="server" name="hGrillaIndicePagina"
                                        style="width: 16px; height: 16px; size: 1" type="hidden" />
                                    <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="center" style="height: 26px">
                                    <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label></td>
                            </tr>
                        </table>
                        <!-- Fin Grilla -->
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>