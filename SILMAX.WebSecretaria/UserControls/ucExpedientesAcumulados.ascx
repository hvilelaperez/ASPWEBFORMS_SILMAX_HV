<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedientesAcumulados.ascx.vb"
    Inherits="UserControls_ucExpedientesAcumulados" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
            <tr>
                <td align="right" colspan="2">
                    <asp:Button ID="btnActualizarGrillaExpedientes" runat="server" CausesValidation="False"
                        OnClick="btnActualizarGrillaExpedientes_Click" Text="G.Expedientes" />
                    <asp:Button ID="btnAgregar" runat="server" CssClass="BotonEstandar" Text="Agregar" />
                    <asp:Button ID="btnEliminar" runat="server" CssClass="BotonEstandar" Text="Eliminar"
                        OnClick="btnEliminar_Click" /></td>
            </tr>
            <tr>
                <td align="right" colspan="2">
                    <asp:GridView ID="gvExpedientesEncontrados" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                        PageSize="6" Width="100%" OnRowDataBound="gvExpedientesEncontrados_RowDataBound">
                        <RowStyle CssClass="ItemGrilla" />
                        <Columns>
                            <asp:BoundField HeaderText="NRO.">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle Width="10%" VerticalAlign="Top" />
                                <FooterStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="expec_vNumeroExpediente" HeaderText="NUM. EXPEDIENTE">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle Width="15%" VerticalAlign="Top" HorizontalAlign="Center" />
                                <FooterStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField DataField="expec_vIdCodigoSilmax" HeaderText="CODIGO SILMAX">
                                <ItemStyle Width="15%" HorizontalAlign="Center" VerticalAlign="Top" />
                                <FooterStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                            <asp:BoundField HeaderText="ASUNTO" DataField="tablc_vDescripcion">
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Top" Width="60%" />
                                <FooterStyle HorizontalAlign="Center" />
                            </asp:BoundField>
                        </Columns>
                        <PagerStyle CssClass="PagerGrilla" />
                        <HeaderStyle CssClass="GrillaTituloInterior" />
                        <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                    </asp:GridView>
                    <asp:Label ID="lblResultadoExpedientesRelacionadosEncontrados" runat="server" CssClass="ResultadoBusqueda"
                        Visible="False"></asp:Label></td>
            </tr>
            <tr>
                <td align="right" colspan="2" style="width: 100%">
                    <input id="hIdExpediente" runat="server" name="hIdExpediente" style="width: 16px;
                        height: 16px; size: 1" type="hidden" />
                    <input id="hIdAreaGestion_TipoExpediente" runat="server" name="hIdAreaGestion_TipoExpediente"
                        style="width: 16px; height: 16px; size: 1" type="hidden" />
                    <input id="hGrillaIndicePaginaExpedienteRelacionado" runat="server" name="hGrillaIndicePaginaExpedienteRelacionado"
                        style="width: 16px; height: 16px; size: 1" type="hidden" /><input id="hCodigoExpedienteRelacionado"
                            runat="server" name="hCodigoExpedienteRelacionado" style="width: 16px; height: 16px;
                            size: 1" type="hidden" /><asp:Label ID="lblTotalRegistrosExpedientesRelacionadosEncontrados"
                                runat="server" CssClass="TextoNormal" Visible="False">TOTAL REGISTROS:&nbsp;</asp:Label></td>
            </tr>
            <tr>
                <td align="center" colspan="2" style="height: 5px">
                </td>
            </tr>
        </table>
    </ContentTemplate>
</asp:UpdatePanel>
