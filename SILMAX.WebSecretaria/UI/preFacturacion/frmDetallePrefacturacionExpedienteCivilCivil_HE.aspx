<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmDetallePrefacturacionExpedienteCivilCivil_HE.aspx.vb" Inherits="UI_preFacturacion_frmDetallePrefacturacionExpedienteCivilCivil_HE" %>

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
<body  onload="ConfigurarPaginaWebAlCargarla();"
    onunload="ConfigurarPaginaWebAlDescargarla();" style="margin-bottom: 0; margin-left: 0;
    margin-right: 0; margin-top: 0; background-color: #f3f3ff">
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
                                    <tr style="width: 100%; height: 460px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td>
                                            <table id="tContenido" border="0" cellpadding="1" cellspacing="1" style="width: 100%;
                                                text-align: left">
                                                <tr>
                                                    <td>
                                                        <!-- Area de trabajo -->
                                                        <table id="TablaAreaTrabajo" cellspacing="0" cellpadding="0" style="width: 100%;
                                                            text-align: center" border="0">
                                                            <tr class="TablaFilaTitulo" >
                                                                <td align="center">
                                                                    <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">REGISTRAR DETALLE DE PREFACTURA</asp:Label></td>
                                                            </tr>
                                                            <tr>
                                                                <td style="height: 102px">
                                                                    <table id="Table3" border="0" cellpadding="1" cellspacing="1" style="width: 100%;">
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 49%">
                                                                                <asp:Label ID="Label1" runat="server" CssClass="TextoEtiqueta" Width="140px">Nro Factura:</asp:Label></td>
                                                                            <td  style=" width: 70%;" valign="middle" align="left">
                                                                                <asp:TextBox ID="txtNroFactura" runat="server" CssClass="TextoDetalle" MaxLength="100"
                                                                                    Width="15%"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 49%; height: 10px;">
                                                                                <asp:Label ID="lblDescricion" runat="server" CssClass="TextoEtiqueta" Width="140px">Honorario Pactado:</asp:Label></td>
                                                                            <td  style=" width: 70%; height: 10px;" valign="middle" align="left">
                                                                                <asp:TextBox ID="txtHonorarioPactado" runat="server" CssClass="TextoDetalle" MaxLength="100"
                                                                                    Width="15%"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 49%; height: 8px;">
                                                                                <asp:Label ID="Label2" runat="server" CssClass="TextoEtiqueta" Width="140px">Periodo Comprendido:</asp:Label></td>
                                                                            <td  style=" width: 70%; height: 8px;" valign="middle" align="left">
                                                                                <asp:TextBox ID="txtPeriodoComprendido" runat="server" CssClass="TextoDetalle" MaxLength="10"
                                                                                    Width="25%"></asp:TextBox></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 49%">
                                                                                <asp:Label ID="Label3" runat="server" CssClass="TextoEtiqueta" Width="140px">Forma de Pago:</asp:Label></td>
                                                                            <td align="left"  style=" width: 70%" valign="middle">
                                                                                <asp:DropDownList ID="ddlFormaPago" runat="server" CssClass="TextoDetalle"
                                                                                    Width="26%">
                                                                                </asp:DropDownList></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="right" valign="middle" style="width: 49%; height: 13px;">
                                                                                <asp:Label ID="Label4" runat="server" CssClass="TextoEtiqueta" Width="140px">Nro Cuotas:</asp:Label></td>
                                                                            <td align="left"  style=" width: 70%; height: 13px;" valign="middle">
                                                                                <asp:TextBox ID="txtNroCuotas" runat="server" CssClass="TextoDetalle" Width="15%"></asp:TextBox></td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                           
                                                              <tr style="height: 20px">
                                                                <td align="center" style="height: 4px">   </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center">
                                                                    <table id="Table4" cellspacing="1" cellpadding="1" width="50%" border="0">
                                                                        <tr>
                                                                            <td align="right" style="width: 45%; height: 97px;">
                                                                                <asp:UpdatePanel ID="uppAceptar" runat="server">
                                                                                    <ContentTemplate>
                                                                                        <asp:Button CausesValidation="true" ID="ibtnAceptar" runat="server" CssClass="BotonEstandar"
                                                                                            Text="Aceptar" Width="84px" />
                                                                                    </ContentTemplate>
                                                                                </asp:UpdatePanel>
                                                                            </td>
                                                                            <td style="width: 10%; height: 97px;">
                                                                            </td>
                                                                            <td style="width: 45%; height: 97px;">
                                                                                <asp:Button ID="ibtnCancelar" runat="server" Text="Cancelar" CausesValidation="False"
                                                                                    CssClass="BotonEstandar" Width="84px"></asp:Button></td>
                                                                        </tr>
                                                                    </table>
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