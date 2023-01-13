<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucAreaGestionTipoExpedienteInstanciaActoProcesal.ascx.vb" Inherits="UserControls_ucAreaGestionTipoExpedienteInstanciaActoProcesal" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; vertical-align: top">
    
    <tr>
        <td valign="top">
            <asp:UpdatePanel ID="UpProvision" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table cellpadding="0" cellspacing="0" width="100%" border="0">
                        <tr>
                            <td style="height: 38px" align="right">
                               <table border="0" class="TablaFilaEtiqueta" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 42%; text-align: left; height: 19px;">
                                            <input id="hACEliminar" runat="server" name="hACEliminar" style="width: 16px; height: 16px;
                                                size: 1" type="hidden" /><input id="hiInstancia_ActoProcesal" runat="server" name="hACModificar"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" />
                                            <input id="HivCodigoActoProcesal" runat="server" name="hACModificar"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" /></td>
                                        <td style="width: 50%; text-align: right; height: 19px;">
                                            <asp:Button ID="btnActualizarGRilla" runat="server" CausesValidation="False" Text="Agregar" CssClass="BotonEstandar" OnClick="btnActualizarSeccion_Click1"
                                                />
                                            <asp:Button ID="btnAgregar" runat="server" CausesValidation="False" Text="Agregar" CssClass="BotonEstandar" OnClick="btnActualizarSeccion_Click1"
                                                /><asp:Button ID="BtnEliminar" runat="server" CssClass="BotonEstandar" Text="Eliminar"
                                                 CausesValidation="False"  />
                                            </td>
                                    </tr>
                                </table>
                                
                            </td>
                        </tr>
                        <tr valign="top">
                            <td style="width: 100%;">
                                <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                    <tr align="center" valign="top">
                                        <td style="width: 100%; text-align: right;">
                                            <asp:GridView ID="gvAreaGestionTipoExpedienteInstanciaActoProcesal" runat="server" AllowPaging="True" AllowSorting="True"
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
                                                    <asp:BoundField HeaderText="Acto Procesal" DataField="vCodigoActoProcesal">
                                                        <ItemStyle Width="20%" Height="20px" HorizontalAlign="Left" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="atapc_iIndRequiereResolucion" HeaderText="Requiere Resolusi&#243;n" >
                                                        <ItemStyle Width="20%" />
                                                    </asp:BoundField>
                                                    <asp:BoundField HeaderText="Descrip. Acto Procesal"
                                                        DataField="vCodigoTipoActoProcesal">
                                                        <ItemStyle Width="30%" Height="20px" HorizontalAlign="Left" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="vCodigoEstadoRegistro" HeaderText="Estado" >
                                                        <ItemStyle Width="20%" />
                                                    </asp:BoundField>
                                                    <asp:TemplateField HeaderText="MOD.">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="imgBtnModificar" runat="server" ImageUrl="~/Images/body/icons/Modificar.png"
                                                                ToolTip="Modificar el registro" />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            </td>
                                    </tr>
                                    <tr align="center" valign="top">
                                        <td style="width: 100%;">
                                            <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100%; height: 19px;" align="right"><input id="hIdEAGTEP" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" name="hIdEAGTEP" runat="server" /><input id="hIdAreaTipoExpediente_Intancia" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" name="hIdAreaGestionTipoExpediente" runat="server" /><input
                                                        id="hCodigo" style="width: 16px; height: 16px; size: 1" type="hidden" name="hCodigo"
                                                        runat="server" />
                                            <input id="hGrillaIndicePagina" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                name="hGrillaIndicePagina" runat="server" />
                                            <input id="hGrillaColumnaOrdenamiento" style="width: 16px; height: 16px; size: 1"
                                                type="hidden" name="hGrillaIndicePagina" runat="server" />
                                            <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:</asp:Label>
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
