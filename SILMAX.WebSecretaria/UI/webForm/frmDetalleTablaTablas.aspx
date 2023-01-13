<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetalleTablaTablas.aspx.vb"
    Inherits="UI_webForm_frmDetalleTablaTablas" %>

<%@ Register Assembly="eWorld.UI" Namespace="eWorld.UI" TagPrefix="ew" %>
<%@ Register Src="../../UserControls/ucProgresoProceso.ascx" TagName="ucProgresoProceso"
    TagPrefix="uc3" %>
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
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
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
                                        <td>
                                            <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                                                text-align: left">
                                                <tr>
                                                    <td>
                                                        <!-- Area de trabajo -->
                                                        <table id="TablaAreaTrabajo" cellspacing="0" cellpadding="0" style="width: 100%;
                                                            text-align: center" border="0">
                                                            <tr class="TablaFilaTitulo">
                                                                <td align="center">
                                                                    <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRAR DETALLE DE TABLA DE APLICACION</asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <table id="Table3" border="0" cellpadding="1" cellspacing="1" style="width: 100%;">
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 30%">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoNormal" Width="140px">Descripcion:</asp:Label></td>
                                                                            <td style="width: 70%;" valign="middle" align="left">
                                                                                <asp:TextBox ID="txtDescripcion" runat="server" CssClass="TextoDetalle" MaxLength="100"
                                                                                    Width="95%"></asp:TextBox>
                                                                                <asp:RequiredFieldValidator ID="rfvValidaDescripcion" runat="server" ControlToValidate="txtDescripcion"
                                                                                    ErrorMessage="RequiredFieldValidator" Width="7px">*</asp:RequiredFieldValidator></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 30%">
                                                                                <asp:Label ID="lblDescricion" runat="server" CssClass="TextoNormal" Width="140px">Descripcion Detallada:</asp:Label></td>
                                                                            <td style="width: 70%" valign="middle" align="left">
                                                                                <asp:TextBox ID="txtDescripcionDetallada" runat="server" CssClass="TextoDetalle"
                                                                                    MaxLength="500" Width="95%" Height="50px" TextMode="MultiLine"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 30%">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoNormal" Width="140px">Abreviatura 1:</asp:Label></td>
                                                                            <td style="width: 70%" valign="middle" align="left">
                                                                                <asp:TextBox ID="txtAbreviatura1" runat="server" CssClass="TextoDetalle" MaxLength="10"
                                                                                    Width="10%"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 30%">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoNormal" Width="140px">Abreviatura 2:</asp:Label></td>
                                                                            <td align="left" style="width: 70%" valign="middle">
                                                                                <asp:TextBox ID="txtAbreviatura2" runat="server" CssClass="TextoDetalle" MaxLength="10"
                                                                                    Width="10%"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 30%">
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoNormal" Width="140px">Valor Numerico 1:</asp:Label></td>
                                                                            <td align="left" style="width: 70%" valign="middle">
                                                                                <ew:NumericBox ID="nbValor1" runat="server" MaxLength="20" Width="15%"></ew:NumericBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 30%">
                                                                                <asp:Label ID="Label5" runat="server" CssClass="TextoNormal" Width="140px">Valor Numerico 2:</asp:Label></td>
                                                                            <td align="left" style="width: 70%" valign="middle">
                                                                                <ew:NumericBox ID="nbValor2" runat="server" MaxLength="20" Width="15%"></ew:NumericBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 30%">
                                                                                <asp:Label ID="Label6" runat="server" CssClass="TextoNormal" Width="140px">Orden:</asp:Label></td>
                                                                            <td align="left" style="width: 70%" valign="middle">
                                                                                <ew:NumericBox ID="nbOrden" runat="server" PositiveNumber="True" MaxLength="20" Width="15%"></ew:NumericBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 30%">
                                                                                <asp:Label ID="Label8" runat="server" CssClass="TextoNormal" Width="140px">Editable:</asp:Label></td>
                                                                            <td align="left" style="width: 70%" valign="middle">
                                                                                <asp:DropDownList ID="ddlbEditable" runat="server" AutoPostBack="True" CssClass="TextoDetalle"
                                                                                    Width="16%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr style="height: 20px">
                                                                <td align="center">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center">
                                                                    <table id="Table4" cellspacing="1" cellpadding="1" width="50%" border="0">
                                                                        <tr>
                                                                            <td align="right" style="width: 45%">
                                                                                <asp:UpdatePanel ID="uppAceptar" runat="server">
                                                                                    <ContentTemplate>
                                                                                        <asp:Button CausesValidation="true" ID="ibtnAceptar" runat="server" CssClass="BotonEstandar"
                                                                                            Text="Aceptar" Width="84px" />
                                                                                    </ContentTemplate>
                                                                                </asp:UpdatePanel>
                                                                            </td>
                                                                            <td style="width: 10%">
                                                                            </td>
                                                                            <td style="width: 45%">
                                                                                <asp:Button ID="ibtnCancelar" runat="server" Text="Cancelar" CausesValidation="False"
                                                                                    CssClass="BotonEstandar" Width="84px"></asp:Button></td>
                                                                        </tr>
                                                                    </table>
                                                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowSummary="False"
                                                                        ShowMessageBox="True"></asp:ValidationSummary>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <!-- Fin Area de trabajo -->
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 50px; vertical-align: top">
                                        <!--Region del Pie de Pagina-->
                                        <td >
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
