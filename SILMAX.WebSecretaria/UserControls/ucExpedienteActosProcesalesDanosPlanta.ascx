<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucExpedienteActosProcesalesDanosPlanta.ascx.vb"
    Inherits="UserControls_ucExpedienteActosProcesalesDanosPlanta" %>
<%@ Register Src="ucExpedienteActosProcesalesResoluciones.ascx" TagName="ucExpedienteActosProcesalesResoluciones"
    TagPrefix="uc1" %>
<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
    
    <tr>
        <td>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table id="tbGrilla" cellpadding="0" cellspacing="0" width="100%" border="0">
                        <tr>
                            <td>
                                <table border="0" class="TablaFilaEtiqueta" cellpadding="0" cellspacing="0" style="width: 100%">
                                    <tr >
                                        <td style="width: 50%; text-align: left">
                                            <asp:Label ID="lblActosProcesales" CssClass="TextoNormalNegrita" runat="server" Text="Actos Procesales"></asp:Label></td>
                                        <td style="width: 50%; text-align: right">
                                            <asp:Label ID="lblNumeroExpediente" CssClass="TextoNormal" runat="server" Text="Número de Expediente:"></asp:Label>
                                        </td>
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
                                                        style="width: 16px; height: 16px; size: 1" type="hidden" /><asp:Button ID="btnActualizarGrilla"
                                                            runat="server" CausesValidation="False" Text="Refrescar" /><asp:Button ID="btnResolucion"
                                                                CausesValidation="false" runat="server" Text="Resolucion" CssClass="BotonEstandar" /><asp:Button
                                                                    ID="btnNuevo" CausesValidation="false" runat="server" Text="Nuevo" CssClass="BotonEstandar" /><asp:Button
                                                                        ID="btnEliminar" CausesValidation="false" runat="server" Text="Eliminar" CssClass="BotonEstandar"
                                                                        Visible="False" />
                                            </td>
                                        </tr>
                                        <tr align="center" valign="top">
                                            <td style="width: 100%;">
                                                <asp:GridView ID="gvActoProcesal" runat="server" AllowPaging="True" AllowSorting="True"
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
                                                        <asp:BoundField HeaderText="ACTO PROCESAL" DataField="ActoProcesal" SortExpression="ActoProcesal">
                                                            <ItemStyle Width="15%" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="INSTANCIA" DataField="Instancia" SortExpression="Instancia">
                                                            <ItemStyle Width="10%" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="DEPENDENCIA" DataField="NombreEntidadDependencia" SortExpression="NombreEntidadDependencia">
                                                            <ItemStyle Width="10%" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="FECHA ACTO" ApplyFormatInEditMode="True" DataField="eatac_dFechaActoProcesal"
                                                            HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy}" SortExpression="eatac_dFechaActoProcesal">
                                                            <ItemStyle Width="10%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="ASESOR" DataField="NombreAsesor" SortExpression="NombreAsesor">
                                                            <ItemStyle Width="15%" Height="20px" HorizontalAlign="Center" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="PREFACTURA">
                                                            <ItemStyle Width="10%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="MONTO">
                                                            <ItemStyle Width="10%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="ESTADO" HtmlEncode="False" DataField="EstadoExpediente"
                                                            SortExpression="EstadoExpediente">
                                                            <ItemStyle Width="15%" Height="20px" HorizontalAlign="Left" />
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="IdES" Visible="False"></asp:BoundField>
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
                                                <input id="hCodigoAreaGestion_TipoExpediente" style="width: 16px; height: 16px; size: 1"
                                                    type="hidden" name="hCodigoAreaGestion_TipoExpediente" runat="server" />
                                                <input id="hCodigoActoProcesal" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                    name="hCodigoActoProcesal" runat="server" />
                                                <input id="hCodigoExpedienteActoProcesal" style="width: 16px; height: 16px; size: 1"
                                                    type="hidden" name="hCodigoExpedienteActoProcesal" runat="server" />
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
                        <tr>
                            <td>
                                <uc1:ucExpedienteActosProcesalesResoluciones ID="UcExpedienteActosProcesalesResoluciones1"
                                    runat="server"></uc1:ucExpedienteActosProcesalesResoluciones>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </td>
    </tr>
</table>
