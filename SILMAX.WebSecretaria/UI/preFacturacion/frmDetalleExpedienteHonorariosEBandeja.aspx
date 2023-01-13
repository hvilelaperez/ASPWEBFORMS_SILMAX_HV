<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleExpedienteHonorariosEBandeja.aspx.vb"
    Inherits="UI_webForm_frmDetalleExpedienteHonorariosEspeciales"%>
    
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>

<%@ Register Assembly="WebDateControl" Namespace="WebDateControl" TagPrefix="dc" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center;
            vertical-align: text-top">
            <tr style="vertical-align: top">
                <!--Region de Trabajo del Desarrollador -->
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
                        <tr class="TablaFilaTitulo">
                            <td align="center">
                                <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRO Y MANTENIMIENTO DE HONORARIOS ESPECIALES</asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                                    <ContentTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0" width="100%">
                                            <tr>
                                                <td class="TablaColumnaEtiqueta" align="right" style="width: 20%">
                                                    <asp:Label ID="lblHonorarioEspecial" runat="server" Text="Honorario Especial :" CssClass="Textoetiqueta">
                                                    </asp:Label></td>
                                                <td align="left" style="width: 30%" valign="top" class="TablaColumnaDetalle">
                                                    <asp:DropDownList ID="ddlHonorarioEspecial" runat="server" CssClass="TextoDetalle"
                                                        Width="90%">
                                                    </asp:DropDownList><asp:RequiredFieldValidator ID="rfvHonorarioEspecial" runat="server" ControlToValidate="ddlHonorarioEspecial"
                                                        InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                <td class="TablaColumnaEtiqueta" align="right" style="width: 20%" valign="top">
                                                    <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoDetalle" Width="90%" Visible="False">
                                                    </asp:DropDownList></td>
                                                <td align="left" style="width: 30%" valign="top" class="TablaColumnaDetalle">
                                                    &nbsp;
                                                    <asp:Label ID="lblAsesor" runat="server" CssClass="Textoetiqueta" Text="Asesor :" Visible="False"></asp:Label>
                                                    <asp:RequiredFieldValidator ID="rfvValidaAsesor" runat="server" ControlToValidate="ddlAsesor"
                                                        InitialValue="-1" Visible="False">*</asp:RequiredFieldValidator></td>
                                            </tr>
                                            <tr>
                                                <td class="TablaColumnaEtiqueta" align="right" style="width: 20%">
                                                    <asp:Label ID="lblConcepto" runat="server" CssClass="Textoetiqueta" Text="Concepto :">
                                                    </asp:Label></td>
                                                <td align="left" valign="top" colspan="3" style="width: 30%" class="TablaColumnaDetalle">
                                                    <asp:TextBox ID="txtConcepto" TextMode="MultiLine" runat="server" CssClass="TextoDetalle"
                                                        Width="95%" MaxLength="500"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvConcepto" runat="server" ControlToValidate="txtConcepto">*</asp:RequiredFieldValidator></td>
                                            </tr>
                                            <tr>
                                                <td class="TablaColumnaEtiqueta" align="right" style="width: 20%">
                                                    <asp:Label ID="lblModalidadPago" runat="server" Text="Modalidad de Pago :" CssClass="Textoetiqueta"></asp:Label></td>
                                                <td align="left" style="width: 30%" valign="top" class="TablaColumnaDetalle">
                                                    <asp:DropDownList ID="ddlModalidadPago" runat="server" CssClass="TextoDetalle" Width="60%">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvModalidadPago" runat="server" ControlToValidate="ddlModalidadPago"
                                                        InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                <td class="TablaColumnaEtiqueta" align="right" style="width: 20%" valign="top">
                                                    <asp:Label ID="lblMontoAcordado" runat="server" Text="Monto Acordado :" CssClass="Textoetiqueta"></asp:Label></td>
                                                <td align="left" style="width: 30%" valign="top" class="TablaColumnaDetalle">
                                                    <ewc:NumericBox ID="nbMontoAcordado" runat="server" MaxLength="20" CssClass="TextoDetalle"
                                                        DecimalSign="," GroupingSeparator="'"></ewc:NumericBox>
                                                    <asp:RequiredFieldValidator ID="rfvMontoAcordado" runat="server" ControlToValidate="nbMontoAcordado">*</asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="TablaColumnaEtiqueta" align="right" style="width: 20%">
                                                    <asp:Label ID="lblMoneda" runat="server" Text="Moneda :" CssClass="Textoetiqueta"></asp:Label></td>
                                                <td align="left" style="width: 30%" valign="top" class="TablaColumnaDetalle">
                                                    <asp:DropDownList ID="ddlMoneda" runat="server" CssClass="TextoDetalle" AutoPostBack="true"
                                                        Width="55%">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvMoneda" runat="server" ControlToValidate="ddlMoneda"
                                                        InitialValue="-1">*</asp:RequiredFieldValidator>
                                                    <asp:DropDownList ID="ddlTipoCambio" runat="server" CssClass="TextoDetalle" Width="30%"
                                                        Enabled="False">
                                                    </asp:DropDownList></td>
                                                <td class="TablaColumnaEtiqueta" align="right" style="width: 20%" valign="top">
                                                    <asp:Label ID="lblFechaAcuerdo" runat="server" Text="Fecha de Acuerdo :" CssClass="Textoetiqueta"></asp:Label></td>
                                                <td align="left" style="width: 30%" valign="top" class="TablaColumnaDetalle">
                                                    <dc:DateControl ID="calFechaAcuerdo" runat="server" MaxLength="10" CssClass="TextoDetalle"></dc:DateControl><asp:RequiredFieldValidator
                                                        ID="rfvFechaAcuerdo" runat="server" ControlToValidate="calFechaAcuerdo" InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                            </tr>
                                            <tr>
                                                <td class="TablaColumnaEtiqueta" align="right" style="width: 20%">
                                                    <asp:Label ID="lblCondicionPago" runat="server" CssClass="Textoetiqueta" Text="Condicion de Pago :">
                                                    </asp:Label></td>
                                                <td align="left" valign="top" colspan="3" style="width: 30%" class="TablaColumnaDetalle">
                                                    <asp:TextBox ID="txtCondicionPago" TextMode="MultiLine" runat="server" CssClass="TextoDetalle"
                                                        Width="95%" MaxLength="500"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvCondicionPago" runat="server" ControlToValidate="txtCondicionPago">*</asp:RequiredFieldValidator></td>
                                            </tr>
                                            <tr>
                                                <td colspan="4">
                                                    <hr>
                                                    <asp:Panel ID="pnlGrillaFraccionamiento" runat="server" Width="100%" Visible="false">
                                                        <table cellpadding="1" cellspacing="1" border="0" width="100%">
                                                            <tr align="center" valign="top">
                                                                <td style="width: 100%; text-align: right">
                                                                    <asp:Button ID="btnAgregarFraccionamientoDetalle" runat="server" CssClass="BotonEstandar"
                                                                        Text="Agregar" CausesValidation="False" />
                                                                    <asp:Button ID="btnModificarFraccionamiento" runat="server" CssClass="BotonEstandar"
                                                                        Text="Modificar" Visible="true" CausesValidation="False" />
                                                                    <asp:Button ID="btnEliminarFraccionamiento" runat="server" CssClass="BotonEstandar"
                                                                        Text="Eliminar" Visible="true" CausesValidation="False" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" style="width: 30%">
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
                                                                            <asp:BoundField DataField="eahfc_vEstadopago" HeaderText="Estado de Pago" ReadOnly="True">
                                                                                <ItemStyle HorizontalAlign="Left" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="eahfc_vNumeroDocumento" HeaderText="Numero Documento"
                                                                                ReadOnly="True"></asp:BoundField>
                                                                            <asp:BoundField DataField="eahfc_nMontoPago" HeaderText="Monto Pago" ReadOnly="True"
                                                                                ApplyFormatInEditMode="True" DataFormatString="{0:###,###,###.00}" HtmlEncode="False">
                                                                                <ItemStyle HorizontalAlign="Right" />
                                                                            </asp:BoundField>
                                                                            <asp:BoundField DataField="eahfc_vMoneda" HeaderText="Moneda" ReadOnly="True"></asp:BoundField>
                                                                            <asp:BoundField DataField="eahfc_dFechaDocumento" HeaderText="Fecha Documento" ReadOnly="True"
                                                                                DataFormatString="{0:dd/MM/yyyy}">
                                                                                <ItemStyle Width="15%" HorizontalAlign="Center" />
                                                                            </asp:BoundField>
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                    <asp:Label ID="lblResultadoFraccionamiento" runat="server" CssClass="ResultadoBusqueda"
                                                                        Visible="False"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 100%;" align="right">
                                                                    <input id="hCodigoFraccionamiento" style="width: 16px; height: 16px; size: 1" type="hidden"
                                                                        name="hCodigoFraccionamiento" runat="server" />
                                                                    <asp:Label ID="lblTotalRegistrosFraccionamiento" runat="server" CssClass="TextoNormal"
                                                                        Visible="False">TOTAL REGISTROS:0.0</asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <table cellpadding="0" style="width: 100%; height: 30px" cellspacing="0" border="0">
                                                                        <tr>
                                                                            <td style="text-align: right; width: 250px;">
                                                                                <asp:Button ID="btnGrabar" runat="server" Text="Grabar" CssClass="BotonEstandar" /></td>
                                                                            <td style="width: 20px">
                                                                            </td>
                                                                            <td style="text-align: left">
                                                                                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="BotonEstandar"
                                                                                    CausesValidation="False" />
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="4">
                                                    <asp:Panel ID="pnlDetalleFraccionamiento" runat="server" Width="100%" Visible="false">
                                                        <table cellpadding="1" cellspacing="1" border="0" width="100%">
                                                            <tr align="center" valign="top">
                                                                <td colspan="4" style="width: 100%; text-align: right">
                                                                    <asp:Button ID="btnAgregarFraccionamientoGrilla" runat="server" CssClass="BotonEstandar"
                                                                        Text="Ver Pagos" CausesValidation="False" />
                                                                    <asp:Button ID="btnAgregarFraccionamiento" runat="server" CssClass="BotonEstandar"
                                                                        Text="Agregar" CausesValidation="False" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblNumeroCT" runat="server" Text="Numero CT :" CssClass="Textoetiqueta"></asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <asp:TextBox ID="txtNumeroCT" runat="server" CssClass="TextoDetalle" Width="70%"
                                                                        MaxLength="20"></asp:TextBox></td>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblNumeroFile" runat="server" Text="Numero File :" CssClass="Textoetiqueta"></asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <asp:TextBox ID="txtNumeroFile" runat="server" CssClass="TextoDetalle" Width="70%"
                                                                        MaxLength="20"></asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblNumeroDocumento" runat="server" Text="Numero de Documento :" CssClass="Textoetiqueta">
                                                                    </asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <asp:TextBox ID="txtNumeroDocumento" runat="server" CssClass="TextoDetalle" Width="70%"
                                                                        MaxLength="20"></asp:TextBox></td>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblFechaDocumento" runat="server" Text="Fecha Documento :" CssClass="Textoetiqueta">
                                                                    </asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <dc:DateControl ID="calFechaDocumento" runat="server" MaxLength="10" CssClass="TextoDetalle"></dc:DateControl></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblTipoDocumento" runat="server" Text="Tipo de Documento :" CssClass="Textoetiqueta">
                                                                    </asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <asp:DropDownList ID="ddlTipoDocumento" runat="server" CssClass="TextoDetalle" Width="70%">
                                                                    </asp:DropDownList>
                                                                    <asp:Label ID="lblFaltaTipoDocumento" runat="server" CssClass="TextoRojo" Text="*"
                                                                        Visible="False"></asp:Label></td>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblFechaPago" runat="server" Text="Fecha de Pago :" CssClass="Textoetiqueta">
                                                                    </asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <dc:DateControl ID="calFechaPago" runat="server" MaxLength="10" CssClass="TextoDetalle"></dc:DateControl></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblMontoPago" runat="server" Text="Monto de Pago :" CssClass="Textoetiqueta"></asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <ewc:NumericBox ID="nbMontoPago" runat="server" CssClass="TextoDetalle" MaxLength="20"></ewc:NumericBox>
                                                                    <asp:Label ID="lblFaltaMontoPago" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                                                    </asp:Label></td>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblAprobadorPago" runat="server" Text="Aprobador Pago :" CssClass="Textoetiqueta"></asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <asp:DropDownList ID="ddlAprobadorPago" runat="server" CssClass="TextoDetalle" Width="80%">
                                                                    </asp:DropDownList><asp:Label ID="lblFaltaAprobadorPago" runat="server" CssClass="TextoRojo"
                                                                        Text="*" Visible="False"></asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblCodigoMoneda" runat="server" Text="Moneda :" CssClass="Textoetiqueta"></asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <asp:DropDownList ID="ddlMonedaFraccionamiento" runat="server" CssClass="TextoDetalle"
                                                                        AutoPostBack="true" Width="60%">
                                                                    </asp:DropDownList>
                                                                    <asp:Label ID="lblFaltaMoneda" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                                                    </asp:Label></td>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblTipoCambioFraccionamiento" runat="server" Text="Tipo de Cambio :"
                                                                        CssClass="Textoetiqueta"></asp:Label>
                                                                </td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <asp:DropDownList ID="ddlTipocambioFraccionamiento" runat="server" CssClass="TextoDetalle"
                                                                        AutoPostBack="true" Width="40%" Enabled="False">
                                                                    </asp:DropDownList></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblCondicionPagoFraccionamiento" runat="server" Text="Condicion Pago :"
                                                                        CssClass="Textoetiqueta"></asp:Label></td>
                                                                <td align="left" colspan="3" class="TablaColumnaDetalle">
                                                                    <asp:TextBox ID="txtCondicionPagoFraccionamiento" TextMode="MultiLine" runat="server"
                                                                        CssClass="TextoDetalle" Width="95%" MaxLength="500"></asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblEstadoPago" runat="server" Text="Estado de Pago :" CssClass="Textoetiqueta"></asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <asp:DropDownList ID="ddlEstadoPago" runat="server" CssClass="TextoDetalle" Width="80%">
                                                                    </asp:DropDownList>
                                                                    <asp:Label ID="lblFaltaEstadoPago" runat="server" Text="*" Visible="false" CssClass="TextoRojo">
                                                                    </asp:Label></td>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblNumeroCarta" runat="server" Text="Numero Carta :" CssClass="Textoetiqueta"></asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <asp:TextBox ID="txtNumeroCarta" runat="server" CssClass="TextoDetalle" Width="70%">
                                                                    </asp:TextBox></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblFechaCarta" runat="server" Text="Fecha Carta :" CssClass="Textoetiqueta"></asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <dc:DateControl ID="calFechaCarta" runat="server" MaxLength="10" CssClass="TextoDetalle"></dc:DateControl></td>
                                                                <td align="right" style="width: 20%" class="TablaColumnaEtiqueta">
                                                                    <asp:Label ID="lblMontoCarga" runat="server" Text="Monto Carta :" CssClass="Textoetiqueta"></asp:Label></td>
                                                                <td align="left" style="width: 30%" class="TablaColumnaDetalle">
                                                                    <ewc:NumericBox ID="nbMontoCarga" runat="server" CssClass="TextoDetalle" DecimalPlaces="2"></ewc:NumericBox>
                                                                    <asp:Label ID="lblFaltaMontoCarta" runat="server" CssClass="TextoRojo" Text="*" Visible="False"></asp:Label></td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnAgregarFraccionamientoGrilla" />
                                        <asp:AsyncPostBackTrigger ControlID="btnAgregarFraccionamiento" />
                                        <asp:AsyncPostBackTrigger ControlID="btnGrabar" />
                                        <asp:AsyncPostBackTrigger ControlID="btnCancelar" />
                                        <asp:AsyncPostBackTrigger ControlID="btnAgregarFraccionamientoDetalle" />
                                        <asp:AsyncPostBackTrigger ControlID="btnModificarFraccionamiento" />
                                        <asp:AsyncPostBackTrigger ControlID="btnEliminarFraccionamiento" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    ShowSummary="False" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
