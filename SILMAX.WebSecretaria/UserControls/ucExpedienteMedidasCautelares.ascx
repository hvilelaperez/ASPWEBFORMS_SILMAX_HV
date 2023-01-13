<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteMedidasCautelares.ascx.vb"
    Inherits="UserControls_ucExpedienteMedidasCautelares" %>
<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; vertical-align: top">
    
    <tr valign="top">
        <td>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <contenttemplate>
                    <table id="tbGrilla" width="100%" border="0" cellpadding="0" cellspacing="0">
                        <tr>
                            <td>
                               <table border="0" class="TablaFilaEtiqueta" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 50%; text-align: left">
                                            <asp:Label ID="lblMedidasCautelares" CssClass="TextoNormalNegrita" runat="server"
                                                Text="Medidas Cautelares"></asp:Label></td>
                                        <td style="width: 50%; text-align: right">
                                            <asp:Label ID="lblNumeroExpediente" CssClass="TextoNormal" runat="server" Text="Número de Expediente:"></asp:Label></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr valign="top">
                            <td>
                                <asp:Panel ID="pnlGrilla" runat="server" Width="100%" Visible="true">
                                    <table cellpadding="0" cellspacing="0" width="100%" style="text-align: left" border="0">
                                        <tr valign="top">
                                            <td>
                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                    <tr>
                                                        <td style="width: 50%; text-align: right">
                                                            <asp:Label ID="lblTipo" CssClass="TextoEtiqueta" runat="server" Text="Tipo:"></asp:Label></td>
                                                        <td style="width: 50%; text-align: left">
                                                            <asp:DropDownList ID="ddlTipoMedida" runat="server" CssClass="TextoDetalle" AutoPostBack="True"
                                                                Width="190">
                                                            </asp:DropDownList><input id="hiIdAreaGestionTipoExpedienteMedidaCautelar" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                    name="hiIdAreaGestionTipoExpedienteMedidaCautelar" runat="server" /></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr align="center" valign="top">
                                            <td style="width: 100%; text-align: right">
                                                <input id="hACEliminar" runat="server" name="hACEliminar" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" />
                                                    <input id="hACModificar" runat="server" name="hACModificar"
                                                        style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                        <asp:Button ID="btnActualizarGrilla" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                                                    OnClick="btnActualizarGrilla_Click" Text="Refrescar" Width="80px" />
                                                    <asp:Button ID="btnNuevo" runat="server" CssClass="BotonEstandar" Text="Nuevo" 
                                                    CausesValidation="False" Width="80px" />
                                                    <asp:Button ID="btnEliminar" runat="server" CssClass="BotonEstandar" Text="Eliminar"
                                                     CausesValidation="False" Visible="False" Width="80px" />
                                            </td>
                                        </tr>
                                        <tr align="center" valign="top">
                                            <td style="width: 100%;" valign="top">
                                                <asp:GridView ID="gvMedidasCautelares" runat="server" AllowPaging="True" AllowSorting="True"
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
                                                        <asp:BoundField DataField="tablc_vDescripcion" HeaderText="Tipo" SortExpression="tablc_vDescripcion">
                                                            <ItemStyle Width="25%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="descripcion" SortExpression="eatmc_vDescripcion" DataField="eatmc_vDescripcion">
                                                            <ItemStyle Width="50%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="moneda" HeaderText="Tipo Moneda" SortExpression="moneda">
                                                            <ItemStyle Width="10%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField ApplyFormatInEditMode="True" DataField="eatmc_nMontoOrdenado" HeaderText="Monto"
                                                            HtmlEncode="False" SortExpression="eatmc_nMontoOrdenado" DataFormatString="{0:###,###,###.00}">
                                                            <ItemStyle Width="10%" Height="20px" HorizontalAlign="Right" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Fecha" SortExpression="eatmc_dFechaMedidaCautelar" DataField="eatmc_dFechaMedidaCautelar"
                                                            ApplyFormatInEditMode="True" HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy}">
                                                            <ItemStyle Width="100px" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="MOD.">
                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="imgBtnModificar" runat="server" ImageUrl="~/Images/body/icons/Modificar.png"
                                                                    ToolTip="Modificar el registro" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                                <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 100%;" align="right" id="hIdES">
                                                <input id="hIdExpediente" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                    name="hIdExpediente" runat="server" />
                                                <input id="hidAreaGestion_TipoExpediente" style="width: 16px; height: 16px; size: 1"
                                                    type="hidden" name="hidAreaGestion_TipoExpediente" runat="server" />
                                                <input id="hCodigo" style="width: 16px; height: 16px; size: 1" type="hidden" name="hCodigo"
                                                    runat="server" />
                                                <input id="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                    name="hGrillaIndicePagina" runat="server" />
                                                <input id="hGrillaColumnaOrdenamiento" style="width: 16px; height: 16px; size: 1"
                                                    type="hidden" name="hGrillaColumnaOrdenamiento" runat="server" />
                                                <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:0.0</asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </td>
                        </tr>
                        <tr style="height: 10px">
                            <td>
                            </td>
                        </tr>
                    </table>
                </contenttemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
