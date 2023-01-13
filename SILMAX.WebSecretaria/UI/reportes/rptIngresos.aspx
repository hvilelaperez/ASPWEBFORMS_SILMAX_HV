<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptIngresos.aspx.vb" Inherits="UI_reportes_rptIngresos" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html>
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body class="body" onkeydown="return BloquearPostBackAlPrecionarTecla();" onload="ConfigurarPaginaWebAlCargarla();"
    onunload="ConfigurarPaginaWebAlDescargarla();">
    <form id="form1" runat="server">
        <table id="tGeneral" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            text-align: center">
            <tr>
                <td>
                    <table id="tWFijo" border="0" cellpadding="0" cellspacing="0" style="width: 1002px;
                        text-align: center">
                        <tr>
                            <td style="width: 5px">
                            </td>
                            <td>
                                <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                    text-align: center">
                                    <tr style="vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td style="height: 90px">
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 450px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td style="height: 360px">
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 100%;">
                                                        <br />
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td>
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" class="TablaFilaTitulo" colspan="6" style="height: 19px">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE DE INGRESOS</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 19px;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                                            <td style="width: 30%; height: 19px;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlArea" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 19px;" class="TablaColumnaDetalle">
                                                                                <asp:RequiredFieldValidator ID="rfvAreaExpediente" runat="server" ControlToValidate="ddlArea">*</asp:RequiredFieldValidator></td>
                                                                            <td align="right" style="width: 10%" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label24" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td style="width: 30%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoExpediente" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 19px;" class="TablaColumnaDetalle">
                                                                                <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente"
                                                                                    ErrorMessage="*">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td colspan="6" style="height: 20px" class="TablaColumnaDetalle">
                                                                                <uc3:ucLineaHorizontal ID="UcLineaHorizontal2" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 24px;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Numero Expediente:</asp:Label></td>
                                                                            <td style="width: 30%; height: 24px;" class="TablaColumnaDetalle">
                                                                                <asp:TextBox ID="txtNroExpediente" runat="server" CssClass="TextoDetalle" Width="100%"></asp:TextBox></td>
                                                                            <td style="width: 5%; height: 24px;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 10%; height: 24px;" class="TablaColumnaEtiqueta   ">
                                                                            </td>
                                                                            <td style="width: 30%; height: 24px" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%; height: 24px" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:RadioButton ID="rbDemandante" runat="server" Text="Demandante" CssClass="TextoEtiqueta"
                                                                                    GroupName="Grupo" Checked="True" />
                                                                                &nbsp;
                                                                                <asp:RadioButton ID="rbDemandado" runat="server" Text="Demandado" CssClass="TextoEtiqueta"
                                                                                    GroupName="Grupo" /></td>
                                                                            <td style="width: 5%" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 10%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                                                            <td style="width: 30%; height: 20px" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 20px" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 20px" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Empresa TDP:</asp:Label></td>
                                                                            <td style="width: 30%; height: 20px" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEmpresa" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 20px" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 10%; height: 20px;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                                            <td style="width: 30%; height: 20px" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 20px" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:ListBox ID="ListEmpresa" runat="server" Width="100%" CssClass="TextoEstandar"
                                                                                    Height="100%"></asp:ListBox></td>
                                                                            <td style="width: 5%" align="right" class="TablaColumnaDetalle">
                                                                                <asp:Button ID="bntAdicionarEmpresa" runat="server" CssClass="BotonEstandar"
                                                                                    Text="+" Width="20px" CausesValidation="False" />
                                                                                <br />
                                                                                <br />
                                                                                <asp:Button ID="bntQuitarEmpresa" runat="server" CssClass="BotonEstandar"
                                                                                    Text="-" Width="20px" CausesValidation="False" />
                                                                            </td>
                                                                            <td align="right" style="width: 10%;" class="TablaColumnaEtiqueta   ">
                                                                            </td>
                                                                            <td style="width: 30%; height: 20px" class="TablaColumnaDetalle">
                                                                                <asp:ListBox ID="ListAsesor" runat="server" Width="100%" CssClass="TextoEstandar"
                                                                                    Height="100%"></asp:ListBox></td>
                                                                            <td style="width: 5%; height: 20px" align="right" class="TablaColumnaDetalle">
                                                                                <asp:Button ID="btnAdicionarAsesor" runat="server" CssClass="BotonEstandar"
                                                                                    Text="+" Width="20px" CausesValidation="False" /><br />
                                                                                <br />
                                                                                <asp:Button ID="btnQuitarAsesor" runat="server" CssClass="BotonEstandar"
                                                                                    Text="-" Width="20px" CausesValidation="False" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 20px" class="TablaColumnaEtiqueta   ">
                                                                                </td>
                                                                            <td style="width: 30%; height: 20px" class="TablaColumnaDetalle">
                                                                                </td>
                                                                            <td style="width: 5%; height: 20px" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td id="FilaEntidad_Etiqueta" visible="false" runat="server" align="right" style="width: 10%;" class="TablaColumnaEtiqueta   ">
                                                                                </td>
                                                                            <td id="FilaEntidad_Combo" visible="false"  runat="server"  style="width: 30%; height: 20px" class="TablaColumnaDetalle">
                                                                                &nbsp;</td>
                                                                            <td style="width: 5%; height: 20px" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 20px" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Tipo Ingreso:</asp:Label></td>
                                                                            <td style="width: 30%; height: 20px" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoIngreso" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 20px" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 10%" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label13" runat="server" CssClass="TextoEtiqueta">Tipo Documento:</asp:Label></td>
                                                                            <td style="width: 30%; height: 20px" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoDocumento" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 20px" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 57px;" class="TablaColumnaEtiqueta   ">
                                                                            </td>
                                                                            <td style="width: 30%; height: 57px;" class="TablaColumnaDetalle">
                                                                                <asp:ListBox ID="ListTipoIngreso" runat="server" Width="100%" CssClass="TextoEstandar"
                                                                                    Height="100%"></asp:ListBox></td>
                                                                            <td style="width: 5%; height: 57px;" align="right" class="TablaColumnaDetalle">
                                                                                <asp:Button ID="btnAdicionarTipoIngreso" runat="server" CssClass="BotonEstandar"
                                                                                    Text="+" Width="20px" CausesValidation="False" /><br />
                                                                                <br />
                                                                                <asp:Button ID="btnQuitarTipoIngreso" runat="server" CssClass="BotonEstandar"
                                                                                    Text="-" Width="20px" CausesValidation="False" />
                                                                            </td>
                                                                            <td align="right" style="width: 10%; height: 57px;" valign="top" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Numero Documento:</asp:Label></td>
                                                                            <td style="width: 30%; height: 57px" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:TextBox ID="txtNroDocumento" runat="server" CssClass="TextoDetalle" Width="100%"></asp:TextBox></td>
                                                                            <td style="width: 5%; height: 57px" align="right" class="TablaColumnaDetalle">
                                                                                <br />
                                                                                <br />
                                                                                </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 30px" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta">Rango de Fecha del Registro:</asp:Label></td>
                                                                            <td style="width: 30%; height: 30px" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta">desde:</asp:Label><ewc:CalendarPopup
                                                                                    ID="calFechaInicio" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                                                    GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                                <asp:Label ID="Label10" runat="server" CssClass="TextoEtiqueta">hasta:</asp:Label><ewc:CalendarPopup
                                                                                    ID="calFechaFin" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                                                    GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                                &nbsp;</td>
                                                                            <td style="width: 5%; height: 30px" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 10%; height: 30px;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta" Width="115px">Moneda:</asp:Label></td>
                                                                            <td style="width: 30%; height: 30px" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlMoneda" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 30px" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <uc3:ucLineaHorizontal ID="UcLineaHorizontal1" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%; text-align: center;">
                                                        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center" style="height: 6px">
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" Width="121px" />&nbsp;<asp:Button ID="btnLimpiar" runat="server"
                                                                            CausesValidation="False" CssClass="BotonEstandarPrincipal" Text="Limpiar" Width="121px" /></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" style="width: 100%; text-align: right;">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="width: 100%; height: 4px;">
                                                                    &nbsp;<rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%">
                                                                    </rsweb:ReportViewer>
                                                                    <!-- Grilla -->
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 60px; vertical-align: top">
                                        <!--Region del Pie de Pagina-->
                                        <td>
                                            <uc2:ucPiePagina ID="CuPiePagina1" runat="server" />
                                        </td>
                                    </tr>
                                </table>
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
