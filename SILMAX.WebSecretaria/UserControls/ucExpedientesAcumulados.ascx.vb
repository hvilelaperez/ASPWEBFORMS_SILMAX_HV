Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedientesAcumulados
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoNuevo As String = "GrillaEventoNuevo"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    Private Shared ModoPaginaProcesoExpedientesRelacionados As String = ""
    Private Shared dtExpedientesRelacionadosEncontrados As DataTable
#End Region

#Region "Propiedades del control"
    Private _SelectValueExpedientes As String = ""

    Public ReadOnly Property SelectValueExpedientes() As String
        Get
            _SelectValueExpedientes = ""
            If Not (dtExpedientesRelacionadosEncontrados Is Nothing) Then
                Dim IdExpedientes As String = ""
                Dim Campo As String = Enumeradores.colExpediente.expec_iIdExpediente.ToString()
                Dim Indice As Integer = 0
                For Each FilaDt As DataRow In dtExpedientesRelacionadosEncontrados.Rows
                    If FilaDt.RowState <> DataRowState.Deleted Then
                        IdExpedientes += FilaDt.Item(Campo).ToString()
                        IdExpedientes += ","
                    End If
                Next
                If IdExpedientes.Length > 0 Then _SelectValueExpedientes = IdExpedientes.Substring(0, IdExpedientes.Length - 1)
            End If

            Return _SelectValueExpedientes
        End Get
    End Property

#End Region

#Region "IPaginaMantenimiento"

#End Region

#Region "IPaginaBase"

    Private Function ListarExpedientesBuscados() As DataTable
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hIdExpediente.Value)
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.hIdAreaGestion_TipoExpediente.Value)

        Dim oBeExpediente As New BeExpediente
        Dim dt As DataTable = oBeExpediente.ListarBandejaExpedientesRelacionados(iIdExpediente)

        Return dt
    End Function

    Private Sub LlenarGrillaDocumentoRelacionados(ByVal IndicePagina As Integer)
        Try
            Dim dt As DataTable = Me.ListarExpedientesBuscados()
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                dtExpedientesRelacionadosEncontrados = dt
                Me.gvExpedientesEncontrados.DataSource = dt
                IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvExpedientesEncontrados.PageSize, IndicePagina)
                Me.gvExpedientesEncontrados.PageIndex = IndicePagina
                'Me.lblTotalRegistrosAsesores.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                'Me.VisualizarControlesAsesores(False)
                Me.gvExpedientesEncontrados.DataBind()
            Else
                dtExpedientesRelacionadosEncontrados = dt
                Me.gvExpedientesEncontrados.DataSource = Nothing
                'Me.lblResultadoAsesor.Text = GRILLAVACIA
                'Me.VisualizarControlesAsesores(True)
                Me.gvExpedientesEncontrados.DataBind()
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub RegistrarJScript() 'Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrillaExpedientes)
    End Sub

    Private Sub LlenarJScript()
        Dim AreaGestion_TipoExpediente As String = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Dim strUrl1 As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmBuscarExpedientesAcumulados.aspx", Me.btnActualizarGrillaExpedientes, ConstantesWeb.ModoPagina.Nuevo)
        strUrl1 += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hIdExpediente.Value.ToString()
        strUrl1 += ConstantesWeb.SignoAMPERSON + AreaGestion_TipoExpediente + ConstantesWeb.SignoIGUAL + Me.hIdAreaGestion_TipoExpediente.Value.ToString()

        strUrl1 = HelperWeb.AbrirVentanaWinPopup(strUrl1, ConstantesWeb.SimaxVentaPupup, 670, 380, 50, 50, False, False)

        Me.btnAgregar.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl1)
    End Sub

#End Region

