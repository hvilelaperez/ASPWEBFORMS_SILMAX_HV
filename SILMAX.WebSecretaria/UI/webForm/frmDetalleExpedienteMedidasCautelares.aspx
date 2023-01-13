<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedienteMedidasCautelares.aspx.vb"
    Inherits="UI_webForm_frmDetalleExpedienteMedidasCautelares" %>

<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
            <ContentTemplate>
                <table border="0" cellpadding="1" cellspacing="1" style="width: 100%; text-align: center;
                    vertical-align: text-top">
                    <tr style="vertical-align: top" class="TablaFilaTitulo">
                        <td align="center" colspan="2">
                            <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE MEDIDAS CAUTELARES</asp:Label></td>
                    </tr>
                    <tr id="filaTipoMedidaCautelar" runat="server" visible="false">
                        <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                            <asp:Label ID="lblTipoMedidaCautelar" runat="server" CssClass="TextoEtiqueta" Text="Tipo Medida Cautelar :"></asp:Label></td>
                        <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                            <asp:DropDownList ID="ddlTipoMedidaCautelar" runat="server" CssClass="TextoDetalle"
                                Width="40%">
                            </asp:DropDownList><asp:RequiredFieldValidator ID="rfvTipoMedidaCautelar" runat="server"
                                ControlToValidate="ddlTipoMedidaCautelar" Width="7px">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                            <asp:Label ID="lblDescripcion" runat="server" CssClass="TextoEtiqueta" Text="Descripcion :"></asp:Label></td>
                        <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                            <asp:TextBox ID="txtDescripcion" TextMode="MultiLine" runat="server" CssClass="TextoDetalle"
                                Width="70%" MaxLength="500"></asp:TextBox><asp:RequiredFieldValidator ID="rfvValidaDescripcion"
                                    runat="server" ControlToValidate="txtDescripcion" Width="7px">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                            <asp:Label ID="lblFechaMedidaCautelar" runat="server" Text="Fecha Medida Cautelar :"
                                CssClass="TextoEtiqueta"></asp:Label></td>
                        <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                            <dc:DateControl ID="calFechaMedidaCaultelar" runat="server" MaxLength="10" CssClass="TextoDetalle"></dc:DateControl><asp:RequiredFieldValidator
                                ID="rfvFechaMedidaCautelar" runat="server" ControlToValidate="calFechaMedidaCaultelar"
                                Width="7px">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                            <asp:Label ID="lblObservacion" runat="server" Text="Observacion :" CssClass="TextoEtiqueta"></asp:Label></td>
                        <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                            <asp:TextBox ID="txtObservacion" TextMode="MultiLine" runat="server" CssClass="TextoDetalle"
                                Width="70%" MaxLength="2000"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                            <asp:Label ID="lblObjetoEmbargo" runat="server" Text="Objeto de Embargo :" CssClass="TextoEtiqueta"
                                Visible="True"></asp:Label>
                        </td>
                        <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                            <asp:DropDownList ID="ddlObjetoEmbargo" runat="server" CssClass="TextoDetalle" Width="40%"
                                Visible="True">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                            <asp:Label ID="lblTipoEmbargo" runat="server" Text="Tipo de Embargo :" CssClass="TextoEtiqueta"
                                Visible="True"></asp:Label></td>
                        <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                            <asp:DropDownList ID="ddlTipoEmbargo" runat="server" CssClass="TextoDetalle" Width="40%"
                                Visible="True">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                            <asp:Label ID="lblEmbargoAplicado" runat="server" Text="Embargo Aplicado :" CssClass="TextoEtiqueta"
                                Visible="True"></asp:Label></td>
                        <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                            <asp:DropDownList ID="ddlEmbargoAplicado" runat="server" CssClass="TextoDetalle"
                                Width="40%" Visible="True">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                            <asp:Label ID="lblFechaOrdenamiento" runat="server" Text="Fecha de Ordenamiento :"
                                CssClass="TextoEtiqueta"></asp:Label></td>
                        <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                            <dc:DateControl ID="calFechaOrdenamiento" runat="server" MaxLength="10" CssClass="TextoDetalle"></dc:DateControl><asp:RequiredFieldValidator
                                ID="rfvFechaOrdenamiento" runat="server" ControlToValidate="calFechaOrdenamiento"
                                Width="7px">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                            <asp:Label ID="lblMontoOrdenado" runat="server" Text="Monto Ordenado :" CssClass="TextoEtiqueta"></asp:Label></td>
                        <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                            <ewc:NumericBox ID="nbMontoOrdenado" runat="server" MaxLength="20" CssClass="TextoDetalle"
                                DecimalSign="," GroupingSeparator="'"></ewc:NumericBox><asp:RequiredFieldValidator
                                    ID="rfvValidaMontoOrdenado" runat="server" ControlToValidate="nbMontoOrdenado"
                                    Width="7px">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 30%" class="TablaColumnaEtiqueta">
                            <asp:Label ID="lblMoneda" runat="server" Text="Moneda :" CssClass="TextoEtiqueta"></asp:Label></td>
                        <td align="left" style="width: 70%" valign="top" class="TablaColumnaDetalle">
                            <asp:DropDownList ID="ddlMoneda" runat="server" CssClass="TextoDetalle" AutoPostBack="true"
                                Width="40%">
                            </asp:DropDownList><asp:RequiredFieldValidator ID="rfvMoneda" runat="server" InitialValue="-1"
                                ControlToValidate="ddlMoneda" Width="7px">*</asp:RequiredFieldValidator></td>
                    </tr>
                    <tr>
                        <td align="right" style="width: 30%;" class="TablaColumnaEtiqueta">
                            <asp:Label ID="lblTipoCambio" runat="server" Text="Tipo de Cambio :" CssClass="TextoEtiqueta"></asp:Label></td>
                        <td align="left" style="width: 70%;" valign="top" class="TablaColumnaDetalle">
                            <asp:DropDownList ID="ddlTipoCambio" runat="server" CssClass="TextoDetalle" Width="40%"
                                Enabled="False">
                            </asp:DropDownList></td>
                    </tr>
                    <tr style="height: 5px">
                    </tr>
                    <tr>
                        <td align="center" colspan="2" style="width: 100%">
                            <asp:Panel ID="pnlGrillaFraccionamiento" runat="server" Width="100%" Visible="False">
                                <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                    <tr style="text-align: center">
                                        <td align="center" style="width: 100%">
                                            <table cellpadding="1" cellspacing="1" border="0" style="width: 75%">
                                                <tr>
                                                    <td style="width: 50%" align="center">
                                                        <asp:Button ID="btnGrabar" runat="server" Text="Grabar" CssClass="BotonEstandar" />
                                                    </td>
                                                    <td style="width: 50%" align="center">
                                                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="BotonEstandar"
                                                            CausesValidation="False" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <hr />
                                        </td>
                                    </tr>
                                    <tr align="center" valign="top">
                                        <td style="width: 100%; text-align: right">
                                            <asp:Button ID="btnAgregarFraccionamientoDetalle" runat="server" CssClass="BotonEstandar"
                                                Text="Agregar Fraccionamiento" Width="150px" CausesValidation="False" />
                                            <asp:Button ID="btnModificarFraccionamiento" runat="server" CssClass="BotonEstandar"
                                                Text="Modificar" CausesValidation="False" />
                                            <asp:Button ID="btnEliminarFraccionamiento" runat="server" CssClass="BotonEstandar"
                                                Text="Eliminar" CausesValidation="False" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" style="width: 30%" class="TablaColumnaDetalle">
                                            <asp:GridView ID="gvFraccionamiento" runat="server" AllowSorting="True" AutoGenerateColumns="False"
                                                PageSize="6" Width="100%">
                                                <PagerSettings PageButtonCount="15" />
                                                <PagerStyle CssClass="PagerGrilla" />
                                                <RowStyle CssClass="ItemGrilla" />
                                                <HeaderStyle CssClass="GrillaTitulo" Height="20px" />
                                                <AlternatingRowStyle CssClass="AlternateItemGrilla" />
                                                <Columns>
                                                    <asp:BoundField HeaderText="NRO">
                                                        <ItemStyle Width="5%" />
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CondicionEmbargo" HeaderText="Condicion Embargo" ReadOnly="True">
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="EntidadFinanciera" HeaderText="Entidad Financiera" ReadOnly="True">
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Eatfc_nMonto" HeaderText="Monto" ReadOnly="True" DataFormatString="{0:###,###,###.00}"
                                                        ApplyFormatInEditMode="True" HtmlEncode="False"></asp:BoundField>
                                                    <asp:BoundField DataField="Eatfc_dFechaEjecucion" HeaderText="Fecha Ejecucion" HtmlEncode="False"
                                                        ApplyFormatInEditMode="True" ReadOnly="True" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                                                </Columns>
                                            </asp:GridView>
                                            <asp:Label ID="lblResultadoFraccionamiento" runat="server" CssClass="ResultadoBusqueda"
                                                Visible="False"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100%" align="right">
                                            <input id="hGrillaIndicePagina" runat="server" name="hGrillaIndicePagina" style="width: 16px;
                                                height: 16px; size: 1" type="hidden" />
                                            <input id="hGrillaColumnaOrdenamiento" runat="server" name="hGrillaColumnaOrdenamiento"
                                                style="width: 16px; height: 16px; size: 1" type="hidden" />
                                            <input id="hCodigoFraccionamiento" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                name="hCodigoFraccionamiento" runat="server" />
                                            <asp:Label ID="lblTotalRegistrosFraccionamiento" runat="server" CssClass="TextoNormal"
                                                Visible="False">TOTAL REGISTROS:</asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2" style="width: 100%">
                            <asp:Panel ID="pnlDetalleFraccionamiento" runat="server" Width="100%" Visible="false">
                                <table cellpadding="1" cellspacing="1" border="0" width="100%">
                                    <tr>
                                        <td align="center" colspan="4">
                                        </td>
                                    </tr>
                                    <tr align="center" valign="top">
                                        <td style="width: 100%; text-align: right" colspan="4">
                                            <asp:Button ID="btnAgregarFraccionamientoGrilla" runat="server" CssClass="BotonEstandar"
                                                Text="Ver Fraccionamientos" Width="150px" CausesValidation="False" />
                                            <asp:Button ID="btnAgregarFraccionamiento" runat="server" CssClass="BotonEstandar"
                                                Text="Agregar" CausesValidation="False" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" style="width: 18%" class="TablaColumnaEtiqueta">
                                            <asp:Label ID="lblCondicionEmbargoFraccionamiento" runat="server" Text="Condicion Embargo :"
                                                CssClass="TextoEtiqueta"></asp:Label></td>
                                        <td align="left" style="width: 32%" class="TablaColumnaDetalle">
                                            <asp:DropDownList ID="ddlCondicionEmbargoFraccionamiento" runat="server" CssClass="TextoDetalle"
                                                Width="90%">
                                            </asp:DropDownList>
                                            <asp:Label ID="lblfaltaCondicionEmbargo" runat="server" Text="*" Visible="false"
                                                CssClass="TextoRojo">
                                            </asp:Label></td>
                                        <td align="right" style="width: 18%" class="TablaColumnaEtiqueta">
                                            <asp:Label ID="lblEntidadFinancieraFraccionamiento" runat="server" Text="Entidad Financiera :"
                                                CssClass="TextoEtiqueta"></asp:Label></td>
                                        <td align="left" style="width: 32%" class="TablaColumnaDetalle">
                                            <asp:DropDownList ID="ddlEntidadFinancieraFraccionamiento" runat="server" CssClass="TextoDetalle"
                                                Width="90%">
                                            </asp:DropDownList>
                                            <asp:Label ID="lblFaltaEntidadFinanciera" runat="server" Text="*" Visible="false"
                                                CssClass="TextoRojo">
                                            </asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" style="width: 18%" class="TablaColumnaEtiqueta">
                                            <asp:Label ID="lblMontoFraccionamiento" runat="server" Text="Monto :" CssClass="TextoEtiqueta"></asp:Label></td>
                                        <td align="left" style="width: 32%" class="TablaColumnaDetalle">
                                            <ewc:NumericBox ID="nbMontoFraccionamiento" runat="server" CssClass="TextoDetalle"
                                                MaxLength="20"></ewc:NumericBox>
                                            <asp:Label ID="lblFaltaMonto" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                            </asp:Label></td>
                                        <td align="right" style="width: 18%" class="TablaColumnaEtiqueta">
                                            <asp:Label ID="lblFechaEjecucionFraccionamiento" runat="server" Text="Fecha Ejecucion :"
                                                CssClass="TextoEtiqueta">
                                            </asp:Label></td>
                                        <td align="left" style="width: 32%" class="TablaColumnaDetalle">
                                            <dc:DateControl ID="calFechaEjecucionFraccionamiento" runat="server" MaxLength="10"
                                                CssClass="TextoDetalle"></dc:DateControl>
                                            <asp:Label ID="lblFaltaFechaEjecucion" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                            </asp:Label></td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
