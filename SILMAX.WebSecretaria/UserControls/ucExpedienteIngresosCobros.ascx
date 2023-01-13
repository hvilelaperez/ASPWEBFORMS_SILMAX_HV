<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteIngresosCobros.ascx.vb"
    Inherits="UserControls_ucExpedienteIngresosCobros" %>
<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
    <tr>
        <td>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table id="tbGrilla" cellpadding="0" cellspacing="0" width="100%" border="0">
                        <tr>
                            <td>
                                <table border="0" class="TablaFilaEtiqueta" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 100%; text-align: left">
                                            <asp:Label ID="lblIngreso" CssClass="TextoNormalNegrita" runat="server" Text="Recuperos"></asp:Label></td>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Panel ID="pnlGrilla" runat="server" Width="100%" Visible="true">
                                    <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                        <tr align="center" valign="top">
                                            <td style="width: 100%; text-align: right">
                                                <input id="hACNuevo" runat="server" name="hACNuevo" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" />
                                                <input id="hACEliminar" runat="server" name="hACEliminar" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" /><input id="hACModificar" runat="server" name="hACModificar"
                                                        style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                <asp:Button ID="btnActualizarGrilla" runat="server" CausesValidation="False" Text="Refrescar" />
                                                <asp:Button ID="btnNuevo" runat="server" CssClass="BotonEstandar" Text="Nuevo" />
                                                <asp:Button ID="btnEliminar" runat="server" CssClass="BotonEstandar" Text="Eliminar"
                                                    Visible="False" />
                                            </td>
                                        </tr>
                                        <tr align="center" valign="top">
                                            <td style="width: 100%">
                                                <asp:GridView ID="gridv" runat="server" AllowPaging="True" AllowSorting="True" Width="100%"
                                                    AutoGenerateColumns="False">
                                                    <FooterStyle CssClass="FooterGrilla" />
                                                    <Columns>
                                                        <asp:BoundField HeaderText="NRO">
                                                            <ItemStyle Width="2%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros"
                                                            HeaderText="ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros"
                                                            Visible="False" />
                                                        <asp:BoundField DataField="TABLC_VDESCRIPCIONDP" HeaderText="TIPO DOCUMENTO" SortExpression="TABLC_VDESCRIPCIONDP" />
                                                        <asp:BoundField DataField="ettcc_vNumeroDocumento" HeaderText="NRO. DOCUMENTO" SortExpression="ettcc_vNumeroDocumento" />
                                                        <asp:BoundField ApplyFormatInEditMode="True" DataField="ettcc_dFechaPago" DataFormatString="{0:dd/MM/yyyy}"
                                                            HeaderText="FECHA PAGO" HtmlEncode="False" SortExpression="ettcc_dFechaPago" />
                                                        <asp:BoundField DataField="TABLC_VDESCRIPCIONM" HeaderText="MONEDA" SortExpression="TABLC_VDESCRIPCIONM" />
                                                        <asp:BoundField ApplyFormatInEditMode="True" DataField="ettcc_nMontoPago" DataFormatString="{0:###,###,###.00}"
                                                            HeaderText="MONTO PAGO" HtmlEncode="False" SortExpression="ettcc_nMontoPago" />
                                                        <asp:BoundField DataField="ettcc_dFechaRegistra" HeaderText="ettcc_dFechaRegistra"
                                                            Visible="False" />
                                                        <asp:TemplateField HeaderText="MOD.">
                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="imgBtnModificar" runat="server" ImageUrl="~/Images/body/icons/Modificar.png"
                                                                    ToolTip="Modificar el registro" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <RowStyle CssClass="ItemGrilla" />
                                                    <PagerStyle CssClass="PagerGrilla" />
                                                    <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                </asp:GridView>
                                                <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td style="width: 100%" align="right" id="hIdES">
                                                <input id="hEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso" runat="server"
                                                    name="hEttic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso" style="width: 16px;
                                                    height: 16px; size: 1" type="hidden" />
                                                <input id="hFechaRegistro" runat="server" name="hFechaRegistro" style="width: 16px;
                                                    height: 16px; size: 1" type="hidden" />
                                                <input id="hCodigo" runat="server" name="hCodigo2" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" />
                                                <input id="hGrillaIndicePagina" runat="server" name="hGrillaIndicePagina2" style="width: 16px;
                                                    height: 16px; size: 1" type="hidden" />
                                                <input id="hGrillaColumnaOrdenamiento" runat="server" name="hGrillaIndicePagina"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoEtiqueta" Visible="False">TOTAL REGISTROS:</asp:Label><asp:Label
                                                    ID="lblTotalBdRegistro" runat="server" CssClass="TextoEtiqueta" Visible="False">0.0</asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