#Region "Métodos Privados"

    Private Sub HacerControlComandoNetAjax()

    End Sub

    Private Function NombreAreaGestionTipoExpediente(ByVal IdAreaGestion_TipoExpediente As Integer) As String
        Dim Nombre As String = ""

        Select Case IdAreaGestion_TipoExpediente
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_CIVIL_CONTENCIOSO)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_CIVIL_CONTENCIOSO.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_COACTIVO)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_COACTIVO.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_CIVIL)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_CIVIL.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_ARBITRAJE)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_ARBITRAJE.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_CONCILIACION)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_CONCILIACION.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_ADMINISTRATIVO)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_ADMINISTRATIVO.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_AMPARO)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_AMPARO.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_CONTENCIOSO)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_CONTENCIOSO.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_LABORAL)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_LABORAL.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_PENAL_EXPEDIENTE_PENAL)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_PENAL_EXPEDIENTE_PENAL.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_ADMINISTRATIVO)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_ADMINISTRATIVO.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_CIVIL_CONTENCIOSO)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_CIVIL_CONTENCIOSO.ToString()
            Case Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_DE_ARBITRAJE)
                Nombre = Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_DE_ARBITRAJE.ToString()
        End Select
        Return Nombre
    End Function

    Private Sub LimpiarControles()        
        dtExpedientesRelacionadosEncontrados = Nothing
        Me.gvExpedientesEncontrados.DataSource = dtExpedientesRelacionadosEncontrados
        Me.gvExpedientesEncontrados.DataBind()
    End Sub

    Private Sub ReiniciarControlesAsesores()
        Me.hCodigoExpedienteRelacionado.Value = "0"
        Me.hGrillaIndicePaginaExpedienteRelacionado.Value = "0"
    End Sub

    Private Sub LlenarGrillaDocumentoRelacionados()
        Me.ReiniciarControlesAsesores()
        Me.LlenarGrillaDocumentoRelacionados(Convert.ToInt32(Me.hGrillaIndicePaginaExpedienteRelacionado.Value))
    End Sub

    Private Sub CargarPrincipal(ByVal IdExpediente As Integer, ByVal IdAreaGestion_TipoExpediente As Integer)
        Me.hIdExpediente.Value = IdExpediente
        Me.hIdAreaGestion_TipoExpediente.Value = IdAreaGestion_TipoExpediente
        Me.LimpiarControles()
        Me.LlenarGrillaDocumentoRelacionados()
    End Sub

    Private Sub CrearColumnas(ByRef dt As DataTable, ByVal sNombreDatatable As String)
        dt = New DataTable(sNombreDatatable)
        dt.Columns.Add(Enumeradores.colExpediente.expec_iIdExpediente.ToString())
        'dt.Columns.Add(Enumeradores.colExpediente.expec_iIdExpedienteAcumula.ToString())
        dt.Columns.Add(Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString())
        dt.Columns.Add(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString())
        dt.Columns.Add(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())
    End Sub

    Private Sub AgregarExpediente(ByVal dtExpediente As DataTable)

        If (dtExpedientesRelacionadosEncontrados Is Nothing) Then
            Me.CrearColumnas(dtExpedientesRelacionadosEncontrados, "dtExpedientesRelacionadosEncontrados")
        End If

        Dim NuevaFila As DataRow = dtExpedientesRelacionadosEncontrados.NewRow()
        Dim iIdExpediente As Integer = dtExpediente.Rows(0).Item(Enumeradores.colExpediente.expec_iIdExpediente.ToString())
        Dim expec_vIdCodigoSilmax As String = dtExpediente.Rows(0).Item(Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString())
        Dim tablc_vDescripcion As String = dtExpediente.Rows(0).Item(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())
        Dim expec_vNumeroExpediente As String = dtExpediente.Rows(0).Item(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString())

        NuevaFila(Enumeradores.colExpediente.expec_iIdExpediente.ToString()) = iIdExpediente
        'NuevaFila(Enumeradores.colExpediente.expec_iIdExpedienteAcumula.ToString()) = iIdExpediente
        NuevaFila(Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString()) = expec_vIdCodigoSilmax 'Codigo SIL
        NuevaFila(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()) = expec_vNumeroExpediente 'Num. Exp.
        NuevaFila(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()) = tablc_vDescripcion 'Asunto

        dtExpedientesRelacionadosEncontrados.Rows.Add(NuevaFila)
        Me.gvExpedientesEncontrados.DataSource = dtExpedientesRelacionadosEncontrados
        Me.gvExpedientesEncontrados.DataBind()

        'NetAjax.JsMensajeAlert(Me.Page, "El expediente seleccionado ya existe.")

    End Sub

    Private Sub EliminarExpedienteRelacionado()
        Dim FilaUbicada As DataRow()
        FilaUbicada = dtExpedientesRelacionadosEncontrados.Select(Enumeradores.colExpediente.expec_iIdExpediente.ToString() & " = " & Me.hCodigoExpedienteRelacionado.Value.ToString())
        FilaUbicada(0).Delete()
        Me.gvExpedientesEncontrados.DataSource = dtExpedientesRelacionadosEncontrados
        Me.gvExpedientesEncontrados.DataBind()
    End Sub

#End Region

#Region "Métodos públicos"

    Public Sub CargarFormulario(ByVal IdExpediente As Integer, ByVal IdAreaGestion_TipoExpediente As Integer)
        Try
            Me.HacerControlComandoNetAjax()
            Me.CargarPrincipal(IdExpediente, IdAreaGestion_TipoExpediente)
            Me.LlenarJScript()
            HelperWeb.ReiniciarSession()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#Region "Eventos de Formulario"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.RegistrarJScript()
    End Sub

    Protected Sub btnActualizarGrillaExpedientes_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            If (HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl Is Nothing) Then Return
            Dim dt As DataTable = CType(HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl, DataTable)
            If (Not dt Is Nothing) AndAlso (dt.Rows.Count > 0) Then
                Me.AgregarExpediente(dt)
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
        End Try
    End Sub

    Protected Sub gvExpedientesEncontrados_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)

            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvExpedientesEncontrados, e)

            Dim IdPersonaEmpresa As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoExpedienteRelacionado.ClientID, IdPersonaEmpresa.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub btnEliminar_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If Me.hCodigoExpedienteRelacionado.Value.Length > 0 Then
            Me.EliminarExpedienteRelacionado()
            Me.hCodigoExpedienteRelacionado.Value = ""
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub
#End Region

End Class
