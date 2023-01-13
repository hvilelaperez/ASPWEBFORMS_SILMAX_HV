Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity


Partial Class UI_webForm_frmBuscarLitigantes
    Inherits WebPaginaBasePopup
    Implements IPaginaBase

#Region "Constantes"
    Private Const ConstKeyTipoLitigante As String = "TipoLitigante"
    Private Shared dtLitigante As DataTable = Nothing
    'Private Shared dtDemandados As DataTable = Nothing
#End Region

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles
        HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboTipoPersona()
        Me.LlenarComboEmpresaContrata()
    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos
        If Me.TipoLitiganteActivo() = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante) Then
            Me.lblTitulo.Text = "BUSQUEDA DE DEMANDANTE / DENUNCIANTE"
        ElseIf Me.TipoLitiganteActivo() = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado) Then
            Me.lblTitulo.Text = "BUSQUEDA DE DEMANDADO / DENUNCIADO"
        End If
    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion

    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript
        Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " window.close(); return false;")
    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page, "")
    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

#End Region

#Region "Metodos Privados"
    Private Sub LlenarComboTipoPersona()
        Dim dtAsesor As DataTable
        Dim oBeTablaTablas As New BeTablaTablas
        dtAsesor = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Empresa, -1, "")
        Me.ddlTipoPersona.DataSource = dtAsesor
        HelperWeb.LlenarCombo(Me.ddlTipoPersona, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtAsesor)
        HelperWeb.ComboAddItemTodos(Me.ddlTipoPersona)

    End Sub

    Private Sub LlenarComboEmpresaContrata()
        Dim dtAsesor As DataTable
        Dim oBeTablaTablas As New BeTablaTablas
        dtAsesor = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Empresa_Contrata, -1, "")
        Me.ddlEmpresaContrata.DataSource = dtAsesor
        HelperWeb.LlenarCombo(Me.ddlEmpresaContrata, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtAsesor)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEmpresaContrata)
    End Sub

    Private Sub LlenarGrillaPaginacionPersonaEmpresa(ByVal IndicePagina As Integer)
        Try
            Dim dt As DataTable = Me.ListarPersonaEmpresa
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                Me.gvEmpleadoGrupoTelefonica.DataSource = dt
                'dtPersonaEmpresa = dt -- Indagar sobre este codigo
                IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvEmpleadoGrupoTelefonica.PageSize, IndicePagina)
                Me.gvEmpleadoGrupoTelefonica.PageIndex = IndicePagina
                'Me.lblTotalRegistrosPersonaEmpresa.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                'Me.VisualizarControlesLitigantes(False)
                Me.gvEmpleadoGrupoTelefonica.DataBind()
            Else
                Me.gvEmpleadoGrupoTelefonica.DataSource = Nothing
                'Me.lblResultadoPersonaEmpresa.Text = GRILLAVACIA
                'Me.VisualizarControlesLitigantes(True)
                Me.gvEmpleadoGrupoTelefonica.DataBind()
            End If

        Catch ex As Exception
            Throw ex
            'HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Private Function ListarPersonaEmpresa() As DataTable
        Me.hCodigoPersonaEmpresa.Value = ""
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Return oBePersonaEmpresa.Listar(Me.ddlTipoPersona.SelectedValue, Me.txtApellidosNombresEmpleadoGrupoTelefonica.Text, Me.txtCIPEmpleadoGrupoTelefonica.Text, Me.txtNumeroDocumento.Text)

    End Function

    Private Sub LlenarGrillaPersonaEmpresa()
        Me.ReiniciarControlesLitigantes()
        Me.LlenarGrillaPaginacionPersonaEmpresa(Convert.ToInt32(Me.hGrillaIndicePaginaPersonaEmpresa.Value))
    End Sub

    Private Sub ReiniciarControlesLitigantes()
        Me.VisualizarControlesLitigantes(False)
    End Sub

    Private Sub VisualizarControlesLitigantes(ByVal blnEsVisible As Boolean)
        Me.lblResultadoPersonaEmpresa.Visible = Not blnEsVisible
        Me.lblTotalRegistrosPersonaEmpresa.Visible = blnEsVisible
    End Sub

    Private Sub LimpiarBuscarTipoPersona()
        'HelperWeb.SeleccionarItemComboWeb(Me.ddlTipoPersona, ConstantesWeb.ValorConstanteMenosUno)
        Me.ddlTipoPersona.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.txtNumeroDocumento.Text = ""
        Me.txtApellidosNombresEmpleadoGrupoTelefonica.Text = ""
        Me.txtCIPEmpleadoGrupoTelefonica.Text = ""
    End Sub

    Private Function TipoLitiganteActivo() As Integer
        Dim Tipo As Integer = Convert.ToInt32(Me.Page.Request.Params(ConstKeyTipoLitigante))
        Return Tipo
    End Function

    Private Function IdExpediente() As Integer
        Dim Id As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
        Return Id
    End Function

    'Private Sub AgregarPersonaEmpleado()
    '    If Me.TipoLitiganteActivo() = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante) Then
    '        Me.AgregarDemandante()
    '    Else
    '        Me.AgregarDemandado()
    '    End If

    'End Sub

    Private Sub CrearDataTableLitigante()
        dtLitigante = Nothing
        dtLitigante = New DataTable()

        dtLitigante.Columns.Add(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString())
        dtLitigante.Columns.Add(Enumeradores.colExpediente_Litigante.expec_iIdExpediente.ToString())
        dtLitigante.Columns.Add(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString())
        dtLitigante.Columns.Add(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString())
        dtLitigante.Columns.Add(Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString())
        dtLitigante.Columns.Add(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro.ToString())
        dtLitigante.Columns.Add(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoEstadoRegistro.ToString())
        dtLitigante.Columns.Add(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoContrata.ToString())
        dtLitigante.Columns.Add(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString())
        dtLitigante.Columns.Add(Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString())
        dtLitigante.Columns.Add(Enumeradores.colExpediente_Litigante.exlic_vObservaciones.ToString())
        dtLitigante.Columns.Add(Enumeradores.colExpediente_Litigante.exlic_iIdUsuarioRegistra.ToString())
        dtLitigante.Columns.Add(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())

    End Sub


    Private Sub AgregarLitigante()
        Dim iIdExpediente_Litigante As Integer = (Convert.ToInt32(Helper.MateObtenerNumerosRando(6)) * -1)
        Dim NuevaFila As DataRow
        Dim iIdExpediente As Integer = Me.IdExpediente()
        Dim iDPersonaEmpleado As Integer = Convert.ToInt32(Me.hCodigoPersonaEmpresa.Value)
        Dim peemc_vNombrePersonaEmpresa As String = Me.hNombrePersonaEmpresa.Value
        Dim tablc_vDescripcion As String = Me.hTipoPersonaEmpresa.Value
        Me.CrearDataTableLitigante()

        NuevaFila = dtLitigante.NewRow()

        '      Dim FilaUbicada As DataRow() = dtPersonaEmpresa.Select(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString() & " = " & iDPersonaEmpleado.ToString())
        '      peemc_vNombrePersonaEmpresa = FilaUbicada(0)(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString())
        '      tablc_vDescripcion = FilaUbicada(0)(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())

        NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString()) = iIdExpediente_Litigante '(dtLitigante.Rows.Count + 1) * -1
        NuevaFila(Enumeradores.colExpediente_Litigante.expec_iIdExpediente.ToString()) = iIdExpediente
        NuevaFila(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString()) = iDPersonaEmpleado
        NuevaFila(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()) = peemc_vNombrePersonaEmpresa
        NuevaFila(Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString()) = Me.TipoLitiganteActivo()
        NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
        NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoEstadoRegistro.ToString()) = ConstantesWeb.ValorConstanteUno
        NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoContrata.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Empresa_Contrata)
        NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString()) = Convert.ToInt32(Me.ddlEmpresaContrata.SelectedValue)
        NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString()) = IIf(Me.chkTerceroResponsable.Checked, 1, 0)
        NuevaFila(Enumeradores.colExpediente_Litigante.exlic_vObservaciones.ToString()) = ""
        NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIdUsuarioRegistra.ToString()) = HelperWeb.CuIdUsuarioInicioSession
        NuevaFila(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()) = tablc_vDescripcion

        dtLitigante.Rows.Add(NuevaFila)
        HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = dtLitigante.Copy
        dtLitigante = Nothing
        Me.ltlMensaje.Text = HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)

        'Me.gvDemandante.DataSource = dtDemandantes
        'Me.gvDemandante.DataBind()


    End Sub

    'Private Sub AgregarDemandado()

    '    If (dtDemandados Is Nothing) Then Me.CrearColumnas(dtDemandados, "dtDemandados", ConstantesWeb.ValorConstanteDos)

    '    Dim NuevaFila As DataRow
    '    Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
    '    Dim iTipoLitigante As Integer = Me.BuscarTipoLitigante()
    '    Dim iDPersonaEmpleado As Integer = Convert.ToInt32(Me.hCodigoPersonaEmpresa.Value)
    '    Dim peemc_vNombrePersonaEmpresa As String = ""
    '    Dim tablc_vDescripcion As String = ""

    '    If Not (HelperWeb.ExisteLitigante(dtDemandantes, dtDemandados, iIdExpediente, iDPersonaEmpleado)) Then
    '        NuevaFila = dtDemandados.NewRow()

    '        Dim FilaUbicada As DataRow() = dtPersonaEmpresa.Select(Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString() & " = " & iDPersonaEmpleado.ToString())
    '        peemc_vNombrePersonaEmpresa = FilaUbicada(0)(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString())
    '        tablc_vDescripcion = FilaUbicada(0)(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())

    '        NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString()) = (dtDemandados.Rows.Count + 1) * -1
    '        NuevaFila(Enumeradores.colExpediente_Litigante.expec_iIdExpediente.ToString()) = iIdExpediente
    '        NuevaFila(Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()) = iDPersonaEmpleado
    '        NuevaFila(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()) = peemc_vNombrePersonaEmpresa
    '        NuevaFila(Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString()) = iTipoLitigante
    '        NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
    '        NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoEstadoRegistro.ToString()) = ConstantesWeb.ValorConstanteUno
    '        NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoContrata.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Empresa_Contrata)
    '        NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString()) = Convert.ToInt32(Me.ddlEmpresaContrata.SelectedValue)
    '        NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString()) = IIf(Me.chkTerceroResponsable.Checked, 1, 0)
    '        NuevaFila(Enumeradores.colExpediente_Litigante.exlic_vObservaciones.ToString()) = ""
    '        NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIdUsuarioRegistra.ToString()) = HelperWeb.CuIdUsuarioInicioSession
    '        NuevaFila(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()) = tablc_vDescripcion

    '        dtDemandados.Rows.Add(NuevaFila)
    '        Me.gvDemandado.DataSource = dtDemandados
    '        Me.gvDemandado.DataBind()

    '        ' Me.ContarFilasDemandado()
    '    Else
    '        NetAjax.JsMensajeAlert(Me.Page, "La persona empresa seleccionada ya existe como demandante / demandado.")
    '    End If

    'End Sub

