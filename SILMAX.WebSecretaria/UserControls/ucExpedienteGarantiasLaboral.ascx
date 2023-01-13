<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteGarantiasLaboral.ascx.vb" Inherits="UserControls_ucExpedienteGarantiasLaboral" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
   
    <tr>
        <td>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="conditional">
                <ContentTemplate>
                    <table cellpadding="0" cellspacing="0" width="100%" border="0">
                        <tr>
                            <td>
                                 <table border="0" class="TablaFilaEtiqueta" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 50%; text-align: left">
                                            <asp:Label ID="lblGarantia" CssClass="TextoNormalNegrita" runat="server" Text="Garantias"></asp:Label></td>
                                        <td style="width: 50%; text-align: right">
                                            <asp:Label ID="lblNumeroExpediente" CssClass="TextoNormal" runat="server" Text="Número de Expediente:"></asp:Label></td>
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
                                                <input id="hACEliminar" runat="server" name="hACEliminar" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" /><input id="hACModificar" runat="server" name="hACModificar"
                                                        style="width: 16px; height: 16px; size: 1" type="hidden" /><asp:Button ID="btnActualizarGrilla" CausesValidation="false" runat="server" Text="Refrescar"
                                                    CssClass="BotonEstandar" />
                                                <asp:Button ID="btnNuevo" CausesValidation="false" runat="server" Text="Nuevo" CssClass="BotonEstandar"
                                                     /><asp:Button ID="btnEliminar" CausesValidation="false" runat="server" Text="Eliminar"
                                                    CssClass="BotonEstandar" Visible="False"  />
                                            </td>
                                        </tr>
                                        <tr align="center" valign="top">
                                            <td style="width: 100%;">
                                                <asp:GridView ID="gvGarantia" runat="server" AllowPaging="True" AllowSorting="True"
                                                    AutoGenerateColumns="False" Width="100%" PageSize="6">
                                                    <PagerSettings PageButtonCount="15" />
                                                    <RowStyle CssClass="ItemGrilla" />
                                                    <PagerStyle CssClass="PagerGrilla" />
                                                    <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                    <Columns>
                                                        <asp:BoundField HeaderText="NRO">
                                                            <ItemStyle Width="5%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Tipo Garantia" SortExpression="Garantia" DataField="Garantia">
                                                            <ItemStyle Width="25%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Nro. Garantia" SortExpression="eatgc_vNumeroFianza" DataField="eatgc_vNumeroFianza">
                                                            <ItemStyle Width="25%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Monto Garantia" SortExpression="eatgc_nMontoFianza" DataField="eatgc_nMontoFianza"
                                                            ApplyFormatInEditMode="True" DataFormatString="{0:###,###,###.00}" HtmlEncode="False">
                                                            <ItemStyle Width="25%" Height="20px" HorizontalAlign="Right" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Fecha Vencimiento" SortExpression="eatgc_dFechaVencimientoFianza"
                                                            DataField="eatgc_dFechaVencimientoFianza" ApplyFormatInEditMode="True" HtmlEncode="False"
                                                            DataFormatString="{0:dd/MM/yyyy}">
                                                            <ItemStyle Width="25%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="IdES" SortExpression="ategc_iIdAreaGestion_TipoExpediente_Garantia"
                                                            DataField="ategc_iIdAreaGestion_TipoExpediente_Garantia" Visible="False"></asp:BoundField>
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
                                            <td style="width: 100%;" align="right" id="hIdES">
                                                <input id="hIdAreaGestion_TipoExpediente" style="width: 16px; height: 16px; size: 1"
                                                    type="hidden" name="hIdAreaGestion_TipoExpediente" runat="server" />
                                                <input id="hIdExpedienteTipoExpedienteGarantia" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" name="hIdExpedienteTipoExpedienteGarantia" runat="server" />
                                                <input id="hCodigoExpedienteGarantia" style="width: 16px; height: 16px; size: 1"
                                                    type="hidden" name="hCodigoExpedienteGarantia" runat="server" />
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
                        <tr style="height: 10px">
                            <td>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>

