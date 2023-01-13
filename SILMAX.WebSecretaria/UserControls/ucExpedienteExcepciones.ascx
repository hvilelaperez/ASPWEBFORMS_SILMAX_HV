<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteExcepciones.ascx.vb"
    Inherits="UserControls_ucExpedienteExcepciones" %>
<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; vertical-align: top">
    <tr>
        <td valign="top">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="conditional">
                <ContentTemplate>
                    <table cellpadding="0" cellspacing="0" width="100%" border="0">
                        <tr>
                            <td>
                                <table border="0" class="TablaFilaEtiqueta" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 50%; text-align: left">
                                            <asp:Label ID="lblExcepcion" CssClass="TextoNormalNegrita" runat="server" Text="Excepciones"></asp:Label></td>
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
                                            <td style="width: 100%; text-align: right">
                                                <input id="hACEliminar" runat="server" name="hACEliminar" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" /><input id="hACModificar" runat="server" name="hACModificar"
                                                        style="width: 16px; height: 16px; size: 1" type="hidden" /><asp:Button ID="btnActualizarGrilla"
                                                            CausesValidation="false" runat="server" CssClass="BotonEstandar" Text="Refrescar" /><asp:Button
                                                                ID="btnNuevo" CausesValidation="false" runat="server" Text="Nuevo" CssClass="BotonEstandar" />
                                                <asp:Button ID="btnEliminar" CausesValidation="false" runat="server" Text="Eliminar"
                                                    CssClass="BotonEstandar" Visible="False" />
                                            </td>
                                        </tr>
                                        <tr align="center" valign="top">
                                            <td style="width: 100%;">
                                                <asp:GridView ID="gvExcepcion" runat="server" AllowPaging="True" AllowSorting="True"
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
                                                        <asp:BoundField HeaderText="Tipo" SortExpression="TABLC_VDESCRIPCION" DataField="TABLC_VDESCRIPCION">
                                                            <ItemStyle Width="70%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Fecha Excepcion" SortExpression="eatec_dFechaExcepcion"
                                                            DataField="eatec_dFechaExcepcion" DataFormatString="{0:dd/MM/yyyy}" ApplyFormatInEditMode="True"
                                                            HtmlEncode="False">
                                                            <ItemStyle Width="25%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Fecha Absolucion" Visible="false" SortExpression="eatec_dFechaAbsolucion"
                                                            DataField="eatec_dFechaAbsolucion" DataFormatString="{0:dd/MM/yyyy}" ApplyFormatInEditMode="True"
                                                            HtmlEncode="False">
                                                            <ItemStyle Width="20%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Resolucion" Visible="false" SortExpression="TABLC_VDESCRIPCION_"
                                                            DataField="TABLC_VDESCRIPCION_">
                                                            <ItemStyle Width="25%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="IdEAGTEE" SortExpression="eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion"
                                                            DataField="eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion" Visible="False">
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
                                            <td style="width: 100%;" align="right">
                                                <input id="hIdEAGTEE" style="width: 16px; height: 16px; size: 1" type="hidden" name="hIdEAGTEE"
                                                    runat="server" />
                                                <input id="hIdAreaGestionTipoExpediente" style="width: 16px; height: 16px; size: 1"
                                                    type="hidden" name="hIdAreaGestionTipoExpediente" runat="server" />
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
                            <td>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
