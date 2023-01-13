<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rptEgresos.aspx.vb" Inherits="UI_reportes_rptEgresos" %>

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
                                    <tr style="height: 90px; vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td>
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 360px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td style="height: 360px">
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr>
                                                    <td style="width: 100%; height: 530px;" class="TablaColumnaDetalle">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td class="TablaColumnaDetalle">
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="center" class="TablaFilaTitulo" colspan="6" style="height: 16px">
                                                                                <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">REPORTE DE EGRESOS</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left" colspan="6" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label10" runat="server" CssClass="TextoEtiqueta" Font-Bold="True">Filtro para el Reporte de Egresos</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                                            <td style="width: 30%;">
                                                                                <asp:DropDownList ID="ddlArea_E" runat="server" CssClass="TextoEstandar" Width="100%"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList>
                                                                            </td>
                                                                            <td style="width: 5%;" align="left" class="TablaColumnaDetalle">
                                                                                <asp:RequiredFieldValidator ID="rfvAreaExpediente" runat="server" ControlToValidate="ddlArea_E"
                                                                                    InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label24" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoExpediente_E" runat="server" AutoPostBack="True" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                                <asp:RequiredFieldValidator ID="rfvTipoExpediente" runat="server" ControlToValidate="ddlTipoExpediente_E"
                                                                                    InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaDetalle" colspan="6">
                                                                                <uc3:ucLineaHorizontal ID="UcLineaHorizontal3" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta">Nro Expediente:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:TextBox ID="txtNroExpediente_E" runat="server" CssClass="TextoDetalle" Width="100%"></asp:TextBox></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta">Asunto:</asp:Label></td>
                                                                            <td style="width: 30%;">
                                                                                <asp:DropDownList ID="ddlAsunto_E" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:RadioButton ID="rbDemandante_E" runat="server" Text="Demandante" CssClass="TextoEtiqueta"
                                                                                    GroupName="Grupo" Checked="True" />
                                                                                &nbsp;
                                                                                <asp:RadioButton ID="rbDemandado_E" runat="server" Text="Demandado" CssClass="TextoEtiqueta"
                                                                                    GroupName="Grupo" /></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Empresa TDP:</asp:Label></td>
                                                                            <td style="width: 30%; height: 20px;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEmpresa_E" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 20px;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                                            <td style="width: 30%; height: 20px;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsesor_E" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 20px;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:ListBox ID="listEmpresa_E" runat="server" Width="100%" CssClass="TextoEstandar">
                                                                                </asp:ListBox></td>
                                                                            <td style="width: 5%" align="right" class="TablaColumnaDetalle">
                                                                                <asp:Button ID="bntAdicionarEmpresa" runat="server" CssClass="BotonEstandarPrincipal"
                                                                                    Text="+" Width="20px" CausesValidation="False" />
                                                                                <asp:Button ID="bntQuitarEmpresa" runat="server" CssClass="BotonEstandarPrincipal"
                                                                                    Text="-" Width="20px" CausesValidation="False" />
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                </td>
                                                                            <td style="width: 5%" align="right" class="TablaColumnaDetalle">
                                                                                &nbsp;
                                                                            </td>
                                                                            
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta">Modalidad de Pago:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlModalidad_E" runat="server" CssClass="TextoEstandar" Width="100%"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList>
                                                                            </td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="FilaViaPago" visible="false" runat="server">
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label19" runat="server" CssClass="TextoEtiqueta">Via de Pago:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlViaPago_E" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta">Tipo de Egreso:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoEgreso_E" runat="server" CssClass="TextoEstandar" Width="100%"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="FilaGrupo" visible="false" runat="server">
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label26" runat="server" CssClass="TextoEtiqueta">Grupo:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlGrupo_E" runat="server" CssClass="TextoEstandar" Width="100%"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="FilaCuadroTasa" visible="false" runat="server">
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label27" runat="server" CssClass="TextoEtiqueta">Cuadro de Tasa:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlCuadroTasa_E" runat="server" CssClass="TextoEstandar" Width="100%"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr id="FilaConceptoTasa" visible="false" runat="server">
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label28" runat="server" CssClass="TextoEtiqueta">Concepto de Tasa:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlConceptoTasa_E" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label12" runat="server" CssClass="TextoEtiqueta">Estado del Egreso:</asp:Label></td>
                                                                            <td style="width: 30%" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEstadoEgreso_E" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Rango Fecha del Estado:</asp:Label></td>
                                                                            <td style="width: 30%" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta">Inicio:</asp:Label>
                                                                                <ewc:CalendarPopup ID="calFechaInicio_E" runat="server" ClearDateText="Limpiar Fecha"
                                                                                    CssClass="TextoDetalleSinBorde" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                                <asp:Label ID="Label25" runat="server" CssClass="TextoEtiqueta">Fin:</asp:Label>&nbsp;<ewc:CalendarPopup
                                                                                    ID="calFechaFin_E" runat="server" ClearDateText="Limpiar Fecha" CssClass="TextoDetalleSinBorde"
                                                                                    GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Width="70px">
                                                                                    <TextBoxLabelStyle CssClass="TextoDetalle" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ewc:CalendarPopup>
                                                                            </td>
                                                                            <td style="width: 5%" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label13" runat="server" CssClass="TextoEtiqueta">Moneda:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlMoneda_E" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaDetalle" colspan="6">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                        </tr>
                                                                    </table>
                                                                    <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="left" colspan="6" class="TablaColumnaDetalle" style="width: 100%">
                                                                                <asp:Label ID="Label15" runat="server" CssClass="TextoEtiqueta" Font-Bold="True">Filtro para el Reporte de Egresos(Pago Fijo)</asp:Label></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta">Area:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlArea_EP" runat="server" CssClass="TextoEstandar" Width="100%"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                                <asp:RequiredFieldValidator ID="rfvAreaExpediente_EP" runat="server" ControlToValidate="ddlArea_EP"
                                                                                    InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label21" runat="server" CssClass="TextoEtiqueta">Tipo Expediente:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlTipoExpediente_EP" runat="server" CssClass="TextoEstandar"
                                                                                    Width="100%" AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                                <asp:RequiredFieldValidator ID="rfvTipoExpediente_EP" runat="server" ControlToValidate="ddlTipoExpediente_EP"
                                                                                    InitialValue="-1">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaDetalle" colspan="6" style="height: 26px">
                                                                                <uc3:ucLineaHorizontal ID="UcLineaHorizontal4" runat="server" />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label20" runat="server" CssClass="TextoEtiqueta">Asesor:</asp:Label></td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsesor_EP" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 67px;" class="TablaColumnaEtiqueta   ">
                                                                            </td>
                                                                            <td style="width: 30%; height: 67px;" class="TablaColumnaDetalle">
                                                                                <asp:ListBox ID="listAsesor_EP" runat="server" CssClass="TextoEstandar" Width="100%">
                                                                                </asp:ListBox></td>
                                                                            <td style="width: 5%; height: 67px;" align="right" class="TablaColumnaDetalle">
                                                                                <asp:Button ID="bntAdicionarAsesor_EP" runat="server" CssClass="BotonEstandarPrincipal"
                                                                                    Text="+" Width="20px" CausesValidation="False" /><br />
                                                                                <br />
                                                                                <asp:Button ID="bntQuitarAsesor_EP" runat="server" CssClass="BotonEstandarPrincipal"
                                                                                    Text="-" Width="20px" CausesValidation="False" /></td>
                                                                            <td align="right" style="width: 15%; height: 67px;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%; height: 67px;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%; height: 67px;" class="TablaColumnaDetalle">
                                                                                <br />
                                                                                <br />
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label22" runat="server" CssClass="TextoEtiqueta">Fecha de Inicio de Registro:</asp:Label></td>
                                                                            <td style="width: 30%; height: 20px;" align="right" class="TablaColumnaDetalle">
                                                                                &nbsp;<asp:Label ID="Label14" runat="server" CssClass="TextoEtiqueta">Anio:</asp:Label><asp:DropDownList
                                                                                    ID="ddlAnioInicio_EP" runat="server" CssClass="TextoEstandar" Width="30%">
                                                                                </asp:DropDownList>
                                                                                <asp:Label ID="Label16" runat="server" CssClass="TextoEtiqueta">Mes:</asp:Label><asp:DropDownList
                                                                                    ID="ddlMesInicio_EP" runat="server" CssClass="TextoEstandar" Width="40%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%; height: 20px;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%; height: 20px;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%; height: 20px;" class="TablaColumnaDetalle">
                                                                                &nbsp;</td>
                                                                            <td style="width: 5%; height: 20px;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta   ">
                                                                                <asp:Label ID="Label23" runat="server" CssClass="TextoEtiqueta">Fecha de Fin de Registro:</asp:Label></td>
                                                                            <td style="width: 30%;" align="right" class="TablaColumnaDetalle">
                                                                                &nbsp;<asp:Label ID="Label17" runat="server" CssClass="TextoEtiqueta">Anio:</asp:Label><asp:DropDownList
                                                                                    ID="ddlAnioFin_EP" runat="server" CssClass="TextoEstandar" Width="30%">
                                                                                </asp:DropDownList>
                                                                                <asp:Label ID="Label18" runat="server" CssClass="TextoEtiqueta">Mes:</asp:Label><asp:DropDownList
                                                                                    ID="ddlMesFin_EP" runat="server" CssClass="TextoEstandar" Width="40%">
                                                                                </asp:DropDownList></td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td align="right" style="width: 15%;" class="TablaColumnaEtiqueta">
                                                                            </td>
                                                                            <td style="width: 30%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                            <td style="width: 5%;" class="TablaColumnaDetalle">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" class="TablaColumnaDetalle" colspan="6" style="height: 20px; text-align: center">
                                                                                <asp:Label ID="Label9" runat="server" CssClass="TextoEtiqueta" Visible="False">Ordenado por:</asp:Label>
                                                                                <asp:DropDownList ID="ddlOrdenarPor" runat="server" CssClass="TextoEstandar" Width="20%"
                                                                                    Visible="False">
                                                                                    <asp:ListItem Value="expec_vNumeroExpediente">Nro Expediente</asp:ListItem>
                                                                                    <asp:ListItem Value="tablc_vDescripcion_TipoEgreso">Tipo Egreso</asp:ListItem>
                                                                                    <asp:ListItem Value="eamec_dFechaModifica">Fecha Estado</asp:ListItem>
                                                                                </asp:DropDownList>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width: 100%">
                                                        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                                            <tr>
                                                                <td align="center" style="height: 6px">
                                                                    <asp:Button ID="btnGenerarReporte" runat="server" CssClass="BotonEstandarPrincipal"
                                                                        Text="Generar Reporte" Width="121px" />&nbsp;<asp:Button ID="btnLimpiar" runat="server"
                                                                            CausesValidation="False" CssClass="BotonEstandarPrincipal" Text="Limpiar" Width="121px" /></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center" style="width: 100%; text-align: right; height: 31px;">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" style="width: 100%; height: 12px;">
                                                                    <!-- Grilla -->
                                                                    <rsweb:ReportViewer ID="rpv" runat="server" Height="800px" Width="100%">
                                                                    </rsweb:ReportViewer>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 60px; vertical-align: top">
                                        <!--Region del Pie de Pagina-->
                                        <td style="height: 1px">
                                            <uc2:ucPiePagina ID="CuPiePagina1" runat="server" />
                                        </td>
                                    </tr>
                                </table>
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
