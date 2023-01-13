<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteHonorariosEspeciales.ascx.vb"
    Inherits="UserControls_ucExpedienteHonorariosEspeciales" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; vertical-align: top">
   
    <tr valign="top">
        <td>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="conditional">
                <ContentTemplate>
                    <table width="100%" border="0" cellpadding="0" cellspacing="0">
                        <tr>
                            <td>
                                <table border="0" class="TablaFilaEtiqueta" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 50%; text-align: left">
                                            <asp:Label ID="lblHonorariosEspeciales" CssClass="TextoNormalNegrita" runat="server"
                                                Text="Honorarios Especiales"></asp:Label></td>
                                        <td style="width: 50%; text-align: right">
                                            <asp:Label ID="lblNumeroExpediente" CssClass="TextoNormal" runat="server" Text="Número de Expediente:"></asp:Label></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr valign="top">
                            <td align="center">
                                <asp:Panel ID="pnlGrilla" runat="server" Width="100%" Visible="true">
                                    <table cellpadding="0" cellspacing="0" width="100%" style="text-align: left" border="0">
                                        <tr align="center" valign="top">
                                            <td style="width: 100%; text-align: right">
                                                <input id="hACEliminar" runat="server" name="hACEliminar" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" /><input id="hACModificar" runat="server" name="hACModificar"
                                                        style="width: 16px; height: 16px; size: 1" type="hidden" /><asp:Button ID="btnActualizarGrilla" runat="server" CausesValidation="false" Text="Refrescar" /><asp:Button ID="btnNuevo" runat="server" CssClass="BotonEstandar" Text="Nuevo" 
                                                    CausesValidation="False" /><asp:Button ID="btnEliminar" runat="server" CssClass="BotonEstandar" Text="Eliminar"
                                                     CausesValidation="False" />
                                            </td>
                                        </tr>
                                        <tr align="center" valign="top">
                                            <td style="width: 100%" valign="top">
                                                <asp:GridView ID="gvHonorariosEspeciales" runat="server" AllowPaging="True" AllowSorting="True"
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
                                                        <asp:BoundField DataField="asesc_vNombreAsesor" HeaderText="Asesor" SortExpression="asesc_vNombreAsesor">
                                                            <ItemStyle Width="20%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Concepto" SortExpression="eahec_vConcepto" DataField="eahec_vConcepto">
                                                            <ItemStyle Width="30%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Monto Total" SortExpression="eahec_nMontoAcordado" DataField="eahec_nMontoAcordado"
                                                            DataFormatString="{0:###,###,###.00}">
                                                            <ItemStyle Width="10%" Height="20px" HorizontalAlign="Right" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Moneda" DataField="MONEDA" SortExpression="MONEDA">
                                                            <ItemStyle Width="5%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="FORMAPAGO" HeaderText="Modalidad de Pago" SortExpression="FORMAPAGO">
                                                            <ItemStyle Width="15%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="ESTADOPAGO" HeaderText="Estado de Pago" SortExpression="ESTADOPAGO">
                                                            <ItemStyle Width="20%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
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
                                            <td style="width: 100%" align="right" id="hIdES">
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
                                                <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:</asp:Label>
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
