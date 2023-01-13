<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteIngresosDanosPlanta.ascx.vb" Inherits="UserControls_ucExpedienteIngresosDanosPlanta" %>
<%@ Register Src="ucExpedienteIngresosCobros.ascx" TagName="ucExpedienteIngresosCobros"
    TagPrefix="uc1" %>

<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
  
    <tr>
        <td>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table cellpadding="0" cellspacing="0" width="100%" border="0">
                        <tr>
                            <td>
                              <table border="0" class="TablaFilaEtiqueta" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr>
                                        <td style="width: 50%; text-align: left">
                                            <asp:Label ID="lblIngreso" CssClass="TextoNormalNegrita" runat="server" Text="Ingresos"></asp:Label></td>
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
                                                <input id="hACCobros" runat="server" name="hACCobros" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" />
                                                <input id="hACEliminar" runat="server" name="hACEliminar" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" /><input id="hACModificar" runat="server" name="hACModificar"
                                                        style="width: 16px; height: 16px; size: 1" type="hidden" /><asp:Button ID="btnActualizarGrilla" runat="server" CausesValidation="false" Text="Refrescar" />
                                                <asp:Button ID="btnCobros" runat="server" CausesValidation="false" Text="Cobros" CssClass="BotonEstandar" />
                                                <asp:Button ID="btnNuevo" runat="server" CausesValidation="false" Text="Nuevo" CssClass="BotonEstandar" />
                                                <asp:Button ID="btnEliminar" runat="server" CausesValidation="false" Text="Eliminar"
                                                    CssClass="BotonEstandar" />
                                            </td>
                                        </tr>
                                        <tr align="center" valign="top">
                                            <td style="width: 100%;">
                                                <asp:GridView ID="gvIngreso" runat="server" AllowPaging="True" AllowSorting="True"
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
                                                        <asp:BoundField HeaderText="Tipo Ingreso" SortExpression="tablc_vDescripcion" DataField="tablc_vDescripcion">
                                                            <ItemStyle Width="20%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Fecha Ingreso" SortExpression="ettic_dFechaIngreso" DataField="ettic_dFechaIngreso"
                                                            DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="False">
                                                            <ItemStyle Width="10%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Tipo Documento" SortExpression="tablc_vDescripcion_"
                                                            DataField="tablc_vDescripcion_">
                                                            <ItemStyle Width="20%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Nro. Documento" SortExpression="ettic_vNumeroDocumento"
                                                            DataField="ettic_vNumeroDocumento">
                                                            <ItemStyle Width="15%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Moneda" SortExpression="TABLC_VDESCRIPCIONM" DataField="TABLC_VDESCRIPCIONM">
                                                            <ItemStyle Width="15%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Monto" SortExpression="ettic_nMontoIngreso" DataField="ettic_nMontoIngreso"
                                                            ApplyFormatInEditMode="True" DataFormatString="{0:###,###,###.00}" HtmlEncode="False">
                                                            <ItemStyle Width="15%" Height="20px" HorizontalAlign="Right" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="IdEAAGTETI" SortExpression="ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso"
                                                            DataField="ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso"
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
                                            <td style="width: 100%;" align="right" id="hIdES">
                                                <input id="hCodigoAreaGestion" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                    name="hCodigoAreaGestion" runat="server" />
                                                <input id="hEAAGTETI" style="width: 16px; height: 16px; size: 1" type="hidden" name="hEAAGTETI"
                                                    runat="server" />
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
                        <tr style="height: 5px">
                            <td>
                            </td>
                        </tr>
                        <tr >
                            <td >
                                <uc1:ucExpedienteIngresosCobros ID="UcExpedienteIngresosCobros1" runat="server" />
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
