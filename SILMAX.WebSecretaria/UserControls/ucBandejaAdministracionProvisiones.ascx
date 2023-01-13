<link href="../style/Estilos.css" type="text/css" rel="stylesheet" />
<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucBandejaAdministracionProvisiones.ascx.vb"
    Inherits="UserControls_ucBandejaAdministracionProvisiones" %>
<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Src="ucLineaHorizontal.ascx" TagName="ucLineaHorizontal" TagPrefix="uc1" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
    <tr style="height: 5px">
        <td>
        </td>
    </tr>
    <tr>
        <td>
            <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                <tr>
                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                        <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Area de Gestion:</asp:Label></td>
                    <td style="width: 35%" class="TablaColumnaDetalle">
                        <asp:DropDownList ID="ddlAreaGestion" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            Width="95%">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvAreaGestion" runat="server" ControlToValidate="ddlAreaGestion">*</asp:RequiredFieldValidator></td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <input id="hIdAreaGestion" style="width: 10px; height: 10px; size: 1" type="hidden"
                            name="hIdAreaGestion" runat="server" />
                        <asp:Label ID="lblNroExpActual" runat="server" CssClass="TextoEtiqueta">Tipo de Expediente:</asp:Label>
                    </td>
                    <td style="width: 35%" class="TablaColumnaDetalle">
                        <asp:UpdatePanel ID="uppTipoProceso" runat="server" UpdateMode="conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlTipoProceso" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                    Width="95%">
                                </asp:DropDownList><asp:RequiredFieldValidator ID="rfvTipoProceso" runat="server"
                                    ControlToValidate="ddlTipoProceso">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlAreaGestion" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                    </td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                    </td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                    </td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                    </td>
                </tr>
                <tr id="filaEntidadOverride" runat="server" visible="false">
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="lblEntidadAdministrativa" runat="server" CssClass="TextoEtiqueta"
                            Text="Entidad Administrativa:"></asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                        <asp:DropDownList ID="ddlEntidadAdministrativa" runat="server" CssClass="TextoEstandar"
                            Width="95%">
                        </asp:DropDownList></td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Considere solo Override:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                        <asp:CheckBox ID="chkOverride" runat="server" CssClass="TextoEstandar" /></td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="lblNumExpediente" runat="server" CssClass="TextoEtiqueta">Nro. de Expediente:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                        <asp:TextBox ID="txtNumExpediente" runat="server" CssClass="TextoEstandar"></asp:TextBox></td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="lblFechaNotificacionDenuncia" runat="server" CssClass="TextoEtiqueta">Fecha Notificacion:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                        <asp:Label ID="Label34" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label>
                        <ewc:CalendarPopup ID="CalFechaInicioNotificacion" runat="server" ClearDateText="Limpiar Fecha"
                            Nullable="True" Width="18%">
                            <TextBoxLabelStyle CssClass="TextoDetalle" />
                            <ButtonStyle CssClass="BotonCalendario" />
                        </ewc:CalendarPopup>
                        <asp:Label ID="Label35" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label><ewc:CalendarPopup
                            ID="CalFechaFinNotificacion" runat="server" ClearDateText="Limpiar Fecha" Nullable="True"
                            Width="18%">
                            <TextBoxLabelStyle CssClass="TextoDetalle" />
                            <ButtonStyle CssClass="BotonCalendario" />
                        </ewc:CalendarPopup>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                    <td style="width: 35%" class="TablaColumnaDetalle">
                        <asp:UpdatePanel ID="uppAsunto" runat="server" UpdateMode="conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="95%">
                                </asp:DropDownList>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                        <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                    <td style="width: 35%" class="TablaColumnaDetalle">
                        <asp:UpdatePanel ID="uppAsesor" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="95%">
                                </asp:DropDownList>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                    </td>
                    <td style="width: 35%" class="TablaColumnaDetalle">
                    </td>
                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                    </td>
                    <td style="width: 35%" class="TablaColumnaDetalle">
                    </td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="lblDepartamento" runat="server" CssClass="TextoEtiqueta">Departamento:</asp:Label></td>
                    <td style="width: 35%" class="TablaColumnaDetalle">
                        <asp:DropDownList ID="ddlDepartamento" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            Width="95%">
                        </asp:DropDownList></td>
                    <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                        <asp:Label ID="lblProvincia" runat="server" CssClass="TextoEtiqueta">Provincia:</asp:Label></td>
                    <td style="width: 35%" class="TablaColumnaDetalle">
                        <asp:UpdatePanel ID="uppProvincia" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlProvincia" runat="server" CssClass="TextoEstandar" Width="95%">
                                </asp:DropDownList>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlDepartamento" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="lblNombre" runat="server" CssClass="TextoEtiqueta">Nombre:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="TextoEstandar" MaxLength="30"
                            Width="45%"></asp:TextBox>
                        <asp:DropDownList ID="ddlDependencia" runat="server" CssClass="TextoEstandar" Width="45%">
                        </asp:DropDownList>
                    </td>
                    <td align="right" class="TablaColumnaEtiqueta" colspan="2">
                        <asp:UpdatePanel ID="uppCompetencia" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:RadioButtonList ID="rblTipoCompetencia" runat="server" CssClass="TextoEtiqueta"
                                    RepeatDirection="Horizontal">
                                </asp:RadioButtonList>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr id="filaDelitoJuzgado" runat="server" visible="false">
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="lblDelito" runat="server" CssClass="TextoEtiqueta">Delito:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                    </td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="lblJuzgado" runat="server" CssClass="TextoEtiqueta">Juzgado:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                        <asp:DropDownList ID="ddlJuzgado" runat="server" CssClass="TextoEstandar" Width="95%">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                    </td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                    </td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                    </td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td align="right" class="TablaColumnaEtiqueta">
            <uc1:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
        </td>
    </tr>
    <tr>
        <td>
            <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                    </td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                    </td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                    </td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                    </td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="lblPretension" runat="server" CssClass="TextoEtiqueta">Pretension:</asp:Label>
                    </td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                        <asp:UpdatePanel ID="uppPretension" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlDelito" runat="server" CssClass="TextoEstandar" Width="95%">
                                </asp:DropDownList>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlTipoProceso" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Prescrito:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                        <asp:DropDownList ID="ddlPrescripcion" runat="server" CssClass="TextoEstandar" Width="40%">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Fecha de cese:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                        <ewc:CalendarPopup ID="CalendarPopup1" runat="server" ClearDateText="Limpiar Fecha"
                            Nullable="True" Width="18%">
                            <TextBoxLabelStyle CssClass="TextoDetalle" />
                            <ButtonStyle CssClass="BotonCalendario" />
                        </ewc:CalendarPopup>
                    </td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                    </td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                    </td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Monto probable S/. Mayor a:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                        <ew:NumericBox ID="nbMontoProbable" runat="server" CssClass="TextoEstandar" MaxLength="20"
                            Width="40%"></ew:NumericBox></td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                        <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Empresa TdP:</asp:Label></td>
                    <td class="TablaColumnaDetalle" style="width: 35%">
                        <asp:DropDownList ID="ddlEmpresaTdP" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                            Width="95%">
                        </asp:DropDownList></td>
                </tr>
                <tr>
                    <td align="right" class="TablaColumnaEtiqueta" colspan="2">
                    </td>
                    <td align="right" class="TablaColumnaEtiqueta" style="width: 15%">
                    </td>
                    <td style="width: 35%; text-align: right">
                        <asp:Button ID="btnBuscar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                            Text="Buscar" />
                        <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandar"
                            Text="Limpiar" />
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td valign="top" style="width: 100%">
            <!-- Grilla -->
            <asp:UpdatePanel ID="UpdatePanelGrilla" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <table cellspacing="0" cellpadding="0" border="0" style="width: 100%">
                        <tr align="center" valign="top">
                            <td style="width: 100%;" align="center">
                                <asp:GridView ID="gridv" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False"
                                    Width="100%" DataKeyNames="agtec_iIdAreaGestion_TipoExpediente,expec_vIdCodigoSilmax,expec_vNumeroExpediente,expec_dFechaNotificacion,Denunciante,Denunciado,Local,expec_iIdExpediente">
                                    <FooterStyle CssClass="FooterGrilla" />
                                    <RowStyle CssClass="ItemGrilla" />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sel.">
                                            <HeaderTemplate>
                                                Sel.
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSeleccionar" runat="server" />
                                            </ItemTemplate>
                                            <ItemStyle Width="2%" />
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="expec_iIdExpediente" HeaderText="expec_iIdExpediente"
                                            Visible="False" SortExpression="expec_iIdExpediente">
                                            <ItemStyle Width="5%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="agtec_iIdAreaGestion_TipoExpediente" HeaderText="agtec_iIdAreaGestion_TipoExpediente"
                                            Visible="False" SortExpression="agtec_iIdAreaGestion_TipoExpediente">
                                            <ItemStyle Width="0%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="expec_vIdCodigoSilmax" HeaderText="Cod. Sil" SortExpression="expec_vIdCodigoSilmax">
                                            <ItemStyle Width="8%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="expec_vNumeroExpediente" HeaderText="Nro. Expediente"
                                            ApplyFormatInEditMode="True" HtmlEncode="False" SortExpression="expec_vNumeroExpediente">
                                            <ItemStyle Width="5%" HorizontalAlign="Center" VerticalAlign="Middle" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="tablc_vDescripcion" HeaderText="Asunto" SortExpression="tablc_vDescripcion">
                                            <ItemStyle Width="13%" HorizontalAlign="Left" VerticalAlign="Middle" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="expec_dFechaNotificacion" HeaderText="Fecha Notificaci&#243;n"
                                            SortExpression="expec_dFechaNotificacion" DataFormatString="{0:dd/MM/yyyy}">
                                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Denunciante" HeaderText="Denunciante" SortExpression="Denunciante">
                                            <ItemStyle HorizontalAlign="Left" Width="13%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Denunciado" HeaderText="Denunciado" SortExpression="Denunciado">
                                            <ItemStyle HorizontalAlign="Left" Width="13%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Local" HeaderText="Localidad" SortExpression="Local">
                                            <ItemStyle Width="20%" HorizontalAlign="Left" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="eappc_iIndRelevanciaProvision" HeaderText="Provision Relevante"
                                            ApplyFormatInEditMode="True" HtmlEncode="False" SortExpression="eappc_iIndRelevanciaProvision">
                                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="aatec_iIdAsunto_AreaGestion_TipoExpediente" HeaderText="aatec_iIdAsunto_AreaGestion_TipoExpediente"
                                            SortExpression="aatec_iIdAsunto_AreaGestion_TipoExpediente" Visible="False" />
                                    </Columns>
                                    <PagerStyle CssClass="PagerGrilla" />
                                    <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <input id="hCodigo" style="width: 10px; height: 10px; size: 1" type="hidden" name="hCodigo"
                                    runat="server" />
                                <input id="hGrillaIndicePagina" style="width: 10px; height: 10px; size: 1" type="hidden"
                                    name="hGrillaIndicePagina" runat="server" />
                                <input id="hGrillaColumnaOrdenamiento" style="width: 10px; height: 10px; size: 1"
                                    type="hidden" name="hGrillaIndicePagina" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnBuscar" />
                    <asp:AsyncPostBackTrigger ControlID="btnLimpiar" />
                </Triggers>
            </asp:UpdatePanel>
            <!-- Fin Grilla -->
        </td>
    </tr>
</table>
