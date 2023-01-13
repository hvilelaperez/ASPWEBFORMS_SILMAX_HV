<%@ Page Language="VB" AutoEventWireup="false" CodeFile="frmSeleccionLocalidad.aspx.vb"
    Inherits="UI_webForm_frmSeleccionLocalidad" %>

<%@ Register Src="../../UserControls/ucRegiones.ascx" TagName="ucRegiones" TagPrefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>TdP - SILMAX</title>
    <link href="../../style/Estilos.css" type="text/css" rel="stylesheet" />

    <script language="javascript" type="text/jscript" src="../../Script/jscript.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center;
            vertical-align: text-top">
            <tr>
                <td>
                    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: center">
                                    <tr style="vertical-align: top">
                                        <!--Region de Trabajo del Desarrollador -->
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" style="width: 100%; text-align: left">
                                                <tr class="TablaFilaTitulo">
                                                    <td align="center">
                                                        <asp:Label ID="lblTitulo" runat="server" CssClass="TituloPrincipal">SELECCION DE LOCALIDAD</asp:Label></td>
                                                </tr>
                                                <tr style="height: 15px">
                                                    <td>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" cellspacing="0" style="width: 100%" border="0">
                                                            <tr>
                                                                <td>
                                                                    <uc1:ucRegiones ID="UcRegiones1" runat="server" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellpadding="0" style="width: 100%; height: 30px" cellspacing="0" border="0">
                                                            <tr>
                                                                <td style="text-align: right; width: 190px;">
                                                                    <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" CssClass="BotonEstandar"
                                                                         /></td>
                                                                <td style="width: 20px">
                                                                </td>
                                                                <td style="text-align: left">
                                                                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="BotonEstandar"
                                                                        CausesValidation="False"  />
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
