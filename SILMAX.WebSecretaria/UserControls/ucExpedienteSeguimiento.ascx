<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteSeguimiento.ascx.vb"
    Inherits="UserControls_ucExpedienteSeguimiento" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; vertical-align: top">
   
    <tr>
        <td valign="top">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table cellpadding="0" cellspacing="0" id="tbGrilla" width="100%" border="0">
                        <tr>
                            <td>
                                <table border="0" class="TablaFilaEtiqueta" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 50%; text-align: left">
                                            <asp:Label ID="lbSeguimiento" CssClass="TextoNormalNegrita" runat="server" Text="Seguimiento"></asp:Label></td>
                                        <td style="width: 50%; text-align: right">
                                            <asp:Label ID="lblNumeroExpediente" CssClass="TextoNormal" runat="server" Text="Número de Expediente:"></asp:Label></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr valign="top">
                            <td>
                                <asp:Panel ID="pnlGrilla" runat="server" Width="100%" Visible="true">
                                    <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                        <tr align="center" valign="top">
                                            <td style="width: 100%; text-align: right"><input id="hACEliminar" style="width: 16px; height: 16px; size: 1" type="hidden" name="hACEliminar"
                                                    runat="server" /><input id="hACModificar" style="width: 16px; height: 16px; size: 1" type="hidden" name="hACModificar"
                                                    runat="server" /><asp:Button ID="btnActualizarGrilla" runat="server" CausesValidation="False"
                                                    Text="Refrescar"/>
                                                <asp:Button ID="btnPanel" CausesValidation="false" Height="0" Width="0" runat="server"
                                                    CssClass="BotonEstandar" Text="Panel" />
                                                <asp:Button ID="btnNuevo" CausesValidation="false" runat="server" Text="Nuevo" CssClass="BotonEstandar"
                                                     />
                                                <asp:Button ID="btnEliminar" CausesValidation="false" runat="server" Text="Eliminar"
                                                    CssClass="BotonEstandar" Visible="False"  />
                                            </td>
                                        </tr>
                                        <tr align="center" valign="top">
                                            <td style="width: 100%;">
                                                <asp:GridView ID="gvSeguimiento" runat="server" AllowPaging="True" AllowSorting="True"
                                                    AutoGenerateColumns="False" PageSize="6" Width="100%">
                                                    <PagerSettings PageButtonCount="15" />
                                                    <PagerStyle CssClass="PagerGrilla" />
                                                    <RowStyle CssClass="ItemGrilla" />
                                                    <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                    <Columns>
                                                        <asp:BoundField HeaderText="NRO">
                                                            <ItemStyle Width="5%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="descripcion" SortExpression="exsec_vDescripcionSeguimiento"
                                                            DataField="exsec_vDescripcionSeguimiento">
                                                            <ItemStyle Width="80%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Fecha" SortExpression="exsec_dFechaSeguimiento" DataField="exsec_dFechaSeguimiento"
                                                            DataFormatString="{0:dd/MM/yyyy}" ApplyFormatInEditMode="True" HtmlEncode="False">
                                                            <ItemStyle Width="15%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="IdES" SortExpression="exsec_iIdExpediente_Seguimiento"
                                                            DataField="exsec_iIdExpediente_Seguimiento" Visible="False"></asp:BoundField>
                                                        <asp:TemplateField HeaderText="MOD.">
                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="imgBtnModificar" runat="server" ImageUrl="~/Images/body/icons/Modificar.png"
                                                                    ToolTip="Modificar el registro" />
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Center" Width="50px" />
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                                <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 100%;" align="right">
                                                <input id="hCodigoExpedienteSeguimiento" style="width: 16px; height: 16px; size: 1"
                                                    type="hidden" name="hCodigoExpedienteSeguimiento" runat="server" />
                                                <input id="hCodigo" style="width: 16px; height: 16px; size: 1" type="hidden" name="hCodigo"
                                                    runat="server" />
                                                <input id="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                    name="hGrillaIndicePagina" runat="server" />
                                                <input id="hGrillaColumnaOrdenamiento" style="width: 16px; height: 16px; size: 1"
                                                    type="hidden" name="hGrillaIndicePagina" runat="server" />
                                                <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>&nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </td>
                        </tr>
                        <tr valign="top" style="height: 10px">
                            <td align="center" style="height: 10px">
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
