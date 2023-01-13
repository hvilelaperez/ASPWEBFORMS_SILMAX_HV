<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteProvision.ascx.vb"
    Inherits="UserControls_ucExpedienteProvision" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; vertical-align: top">
    
    <tr>
        <td valign="top">
            <asp:UpdatePanel ID="UpProvision" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table cellpadding="0" cellspacing="0" width="100%" border="0">
                        <tr>
                            <td>
                               <table border="0" class="TablaFilaEtiqueta" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 50%; text-align: left">
                                            <asp:Label ID="lblProvisiones" CssClass="TextoNormalNegrita" runat="server" Text="Provisiones"></asp:Label></td>
                                        <td style="width: 50%; text-align: right">
                                            <asp:Label ID="lblNumeroExpediente" CssClass="TextoNormal" runat="server" Text="Número de Expediente:"></asp:Label></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr valign="top">
                            <td style="width: 100%;">
                                <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                    <tr align="center" valign="top">
                                        <td style="width: 100%; text-align: right;">
                                            <input id="hACEliminar" runat="server" name="hACEliminar" style="width: 16px; height: 16px;
                                                size: 1" type="hidden" /><input id="hACModificar" runat="server" name="hACModificar"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" /><asp:Button ID="btnActualizarSeccion" runat="server" CausesValidation="False" Text="Refrescar"
                                                OnClick="btnActualizarSeccion_Click" /><asp:Button ID="BtnEliminar" runat="server" CssClass="BotonEstandar" Text="Eliminar"
                                                 CausesValidation="False" />
                                        </td>
                                    </tr>
                                    <tr align="center" valign="top">
                                        <td style="width: 100%;">
                                            <asp:GridView ID="gvProvision" runat="server" AllowPaging="True" AllowSorting="True"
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
                                                    <asp:BoundField HeaderText="Pretension" SortExpression="TABLC_VDESCRIPCION" DataField="TABLC_VDESCRIPCION">
                                                        <ItemStyle Width="20%" Height="20px" HorizontalAlign="Left" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Observ. Pretension" SortExpression="eatpc_vObservacionPretension"
                                                        DataField="eatpc_vObservacionPretension">
                                                        <ItemStyle Width="20%" Height="20px" HorizontalAlign="Left" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Fecha Pretension" SortExpression="eatpc_dFechaRegistra"
                                                        DataField="eatpc_dFechaRegistra" ApplyFormatInEditMode="True" DataFormatString="{0:dd/MM/yyyy}"
                                                        HtmlEncode="False">
                                                        <ItemStyle Width="10%" Height="20px" HorizontalAlign="Left" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Moneda" SortExpression="TABLC_VDESCRIPCIONM" DataField="TABLC_VDESCRIPCIONM">
                                                        <ItemStyle Width="10%" Height="20px" HorizontalAlign="Left" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Monto Pretension" SortExpression="eatpc_nMontoPretension"
                                                        DataField="eatpc_nMontoPretension" ApplyFormatInEditMode="True" DataFormatString="{0:####,###,###.00}"
                                                        HtmlEncode="False">
                                                        <ItemStyle Width="15%" Height="20px" HorizontalAlign="Right" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Actual" SortExpression="ProvisionActual" DataField="ProvisionActual"
                                                        ApplyFormatInEditMode="True" DataFormatString="{0:####,###,###.00}" HtmlEncode="False">
                                                        <ItemStyle Width="10%" Height="20px" HorizontalAlign="Right" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Anterior" SortExpression="ProvisionAnterior" DataField="ProvisionAnterior"
                                                        ApplyFormatInEditMode="True" DataFormatString="{0:####,###,###.00}" HtmlEncode="False">
                                                        <ItemStyle Width="10%" Height="20px" HorizontalAlign="Right" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="IdEAGTEP" SortExpression="eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension"
                                                        DataField="eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension" Visible="False">
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="IdCodigoProvision" SortExpression="tablc_iIdCodigoProvision"
                                                        DataField="tablc_iIdCodigoProvision" Visible="False"></asp:BoundField>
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
                                        <td style="width: 100%; height: 19px;" align="right"><input id="hIdEAGTEP" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" name="hIdEAGTEP" runat="server" /><input id="hIdAreaGestionTipoExpediente" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" name="hIdAreaGestionTipoExpediente" runat="server" /><input
                                                        id="hCodigo" style="width: 16px; height: 16px; size: 1" type="hidden" name="hCodigo"
                                                        runat="server" />
                                            <input id="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                name="hGrillaIndicePagina" runat="server" />
                                            <input id="hGrillaColumnaOrdenamiento" style="width: 16px; height: 16px; size: 1"
                                                type="hidden" name="hGrillaIndicePagina" runat="server" />
                                            <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>&nbsp;
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