#End Region


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.HistorialWebRestablecerPagina()
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub


    Protected Sub gvEmpleadoGrupoTelefonica_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvEmpleadoGrupoTelefonica.PageIndexChanging
        Try
            Me.hGrillaIndicePaginaPersonaEmpresa.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaPersonaEmpresa()
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub gvEmpleadoGrupoTelefonica_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvEmpleadoGrupoTelefonica.RowDataBound
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)

            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvEmpleadoGrupoTelefonica, e)

            Dim IdPersonaEmpresa As Integer = Convert.ToInt32(dr(Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()))
            Dim NombrePersonaEmpresa As String = Convert.ToString(dr(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()))
            Dim tablc_vDescripcion As String = Convert.ToString(dr(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoPersonaEmpresa.ClientID, IdPersonaEmpresa.ToString())
            strJs += HelperWeb.AsignarDatoControlHtml(Me.hNombrePersonaEmpresa.ClientID, NombrePersonaEmpresa)
            strJs += HelperWeb.AsignarDatoControlHtml(Me.hTipoPersonaEmpresa.ClientID, tablc_vDescripcion)
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub btnBuscarEmpleadoGrupoTelefonica_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBuscarEmpleadoGrupoTelefonica.Click
        Try
            Me.hGrillaIndicePaginaPersonaEmpresa.Value = "0"
            Me.LlenarGrillaPersonaEmpresa()
            'Me.LimpiarBuscarTipoPersona()
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub

    Protected Sub btnGrabarEmpleadoGrupoTelefonica_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGrabarEmpleadoGrupoTelefonica.Click
        Try
            If (Me.hCodigoPersonaEmpresa.Value.Trim().Length > 0) Then
                Me.AgregarLitigante()
            Else
                Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert("Falta seleccionar el un Registro en el servidor")
            End If

            'Dim strModoPagina As String = ModoPaginaProcesoLitigantes
            'Select Case strModoPagina
            '    Case ConstantesWeb.ModoPagina.Nuevo.ToString()
            '        If Me.hCodigoPersonaEmpresa.Value.Length > 0 Then
            '            Me.AgregarPersonaEmpleado()
            '            'Me.panelMantenimiento.Visible = False
            '        End If
            '    Case ConstantesWeb.ModoPagina.Modificar.ToString()
            '        Me.ModificarPersonaEmpleado()
            '        'Me.panelMantenimiento.Visible = False
            'End Select
        Catch ex As Exception
            HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
            'NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub ddlTipoPersona_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoPersona.SelectedIndexChanged
        Try
            Me.hGrillaIndicePaginaPersonaEmpresa.Value = "0"
            Me.LlenarGrillaPersonaEmpresa()
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb(Me.ltlMensaje, ex)
        End Try
    End Sub
End Class
