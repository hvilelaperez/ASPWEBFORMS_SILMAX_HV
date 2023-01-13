<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmReporteExpedientePorMateria.aspx.vb"
    Inherits="UI_reportes_frmReporteExpedientePorMateria" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Assembly="eWorld.UI.Compatibility" Namespace="eWorld.UI.Compatibility"
    TagPrefix="ewc" %>
<%@ Register Src="../../UserControls/ucLineaHorizontal.ascx" TagName="ucLineaHorizontal"
    TagPrefix="uc4" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso"
    TagPrefix="uc3" %>
<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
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
                </td>
            </tr>
        </table>
        <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
            text-align: center">
            <tr style="height: 110px; vertical-align: top">
                <!--Region de la Cabecera-->
                <td id="cCabecera" style="width: 992px; height: 110px;">
                    <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                </td>
            </tr>
            <tr style="width: 100%; vertical-align: top">
                <!--Region de Trabajo del Desarrollador -->
                <td style="width: 992px;">
                    <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                        text-align: left">
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%;">
                                    <!-- Titulo de la tabla -->
                                    <tr>
                                        <td style="width: 990px;">
                                            <table class="TablaFilaTitulo" style="width: 990px">
                                                <tr>
                                                    <td align="center" style="height: 21px">
                                                        <asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal" Width="404px">REPORTES EXPEDIENTES POR MATERIA</asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                <tr style="height: 10px">
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="width: 100%;">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%">
                                                            <tr>
                                                                <td style="width: 100%;">
                                                                    <table id="TablaFiltrosStandar" border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label53" runat="server" CssClass="TextoEtiqueta" Text="Area Gestion :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAreaGestion" runat="server" CssClass="TextoEstandar" Width="200px"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                            <td align="left" style="width: 25%;" valign="top">
                                                                            </td>
                                                                            <td align="left" style="width: 25%;" valign="top">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblMateria" runat="server" Text="Materia :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlMateria" runat="server" CssClass="TextoEstandar" Width="285px"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                            <td align="left" valign="top" colspan="2">
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label2" runat="server" Text="Nombre :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:TextBox ID="txtNombreTipoPersona" runat="server" Width="80px" CssClass="TextoEstandar"></asp:TextBox>&nbsp;<asp:DropDownList ID="ddlNombre" runat="server" CssClass="TextoEstandar" Width="200px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="left" valign="top" colspan="2" class="TablaColumnaDetalle">
                                                                                <asp:RadioButtonList ID="btlLitigantes" runat="server" CssClass="TextoEstandar" RepeatColumns="4" RepeatDirection="Horizontal">
                                                                                </asp:RadioButtonList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="Right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblDepartamento" runat="server" Text="Departamento :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlDepartamento" runat="server" CssClass="TextoEstandar" Width="200px"
                                                                                    AutoPostBack="True">
                                                                                </asp:DropDownList></td>
                                                                            <td align="Right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblProvincia" runat="server" Text="Provincia :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlProvincia" runat="server" CssClass="TextoEstandar" Width="200px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblPretensionDelito" runat="server" Text="Pretension/Delito :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlPretensionDelito" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="Right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblFechaArchivamiento" runat="server" Text="Fecha de Archivamiento :  (Fecha de Acto)"
                                                                                    CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:CalendarPopup ID="calInicioFechaActoProcesal" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp; &nbsp;
                                                                                <ew:CalendarPopup ID="calFinFechaActoProcesal" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp;</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblAsunto" runat="server" CssClass="TextoEtiqueta" Text="Asunto :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsunto" runat="server" CssClass="TextoEstandar" Width="200px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblEstadoExpediente" runat="server" Text="Estado de Expediente :"
                                                                                    CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 25%" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlEstadoExpediente" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblInstancia" runat="server" Text="Instancia :" CssClass="TextoEtiqueta">
                                                                                </asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlInstancia" runat="server" CssClass="TextoEstandar" Width="200px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblAsesor" runat="server" Text="Asesor :" CssClass="TextoEtiqueta">
                                                                                </asp:Label></td>
                                                                            <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAsesor" runat="server" CssClass="TextoEstandar" Width="200px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr id="filaFiltrosCivil" runat="server" visible="false">
                                                                <td style="width: 100%;">
                                                                    <table id="TablaFiltrosCivil" border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <tr>
                                                                            <td align="right" style="width: 20%; height: 22px;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label14" runat="server" CssClass="TextoEtiqueta" Text="Fecha Notificacion :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%; height: 22px;" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:CalendarPopup ID="calInicioFechaNotificacionCivil" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp; &nbsp;
                                                                                <ew:CalendarPopup ID="calFinFechaNotificacionCivil" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp;</td>
                                                                            <td align="right" style="width: 25%; height: 22px;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label19" runat="server" CssClass="TextoEtiqueta" Text="Fecha de Archivamiento (Fecha Digitacion)"></asp:Label></td>
                                                                            <td align="left" style="width: 25%; height: 22px;" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:CalendarPopup ID="calInicioFechaDigitacionCivil" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp;&nbsp;
                                                                                <ew:CalendarPopup ID="calFinFechaDigitacionCivil" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp;</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label22" runat="server" CssClass="TextoEtiqueta" Text="Juzgado Origen : (Nro - Nombre)"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:NumericBox ID="nbJuzgadoOrigenNroCivil" runat="server" DecimalPlaces="2" Width="60px"
                                                                                    CssClass="TextoEstandar"></ew:NumericBox>&nbsp; -
                                                                                <asp:TextBox ID="txtJuzgadoOrigenNombreCivil" runat="server" CssClass="TextoEstandar"
                                                                                    Width="130px"></asp:TextBox></td>
                                                                            <td align="right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label23" runat="server" CssClass="TextoEtiqueta" Text="Juzgado Actual : (Nro - Nombre)"></asp:Label></td>
                                                                            <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:NumericBox ID="nbJuzgadoActualNroCivil" runat="server" DecimalPlaces="2" Width="60px"
                                                                                    CssClass="TextoEstandar"></ew:NumericBox>
                                                                                -
                                                                                <asp:TextBox ID="txtJuzgadoActualNombreCivil" runat="server" CssClass="TextoEstandar"
                                                                                    Width="130px"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%; height: 25px;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label24" runat="server" CssClass="TextoEtiqueta" Text="Fecha de Digitacion : (Ingreso Demanda)"></asp:Label></td>
                                                                            <td align="left" style="width: 30%; height: 25px;" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:CalendarPopup ID="calInicioFechaIngresoCivil" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp; &nbsp;
                                                                                <ew:CalendarPopup ID="calFinFechaIngresoCivil" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                </td>
                                                                            <td align="right" style="width: 25%; height: 25px;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label27" runat="server" CssClass="TextoEtiqueta" Text="Fecha Encargo :"></asp:Label></td>
                                                                            <td align="left" style="width: 25%; height: 25px;" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:CalendarPopup ID="calInicioFechaEncargoCivil" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp; &nbsp;
                                                                                <ew:CalendarPopup ID="calFinFechaENcargoCivil" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp;</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label30" runat="server" CssClass="TextoEtiqueta" Text="Via Procedimental :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlViaProcedimentalCivil" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label31" runat="server" CssClass="TextoEtiqueta" Text="Resultado Procesal :"></asp:Label></td>
                                                                            <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlResultadoProcesalCivil" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label33" runat="server" CssClass="TextoEtiqueta" Text="Forma Finalizacion :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlFornaFinalizacionCivil" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                &nbsp;<asp:Label ID="Label37" runat="server" CssClass="TextoEtiqueta" Text="Acumulacion :"></asp:Label></td>
                                                                            <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAcumulacionCivil" runat="server" CssClass="TextoEstandar"
                                                                                    Width="80px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label34" runat="server" CssClass="TextoEtiqueta" Text="Monto Pretendido :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta">Desde</asp:Label>
                                                                                <ew:NumericBox ID="nbDesdeMontoPretendidoCivil" runat="server" DecimalPlaces="2"
                                                                                    Width="80px" CssClass="TextoEstandar"></ew:NumericBox>
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta">Hasta</asp:Label>
                                                                                <ew:NumericBox ID="nbHastaMontoPretendidoCivil" runat="server" DecimalPlaces="2"
                                                                                    Width="80px" CssClass="TextoEstandar"></ew:NumericBox></td>
                                                                            <td align="right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                &nbsp;<asp:Label ID="Label39" runat="server" CssClass="TextoEtiqueta" Text="Relevancia :"></asp:Label></td>
                                                                            <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlRelevanciaCivil" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label38" runat="server" CssClass="TextoEtiqueta" Text="Flag Prescripcion :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlFlagPrescripcionCivil" runat="server" CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%;" valign="top">
                                                                            </td>
                                                                            <td align="left" style="width: 25%;" valign="top">
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr id="filaFiltrosCoactivo" runat="server" visible="false">
                                                                <td style="width: 100%;">
                                                                    <table id="TablaFiltrosCoactivo" border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <td align="right" style="width: 20%; " valign="top" class="TablaColumnaEtiqueta">
                                                                            <asp:Label ID="Label6" runat="server" CssClass="TextoEtiqueta" Text="Fecha Ingreso Entidad :"></asp:Label></td>
                                                                        <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                            <ew:CalendarPopup ID="calInicioFechaIngresoEntidadCoactivo" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp; &nbsp;
                                                                            <ew:CalendarPopup ID="calFinFechaIngresoEntidadCoactivo" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp;</td>
                                                                        <td align="right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                            <asp:Label ID="Label7" runat="server" CssClass="TextoEtiqueta" Text="Fecha Notificacion :"></asp:Label></td>
                                                                        <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                            <ew:CalendarPopup ID="calInicioFechaNotificacionCoactivo" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp; &nbsp;
                                                                            <ew:CalendarPopup ID="calFinFechaNotificacionCoactivo" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp;</td>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label8" runat="server" CssClass="TextoEtiqueta" Text="Administrativos Asociados :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAdministrativosAsociadosCoactivo" runat="server" CssClass="TextoEstandar"
                                                                                    Width="80px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label12" runat="server" CssClass="TextoEtiqueta" Text="Resultado Procesal :"></asp:Label></td>
                                                                            <td align="left" style="width: 25%" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlResultadoProcesalCoactivo" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label10" runat="server" CssClass="TextoEtiqueta" Text="Monto Pretendido :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label16" runat="server" CssClass="TextoEtiqueta">Desde</asp:Label><ew:NumericBox
                                                                                    ID="nbDesdeMontoPretendidoCoactivo" runat="server" DecimalPlaces="2" Width="80px"
                                                                                    CssClass="TextoEstandar"></ew:NumericBox><asp:Label ID="Label40" runat="server" CssClass="TextoEtiqueta">Hasta</asp:Label><ew:NumericBox
                                                                                        ID="nbHastaMontoPretendidoCoactivo" runat="server" DecimalPlaces="2" Width="80px"
                                                                                        CssClass="TextoEstandar"></ew:NumericBox></td>
                                                                            <td align="right" style="width: 25%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label13" runat="server" CssClass="TextoEtiqueta" Text="Forma Finalizacion :"></asp:Label></td>
                                                                            <td align="left" style="width: 25%" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlFormaFinalizacionCoactivo" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%; height: 14px;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label11" runat="server" CssClass="TextoEtiqueta" Text="Monto Sentenciado :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%; height: 14px;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:Label ID="Label41" runat="server" CssClass="TextoEtiqueta">Desde</asp:Label><ew:NumericBox
                                                                                    ID="nbDesdeMontoSentenciadoCoactivo" runat="server" DecimalPlaces="2" Width="80px"
                                                                                    CssClass="TextoEstandar"></ew:NumericBox><asp:Label ID="Label42" runat="server" CssClass="TextoEtiqueta">Hasta</asp:Label><ew:NumericBox
                                                                                        ID="nbHastaMontoSentenciadoCoactivo" runat="server" DecimalPlaces="2" Width="80px"
                                                                                        CssClass="TextoEstandar"></ew:NumericBox></td>
                                                                            <td align="right" style="width: 25%; height: 14px;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label15" runat="server" CssClass="TextoEtiqueta" Text="Fecha de Archivamiento : (Fecha Digitacion)"></asp:Label></td>
                                                                            <td align="left" style="width: 25%; height: 14px;" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:CalendarPopup ID="calInicioFechaArchivamientoCoactivo" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp; &nbsp;
                                                                                <ew:CalendarPopup ID="calFinFechaArchivamientoCoactivo" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp;</td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr id="filaFiltrosLaboral" runat="server" visible="false">
                                                                <td style="width: 100%;">
                                                                    <table id="TablaFiltrosLaboral" border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <td align="right" style="width: 20%" valign="top" class="TablaColumnaEtiqueta">
                                                                            <asp:Label ID="Label49" runat="server" Text="Fecha Notificacion :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                        <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                            <ew:CalendarPopup ID="calInicioFechaNotificacionLaboral" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp; &nbsp;
                                                                            <ew:CalendarPopup ID="calFinFechaNotificacionLaboral" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp;</td>
                                                                        <td align="right" style="width: 25%" valign="top" class="TablaColumnaEtiqueta">
                                                                            <asp:Label ID="Label52" runat="server" Text="Fecha de Archivamiento : (Fecha Digitacion)"
                                                                                CssClass="TextoEtiqueta"></asp:Label></td>
                                                                        <td align="left" style="width: 25%" valign="top" class="TablaColumnaDetalle">
                                                                            <ew:CalendarPopup ID="calInicioFechaArchivamientoLaboral" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp; &nbsp;
                                                                            <ew:CalendarPopup ID="calFinFechaArchivamientoLaboral" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp;</td>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label58" runat="server" Text="Juzgado Origen : (Nro - Nombre)" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:NumericBox ID="nbJuzgadoOrigenNroLaboral" runat="server" Width="60px" CssClass="TextoEstandar"></ew:NumericBox>
                                                                                -
                                                                                <asp:TextBox ID="txtJuzgadoOrigenNombreLaboral" runat="server" CssClass="TextoEstandar"
                                                                                    Width="130px"></asp:TextBox></td>
                                                                            <td align="right" style="width: 25%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label61" runat="server" Text="Juzgado Actual : (Nro - Nombre)" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 25%" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:NumericBox ID="nbJuzgadoActualNroLaboral" runat="server" Width="60px" CssClass="TextoEstandar"></ew:NumericBox>
                                                                                -
                                                                                <asp:TextBox ID="txtJuzgadoActualLaboral" runat="server" CssClass="TextoEstandar"
                                                                                    Width="130px"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label60" runat="server" Text="Fecha digitacion : (Ingreso demanda)"
                                                                                    CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:CalendarPopup ID="calInicioFechaDigitacionLaboral" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp; &nbsp;
                                                                                <ew:CalendarPopup ID="calFinFechaDigitacionLaboral" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp;</td>
                                                                            <td align="right" style="width: 25%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label72" runat="server" CssClass="TextoEtiqueta" Text="Resultado Procesal :"></asp:Label></td>
                                                                            <td align="left" style="width: 25%" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlResultadoProcesalLaboral" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label64" runat="server" CssClass="TextoEtiqueta" Text="Via Procedimental :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlViaProcedimentalLaboral" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label73" runat="server" CssClass="TextoEtiqueta" Text="Forma Finalizacion :"></asp:Label></td>
                                                                            <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlFormaFinalizacionLaboral" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label66" runat="server" CssClass="TextoEtiqueta" Text="Monto Pretendido :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:NumericBox ID="nbMontoPretendidoLaboral" runat="server" Width="70%" CssClass="TextoEstandar"></ew:NumericBox></td>
                                                                            <td align="right" style="width: 25%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label74" runat="server" CssClass="TextoEtiqueta" Text="Acumulacion :"></asp:Label></td>
                                                                            <td align="left" style="width: 25%" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAcumulacionLaboral" runat="server" CssClass="TextoEstandar"
                                                                                    Width="80px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label67" runat="server" CssClass="TextoEtiqueta" Text="Flag Prescripcion :"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlFlagPrescripcionLaboral" runat="server" CssClass="TextoEstandar"
                                                                                    Width="80px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label75" runat="server" CssClass="TextoEtiqueta" Text="Relevancia :"></asp:Label></td>
                                                                            <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlRelevanciaLaboral" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label68" runat="server" CssClass="TextoEtiqueta" Text="Dmte - Sindicato : (Empleado Grupo Telefonica)"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlDmteSindicatoLaboral" runat="server" CssClass="TextoEstandar"
                                                                                    Width="80px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label70" runat="server" CssClass="TextoEtiqueta" Text="Dmte - Activo : (Empleado Grupo Telefonica)"></asp:Label></td>
                                                                            <td align="left" style="width: 25%" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlDmteActivoLaboral" runat="server" CssClass="TextoEstandar"
                                                                                    Width="80px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label69" runat="server" CssClass="TextoEtiqueta" Text="Dmte - Empresa Labora(o) : (Empleado Grupo Telefonica)"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlDmteEmpresaLaboraLaboral" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="Label71" runat="server" CssClass="TextoEtiqueta" Text="Dmte - Fecha de Cese : (Empleado Grupo Telefonica)"></asp:Label></td>
                                                                            <td align="left" style="width: 25%" valign="top" class="TablaColumnaDetalle">
                                                                                <ew:CalendarPopup ID="calInicioFechaCeseLaboral" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp; &nbsp;
                                                                                <ew:CalendarPopup ID="calFinFechaCeseLaboral" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                    ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                    ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                    Width="30%">
                                                                                    <ClearDateStyle CssClass="TextoDetalle" />
                                                                                    <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                    <ButtonStyle CssClass="BotonCalendario" />
                                                                                </ew:CalendarPopup>
                                                                                &nbsp;</td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr id="filaOtrosFiltros" runat="server" visible="true">
                                                                <td>
                                                                    <table id="TablaOtrosFiltros" border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                                                        <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                            <asp:Label ID="lblFechaEncargo" runat="server" Text="Fecha Encargo :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                        <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                            <ew:CalendarPopup ID="calInicioFechaEncargoProcesal" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp; &nbsp;
                                                                            <ew:CalendarPopup ID="calFinFechaEncargoProcesal" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp;</td>
                                                                        <td align="right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                            <asp:Label ID="lblFechaSiniestro" runat="server" Text="Fecha Siniestro :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                        <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                            <ew:CalendarPopup ID="calInicioFechaSiniestroProcesal" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp; &nbsp;
                                                                            <ew:CalendarPopup ID="calFinFechaSiniestroProcesal" runat="server" ButtonStyle-CssClass="BotonCalendario"
                                                                                ClearDateText="Limpiar Fecha" GoToTodayText="Hoy:" Nullable="True" NullableLabelText="Seleccione fecha inicio"
                                                                                ShowClearDate="True" ShowGoToToday="True" Text="..." TextBoxLabelStyle-CssClass="TextoEstandar"
                                                                                Width="30%">
                                                                                <ClearDateStyle CssClass="TextoDetalle" />
                                                                                <TextBoxLabelStyle CssClass="TextoEstandar" />
                                                                                <ButtonStyle CssClass="BotonCalendario" />
                                                                            </ew:CalendarPopup>
                                                                            &nbsp;</td>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblViaProcedimental" runat="server" Text="Via Procedimental :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlViaProcedimental" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblResultadoProcesal" runat="server" Text="Resultado Procesal :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlResultadoProcesal" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" style="width: 20%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblAreaTraslado" runat="server" Text="Area Traslado :" CssClass="TextoEtiqueta">
                                                                                </asp:Label></td>
                                                                            <td align="left" style="width: 30%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlAreaTraslado" runat="server" CssClass="TextoEstandar" Width="200px">
                                                                                </asp:DropDownList></td>
                                                                            <td align="right" style="width: 25%;" valign="top" class="TablaColumnaEtiqueta">
                                                                                <asp:Label ID="lblFormaFinalizacion" runat="server" Text="Forma Finalizacion :" CssClass="TextoEtiqueta"></asp:Label></td>
                                                                            <td align="left" style="width: 25%;" valign="top" class="TablaColumnaDetalle">
                                                                                <asp:DropDownList ID="ddlFormaFinalizacion" runat="server" CssClass="TextoEstandar"
                                                                                    Width="200px">
                                                                                </asp:DropDownList></td>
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
                                        <td>
                                            <table width="100%" border="0" cellpadding="0" cellspacing="0">
                                                <tr>
                                                    <td style="height: 15px;">                                                    
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="width:50px">
                                                    </td>
                                                    <td style="width: 100%; text-align: center" class="TablaColumnaDetalle">
                                                        <asp:CheckBoxList ID="cblCamposMateria" runat="server" CssClass="TextoEstandar" RepeatDirection="Horizontal"
                                                            RepeatColumns="9">
                                                        </asp:CheckBoxList>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                        </tr>
                        <tr>
                            <td style="width: 958px">
                                <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                    <tr>
                                        <td align="center" style="height: 15px">
                                            <asp:Button ID="btnLimpiar" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                Text="Limpiar" Width="121px" />
                                            &nbsp; &nbsp;<asp:Button ID="btnGenerarReporte" runat="server" CausesValidation="False" CssClass="BotonEstandarPrincipal"
                                                Text="Generar Reporte" Width="121px" /></td>
                                    </tr>
                                    <tr>
                                        <td align="center" style="height: 8px">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="width: 100%;">
                                            <!-- Grilla -->
                                            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="400px" Width="100%">
                                            </rsweb:ReportViewer>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <tr style="width: 100%; height: 50px; vertical-align: top">
            <!--Region del Pie de Pagina-->
            <td id="cPiePagina" style="width: 883px; height: 40px;">
                <uc2:ucPiePagina ID="CuPiePagina1" runat="server" />
            </td>
        </tr>
    </form>

    <script type="text/jscript">
			<asp:Literal id="ltlMensaje" runat="server" EnableViewState="False"></asp:Literal>
    </script>

</body>
</html>
