<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmAdministrarAsuntoAreaAdministrativa.aspx.vb"
    Inherits="UI_mantenimiento_frmAdministrarAsuntoAreaAdministrativa" %>

<%@ Register Src="../../UserControls/ucAsuntoPorAreaGestion.ascx" TagName="ucAsuntoPorAreaGestion"
    TagPrefix="uc3" %>
<%@ Register Src="../../UserControls/ucCabecera.ascx" TagName="ucCabecera" TagPrefix="uc1" %>
<%@ Register Src="../../UserControls/ucPiePagina.ascx" TagName="ucPiePagina" TagPrefix="uc2" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.01 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body class="body">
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
                            <td>
                                <table id="tPrincipal" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                    text-align: center">
                                    <tr style="height: 90px; vertical-align: top">
                                        <!--Region de la Cabecera-->
                                        <td style="height: 80px">
                                            <uc1:ucCabecera ID="CuCabecera1" runat="server" />
                                        </td>
                                    </tr>
                                    <tr style="width: 100%; height: 360px; vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td style="height: 360px">
                                            <table id="tContenido" border="0" cellpadding="0" cellspacing="0" style="width: 100%;
                                                text-align: left">
                                                <tr>
                                                    <td style="height: 18px">
                                                    </td>
                                                    <td style="height: 18px">
                                                    </td>
                                                    <td style="height: 18px; text-align: center">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18px">
                                                    </td>
                                                    <td style="height: 18px">
                                                    </td>
                                                    <td style="height: 18px; text-align: center" class="TablaFilaTitulo">
                                                        &nbsp;<asp:Label ID="lblTituloPrincipal" runat="server" CssClass="TituloPrincipal">ADMINISTRAR ASUNTO POR AREA ADMINISTRATIVA</asp:Label></td>
                                                </tr>
                                                <tr>
                                                    <td style="height: 18px">
                                                    </td>
                                                    <td style="height: 18px">
                                                    </td>
                                                    <td style="height: 18px">
                                                        <uc3:ucAsuntoPorAreaGestion ID="UcAsuntoPorAreaGestion1" runat="server" />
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
