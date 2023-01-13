<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteActosProcesalesResoluciones.ascx.vb"
    Inherits="UserControls_ucExpedienteActosProcesalesResoluciones" %>
<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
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
                                        <td style="width: 100%; text-align: left">
                                            <asp:Label ID="lblActosProcesales" CssClass="TextoNormalNegrita" runat="server" Text="Resolucion de los Actos Procesales"></asp:Label></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr align="center" valign="top">
                            <td style="width: 100%; text-align: right">
                                <input id="hACNuevo" runat="server" name="hACNuevo" style="width: 16px; height: 16px;
                                    size: 1" type="hidden" />
                                <input id="hACEliminar" runat="server" name="hACEliminar" style="width: 16px; height: 16px;
                                    size: 1" type="hidden" /><input id="hACModificar" runat="server" name="hACModificar"
                                        style="width: 16px; height: 16px; size: 1" type="hidden" /><asp:Button ID="btnActualizarGrilla"
                                            runat="server" CausesValidation="False" Text="Refrescar" /><asp:Button ID="btnNuevo"
                                                CausesValidation="false" Visible="false" runat="server" Text="Nuevo" CssClass="BotonEstandar" /><asp:Button
                                                    ID="btnEliminar" CausesValidation="false" runat="server" Text="Eliminar" CssClass="BotonEstandar"
                                                    Visible="False" />
                            </td>
                        </tr>
                        <tr align="center" valign="top">
                            <td style="width: 100%;">
                                <asp:GridView ID="gvActoProcesalResolucion" runat="server" AllowPaging="True" AllowSorting="True"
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
                                        <asp:BoundField DataField="TipoResolucion" HeaderText="TIPO RESOLUCION" SortExpression="TipoResolucion">
                                            <ItemStyle Width="20%" Height="20px" HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="atarc_dFechaResolucion" HeaderText="FECHA RESOLUCION"
                                            SortExpression="atarc_dFechaResolucion" ApplyFormatInEditMode="True" HtmlEncode="False"
                                            DataFormatString="{0:dd/MM/yyyy}">
                                            <ItemStyle Width="20%" Height="20px" HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="FECHA NOTIFICACION" ApplyFormatInEditMode="True" HtmlEncode="False"
                                            DataField="atarc_dFechaNotificacion" SortExpression="atarc_dFechaNotificacion"
                                            DataFormatString="{0:dd/MM/yyyy}">
                                            <ItemStyle Width="20%" Height="20px" HorizontalAlign="Center" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="RESULTADO REAL" DataField="etarc_vresultadoreal" SortExpression="etarc_vresultadoreal">
                                            <ItemStyle Width="25%" Height="20px" HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField HeaderText="CONSENTIDA" DataField="etarc_vIndResolucionConsentida"
                                            SortExpression="etarc_vIndResolucionConsentida">
                                            <ItemStyle Width="25%" Height="20px" HorizontalAlign="Center" />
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
                            <td style="width: 100%;" align="right" id="hIdES">
                                <input id="hCodigoInstanciaActual" style="width: 16px; height: 16px; size: 1" type="hidden"
                                    name="hCodigoInstanciaActual" runat="server" />
                                <input id="hCodigoInstanciaNueva" style="width: 16px; height: 16px; size: 1" type="hidden"
                                    name="hCodigoInstanciaNueva" runat="server" />
                                <input id="hCodigoExpediente" style="width: 16px; height: 16px; size: 1" type="hidden"
                                    name="hCodigoExpediente" runat="server" />
                                <input id="hCodigoTipoResolucion" style="width: 16px; height: 16px; size: 1" type="hidden"
                                    name="hCodigoTipoResolucion" runat="server" />
                                <input id="hCodigoAreaGestion_TipoExpediente" style="width: 16px; height: 16px; size: 1"
                                    type="hidden" name="hCodigoAreaGestion_TipoExpediente" runat="server" />
                                <input id="hCodigoActoProcesalResolucion" style="width: 16px; height: 16px; size: 1"
                                    type="hidden" name="hCodigoActoProcesalResolucion" runat="server" />
                                <input id="hCodigo" style="width: 16px; height: 16px; size: 1" type="hidden" name="hCodigo"
                                    runat="server" />
                                <input id="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1" type="hidden"
                                    name="hGrillaIndicePagina" runat="server" />
                                <input id="hGrillaColumnaOrdenamiento" style="width: 16px; height: 16px; size: 1"
                                    type="hidden" name="hGrillaColumnaOrdenamiento" runat="server" />
                                <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
