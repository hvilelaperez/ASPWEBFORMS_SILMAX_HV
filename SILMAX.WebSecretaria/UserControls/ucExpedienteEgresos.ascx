<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteEgresos.ascx.vb"
    Inherits="UserControls_ucExpedienteEgresos" %>
<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; vertical-align: top">
    <tr>
        <td>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="conditional">
                <ContentTemplate>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                        <tr>
                            <td>
                                <table border="0" class="TablaFilaEtiqueta" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 50%; text-align: left">
                                            <asp:Label ID="Label1" CssClass="TextoNormalNegrita" runat="server" Text="Egresos"></asp:Label></td>
                                        <td style="width: 50%; text-align: right">
                                            <asp:Label ID="lblnumeroexpediente" runat="server" CssClass="TextoNormal"></asp:Label></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 100%; text-align: center">
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 60%; text-align: center">
                                            <asp:Label ID="lblModalidad" runat="server" Text="Modalidad :" CssClass="TextoEtiqueta"></asp:Label><asp:DropDownList
                                                ID="ddlModalidad" runat="server" CssClass="TextoDetalle" AutoPostBack="True"
                                                Width="30%">
                                            </asp:DropDownList><input id="hCodigoModalidadEgreso" style="width: 15px; height: 15px;
                                                size: 1;" type="hidden" name="hCodigoModalidadEgreso" runat="server" />
                                            <input id="hTextoModalidadEgreso" style="width: 15px; height: 15px; size: 1;" type="hidden"
                                                name="hTextoModalidadEgreso" runat="server" /></td>
                                        <td style="width: 40%; text-align: right">
                                            <input id="hACNuevo" runat="server" name="hACNuevo" style="width: 16px; height: 16px;
                                                size: 1" type="hidden" />
                                            <input id="hACEliminar" runat="server" name="hACEliminar" style="width: 16px; height: 16px;
                                                size: 1" type="hidden" /><input id="hACModificar" runat="server" name="hACModificar"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" /><asp:Button ID="btnActualizarGrilla"
                                                        runat="server" Text="Refrescar" CssClass="BotonEstandar" CausesValidation="False" Width="80px" />
                                            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="BotonEstandar" CausesValidation="False" Width="80px" />
                                            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="BotonEstandar"
                                                CausesValidation="False" Width="80px" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Panel ID="pnlGrilla" runat="server" Width="100%" Visible="true">
                                    <table cellpadding="0" cellspacing="0" width="100%" border="0" style="text-align: center">
                                        <tr align="center" valign="top">
                                            <td>
                                                <asp:GridView ID="gvEgresos" runat="server" AllowPaging="True" AllowSorting="True"
                                                    AutoGenerateColumns="False" Width="100%">
                                                    <PagerSettings PageButtonCount="15" />
                                                    <RowStyle CssClass="ItemGrilla" />
                                                    <PagerStyle CssClass="PagerGrilla" />
                                                    <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                    <Columns>
                                                        <asp:BoundField HeaderText="NRO">
                                                            <ItemStyle Width="5%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Tipo Egreso" SortExpression="TABLC_VDESCRIPCION" DataField="TABLC_VDESCRIPCION">
                                                            <ItemStyle Width="30%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Fecha Registro" SortExpression="eamec_dFechaRegistra"
                                                            DataField="eamec_dFechaRegistra" HtmlEncode="False" ApplyFormatInEditMode="True"
                                                            DataFormatString="{0:dd/MM/yyyy}">
                                                            <ItemStyle Width="15%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Monto" SortExpression="eamec_nMontoEgreso" DataField="eamec_nMontoEgreso"
                                                            ApplyFormatInEditMode="True" DataFormatString="{0:###,###,###.00}" HtmlEncode="False">
                                                            <ItemStyle Width="15%" Height="20px" HorizontalAlign="Right" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Moneda" SortExpression="TABLC_VDESCRIPCIONM" DataField="TABLC_VDESCRIPCIONM">
                                                            <ItemStyle Width="10%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Estado" SortExpression="TABLC_VDESCRIPCIONEP" DataField="TABLC_VDESCRIPCIONEP">
                                                            <ItemStyle Width="15%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Fecha Liq. Pago" SortExpression="eamec_dFechaLiquidacionPago"
                                                            DataField="eamec_dFechaLiquidacionPago" HtmlEncode="False" ApplyFormatInEditMode="True"
                                                            DataFormatString="{0:dd/MM/yyyy}">
                                                            <ItemStyle Width="20%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="IdEAGTEMETE" SortExpression="eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso"
                                                            DataField="eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso"
                                                            Visible="False"></asp:BoundField>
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
                                            <td align="right" id="hIdES">
                                                <input id="hiIdEAGTEMETE" style="width: 15px; height: 16px; size: 1;" type="hidden"
                                                    name="hiIdEAGTEMETE" runat="server" />
                                                <input id="hIdAreaGestionTipoExpediente" style="width: 15px; height: 16px; size: 1;"
                                                    type="hidden" name="hIdAreaGestionTipoExpediente" runat="server" />
                                                <input id="hCodigo" style="width: 16px; height: 16px; size: 1;" type="hidden" name="hCodigo"
                                                    runat="server" />
                                                <input id="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1;" type="hidden"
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
                    </table>
                    </td></tr>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
