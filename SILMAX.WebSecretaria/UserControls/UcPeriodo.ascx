<%@ Control Language="VB" AutoEventWireup="false" CodeFile="UcPeriodo.ascx.vb" Inherits="UserControls_UcPeriodo" %>
<%@ Register Src="ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc1" %>
<asp:UpdatePanel ID="UpTAB" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
           <tr>
                <td style="width: 100%;">
                    <asp:MultiView ID="mvTAB" runat="server" ActiveViewIndex="0">
                        <asp:View ID="vTab1" runat="server">
                            <table cellpadding="0" cellspacing="0" border="0" style="width: 100%;">
                                <tr valign="top">
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                        <!-- Titulo de la tabla -->
                                                        <!-- Seccion de Filtros -->
                                                        <tr>
                                                            <td>
                                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                    <tr>
                                                                        <td align="right" style="height: 25px">
                                                                        <input id="hiUsuarioElimina" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                                                                                    size: 1" type="hidden" />
                                                                            <input id="hiPeriodo" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                                                                                    size: 1" type="hidden" />

                                                                            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="BotonEstandar" />
                                                                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="BotonEstandar" />
                                                                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="BotonEstandar" OnClick="btnEliminar_Click" /></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%;">
                                                                                <tr>
                                                                                    <td align="center" style="width: 100%; text-align: right" valign="bottom">
                                                                                        <br />
                                                                                        <asp:UpdatePanel ID="UpdatePanelGrilla" runat="server" UpdateMode="Conditional">
                                                                                            <ContentTemplate>
                                                                                                <table id="Table3" border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                                                    <tr align="center" valign="top">
                                                                                                        <td>
                                                                                                            <asp:GridView ID="gridv" runat="server" AllowSorting="True" Width="100%"
                                                                                                                AutoGenerateColumns="False">
                                                                                                                <FooterStyle CssClass="FooterGrilla" />
                                                                                                                <Columns>
                                                                                                                    <asp:BoundField HeaderText="NRO">
                                                                                                                        <ItemStyle Width="2%" />
                                                                                                                    </asp:BoundField>
                                                                                                                    <asp:BoundField DataField="peric_vNombrePeriodo" HeaderText="Nombre Periodo">
                                                                                                                        <ItemStyle HorizontalAlign="Left" Width="30%" />
                                                                                                                    </asp:BoundField>
                                                                                                                    <asp:BoundField DataField="Descripcion" HeaderText="Descripcion" />
                                                                                                                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                                                                                                                    <asp:BoundField DataField="Estado_Registro" HeaderText="Estado Registro" />
                                                                                                                </Columns>
                                                                                                                <RowStyle CssClass="ItemGrilla" />
                                                                                                                <PagerStyle CssClass="PagerGrilla" />
                                                                                                                <HeaderStyle CssClass="GrillaTitulo"/>
                                                                                                                <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                                                                            </asp:GridView>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td align="right" style="width: 100%">
                                                                                                            <input id="hCodigo" runat="server" name="hCodigo" style="width: 16px;
                                                                                                                size: 1; height: 13px;" type="hidden" /><input id="hGrillaIndicePagina" runat="server" name="hGrillaIndicePagina"
                                                                                                                    style="width: 16px; height: 16px; size: 1" type="hidden" /><input id="hGrillaColumnaOrdenamiento"
                                                                                                                        runat="server" name="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1"
                                                                                                                        type="hidden" /><asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoEtiqueta"
                                                                                                                            Visible="False">TOTAL REGISTROS:&nbsp;</asp:Label><asp:Label ID="lblTotalBdRegistro"
                                                                                                                                runat="server" CssClass="TextoEtiqueta" Visible="False">0.0</asp:Label></td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td align="center" style="width: 100%">
                                                                                                            <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label></td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </ContentTemplate>
                                                                                            <Triggers>
                                                                                                <asp:AsyncPostBackTrigger ControlID="btnActualizar" />
                                                                                                <asp:AsyncPostBackTrigger ControlID="btnNuevo" />
                                                                                                <asp:AsyncPostBackTrigger ControlID="btnEliminar" />
                                                                                            </Triggers>
                                                                                        </asp:UpdatePanel>
                                                                                        &nbsp;</td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="center" style="width: 100%; text-align: right">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 100%" valign="top">
                                                                                        <!-- Grilla -->
                                                                                        &nbsp;<!-- Fin Grilla --></td>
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
                        </asp:View>
                        &nbsp;
                    </asp:MultiView>
                </td>
            </tr>
        </table>
    </ContentTemplate>
</asp:UpdatePanel>
