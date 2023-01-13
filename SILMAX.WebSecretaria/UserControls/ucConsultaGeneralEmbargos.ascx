<%@ Control Language="VB" AutoEventWireup="false" CodeFile="ucConsultaGeneralEmbargos.ascx.vb"
    Inherits="UserControls_ucConsultaGeneralEmbargos" %>
<%@ Register Src="ucRegiones.ascx" TagName="ucRegiones" TagPrefix="uc1" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="cc1" %>
<table border="0" cellpadding="0" cellspacing="0" style="width: 100%;">
    <tr valign="top" style="height: 5px">
        <td style="height: 5px">
        </td>
    </tr>
    <tr valign="top">
        <td>
            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                <tr>
                    <td align="left" style="width: 100%" valign="top">
                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                            <tr>
                                <td colspan="2" style="width: 100%;">
                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                        <tr runat="server">
                                            <td align="right" style="width: 15%" valign="top">
                                                <asp:Label ID="lblArea" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                            <td style="width: 85%">
                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 90%">
                                                    <tr>
                                                        <td style="width: 45%; height: 24px;">
                                                            <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                OnSelectedIndexChanged="ddlAreaGestion_SelectedIndexChanged" Width="300px">
                                                            </asp:DropDownList><asp:RequiredFieldValidator ID="rfvAreaGestion" runat="server"
                                                                ControlToValidate="ddlAreaGestion">*</asp:RequiredFieldValidator></td>
                                                        <td align="right" style="width: 15%; height: 24px;">
                                                            <asp:Label ID="lblTipoExpediente" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                        <td style="width: 40%; height: 24px;">
                                                            <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                Width="95%">
                                                            </asp:DropDownList><asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server"
                                                                ControlToValidate="ddlTipoExpediente">*</asp:RequiredFieldValidator></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr >
                                            <td align="right" style="width: 15%" valign="top">
                                                <asp:Label ID="lblTipoEmbargo" runat="server" CssClass="TextoEtiqueta">Tipo Embargo:</asp:Label></td>
                                            <td style="width: 85%">
                                                <asp:DropDownList ID="ddlTipoEmbargo" runat="server" CssClass="TextoEstandar" Width="40%" AutoPostBack="True">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr runat="server" id="trTipoNota">
                                            <td align="right" style="width: 15%; height: 19px" valign="top">
                                                <asp:Label ID="lblTipoNota" runat="server" CssClass="TextoEtiqueta">Tipo Nota:</asp:Label></td>
                                            <td style="width: 85%; height: 19px">
                                                <asp:DropDownList ID="ddlTipoNota" runat="server" CssClass="TextoEstandar" Width="40%"></asp:DropDownList></td>
                                        </tr>
                                        <tr runat="server" id="trSituacion">
                                            <td align="right" style="width: 15%; height: 19px" valign="top">
                                                <asp:Label ID="lblSituacion" runat="server" CssClass="TextoEtiqueta">Situacion:</asp:Label></td>
                                            <td style="width: 85%; height: 19px">
                                                <asp:DropDownList ID="ddlSituacion" runat="server" CssClass="TextoEstandar" Width="40%">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%; height: 19px" valign="top">
                                                <asp:Label ID="lblNumeroExpediente" runat="server" CssClass="TextoEtiqueta">Num. Expediente:</asp:Label></td>
                                            <td style="width: 85%;" align="left" valign="top">
                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 80%">
                                                    <tr>
                                                        <td style="width: 49%; height: 24px;" valign="top">
                                                            <asp:TextBox ID="txtNumeroExpediente" runat="server" CssClass="TextoEstandar" MaxLength="20"
                                                                Width="100%"></asp:TextBox></td>
                                                        <td align="right" style="width: 15%; height: 24px;" valign="top">
                                                            <asp:Label ID="lblFechaEmision" runat="server" CssClass="TextoEtiqueta">Fecha Emision:</asp:Label></td>
                                                        <td style="width: 36%; height: 24px;" valign="top">
                                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                <tr>
                                                                    <td style="width: 50%">
                                                                        <table border="0" cellpadding="0" cellspacing="0">
                                                                            <tr>
                                                                                <td style="width: 15%">
                                                                                    <asp:Label ID="lblFechaEmisionInicio" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label></td>
                                                                                <td style="width: 85%">
                                                                                    <cc1:CalendarPopup ID="CalFechaEmisionInicio" runat="server" Width="63%" ClearDateText="Limpiar Fecha"
                                                                                        Nullable="True">
                                                                                        <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                        <ButtonStyle CssClass="BotonCalendario" />
                                                                                    </cc1:CalendarPopup>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                    <td style="width: 50%">
                                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                                            <tr>
                                                                                <td style="width: 15%">
                                                                                    <asp:Label ID="lblFechaEmisionFin" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label></td>
                                                                                <td style="width: 85%">
                                                                                    <cc1:CalendarPopup ID="CalFechaEmisionFin" runat="server" Width="63%" ClearDateText="Limpiar Fecha"
                                                                                        Nullable="True">
                                                                                        <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                        <ButtonStyle CssClass="BotonCalendario" />
                                                                                    </cc1:CalendarPopup>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%; height: 19px" valign="top">
                                                <asp:Label ID="lblDemandante" runat="server" CssClass="TextoEtiqueta">Demandante:</asp:Label></td>
                                            <td style="width: 85%; height: 19px">
                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 80%">
                                                    <tr>
                                                        <td style="width: 48%">
                                                            <asp:TextBox ID="txtDemandante" runat="server" CssClass="TextoEstandar" MaxLength="20"
                                                                Width="100%"></asp:TextBox></td>
                                                        <td style="width: 28%" align="right">
                                                            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="TextoEstandar" Width="95%">
                                                            </asp:DropDownList></td>
                                                        <td style="width: 22%" align="right">
                                                            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="TextoEstandar" Width="95%">
                                                            </asp:DropDownList></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%; height: 19px" valign="top">
                                                <asp:Label ID="lblDemandado" runat="server" CssClass="TextoEtiqueta">Demandado:</asp:Label></td>
                                            <td style="width: 85%; height: 19px">
                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 80%">
                                                    <tr>
                                                        <td style="width: 48%">
                                                            <asp:TextBox ID="txtDemandado" runat="server" CssClass="TextoEstandar" MaxLength="20"
                                                                Width="100%"></asp:TextBox></td>
                                                        <td style="width: 28%" align="right">
                                                            <asp:DropDownList ID="ddlTipoPersonaEmpresa" runat="server" CssClass="TextoEstandar"
                                                                Width="95%">
                                                            </asp:DropDownList></td>
                                                        <td style="width: 22%" align="right">
                                                            <asp:DropDownList ID="ddlTipoLitigante" runat="server" CssClass="TextoEstandar" Width="95%">
                                                            </asp:DropDownList></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr runat="server" id="trDocumentoRegistro">
                                            <td align="right" style="width: 15%; height: 19px" valign="top">
                                                <asp:Label ID="lblDocumentoRegistro" runat="server" CssClass="TextoEtiqueta">Documento de Registro:</asp:Label></td>
                                            <td style="width: 85%; height: 19px">
                                                <asp:TextBox ID="txtDocumentoRegistro" runat="server" CssClass="TextoEstandar" MaxLength="20"
                                                    Width="39%"></asp:TextBox></td>
                                        </tr>
                                        <tr runat="server" id="trMemoRegistro">
                                            <td align="right" style="width: 15%; height: 19px" valign="top">
                                                <asp:Label ID="lblMemoRegistro" runat="server" CssClass="TextoEtiqueta">Memo de Registro</asp:Label></td>
                                            <td style="width: 85%; height: 19px">
                                                <asp:TextBox ID="txtMemoRegistro" runat="server" CssClass="TextoEstandar" MaxLength="20"
                                                    Width="39%"></asp:TextBox></td>
                                        </tr>
                                        <tr runat="server" id="trBancoNumeroCuenta">
                                            <td align="right" style="width: 15%; height: 19px" valign="top">
                                                <asp:Label ID="lblBanco" runat="server" CssClass="TextoEtiqueta">Banco:</asp:Label></td>
                                            <td style="width: 85%; height: 19px">
                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 80%">
                                                    <tr>
                                                        <td style="width: 50%; height: 24px;">
                                                            <asp:DropDownList ID="ddlBanco" runat="server" CssClass="TextoEstandar" Width="100%">
                                                            </asp:DropDownList></td>
                                                        <td align="right" style="width: 15%; height: 24px;">
                                                            <asp:Label ID="lblNumeroCuenta" runat="server" CssClass="TextoEtiqueta">Nro. Cuenta:</asp:Label></td>
                                                        <td style="width: 35%; height: 24px;">
                                                            <asp:DropDownList ID="ddlNumeroCuenta" runat="server" CssClass="TextoEstandar" Width="95%">
                                                            </asp:DropDownList></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%" valign="top">
                                                <asp:Label ID="lblJuzgado" runat="server" CssClass="TextoEtiqueta">Juzgado:</asp:Label></td>
                                            <td style="width: 85%">
                                                <table border="0" cellpadding="0" cellspacing="0" style="width: 80%">
                                                    <tr>
                                                        <td style="width: 50%; height: 24px;">
                                                            <asp:DropDownList ID="ddlJuzgado" runat="server" CssClass="TextoEstandar" Width="100%">
                                                            </asp:DropDownList></td>
                                                        <td align="right" style="width: 15%; height: 24px;">
                                                            <asp:Label ID="lblEstadoDeNota" runat="server" CssClass="TextoEtiqueta">Estado de Nota:</asp:Label></td>
                                                        <td style="width: 35%; height: 24px;">
                                                            <asp:DropDownList ID="ddlEstadoDeNota" runat="server" CssClass="TextoEstandar" Width="95%">
                                                            </asp:DropDownList></td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 15%; height: 19px" valign="top">
                                                <asp:Label ID="lblAsesor" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                            <td style="width: 85%; height: 19px">
                                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="40%">
                                                </asp:DropDownList></td>
                                        </tr>
                                        <tr runat="server" id="trInstancia">
                                            <td align="right" style="width: 15%" valign="top">
                                                <asp:Label ID="lblUbigeo" runat="server" CssClass="TextoEtiqueta">Ubigeo:</asp:Label></td>
                                            <td style="width: 85%">
                                                <uc1:ucRegiones ID="UcRegiones1" runat="server" />
                                            </td>
                                        </tr>
                                        <tr id="Tr1" runat="server">
                                            <td align="right" style="width: 15%; height: 19px" valign="top">
                                                <asp:Label ID="lblEstadoExpediente" runat="server" CssClass="TextoEtiqueta">Estado Expediente:</asp:Label></td>
                                            <td style="width: 85%; height: 19px">
                                                <asp:DropDownList ID="ddlEstadoExpediente" runat="server" CssClass="TextoEstandar"
                                                    Width="40%">
                                                </asp:DropDownList></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" colspan="2" style="width: 100%">
                                    <table border="0" cellpadding="0" cellspacing="0" style="width: 15%">
                                        <tr>
                                            <td style="width: 50%; height: 24px">
                                                <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                    Text="Limpiar" />&nbsp;</td>
                                            <td style="width: 50%; height: 24px">
                                                <asp:Button ID="btnConsultar" runat="server" CssClass="BotonEstandarPrincipal" Text="Consultar" /></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="width: 100%">
                                    <table id="Table3" border="0" cellpadding="0" cellspacing="0" width="100%">
                                        <tr align="center" valign="top">
                                            <td style="width: 100%">
                                                <asp:GridView ID="gvConsultaExpedientes" runat="server" AllowPaging="True"
                                                    AutoGenerateColumns="False" Width="100%">
                                                    <PagerSettings PageButtonCount="15" />
                                                    <RowStyle CssClass="ItemGrilla" />
                                                    <PagerStyle CssClass="PagerGrilla" />
                                                    <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                    <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                    <Columns>
                                                        <asp:BoundField HeaderText="NRO">
                                                            <ItemStyle Width="2%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="expec_vIdCodigoSilmax" HeaderText="COD. SILMAX" SortExpression="expec_vIdCodigoSilmax">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="10%" />
                                                        </asp:BoundField>
                                                        <asp:TemplateField HeaderText="NRO. EXPEDIENTE" SortExpression="expec_vNumeroExpediente">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="10%" />
                                                            <ItemTemplate>
                                                                <asp:HyperLink ID="LinkVerExpediente" runat="server" Target="_blank"></asp:HyperLink>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="entic_vNombreEntidadDependencia" HeaderText="ENTIDAD"
                                                            SortExpression="entic_vNombreEntidadDependencia">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="20%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="tablc_vDescripcion_Asunto" HeaderText="ASUNTO" SortExpression="tablc_vDescripcion_Asunto">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="18%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="asesc_vNombreAsesor" HeaderText="ASESOR" SortExpression="asesc_vNombreAsesor">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="10%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="expec_dFechaNotificacion" HeaderText="FEC. NOTIF." SortExpression="expec_dFechaNotificacion"
                                                            ApplyFormatInEditMode="True" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="False">
                                                            <ItemStyle Height="20px" HorizontalAlign="Left" Width="12%" />
                                                        </asp:BoundField>
                                                        <asp:BoundField DataField="tablc_vDemandante" HeaderText="DENUNCIANTE" SortExpression="tablc_vDemandante" />
                                                        <asp:BoundField DataField="tablc_vDemandado" HeaderText="DENUNCIADO" SortExpression="tablc_vDemandado" />
                                                        <asp:BoundField DataField="tablc_vLocalidad" HeaderText="LOCALIDAD" SortExpression="tablc_vLocalidad" />
                                                        <asp:BoundField DataField="tablc_vDescripcion_EstadoExpediente" HeaderText="EST. ACTIVO"
                                                            SortExpression="tablc_vDescripcion_EstadoExpediente" />
                                                        <asp:BoundField DataField="tablc_vActoProcesal" HeaderText="ULT. ACTO PROCESAL" SortExpression="tablc_vActoProcesal" />
                                                        <asp:BoundField DataField="tablc_vInstancia" HeaderText="INSTANCIA" SortExpression="tablc_vInstancia" />
                                                        <asp:BoundField ApplyFormatInEditMode="True" DataField="eatac_dFechaActoProcesal"
                                                            DataFormatString="{0:dd/MM/yyyy}" HeaderText="FECHA ACTO" HtmlEncode="False"
                                                            SortExpression="eatac_dFechaActoProcesal" />
                                                    </Columns>
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" style="width: 100%">
                                                <input id="hCodigo" runat="server" name="hCodigo" style="width: 16px; height: 16px;
                                                    size: 1" type="hidden" />
                                                <input id="hCodigoAreaGestionTipoExpediente" runat="server" name="hCodigoAreaGestionTipoExpediente"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                <input id="hNumeroExpediente" runat="server" name="hNumeroExpediente" style="width: 16px;
                                                    height: 16px; size: 1" type="hidden" />
                                                <input id="hGrillaIndicePagina" runat="server" name="hGrillaIndicePagina" style="width: 16px;
                                                    height: 16px; size: 1" type="hidden" />
                                                <input id="hGrillaColumnaOrdenamiento" runat="server" name="hGrillaIndicePagina"
                                                    style="width: 16px; height: 16px; size: 1" type="hidden" />
                                                <asp:Label ID="lblTotalRegistros" runat="server" CssClass="TextoNormal">TOTAL REGISTROS:&nbsp;</asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center" style="height: 26px">
                                                <asp:Label ID="lblResultado" runat="server" CssClass="ResultadoBusqueda" Visible="False"></asp:Label></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>

<script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
</script>

