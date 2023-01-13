Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UserControls_ucExpedienteDatosComunesCoactivo
    Inherits System.Web.UI.UserControl

#Region "Constantes - Variables"

    Private Const UrlDetalle As String = "frmDetalleExpedienteAdministrativoCoactivo.aspx?"
    Private Const GRILLAVACIA As String = "NO SE ENCONTRARON REGISTROS"
    Private Const ConstGrillaEventoNuevo As String = "GrillaEventoNuevo"
    Private Const ConstGrillaEventoModificar As String = "GrillaEventoModificar"
    Private Const ConstGrillaEventoEliminar As String = "GrillaEventoEliminar"
    Private Const ConstGrillaEventoMostrarDetalle As String = "GrillaEventoMostrarDetalle"
    'Private Const ConstTipoLitiganteEmpresaQuePaga As Integer = 7
    Private Shared ModoPaginaProcesoAsesor As String = ""
    Private Shared ModoPaginaProceso As String = ""
    Private Shared ModoPaginaProcesoLitigantes As String = ""
    Private Shared ModoPaginaProcesoExpedientesRelacionados As String = ""
    Private Shared dtAsesores As DataTable
    Private Shared dtDemandantes As DataTable
    Private Shared dtDemandados As DataTable
    Private Shared dtPersonaEmpresa As DataTable
    Private Shared dtExpedientesRelacionados As DataTable
    Private Shared dtExpedientesRelacionadosEncontrados As DataTable
    Private Shared TipoLitiganteActivo As Integer

    Private Const ColumnaOrdenamiento As String = "eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal DESC"

#End Region

#Region "IPaginaMantenimiento"

    Private Sub ModificarAsesor()
        Dim FilaUbicada As DataRow() = dtAsesores.Select(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString() & " = " & Me.hCodigoExpedienteAsesor.Value.ToString())
        For Each Item As DataRow In FilaUbicada
            'Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoAsesor.ToString()) = Convert.ToInt32(Me.ddlTipoAsesor.SelectedValue)
            Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()) = Convert.ToInt32(Me.ddlAsesor.SelectedValue)
            Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoExpedienteAsesor.ToString()) = Convert.ToInt32(Me.ddlEstadoAsesor.SelectedValue)
            Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_vNombreAbogado.ToString()) = Me.txtAbogado.Text
            Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString()) = Format(Me.calFechaEncargo.SelectedDate, ConstantesWeb.FORMATOFECHA4.ToString())
            Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.EstadoAsesor.ToString()) = Me.ddlEstadoAsesor.SelectedItem.Text
            Item(Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()) = Me.ddlAsesor.SelectedItem.Text

            Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.Tablc_vDescripcionTipoPago.ToString()) = Me.ddlFormaPagoAsesor.SelectedItem.Text
            Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoPagoAsesor.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Pago_Asesor)
            Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoPagoAsesor.ToString()) = Me.ddlFormaPagoAsesor.SelectedItem.Value
        Next

        Me.gvActoProcesal.DataSource = HelperWeb.ChequeandoEstadoAsesores(dtAsesores) 'dtAsesores.DefaultView
        Me.gvActoProcesal.DataBind()

    End Sub

    Private Sub AgregarAsesor(ByVal dtAsesoresTemp As DataTable)

        If (dtAsesores Is Nothing) Then
            Me.CrearColumnas(dtAsesores, "dtAsesores", ConstantesWeb.ValorConstanteTres)
        Else
            If dtAsesores.Rows.Count > 0 Then
                'Dim eaatc_dFechaEncargoAsesor As Date = dtAsesores.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString())
                'If eaatc_dFechaEncargoAsesor > Convert.ToDateTime(Me.calFechaEncargo.SelectedDate) Then
                '    NetAjax.JsMensajeAlert(Me.Page, "La fecha de encargo no puede ser menor a la ultima encargada.")
                '    Exit Sub
                'End If
                Dim eaatc_dFechaEncargoAsesor As Date = dtAsesores.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString())
                Dim eaatc_dFechaEncargoAsesorTemp As Date = dtAsesoresTemp.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString())
                If eaatc_dFechaEncargoAsesor >= eaatc_dFechaEncargoAsesorTemp Then
                    NetAjax.JsMensajeAlert(Me.Page, "La fecha de encargo no puede ser menor a la ultima encargada.")
                    Exit Sub
                End If
            End If
        End If

        Dim NuevaFila As DataRow
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        'Dim iIdAsesor As Integer = Convert.ToInt32(Me.ddlAsesor.SelectedValue)
        Dim iIdAsesor As Integer = dtAsesoresTemp.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString())
        Dim NombreAbogado As String = dtAsesoresTemp.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_vNombreAbogado.ToString())
        Dim NombreAsesor As String = dtAsesoresTemp.Rows(0).Item(Enumeradores.colAsesor.asesc_vNombreAsesor.ToString())
        Dim FechaEncargo As Date = dtAsesoresTemp.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString())
        Dim sFormaPagoAsesor As String = dtAsesoresTemp.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.Tablc_vDescripcionTipoPago.ToString())
        Dim iFormaPagoAsesor As Integer = dtAsesoresTemp.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoPagoAsesor.ToString())
        Dim sEstadoAsesor As String = dtAsesoresTemp.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.EstadoAsesor.ToString())
        Dim iEstadoAsesor As Integer = dtAsesoresTemp.Rows(0).Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoExpedienteAsesor.ToString())

        NuevaFila = dtAsesores.NewRow()

        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString()) = (dtAsesores.Rows.Count + 1) * -1
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.expec_iIdExpediente.ToString()) = iIdExpediente
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()) = iIdAsesor
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_vNombreAbogado.ToString()) = NombreAbogado 'Me.txtAbogado.Text
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoAsesor.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Expediente_Tipo_Asesor)
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoAsesor.ToString()) = ConstantesWeb.ValorConstanteUno 'Me.ddlTipoAsesor.SelectedItem.Value
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoExpedienteAsesor.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Expediente_Estado_Asesor)
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoExpedienteAsesor.ToString()) = iEstadoAsesor 'Me.ddlEstadoAsesor.SelectedItem.Value
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString()) = Format(FechaEncargo, ConstantesWeb.FORMATOFECHA4.ToString()) 'Format(Me.calFechaEncargo.SelectedDate, ConstantesWeb.FORMATOFECHA4.ToString())
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoRegistro.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoRegistro.ToString()) = ConstantesWeb.ValorConstanteMenosUno
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdUsuarioRegistra.ToString()) = HelperWeb.CuIdUsuarioInicioSession
        NuevaFila(Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()) = NombreAsesor 'Me.ddlAsesor.SelectedItem.Text
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.EstadoAsesor.ToString()) = iEstadoAsesor 'Me.ddlEstadoAsesor.SelectedItem.Text
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.Tablc_vDescripcionTipoPago.ToString()) = sFormaPagoAsesor 'Me.ddlFormaPagoAsesor.SelectedItem.Text
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoPagoAsesor.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Pago_Asesor)
        NuevaFila(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoPagoAsesor.ToString()) = iFormaPagoAsesor 'Me.ddlFormaPagoAsesor.SelectedItem.Value

        dtAsesores.Rows.Add(NuevaFila)

        Me.gvActoProcesal.DataSource = HelperWeb.ChequeandoEstadoAsesores(dtAsesores)
        Me.gvActoProcesal.DataBind()

    End Sub

    Private Function ExisteExpediente(ByVal iIdExpediente As Integer) As Boolean
        Dim Filtro As String
        Filtro = Enumeradores.colExpediente.expec_iIdExpediente.ToString() & "='" & iIdExpediente.ToString() & "'"

        Dim Existe As Boolean = False
        'Demandante
        If Not (dtExpedientesRelacionados Is Nothing) Then
            Dim RetornoSelect As DataRow() = dtExpedientesRelacionados.Select(Filtro)
            If RetornoSelect.Length > 0 Then
                Existe = True
            End If
        End If

        Return Existe
    End Function

    Private Function ExisteLitigante(ByVal iIdExpediente As Integer, ByVal iDPersonaEmpleado As Integer, ByVal iTipoLitigante As Integer, ByVal iTipoLigiganteActivo As Integer) As Boolean
        Dim Filtro As String
        Filtro = Enumeradores.colExpediente_Litigante.expec_iIdExpediente.ToString() & " = '" & iIdExpediente.ToString() & "'"
        Filtro = Filtro & " And "
        Filtro = Filtro & Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString() & " = '" & iDPersonaEmpleado.ToString() & "'"
        Filtro = Filtro & " And "
        Filtro = Filtro & Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString() & " = '" & iTipoLitigante.ToString() & "'"

        Dim Existe As Boolean = False
        If iTipoLigiganteActivo = ConstantesWeb.ValorConstanteUno Then
            'Demandante
            If Not (dtDemandantes Is Nothing) Then
                Dim RetornoSelect As DataRow() = dtDemandantes.Select(Filtro)
                If RetornoSelect.Length > 0 Then
                    Existe = True
                End If
            End If
        Else
            'Demandado
            If Not (dtDemandados Is Nothing) Then
                Dim RetornoSelect As DataRow() = dtDemandados.Select(Filtro)
                If RetornoSelect.Length > 0 Then
                    Existe = True
                End If
            End If
        End If

        Return Existe
    End Function

    Private Sub CrearColumnas(ByRef dt As DataTable, ByVal sNombreDatatable As String, ByVal iZona As Integer)

        'Zona Litigantes
        Select Case iZona
            Case 1
                dt = New DataTable(sNombreDatatable)
                dt.Columns.Add(Enumeradores.colExpediente.expec_iIdExpediente.ToString())
                dt.Columns.Add(Enumeradores.colExpediente.expec_iIdExpedienteCoactivo.ToString())
                dt.Columns.Add(Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString())
                dt.Columns.Add(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString())
                dt.Columns.Add(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())

            Case 2
                dt = New DataTable(sNombreDatatable)
                dt.Columns.Add(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Litigante.expec_iIdExpediente.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString())
                dt.Columns.Add(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoEstadoRegistro.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoContrata.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Litigante.exlic_vObservaciones.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Litigante.exlic_iIdUsuarioRegistra.ToString())
                dt.Columns.Add(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())

            Case 3
                'Zona Asesores
                dtAsesores = New DataTable(sNombreDatatable)

                'eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente' 
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.expec_iIdExpediente.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_vNombreAbogado.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoAsesor.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoAsesor.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoExpedienteAsesor.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoExpedienteAsesor.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoRegistro.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoRegistro.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdUsuarioRegistra.ToString())
                dt.Columns.Add(Enumeradores.colAsesor.asesc_vNombreAsesor.ToString())
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.EstadoAsesor.ToString())

                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.Tablc_vDescripcionTipoPago.ToString()) 'DESCRIPCION FORMA PAGO ASESOR
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoPagoAsesor.ToString()) 'Tabla Cabecera FORMA PAGO ASESOR
                dt.Columns.Add(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoPagoAsesor.ToString()) 'Codigo FORMA PAGO ASESOR

        End Select

    End Sub

    Private Sub AgregarDemandante(ByVal DtDemandanteTemp As DataTable)

        If (dtDemandantes Is Nothing) Then Me.CrearColumnas(dtDemandantes, "dtDemandantes", ConstantesWeb.ValorConstanteDos)

        Dim NuevaFila As DataRow
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Dim iTipoLitigante As Integer = Me.BuscarTipoLitigante()
        'Dim iDPersonaEmpleado As Integer = Convert.ToInt32(Me.hCodigoPersonaEmpresa.Value)
        Dim iDPersonaEmpleado As Integer = DtDemandanteTemp.Rows(0).Item(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString())
        Dim peemc_vNombrePersonaEmpresa As String = ""
        Dim tablc_vDescripcion As String = ""

        If Not (HelperWeb.ExisteLitigante(dtDemandantes, dtDemandados, iIdExpediente, iDPersonaEmpleado)) Then

            NuevaFila = dtDemandantes.NewRow()

            'Dim FilaUbicada As DataRow() = dtPersonaEmpresa.Select(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString() & " = " & iDPersonaEmpleado.ToString())
            'Dim FilaUbicada As DataRow() = DtDemandante.Select(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString() & " = " & iDPersonaEmpleado.ToString())
            'peemc_vNombrePersonaEmpresa = FilaUbicada(0)(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString())
            peemc_vNombrePersonaEmpresa = DtDemandanteTemp.Rows(0).Item(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString())
            'tablc_vDescripcion = FilaUbicada(0)(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())
            tablc_vDescripcion = DtDemandanteTemp.Rows(0).Item(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())

            NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString()) = (dtDemandantes.Rows.Count + 1) * -1
            NuevaFila(Enumeradores.colExpediente_Litigante.expec_iIdExpediente.ToString()) = iIdExpediente
            NuevaFila(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString()) = iDPersonaEmpleado
            NuevaFila(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()) = peemc_vNombrePersonaEmpresa
            NuevaFila(Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString()) = iTipoLitigante
            NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
            NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoEstadoRegistro.ToString()) = ConstantesWeb.ValorConstanteUno
            NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoContrata.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Empresa_Contrata)
            NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString()) = Convert.ToInt32(Me.ddlEmpresaContrata.SelectedValue)
            NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString()) = IIf(Me.chkTerceroResponsable.Checked, 1, 0)
            NuevaFila(Enumeradores.colExpediente_Litigante.exlic_vObservaciones.ToString()) = ""
            NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIdUsuarioRegistra.ToString()) = HelperWeb.CuIdUsuarioInicioSession
            NuevaFila(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()) = tablc_vDescripcion

            dtDemandantes.Rows.Add(NuevaFila)
            Me.gvDemandante.DataSource = dtDemandantes
            Me.gvDemandante.DataBind()

            'Me.ContarFilasDemandante()
        Else
            NetAjax.JsMensajeAlert(Me.Page, "La persona empresa seleccionada ya existe como demandante / demandado.")
        End If

    End Sub

    Private Sub ContarFilasExpedientesRelacionados()
        If dtExpedientesRelacionados.Rows.Count > 0 Then
            Me.lblResultadoExpedientesRelacionados.Visible = False
            Me.lblTotalRegistrosExpedientesRelacionados.Visible = True
            Me.lblTotalRegistrosExpedientesRelacionados.Text = ConstantesWeb.TotalRegistrosEncontrados + dtExpedientesRelacionados.Rows.Count.ToString()
        Else
            Me.lblTotalRegistrosExpedientesRelacionados.Visible = False
            Me.lblResultadoExpedientesRelacionados.Visible = True
            Me.lblResultadoExpedientesRelacionados.Text = GRILLAVACIA
        End If
    End Sub

    Private Sub ContarFilasDemandante()
        If dtDemandantes.Rows.Count > 0 Then
            Me.lblResultadoDemandante.Visible = False
            Me.lblTotalRegistrosDemandante.Visible = True
            Me.lblTotalRegistrosDemandante.Text = ConstantesWeb.TotalRegistrosEncontrados + dtDemandantes.Rows.Count.ToString()
        Else
            Me.lblTotalRegistrosDemandante.Visible = False
            Me.lblResultadoDemandante.Visible = True
            Me.lblResultadoDemandante.Text = GRILLAVACIA
        End If
    End Sub

    Private Sub AgregarDemandado(ByVal DtDemandanteTemp As DataTable)

        If (dtDemandados Is Nothing) Then Me.CrearColumnas(dtDemandados, "dtDemandados", ConstantesWeb.ValorConstanteDos)

        Dim NuevaFila As DataRow
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Dim iTipoLitigante As Integer = Me.BuscarTipoLitigante()
        'Dim iDPersonaEmpleado As Integer = Convert.ToInt32(Me.hCodigoPersonaEmpresa.Value)
        Dim iDPersonaEmpleado As Integer = DtDemandanteTemp.Rows(0).Item(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString())
        Dim peemc_vNombrePersonaEmpresa As String = ""
        Dim tablc_vDescripcion As String = ""

        If Not (HelperWeb.ExisteLitigante(dtDemandantes, dtDemandados, iIdExpediente, iDPersonaEmpleado)) Then
            NuevaFila = dtDemandados.NewRow()

            'Dim FilaUbicada As DataRow() = dtPersonaEmpresa.Select(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString() & " = " & iDPersonaEmpleado.ToString())
            'Dim FilaUbicada As DataRow() = DtDemandante.Select(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString() & " = " & iDPersonaEmpleado.ToString())
            'peemc_vNombrePersonaEmpresa = FilaUbicada(0)(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString())
            peemc_vNombrePersonaEmpresa = DtDemandanteTemp.Rows(0).Item(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString())
            'tablc_vDescripcion = FilaUbicada(0)(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())
            tablc_vDescripcion = DtDemandanteTemp.Rows(0).Item(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())

            NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString()) = (dtDemandados.Rows.Count + 1) * -1
            NuevaFila(Enumeradores.colExpediente_Litigante.expec_iIdExpediente.ToString()) = iIdExpediente
            NuevaFila(Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()) = iDPersonaEmpleado
            NuevaFila(Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString()) = peemc_vNombrePersonaEmpresa
            NuevaFila(Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString()) = iTipoLitigante
            NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
            NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoEstadoRegistro.ToString()) = ConstantesWeb.ValorConstanteUno
            NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoContrata.ToString()) = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Empresa_Contrata)
            NuevaFila(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString()) = Convert.ToInt32(Me.ddlEmpresaContrata.SelectedValue)
            NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString()) = IIf(Me.chkTerceroResponsable.Checked, 1, 0)
            NuevaFila(Enumeradores.colExpediente_Litigante.exlic_vObservaciones.ToString()) = ""
            NuevaFila(Enumeradores.colExpediente_Litigante.exlic_iIdUsuarioRegistra.ToString()) = HelperWeb.CuIdUsuarioInicioSession
            NuevaFila(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()) = tablc_vDescripcion

            dtDemandados.Rows.Add(NuevaFila)
            Me.gvDemandado.DataSource = dtDemandados
            Me.gvDemandado.DataBind()

            ' Me.ContarFilasDemandado()
        Else
            NetAjax.JsMensajeAlert(Me.Page, "La persona empresa seleccionada ya existe como demandante / demandado.")
        End If

    End Sub

    Private Sub ContarFilasDemandado()
        If dtDemandados.Rows.Count > 0 Then
            Me.lblResultadoDemandado.Visible = False
            Me.lblTotalRegistrosDemandado.Visible = True
            Me.lblTotalRegistrosDemandado.Text = ConstantesWeb.TotalRegistrosEncontrados + dtDemandados.Rows.Count.ToString()
        Else
            Me.lblTotalRegistrosDemandado.Visible = False
            Me.lblResultadoDemandado.Visible = True
            Me.lblResultadoDemandado.Text = GRILLAVACIA
        End If
    End Sub

    Private Sub AgregarPersonaEmpleado()
        If TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante) Then
            'Me.AgregarDemandante()
        Else
            'Me.AgregarDemandado()
        End If
    End Sub

    Private Sub AgregarExpedienteRelacionado(ByVal dtExpedientesRelacionadosTemp As DataTable)
        If (dtExpedientesRelacionados Is Nothing) Then Me.CrearColumnas(dtExpedientesRelacionados, "dtExpedientesRelacionados", ConstantesWeb.ValorConstanteUno)
        Dim NuevaFila As DataRow
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Dim iDExpedienteRelacionadoEncontrado As Integer = dtExpedientesRelacionadosTemp.Rows(0).Item(Enumeradores.colExpediente.expec_iIdExpediente.ToString()) '= Convert.ToInt32(Me.hCodigoExpedienteRelacionadoEncontrado.Value)
        Dim expec_vIdCodigoSilmax As String = ""
        Dim tablc_vDescripcion As String = ""
        Dim expec_vNumeroExpediente As String = ""

        If Not (ExisteExpediente(iDExpedienteRelacionadoEncontrado)) Then
            NuevaFila = dtExpedientesRelacionados.NewRow()
            'Dim FilaUbicada As DataRow() = dtExpedientesRelacionadosEncontrados.Select(Enumeradores.colExpediente.expec_iIdExpediente.ToString() & "='" & iDExpedienteRelacionadoEncontrado.ToString() & "'")
            'expec_vIdCodigoSilmax = FilaUbicada(0)(Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString())
            'tablc_vDescripcion = FilaUbicada(0)(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())
            'expec_vNumeroExpediente = FilaUbicada(0)(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString())
            iDExpedienteRelacionadoEncontrado = dtExpedientesRelacionadosTemp.Rows(0).Item(Enumeradores.colExpediente.expec_iIdExpediente.ToString())
            expec_vIdCodigoSilmax = dtExpedientesRelacionadosTemp.Rows(0).Item(Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString())
            tablc_vDescripcion = dtExpedientesRelacionadosTemp.Rows(0).Item(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString())
            expec_vNumeroExpediente = dtExpedientesRelacionadosTemp.Rows(0).Item(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString())

            NuevaFila(Enumeradores.colExpediente.expec_iIdExpediente.ToString()) = iDExpedienteRelacionadoEncontrado
            NuevaFila(Enumeradores.colExpediente.expec_iIdExpedienteCoactivo.ToString()) = iIdExpediente
            NuevaFila(Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString()) = expec_vIdCodigoSilmax 'Codigo SIL
            NuevaFila(Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()) = expec_vNumeroExpediente 'Num. Exp.
            NuevaFila(Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()) = tablc_vDescripcion 'Asunto

            dtExpedientesRelacionados.Rows.Add(NuevaFila)
            Me.gvExpedientesRelacionados.DataSource = dtExpedientesRelacionados
            Me.gvExpedientesRelacionados.DataBind()

            'Me.ContarFilasExpedientesRelacionados()
        Else
            NetAjax.JsMensajeAlert(Me.Page, "El expediente seleccionado ya existe.")
        End If
    End Sub

    Private Sub AgregarPrincipal() 'Implements IPaginaMantenimiento.Agregar
        Dim retorno As Integer = 0
        Dim oExpedienteBE As New ExpedienteBE
        Dim oBeExpediente As New BeExpediente

        '----------------Recogiendo datos zona principal

        oExpedienteBE.Aatec_iIdAsunto_AreaGestion_TipoExpediente = Me.ddlAsunto.SelectedItem.Value
        oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente = Me.Page.Request.Params(Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString())
        oExpedienteBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental = Types.ConvertNullInt32(Me.ddlViaProcedimental.SelectedValue)
        oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Types.ConvertNullInt32(Me.ddlEntidadAdministrativaPrincipal.SelectedValue)
        oExpedienteBE.Expec_iIdExpedienteAcumula = Types.ConvertNullInt32(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_iIdExpedienteCoactivo = Types.ConvertNullInt32(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_iIdExpedienteOrigen = Types.ConvertNullInt32(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_vIdCodigoSilmax = "1" '//Modificar por Semilla que genera Codigo SILMAX
        oExpedienteBE.Expec_vNumeroExpediente = Me.txtNumeroExpedienteActual.Text
        oExpedienteBE.Expec_vNumeroExpediente_Anterior = Me.txtNumeroExpedienteAnterior.Text
        oExpedienteBE.Expec_dFechaIngreso = Types.ConvertNullDateTime(Me.txtFechaIngresoJuzgado.SelectedValue)
        oExpedienteBE.Expec_dFechaNotificacion = Types.ConvertNullDateTime(Me.txtFechaNotificacion.SelectedValue)
        oExpedienteBE.Tablc_iIdTablaCodigoRelevancia = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Relevancia)
        oExpedienteBE.Tablc_iIdCodigoRelevancia = Types.ConvertNullInt32(Me.ddlRelevancia.SelectedValue)
        oExpedienteBE.Regic_vIdRegion = Types.ConvertNullString(Me.ddlRegion.SelectedValue)
        oExpedienteBE.Ubigc_vIdDepartamento = Types.ConvertNullString(Me.ddlDepartamento.SelectedValue)
        oExpedienteBE.Ubigc_vIdProvincia = Types.ConvertNullString(Me.ddlProvincia.SelectedValue)
        oExpedienteBE.Ubigc_vIdDistrito = Types.ConvertNullString(Me.ddlDistrito.SelectedValue)
        oExpedienteBE.Expec_vNumeroSiniestro = Types.ConvertNullString(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_dFechaSiniestro = Types.ConvertNullDateTime(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_vLugarSiniestro = Types.ConvertNullString(ConstantesWeb.VACIO)
        oExpedienteBE.Tablc_iIdTablaCodigoAreaTraslado = Types.ConvertNullInt32(ConstantesWeb.VACIO)
        oExpedienteBE.Tablc_iIdCodigoAreaTraslado = Types.ConvertNullInt32(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_vObservacionExpediente = Types.ConvertNullString(ConstantesWeb.VACIO)
        oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente)
        oExpedienteBE.Tablc_iIdCodigoEstadoExpediente = ConstantesWeb.ValorConstanteUno
        oExpedienteBE.Expec_vEjecutorCoactivo = Types.ConvertNullString(Me.txtEjecutorCoactivo.Text)
        oExpedienteBE.Expec_vTitularCobranza = Types.ConvertNullString(Me.txtTitularCobranza.Text)
        oExpedienteBE.Expec_vAuxiliarCoactivo = Types.ConvertNullString(Me.txtAuxiliarCoactivo.Text)
        oExpedienteBE.Expec_vEntidadDelegada = Types.ConvertNullString(Me.txtEntidadDelegada.Text)
        oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
        oExpedienteBE.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
        oExpedienteBE.Expec_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession

        '----------------Recogiendo datos zona asesores
        Dim oBEA As New System.Collections.Generic.List(Of Expediente_Asesor_AreaGestion_TipoExpedienteBE)
        Dim oExpediente_Asesor_AreaGestion_TipoExpedienteBE As Expediente_Asesor_AreaGestion_TipoExpedienteBE

        If Not (dtAsesores Is Nothing) Then
            For Each FilaDt As DataRow In dtAsesores.Rows
                FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoRegistro.ToString()) = ConstantesWeb.ValorConstanteUno
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE = New Expediente_Asesor_AreaGestion_TipoExpedienteBE()
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Expec_iIdExpediente = Convert.ToInt32(Me.hCodigo.Value)
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString())
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_vNombreAbogado = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_vNombreAbogado.ToString())
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoAsesor = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoAsesor.ToString())
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoAsesor = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoAsesor.ToString())
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoExpedienteAsesor = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoExpedienteAsesor.ToString())
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoExpedienteAsesor = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoExpedienteAsesor.ToString())
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_dFechaEncargoAsesor = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString())
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoRegistro.ToString())
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoRegistro = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoRegistro.ToString())
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdUsuarioRegistra = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdUsuarioRegistra.ToString())
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoPagoAsesor = Types.ConvertNullInt32(FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoPagoAsesor.ToString()))
                oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoPagoAsesor = Types.ConvertNullInt32(FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoPagoAsesor.ToString()))

                oBEA.Add(oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
            Next
        End If

        '----------------Recogiendo datos zona litigantes
        Dim oBEB As New System.Collections.Generic.List(Of Expediente_LitiganteBE)
        Dim oExpediente_LitiganteBE As New Expediente_LitiganteBE
        Dim CodigoAreaGestion As Integer = Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value)
        Dim iTipoLitigante As Integer = Me.BuscarTipoLitigante()

        If Not (dtDemandantes Is Nothing) Then
            For Each FilaDt As DataRow In dtDemandantes.Rows
                oExpediente_LitiganteBE = New Expediente_LitiganteBE()
                oExpediente_LitiganteBE.Expec_iIdExpediente = Convert.ToInt32(Me.hCodigo.Value)
                oExpediente_LitiganteBE.Peemc_iIdPersonaEmpresa = FilaDt(Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString())
                oExpediente_LitiganteBE.Atelc_iIdAreaGestion_TipoExpediente_Litigante = FilaDt(Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString())
                oExpediente_LitiganteBE.Tablc_iIdTablaCodigoEstadoRegistro = FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro.ToString())
                oExpediente_LitiganteBE.Tablc_iIdCodigoEstadoRegistro = FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoEstadoRegistro.ToString())
                oExpediente_LitiganteBE.Exlic_iIndTerceroResponsable = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString()))
                oExpediente_LitiganteBE.Tablc_iIdTablaCodigoContrata = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoContrata.ToString()))
                oExpediente_LitiganteBE.Tablc_iIdCodigoContrata = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString()))
                oExpediente_LitiganteBE.Exlic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession

                oBEB.Add(oExpediente_LitiganteBE)
            Next
        End If

        If Not (dtDemandados Is Nothing) Then
            For Each FilaDt As DataRow In dtDemandados.Rows
                oExpediente_LitiganteBE = New Expediente_LitiganteBE()
                oExpediente_LitiganteBE.Expec_iIdExpediente = Convert.ToInt32(Me.hCodigo.Value)
                oExpediente_LitiganteBE.Peemc_iIdPersonaEmpresa = FilaDt(Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString())
                oExpediente_LitiganteBE.Atelc_iIdAreaGestion_TipoExpediente_Litigante = FilaDt(Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString())
                oExpediente_LitiganteBE.Tablc_iIdTablaCodigoEstadoRegistro = FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro.ToString())
                oExpediente_LitiganteBE.Tablc_iIdCodigoEstadoRegistro = FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoEstadoRegistro.ToString())
                oExpediente_LitiganteBE.Exlic_iIndTerceroResponsable = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString()))
                oExpediente_LitiganteBE.Tablc_iIdTablaCodigoContrata = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoContrata.ToString()))
                oExpediente_LitiganteBE.Tablc_iIdCodigoContrata = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString()))
                oExpediente_LitiganteBE.Exlic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession

                oBEB.Add(oExpediente_LitiganteBE)
            Next
        End If

        '-----------------Recogiendo Expediente Relacionados
        Dim ContadorFilas As Integer = 0
        If Not (dtExpedientesRelacionados Is Nothing) Then
            ContadorFilas = dtExpedientesRelacionados.Rows.Count - 1
        End If
        Dim IdExpedientesAdministrativos(ContadorFilas) As Integer
        If Not (dtExpedientesRelacionados Is Nothing) Then
            Dim Campo As String = Enumeradores.colExpediente.expec_iIdExpediente.ToString()
            Dim Indice As Integer = 0
            For Each FilaDt As DataRow In dtExpedientesRelacionados.Rows
                If FilaDt.RowState <> DataRowState.Deleted Then
                    IdExpedientesAdministrativos(Indice) = FilaDt.Item(Campo)
                    Indice += 1
                End If
            Next
        End If

        '-----------------Agregar Empresa que paga
        TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.EmpresaQueFactura)
        iTipoLitigante = Me.BuscarTipoLitigante()
        oExpediente_LitiganteBE = New Expediente_LitiganteBE()
        oExpediente_LitiganteBE.Expec_iIdExpediente = Convert.ToInt32(Me.hCodigo.Value)
        oExpediente_LitiganteBE.Peemc_iIdPersonaEmpresa = Convert.ToInt32(Me.ddlEmpresaQuePaga.SelectedItem.Value)
        oExpediente_LitiganteBE.Atelc_iIdAreaGestion_TipoExpediente_Litigante = iTipoLitigante
        oExpediente_LitiganteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro)
        oExpediente_LitiganteBE.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
        oExpediente_LitiganteBE.Exlic_iIndTerceroResponsable = Nothing
        oExpediente_LitiganteBE.Tablc_iIdTablaCodigoContrata = Nothing
        oExpediente_LitiganteBE.Tablc_iIdCodigoContrata = Nothing
        oExpediente_LitiganteBE.Exlic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession

        oBEB.Add(oExpediente_LitiganteBE)


        '----------------Insertando la información
        retorno = oBeExpediente.Insertar(oExpedienteBE, oBEA, oBEB, IdExpedientesAdministrativos)

        If (retorno > 0) Then
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "JsTerminoTransaccion", HistorialWeb.MensajeAlerHistorialWebIrPaginaAnterior("Se registro correctamente..."), True)

            Dim Url As String = UrlDetalle + ConstantesWeb.KEYMODOPAGINA + ConstantesWeb.SignoIGUAL + ConstantesWeb.ModoPagina.Modificar.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + retorno.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestion_TipoExpediente.Value.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_vNumeroExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.txtNumeroExpedienteActual.Text.ToString()
            EncriptarQueryWeb.RedireccionarPaginaDES(Me.Page, Url)
        Else
            NetAjax.JsMensajeAlert(Me.Page, "No se ha podido guardar.")
        End If
    End Sub

    Private Sub ModificarPersonaEmpleado()

        Dim FilaUbicada As DataRow() = dtDemandantes.Select(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString() & "='" & Me.hCodigoDemandante.Value.ToString() & "'")
        For Each Item As DataRow In FilaUbicada
            Item(Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString()) = IIf(Me.chkTerceroResponsable.Checked, 1, 0)
            Item(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString()) = Me.ddlEmpresaContrata.SelectedValue

        Next
        Me.gvDemandante.DataSource = dtDemandantes
        Me.gvDemandante.DataBind()

    End Sub

    Private Sub CargarModoConsulta() 'Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Private Sub CargarModoModificar() 'Implements IPaginaMantenimiento.CargarModoModificar
        Me.LlenarControlesFormulario()
    End Sub

    Private Sub CargarModoNuevo() 'Implements IPaginaMantenimiento.CargarModoNuevo
        'Me.lblTitulo.Text = "REGISTRAR NUEVO EXPEDIENTE"
    End Sub

    Private Sub CargarModoPaginaPrincipal() 'Implements IPaginaMantenimiento.CargarModoPagina
        Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
        ModoPaginaProceso = ModoPagina

        Select Case ModoPagina
            Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                Me.CargarModoNuevo()
            Case ConstantesWeb.ModoPagina.Modificar.ToString()
                Me.CargarModoModificar()
            Case ConstantesWeb.ModoPagina.Consultar.ToString()
                Me.CargarModoConsulta()
        End Select
    End Sub

    Private Sub EliminarDemandante() 'Implements IPaginaMantenimiento.Eliminar
        Dim FilaUbicada As DataRow()
        If TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante) Then
            FilaUbicada = dtDemandantes.Select(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString() & " = " & Me.hCodigoDemandante.Value.ToString())
            FilaUbicada(0).Delete()
            Me.gvDemandante.DataSource = dtDemandantes
            Me.gvDemandante.DataBind()
            'Me.ContarFilasDemandante()
        Else
            FilaUbicada = dtDemandados.Select(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString() & " = " & Me.hCodigoDemandado.Value.ToString())
            FilaUbicada(0).Delete()
            Me.gvDemandado.DataSource = dtDemandados
            Me.gvDemandado.DataBind()
            'Me.ContarFilasDemandado()
        End If
    End Sub

    Private Sub EliminarExpedienteRelacionado() 'Implements IPaginaMantenimiento.Eliminar
        Dim FilaUbicada As DataRow()
        FilaUbicada = dtExpedientesRelacionados.Select(Enumeradores.colExpediente.expec_iIdExpediente.ToString() & "='" & Me.hCodigoExpedienteRelacionado.Value.ToString() & "'")
        FilaUbicada(0).Delete()
        Me.gvExpedientesRelacionados.DataSource = dtExpedientesRelacionados
        Me.gvExpedientesRelacionados.DataBind()
        'Me.ContarFilasExpedientesRelacionados()
    End Sub

    Private Sub ModificarPrincipal() 'Implements IPaginaMantenimiento.Modificar

        Dim retorno As Integer = 0
        Dim oExpedienteBE As New ExpedienteBE
        Dim oBeExpediente As New BeExpediente

        '----------------Recogiendo datos zona principal
        oExpedienteBE.Expec_iIdExpediente = Convert.ToInt32(Me.hCodigo.Value)
        oExpedienteBE.Aatec_iIdAsunto_AreaGestion_TipoExpediente = Me.ddlAsunto.SelectedItem.Value
        oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente = Me.Page.Request.Params(Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString())
        oExpedienteBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental = Types.ConvertNullInt32(Me.ddlViaProcedimental.SelectedValue)
        oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Types.ConvertNullInt32(Me.ddlEntidadAdministrativaPrincipal.SelectedValue)
        oExpedienteBE.Expec_iIdExpedienteAcumula = Types.ConvertNullInt32(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_iIdExpedienteCoactivo = Types.ConvertNullInt32(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_iIdExpedienteOrigen = Types.ConvertNullInt32(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_vIdCodigoSilmax = Me.lblCodigoSilmax.Text '//Modificar por Semilla que genera Codigo SILMAX
        oExpedienteBE.Expec_vNumeroExpediente = Me.txtNumeroExpedienteActual.Text
        oExpedienteBE.Expec_vNumeroExpediente_Anterior = Me.txtNumeroExpedienteAnterior.Text
        oExpedienteBE.Expec_dFechaIngreso = Types.ConvertNullDateTime(Me.txtFechaIngresoJuzgado.SelectedValue)
        oExpedienteBE.Expec_dFechaNotificacion = Types.ConvertNullDateTime(Me.txtFechaNotificacion.SelectedValue)
        oExpedienteBE.Tablc_iIdTablaCodigoRelevancia = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Relevancia)
        oExpedienteBE.Tablc_iIdCodigoRelevancia = Types.ConvertNullInt32(Me.ddlRelevancia.SelectedValue)
        oExpedienteBE.Regic_vIdRegion = Types.ConvertNullString(Me.ddlRegion.SelectedValue)
        oExpedienteBE.Ubigc_vIdDepartamento = Types.ConvertNullString(Me.ddlDepartamento.SelectedValue)
        oExpedienteBE.Ubigc_vIdProvincia = Types.ConvertNullString(Me.ddlProvincia.SelectedValue)
        oExpedienteBE.Ubigc_vIdDistrito = Types.ConvertNullString(Me.ddlDistrito.SelectedValue)
        oExpedienteBE.Expec_vNumeroSiniestro = Types.ConvertNullString(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_dFechaSiniestro = Types.ConvertNullDateTime(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_vLugarSiniestro = Types.ConvertNullString(ConstantesWeb.VACIO)
        oExpedienteBE.Tablc_iIdTablaCodigoAreaTraslado = Types.ConvertNullInt32(ConstantesWeb.VACIO)
        oExpedienteBE.Tablc_iIdCodigoAreaTraslado = Types.ConvertNullInt32(ConstantesWeb.VACIO)
        oExpedienteBE.Expec_vObservacionExpediente = Types.ConvertNullString(ConstantesWeb.VACIO)
        oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente)
        oExpedienteBE.Tablc_iIdCodigoEstadoExpediente = ConstantesWeb.ValorConstanteUno

        oExpedienteBE.Expec_vEjecutorCoactivo = Types.ConvertNullString(Me.txtEjecutorCoactivo.Text)
        oExpedienteBE.Expec_vTitularCobranza = Types.ConvertNullString(Me.txtTitularCobranza.Text)
        oExpedienteBE.Expec_vAuxiliarCoactivo = Types.ConvertNullString(Me.txtAuxiliarCoactivo.Text)
        oExpedienteBE.Expec_vEntidadDelegada = Types.ConvertNullString(Me.txtEntidadDelegada.Text)

        oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
        oExpedienteBE.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
        oExpedienteBE.Expec_iIdUsuarioModifica = HelperWeb.CuIdUsuarioInicioSession

        '----------------Recogiendo datos zona asesores
        Dim oBEA As New System.Collections.Generic.List(Of Expediente_Asesor_AreaGestion_TipoExpedienteBE)
        Dim oExpediente_Asesor_AreaGestion_TipoExpedienteBE As Expediente_Asesor_AreaGestion_TipoExpedienteBE

        If Not (dtAsesores Is Nothing) Then
            For Each FilaDt As DataRow In dtAsesores.Rows
                Dim EstadoRegistro As Integer = Convert.ToInt32(FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoRegistro.ToString()))
                If FilaDt.RowState <> DataRowState.Deleted Then 'And EstadoRegistro = ConstantesWeb.ValorConstanteMenosUno Then
                    FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoRegistro.ToString()) = ConstantesWeb.ValorConstanteUno
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE = New Expediente_Asesor_AreaGestion_TipoExpedienteBE()
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = FilaDt(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString())
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Expec_iIdExpediente = Convert.ToInt32(Me.hCodigo.Value)
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString())
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_vNombreAbogado = Types.ConvertNullString(FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_vNombreAbogado.ToString()))
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoAsesor = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoAsesor.ToString())
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoAsesor = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoAsesor.ToString())
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoExpedienteAsesor = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoExpedienteAsesor.ToString())
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoExpedienteAsesor = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoExpedienteAsesor.ToString())
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_dFechaEncargoAsesor = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString())
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoRegistro.ToString())
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoRegistro = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoRegistro.ToString())
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdUsuarioRegistra = FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdUsuarioRegistra.ToString())
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoPagoAsesor = Types.ConvertNullInt32(FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoPagoAsesor.ToString()))
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoPagoAsesor = Types.ConvertNullInt32(FilaDt.Item(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoPagoAsesor.ToString()))

                    oBEA.Add(oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
                End If
            Next
        End If

        '----------------Recogiendo datos zona litigantes
        Dim oBEB As New System.Collections.Generic.List(Of Expediente_LitiganteBE)
        Dim oExpediente_LitiganteBE As New Expediente_LitiganteBE
        Dim CodigoAreaGestion As Integer = Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value)
        Dim iTipoLitigante As Integer = Me.BuscarTipoLitigante()

        If Not (dtDemandantes Is Nothing) Then
            For Each FilaDt As DataRow In dtDemandantes.Rows
                If FilaDt.RowState <> DataRowState.Deleted Then
                    oExpediente_LitiganteBE = New Expediente_LitiganteBE()
                    oExpediente_LitiganteBE.Exlic_iIdExpediente_Litigante = FilaDt(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString())
                    oExpediente_LitiganteBE.Expec_iIdExpediente = Convert.ToInt32(Me.hCodigo.Value)
                    oExpediente_LitiganteBE.Peemc_iIdPersonaEmpresa = FilaDt(Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString())
                    oExpediente_LitiganteBE.Atelc_iIdAreaGestion_TipoExpediente_Litigante = FilaDt(Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString())
                    oExpediente_LitiganteBE.Tablc_iIdTablaCodigoEstadoRegistro = FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro.ToString())
                    oExpediente_LitiganteBE.Tablc_iIdCodigoEstadoRegistro = FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoEstadoRegistro.ToString())
                    oExpediente_LitiganteBE.Exlic_iIndTerceroResponsable = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString()))
                    oExpediente_LitiganteBE.Tablc_iIdTablaCodigoContrata = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoContrata.ToString()))
                    oExpediente_LitiganteBE.Tablc_iIdCodigoContrata = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString()))
                    oExpediente_LitiganteBE.Exlic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession

                    oBEB.Add(oExpediente_LitiganteBE)
                End If
            Next
        End If

        If Not (dtDemandados Is Nothing) Then
            For Each FilaDt As DataRow In dtDemandados.Rows
                If FilaDt.RowState <> DataRowState.Deleted Then
                    oExpediente_LitiganteBE = New Expediente_LitiganteBE()
                    oExpediente_LitiganteBE.Exlic_iIdExpediente_Litigante = FilaDt(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString())
                    oExpediente_LitiganteBE.Expec_iIdExpediente = Convert.ToInt32(Me.hCodigo.Value)
                    oExpediente_LitiganteBE.Peemc_iIdPersonaEmpresa = FilaDt(Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString())
                    oExpediente_LitiganteBE.Atelc_iIdAreaGestion_TipoExpediente_Litigante = FilaDt(Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString())
                    oExpediente_LitiganteBE.Tablc_iIdTablaCodigoEstadoRegistro = FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro.ToString())
                    oExpediente_LitiganteBE.Tablc_iIdCodigoEstadoRegistro = FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoEstadoRegistro.ToString())
                    oExpediente_LitiganteBE.Exlic_iIndTerceroResponsable = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.exlic_iIndTerceroResponsable.ToString()))
                    oExpediente_LitiganteBE.Tablc_iIdTablaCodigoContrata = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoContrata.ToString()))
                    oExpediente_LitiganteBE.Tablc_iIdCodigoContrata = Types.ConvertNullInt32(FilaDt(Enumeradores.colExpediente_Litigante.tablc_iIdCodigoContrata.ToString()))
                    oExpediente_LitiganteBE.Exlic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession

                    oBEB.Add(oExpediente_LitiganteBE)
                End If
            Next
        End If

        '-----------------Recogiendo Expediente Relacionados
        Dim ContadorFilas As Integer = 0
        If Not (dtExpedientesRelacionados Is Nothing) Then
            ContadorFilas = dtExpedientesRelacionados.Rows.Count - 1
        End If
        Dim IdExpedientesAdministrativos(ContadorFilas) As Integer
        If Not (dtExpedientesRelacionados Is Nothing) Then
            Dim Campo As String = Enumeradores.colExpediente.expec_iIdExpediente.ToString()
            Dim Indice As Integer = 0
            For Each FilaDt As DataRow In dtExpedientesRelacionados.Rows
                If FilaDt.RowState <> DataRowState.Deleted Then
                    IdExpedientesAdministrativos(Indice) = FilaDt.Item(Campo)
                    Indice += 1
                End If
            Next
        End If

        '-----------------Agregar Empresa que paga
        TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.EmpresaQueFactura)
        iTipoLitigante = Me.BuscarTipoLitigante()
        oExpediente_LitiganteBE = New Expediente_LitiganteBE()
        oExpediente_LitiganteBE.Expec_iIdExpediente = Convert.ToInt32(Me.hCodigo.Value)
        oExpediente_LitiganteBE.Peemc_iIdPersonaEmpresa = Convert.ToInt32(Me.ddlEmpresaQuePaga.SelectedItem.Value)
        oExpediente_LitiganteBE.Atelc_iIdAreaGestion_TipoExpediente_Litigante = iTipoLitigante
        oExpediente_LitiganteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.colExpediente_Litigante.tablc_iIdTablaCodigoEstadoRegistro)
        oExpediente_LitiganteBE.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
        oExpediente_LitiganteBE.Exlic_iIndTerceroResponsable = Nothing
        oExpediente_LitiganteBE.Tablc_iIdTablaCodigoContrata = Nothing
        oExpediente_LitiganteBE.Tablc_iIdCodigoContrata = Nothing
        oExpediente_LitiganteBE.Exlic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession

        oBEB.Add(oExpediente_LitiganteBE)

        '-----------------
        retorno = oBeExpediente.Modificar(oExpedienteBE, oBEA, oBEB, IdExpedientesAdministrativos)

        If (retorno > 0) Then
            NetAjax.JsLanzarExecutarScriptRecargarPagina(Me.Page, "JsTerminoTransaccion", HistorialWeb.MensajeAlerHistorialWebIrPaginaAnterior("Se registro correctamente..."), True)

            Dim Url As String = UrlDetalle + ConstantesWeb.KEYMODOPAGINA + ConstantesWeb.SignoIGUAL + ConstantesWeb.ModoPagina.Modificar.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + oExpedienteBE.Expec_iIdExpediente.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestion_TipoExpediente.Value.ToString() & _
            ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_vNumeroExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.txtNumeroExpedienteActual.Text.ToString()
            EncriptarQueryWeb.RedireccionarPaginaDES(Me.Page, Url)
        Else
            NetAjax.JsMensajeAlert(Me.Page, "No se ha podido guardar.")
        End If
    End Sub

    Private Function ValidarCamposPrincipal() As Boolean 'Implements IPaginaMantenimiento.ValidarCampos
        If (Me.txtNumeroExpedienteActual.Text).Length = 0 Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvNumeroExpedienteActual.ErrorMessage)
            Return False
        End If
        'If (Me.txtNumeroExpedienteAnterior.Text).Length = 0 Then
        '    NetAjax.JsMensajeAlert(Me.Page, Me.rfvNumeroExpedienteAnterior.ErrorMessage)
        '    Return False
        'End If
        If Me.txtFechaIngresoJuzgado.Text.ToString.Length = 0 Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvFechaIngresoJuzgado.ErrorMessage)
            Return False
        End If
        If (Me.txtFechaNotificacion.Text.ToString.Length = 0) Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvFechaNotificacion.ErrorMessage)
            Return False
        End If
        If Me.ddlEmpresaQuePaga.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvEmpresaQuePaga.ErrorMessage)
            Return False
        End If
        If Me.ddlAsunto.SelectedValue = ConstantesWeb.ValorConstanteMenosUno Then
            NetAjax.JsMensajeAlert(Me.Page, Me.rfvAsunto.ErrorMessage)
            Return False
        End If
        If gvActoProcesal.Rows.Count = 0 Then
            NetAjax.JsMensajeAlert(Me.Page, "Ingrese el Asesor")
            Return False
        End If
        Return True
    End Function

#End Region

#Region "IPaginaBase"

    

    Private Sub ConfigurarAccesoControles()
        Dim dt As DataTable = HelperWeb.ListarAccionesPorOpcionPorPerfil(Me.Page)
        HelperWeb.ValidarAccionControlPorOpcionEstablecerControl(Me.btnGuardar, HelperWeb.AccionesOpcion.GRABAR_DATOS_COMUNES, dt)
    End Sub

    Private Sub HistorialWebIrPaginaSiguiente() 'Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Private Sub LlenarCombosPrincipal() 'Implements IPaginaBase.LlenarCombos
        Me.LlenarEntidadAdministrativa()
        Me.LlenarAsunto()
        Me.LlenarEmpresaQuePaga()
        Me.LlenarTipoProceso()
        Me.LlenarRegiones()
        Me.LLenarRelevancia()
        Me.LlenarViaProcedimental()
    End Sub
    Private Sub LLenarRelevancia()
        Dim oTablaTablas As New BeTablaTablas
        Dim dt As DataTable = oTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Relevancia, -1, "")
        HelperWeb.LlenarCombo(Me.ddlRelevancia, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlRelevancia)
    End Sub

    Private Sub LlenarViaProcedimental()
        Dim agtec_iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value)
        Dim oBeAreaGestion_TipoExpediente_ViaProcedimental As New BeAreaGestion_TipoExpediente_ViaProcedimental
        Dim dt As DataTable = oBeAreaGestion_TipoExpediente_ViaProcedimental.Listar(agtec_iIdAreaGestion_TipoExpediente)
        HelperWeb.LlenarCombo(Me.ddlViaProcedimental, Enumeradores.colAreaGestion_TipoExpediente_ViaProcedimental.agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlViaProcedimental)
    End Sub

    Private Sub LlenarJScriptPrincipal() 'Implements IPaginaBase.LlenarJScript
        Me.rfvNumeroExpedienteActual.ErrorMessage = "Falta el numero de expediente actual"
        Me.rfvNumeroExpedienteActual.ToolTip = "Falta el numero de expediente actual"

        'Me.rfvNumeroExpedienteAnterior.ErrorMessage = "Falta el numero de expediente anterior"
        'Me.rfvNumeroExpedienteAnterior.ToolTip = "Falta el numero de expediente anterior"

        Me.rfvFechaIngresoJuzgado.ErrorMessage = "Falta fecha de ingreso a juzgado"
        Me.rfvFechaIngresoJuzgado.ToolTip = "Falta fecha de ingreso a juzgado"

        Me.rfvFechaNotificacion.ErrorMessage = "Falta fecha de notificacion"
        Me.rfvFechaNotificacion.ToolTip = "Falta fecha de notificacion"

        Me.rfvEmpresaQuePaga.ErrorMessage = "Falta la empresa que paga"
        Me.rfvEmpresaQuePaga.ToolTip = Me.rfvEmpresaQuePaga.ErrorMessage
        Me.rfvEmpresaQuePaga.InitialValue = ConstantesWeb.ValorConstanteMenosUno

        Me.rfvAsunto.ErrorMessage = "Falta el asunto"
        Me.rfvAsunto.ToolTip = Me.rfvAsunto.ErrorMessage
        Me.rfvAsunto.InitialValue = ConstantesWeb.ValorConstanteMenosUno

        Me.rfvEntidadAdministrativa.ErrorMessage = "Falta la entidad administrativa"
        Me.rfvEntidadAdministrativa.ToolTip = Me.rfvAsunto.ErrorMessage
        Me.rfvEntidadAdministrativa.InitialValue = ConstantesWeb.ValorConstanteMenosUno

        Me.rfvRegion.ErrorMessage = "Falta la region"
        Me.rfvRegion.ToolTip = Me.rfvRegion.ErrorMessage
        Me.rfvRegion.InitialValue = ConstantesWeb.ValorConstanteMenosUno

        Me.rfvDepartamento.ErrorMessage = "Falta el departamento"
        Me.rfvDepartamento.ToolTip = Me.rfvDepartamento.ErrorMessage
        Me.rfvDepartamento.InitialValue = ConstantesWeb.ValorConstanteMenosUno

        Me.rfvProvincia.ErrorMessage = "Falta la provincia"
        Me.rfvProvincia.ToolTip = Me.rfvProvincia.ErrorMessage
        Me.rfvProvincia.InitialValue = ConstantesWeb.ValorConstanteMenosUno

        Me.rfvDistrito.ErrorMessage = "Falta el distrito"
        Me.rfvDistrito.ToolTip = Me.rfvDistrito.ErrorMessage
        Me.rfvDistrito.InitialValue = ConstantesWeb.ValorConstanteMenosUno

        Me.rfvViaProcedimental.ErrorMessage = "Falta Via Procedimental"
        Me.rfvViaProcedimental.ToolTip = Me.rfvViaProcedimental.ErrorMessage
        Me.rfvViaProcedimental.InitialValue = ConstantesWeb.ValorConstanteMenosUno

        Me.rfvRelevancia.ErrorMessage = "Falta Relevancia"
        Me.rfvRelevancia.ToolTip = Me.rfvRelevancia.ErrorMessage
        Me.rfvRelevancia.InitialValue = ConstantesWeb.ValorConstanteMenosUno
    End Sub

    Private Sub RegistrarJScript() 'Implements IPaginaBase.RegistrarJScript
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrillaDemandante)
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrillaDemandado)
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrillaAsesores)
        HelperWeb.RefresRegistrarJS_PaginaPadreComandoBotonAjax(Me.btnActualizarGrillaExpedientesAsociados)
    End Sub

    Private Sub LlenarJScript()
        Const ConstKeyTipoLitigante As String = "TipoLitigante"
        Dim strUrl1 As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmBuscarLitigantes.aspx", Me.btnActualizarGrillaDemandante, ConstantesWeb.ModoPagina.Nuevo)
        strUrl1 += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
        strUrl1 += ConstantesWeb.SignoAMPERSON + ConstKeyTipoLitigante + ConstantesWeb.SignoIGUAL + Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante).ToString()

        Dim strUrl2 As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmBuscarLitigantes.aspx", Me.btnActualizarGrillaDemandado, ConstantesWeb.ModoPagina.Nuevo)
        strUrl2 += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value
        strUrl2 += ConstantesWeb.SignoAMPERSON + ConstKeyTipoLitigante + ConstantesWeb.SignoIGUAL + Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado).ToString()

        Dim strUrl3 As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmBuscarAsesorEncargado.aspx", Me.btnActualizarGrillaAsesores, ConstantesWeb.ModoPagina.Nuevo)
        strUrl3 += ConstantesWeb.SignoAMPERSON + Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestion_TipoExpediente.Value
        strUrl3 += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value

        Dim AreaGestion_TipoExpediente As String = Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()
        Dim strUrl4 As String = HelperWeb.RefresRetornarUrlParcial_AbrirPaginaPopup(Me.Page, "frmBuscarExpedientes.aspx", Me.btnActualizarGrillaExpedientesAsociados, ConstantesWeb.ModoPagina.Nuevo)
        strUrl4 += ConstantesWeb.SignoAMPERSON + Enumeradores.colExpediente.expec_iIdExpediente.ToString() + ConstantesWeb.SignoIGUAL + Me.hCodigo.Value.ToString()
        strUrl4 += ConstantesWeb.SignoAMPERSON + AreaGestion_TipoExpediente + ConstantesWeb.SignoIGUAL + Me.hCodigoAreaGestion_TipoExpediente.Value.ToString()

        strUrl1 = HelperWeb.AbrirVentanaWinPopup(strUrl1, ConstantesWeb.SimaxVentaPupup, 670, 380, 50, 50, False, False)
        strUrl2 = HelperWeb.AbrirVentanaWinPopup(strUrl2, ConstantesWeb.SimaxVentaPupup, 670, 380, 50, 50, False, False)
        strUrl3 = HelperWeb.AbrirVentanaWinPopup(strUrl3, ConstantesWeb.SimaxVentaPupup, 670, 220, 150, 150, False, False)
        strUrl4 = HelperWeb.AbrirVentanaWinPopup(strUrl4, ConstantesWeb.SimaxVentaPupup, 670, 380, 50, 50, False, False)

        'Enumeradores.colExpediente.expec_iIdExpediente.ToString()

        Me.btnNuevoDemandante.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl1)
        Me.btnNuevoDemandado.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl2)
        Me.btnNuevoAsesor.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl3)
        Me.btnNuevoExpedienteRelacionado.Attributes.Add(ConstantesWeb.JsEventoOnClick, strUrl4)

    End Sub

    Private Sub HistorialWebRestablecerPagina() 'Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Private Function ValidarFiltros() As Boolean 'Implements IPaginaBase.ValidarFiltros

    End Function

    Private Sub HacerControlComandoNetAjax() 'Implements IPaginaBase.HacerControlComandoNetAjax
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.ibtnCancelar)
        ''NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.menuTab)

        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.imgbDatosComunes)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.imgbActosProcesales)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.imgbIngresosEgresos)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.imgbMedidasCautelares)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.imgbExcepcionesGarantias)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.imgbHonorariosEspeciales)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.imgbSeguimiento)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.imgbPretensiones)
        'NetAjax.RegistroControlPostBackControlAsync(Me.ScriptManager1, Me.imgbProvisiones)
    End Sub

    Private Sub CargarModoModificarDemandante()
        If (Me.LlenarDatoControlesDetalleDemandante() > 0) Then
            Me.panelMantenimiento.Visible = True
        End If
    End Sub

    Private Function LlenarDatoControlesDetalleDemandante() As Integer
        Try
            Dim FilaUbicada As DataRow()
            If TipoLitiganteActivo = ConstantesWeb.ValorConstanteUno Then
                FilaUbicada = dtDemandantes.Select("exlic_iIdExpediente_Litigante = '" & Me.hCodigoDemandante.Value.ToString() & "'")
            Else
                FilaUbicada = dtDemandados.Select("exlic_iIdExpediente_Litigante = '" & Me.hCodigoDemandado.Value.ToString() & "'")
            End If
            For Each Item As DataRow In FilaUbicada
                If (Not Item.IsNull("exlic_iIndTerceroResponsable")) AndAlso (Not Item.IsNull("tablc_iIdCodigoContrata")) Then
                    Me.chkTerceroResponsable.Checked = IIf(Item("exlic_iIndTerceroResponsable") = 1, 1, 0)
                    Me.ddlEmpresaContrata.SelectedValue = Item("tablc_iIdCodigoContrata")
                End If

                Return 1
            Next
            Return 0

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Function

    Private Sub LlenarGrillaExpedientesAdministrativosRelacionados()
        Me.hGrillaIndicePaginaExpedienteRelacionado.Value = "0"
        Me.ReiniciarControlesExpedientesRelacionados()
        Me.LlenarGrillaPaginacionExpedientesRelacionados(Me.hGrillaIndicePaginaExpedienteRelacionado.Value)
    End Sub

    Private Sub ReiniciarControlesAsesores()
        'Me.VisualizarControlesAsesores(False)
        Me.hCodigoExpedienteAsesor.Value = ConstantesWeb.VACIO.ToString()
        Me.hCodigoTipoExpediente.Value = ConstantesWeb.VACIO.ToString()
        Me.btnGrabarAsesores.Enabled = False
    End Sub

    Private Sub LlenarGrillaAsesores() 'Implements IPaginaBase.LlenarGrilla
        Me.ReiniciarControlesAsesores()
        Me.LlenarGrillaAsesores(Convert.ToInt32(Me.hGrillaIndicePaginaAsesores.Value))
    End Sub

    Private Sub LlenarGrillaLitigantes()
        Me.LlenarGrillaLitigantesDemandantes() 'Ejecutantes
        Me.LlenarGrillaLitigantesDemandandos() 'Obligados
    End Sub

    Private Sub LlenarGrillaLitigantesDemandantes() 'Ejecutantes
        Me.hGrillaIndicePaginaDemandante.Value = "0"
        Me.ReiniciarControlesLitigantesDemandantes()
        Me.LlenarGrillaPaginacionLitigantes(Me.hGrillaIndicePaginaDemandante.Value, Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante))
    End Sub

    Private Sub LlenarGrillaLitigantesDemandandos() 'Obligados
        Me.hGrillaIndicePaginaDemandado.Value = "0"
        Me.ReiniciarControlesLitigantesDemandados()
        Me.LlenarGrillaPaginacionLitigantes(Me.hGrillaIndicePaginaDemandante.Value, Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado))
    End Sub

    Private Sub LlenarGrillaPaginacionExpedientesRelacionados(ByVal IndicePagina As Integer)
        Try
            Dim dt As DataTable = Me.ListarExpedientesRelacionados() 'Falta Implementar
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                Me.gvExpedientesRelacionados.DataSource = dt
                dtExpedientesRelacionados = dt
                Me.gvExpedientesRelacionados.PageIndex = IndicePagina
                IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvExpedientesRelacionados.PageSize, IndicePagina)
                'Me.lblTotalRegistrosExpedientesRelacionados.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()                
                'Me.VisualizarControlesExpedientesRelacionados(True)
                Me.gvExpedientesRelacionados.DataBind()
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarGrillaPaginacionExpedientesRelacionadosEncontrados(ByVal IndicePagina As Integer)
        Try
            Dim dt As DataTable = Me.ListarExpedientesRelacionadosEncontrados() 'Falta Implementar
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                Me.gvExpedientesAdministrativosEncontrados.DataSource = dt
                dtExpedientesRelacionadosEncontrados = dt
                Me.gvExpedientesAdministrativosEncontrados.PageIndex = IndicePagina
                IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvExpedientesAdministrativosEncontrados.PageSize, IndicePagina)
                'Me.lblTotalRegistrosExpedientesRelacionadosEncontrados.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                'Me.VisualizarControlesExpedientesRelacionadosEncontrados(True)
                Me.gvExpedientesAdministrativosEncontrados.DataSource = dt
                Me.gvExpedientesAdministrativosEncontrados.DataBind()
            Else
                Me.gvExpedientesAdministrativosEncontrados.DataSource = Nothing
                'Me.lblResultadoPersonaEmpresa.Text = GRILLAVACIA
                'Me.VisualizarControlesLitigantes(True)
                Me.gvExpedientesAdministrativosEncontrados.DataBind()
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarGrillaAsesores(ByVal IndicePagina As Integer)
        Try
            Dim dt As DataTable = Me.ListarTablasDatosAsesores
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                dtAsesores = dt
                Me.gvActoProcesal.DataSource = dt
                IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvActoProcesal.PageSize, IndicePagina)
                Me.gvActoProcesal.PageIndex = IndicePagina
                ' Me.lblTotalRegistrosAsesores.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                'Me.VisualizarControlesAsesores(False)
                Me.gvActoProcesal.DataBind()
            Else
                dtAsesores = dt
                Me.gvActoProcesal.DataSource = Nothing
                'Me.lblResultadoAsesor.Text = GRILLAVACIA
                'Me.VisualizarControlesAsesores(True)
                Me.gvActoProcesal.DataBind()
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Sub LlenarGrillaPaginacionLitigantes(ByVal IndicePagina As Integer, ByVal TipoLitigante As Integer)
        Try
            Dim dt As DataTable = Me.ListarLitigantes(TipoLitigante)
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                If TipoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante) Then
                    Me.gvDemandante.DataSource = dt
                    dtDemandantes = dt
                    Me.gvDemandante.PageIndex = IndicePagina
                    IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvDemandante.PageSize, IndicePagina)
                    'Me.lblTotalRegistrosDemandante.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                    'Me.VisualizarControlesLitigantesDemandantes(True)
                    Me.gvDemandante.DataBind()
                Else
                    Me.gvDemandado.DataSource = dt
                    dtDemandados = dt
                    Me.gvDemandado.PageIndex = IndicePagina
                    IndicePagina = HelperWeb.ValidarIndicePaginacionGrilla(dt.Rows.Count, Me.gvDemandado.PageSize, IndicePagina)
                    'Me.lblTotalRegistrosDemandado.Text = ConstantesWeb.TotalRegistrosEncontrados + dt.Rows.Count.ToString()
                    'Me.VisualizarControlesLitigantesDemandados(True)
                    Me.gvDemandado.DataBind()
                End If
            Else
                If TipoLitigante = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante) Then
                    Me.gvDemandante.DataSource = dt
                    dtDemandantes = dt
                    'Me.lblResultadoDemandante.Text = GRILLAVACIA
                    'Me.VisualizarControlesLitigantesDemandantes(False)
                    Me.gvDemandante.DataBind()
                Else
                    Me.gvDemandado.DataSource = dt
                    dtDemandados = dt
                    'Me.lblResultadoDemandado.Text = GRILLAVACIA
                    'Me.VisualizarControlesLitigantesDemandados(False)
                    Me.gvDemandado.DataBind()
                End If
            End If

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Function ListarExpedientesRelacionadosEncontrados() As DataTable
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO) 'Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value)
        Dim iIdEntidadAdministrativa As Integer = Convert.ToInt32(Me.ddlEntidadAdministrativa.SelectedValue)
        Dim sNumeroExpediente As String = Me.txtNumeroExpediente.Text
        Dim sLitiganteInvolucrado As String = Me.txtLitiganteInvolucrado.Text
        Dim iTipoLitiganteInvolucrado As Integer = Convert.ToInt32(Me.ddlTipoLitiganteInvolucrado.SelectedValue)

        Dim oBeExpediente As New BeExpediente
        Dim dtExpedienteRelacionadosEncontrados As DataTable

        dtExpedienteRelacionadosEncontrados = oBeExpediente.ListarExpedientesARelacionar(iIdAreaGestionTipoExpediente, iIdEntidadAdministrativa, sNumeroExpediente, sLitiganteInvolucrado, iTipoLitiganteInvolucrado)

        Return dtExpedienteRelacionadosEncontrados
    End Function

    Private Function ListarTablasDatosAsesores() As DataTable
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente As New BeExpediente_Asesor_AreaGestion_TipoExpediente
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Return oBeExpediente_Asesor_AreaGestion_TipoExpediente.Listar(-1, -1, iIdExpediente)
    End Function

    Private Function ListarExpedientesRelacionados() As DataTable
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value)

        Dim oBeExpediente As New BeExpediente
        Dim dtExpedienteRelacionados As DataTable = oBeExpediente.ListarExpedientesRelacionados(iIdExpediente)

        Return dtExpedienteRelacionados
    End Function

    Private Function ListarLitigantes(ByVal TipoLitigante As String) As DataTable
        Dim iIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value)

        Dim oBeExpediente_Litigante As New BeExpediente_Litigante
        Dim dtLitigantes As DataTable = oBeExpediente_Litigante.Listar(iIdExpediente, iIdAreaGestionTipoExpediente, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Litigante, TipoLitigante)

        Return dtLitigantes
    End Function

    Private Sub LlenarGrillaPaginacionPersonaEmpresa(ByVal IndicePagina As Integer)

        Try
            Dim dt As DataTable = Me.ListarPersonaEmpresa
            If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
                Me.gvEmpleadoGrupoTelefonica.DataSource = dt
                dtPersonaEmpresa = dt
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
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Private Function ListarPersonaEmpresa() As DataTable
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Return oBePersonaEmpresa.Listar(Me.ddlTipoPersona.SelectedValue, Me.txtApellidosNombresEmpleadoGrupoTelefonica.Text, Me.txtCIPEmpleadoGrupoTelefonica.Text, Me.txtNumeroDocumento.Text)
    End Function

    Private Function BuscarTipoLitigante() As Integer
        Dim iIdAreaGestion As Integer = Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value)
        Dim oBeAreaGestion_TipoExpediente_Litigante As New BeAreaGestion_TipoExpediente_Litigante
        Dim dtLitigante As DataTable = oBeAreaGestion_TipoExpediente_Litigante.Listar(iIdAreaGestion)
        Dim dataFilter As DataView = dtLitigante.DefaultView
        Dim FiltroLitigante As String
        FiltroLitigante = Enumeradores.colAreaGestion_TipoExpediente_Litigante.tablc_iIdTablaCodigoLitigante.ToString + ConstantesWeb.SignoIGUAL + Convert.ToString(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Litigante)
        FiltroLitigante = FiltroLitigante + " and "
        FiltroLitigante = FiltroLitigante + Enumeradores.colAreaGestion_TipoExpediente_Litigante.tablc_iIdCodigoLitigante.ToString() + ConstantesWeb.SignoIGUAL + TipoLitiganteActivo.ToString()
        dataFilter.RowFilter = FiltroLitigante

        If dataFilter.Count > 0 Then
            Return dataFilter.Item(0)(Enumeradores.colAreaGestion_TipoExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString())
        Else
            Return 0
        End If

    End Function

    Private Function LlenarDatoControlesDetalleAsesores() As Integer
        Try
            Dim oExpediente_Asesor_AreaGestion_TipoExpedienteBE As Expediente_Asesor_AreaGestion_TipoExpedienteBE
            Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente As New BeExpediente_Asesor_AreaGestion_TipoExpediente
            Dim iIdExpediente_Asesor_AreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.hCodigoExpedienteAsesor.Value)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE = oBeExpediente_Asesor_AreaGestion_TipoExpediente.Detalle(iIdExpediente_Asesor_AreaGestion_TipoExpediente, -1, -1)
            If Not (oExpediente_Asesor_AreaGestion_TipoExpedienteBE Is Nothing) Then
                'Me.ddlTipoAsesor.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoAsesor
                'Me.ddlFormaPagoAsesor.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoPagoAsesor
                Me.ddlAsesor.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente
                Me.ddlEstadoAsesor.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoExpedienteAsesor
                Me.txtAbogado.Text = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_vNombreAbogado
                Me.calFechaEncargo.SelectedDate = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_dFechaEncargoAsesor
                Return 1
            End If
            Return 0
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Function

    Private Sub CargarSeccionFormularioDetalleAsesor()
        Me.LimpiarControlesDetalleAsesor()
        Me.LlenarCombosAsesor()
        Me.CargarModoPaginaPrincipal()
    End Sub

    Private Sub LlenarCombosAsesor()
        Me.LlenarComboAsesores()
        Me.LLenarComboTipoAsesor()
        Me.LLenarComboEstadoAsesor()
    End Sub

#End Region

#Region "Métodos Privados"

    Private Sub LimpiarBuscarTipoPersona()
        'HelperWeb.SeleccionarItemComboWeb(Me.ddlTipoPersona, ConstantesWeb.ValorConstanteMenosUno)
        Me.ddlTipoPersona.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.txtNumeroDocumento.Text = ""
        Me.txtApellidosNombresEmpleadoGrupoTelefonica.Text = ""
        Me.txtCIPEmpleadoGrupoTelefonica.Text = ""
    End Sub

    Private Sub LimpiarControlesDetalleAsesor()
        HelperWeb.SeleccionarItemComboWeb(Me.ddlAsesor, ConstantesWeb.ValorConstanteMenosUno)
        HelperWeb.SeleccionarItemComboWeb(Me.ddlEstadoAsesor, ConstantesWeb.ValorConstanteMenosUno)
        Me.txtAbogado.Text = ""
    End Sub

    Private Function ValidarCamposAsesores() As Boolean
        'Me.lblFaltaTipoAsesor.Visible = ConstantesWeb.VALORFALSO
        Me.lblFaltaAsesor.Visible = ConstantesWeb.VALORFALSO
        Me.lblFaltaEstadoAsesor.Visible = ConstantesWeb.VALORFALSO
        Me.lblFaltaFechaEncargo.Visible = ConstantesWeb.VALORFALSO

        'If Me.ddlTipoAsesor.SelectedItem.Value = ConstantesWeb.ValorConstanteMenosUno Then
        '    Me.lblFaltaTipoAsesor.Visible = ConstantesWeb.VALORVERDADERO
        '    NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneTipoAsesor, ConstantesWeb.MensajeNombre.ToString())
        '    Return ConstantesWeb.VALORFALSO
        'End If

        If Me.ddlAsesor.SelectedItem.Value = ConstantesWeb.ValorConstanteMenosUno Then
            Me.lblFaltaAsesor.Visible = ConstantesWeb.VALORVERDADERO
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneAsesor, ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If Me.ddlEstadoAsesor.SelectedItem.Value = ConstantesWeb.ValorConstanteMenosUno Then
            Me.lblFaltaEstadoAsesor.Visible = ConstantesWeb.VALORVERDADERO
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneEstadoAsesor, ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        If Me.calFechaEncargo.Text = ConstantesWeb.VACIO Then
            Me.lblFaltaFechaEncargo.Visible = ConstantesWeb.VALORVERDADERO
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneFechaEncargo, ConstantesWeb.MensajeNombre.ToString())
            Return False
        End If

        Return True
    End Function

    Private Sub EliminarAsesor() 'Implements IPaginaMantenimiento.Eliminar
        Dim FilaUbicada As DataRow() = dtAsesores.Select(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString() & "='" & Me.hCodigoExpedienteAsesor.Value.ToString() & "'")
        FilaUbicada(0).Delete()
        Me.gvActoProcesal.DataSource = dtAsesores
        Me.gvActoProcesal.DataBind()

        If dtAsesores.Rows.Count = 0 Then
            Me.btnNuevoAsesor.Enabled = True
            Me.ddlAsesor.Enabled = True
            Me.ddlEstadoAsesor.Enabled = True
        End If
    End Sub

    Private Sub SetearCombosAsesoresParaNuevo() 'Implements IPaginaBase.HistorialWebIrPaginaSiguiente
        Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
        ModoPaginaProceso = ModoPagina
        Select Case ModoPagina
            Case ConstantesWeb.ModoPagina.Nuevo.ToString(), ConstantesWeb.ModoPagina.Modificar.ToString()
                HelperWeb.SeleccionarItemComboWeb(Me.ddlEstadoAsesor, Convert.ToInt32(Enumeradores.TablaEstadoAsesor.AsesorActivo))
                Me.ddlEstadoAsesor.Enabled = False
        End Select
    End Sub

    Private Sub CargarModoModificarAsesores()
        If (Me.LlenarDatoControlesDetalleAsesores() > 0) Then
            Me.pnlGrilla.Visible = False
            Me.pnlDetalle.Visible = True
        End If
    End Sub

    Private Sub CargarModoNuevoAsesores()
        Me.ddlAsesor.Enabled = True
        Me.ddlFormaPagoAsesor.Enabled = True
        If ModoPaginaProcesoAsesor = ConstantesWeb.ModoPagina.Nuevo.ToString() Then Me.SetearCombosAsesoresParaNuevo()
        Me.pnlGrilla.Visible = False
        Me.pnlDetalle.Visible = True
    End Sub

    Private Sub CargarModoPaginaAsesores()
        Dim strModoPagina As String = ModoPaginaProcesoAsesor
        Select Case strModoPagina
            Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                Me.CargarModoNuevoAsesores()
            Case ConstantesWeb.ModoPagina.Modificar.ToString()
                Me.CargarModoModificarAsesores()
        End Select
    End Sub

    Private Sub LLenarComboTipoAsesor()
        'Dim dtTipoAsesor As DataTable
        'Dim oBeTablaTablas As New BeTablaTablas
        'dtTipoAsesor = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Expediente_Tipo_Asesor, -1, "")
        'Me.ddlAsesor.DataSource = dtTipoAsesor
        'HelperWeb.LlenarCombo(Me.ddlTipoAsesor, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtTipoAsesor)
        'HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoAsesor)
    End Sub

    Private Sub LlenarComboFormaPagoAsesores()
        Dim dtAsesor As DataTable
        Dim oBeTablaTablas As New BeTablaTablas
        dtAsesor = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Pago_Asesor, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.VACIO)
        HelperWeb.LlenarCombo(Me.ddlFormaPagoAsesor, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtAsesor)
    End Sub

    Private Sub LlenarComboAsesores()
        Dim dtAsesor As DataTable
        Dim oBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        dtAsesor = oBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, Me.hCodigoAreaGestion_TipoExpediente.Value, ConstantesWeb.ValorConstanteMenosUno)
        Me.ddlAsesor.DataSource = dtAsesor

        HelperWeb.LlenarCombo(Me.ddlAsesor, Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString(), Enumeradores.colAsesor.asesc_vNombreAsesor.ToString(), dtAsesor)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAsesor)
    End Sub

    Private Sub LLenarComboEstadoAsesor()
        Dim dtEstadoAsesor As DataTable
        Dim oBeTablaTablas As New BeTablaTablas
        dtEstadoAsesor = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Expediente_Estado_Asesor, -1, "")
        Me.ddlEstadoAsesor.DataSource = dtEstadoAsesor
        HelperWeb.LlenarCombo(Me.ddlEstadoAsesor, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtEstadoAsesor)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEstadoAsesor)
    End Sub

    Private Sub LlenarJScriptAsesores() 'Implements IPaginaBase.LlenarJScript

    End Sub

    Private Sub LlenarCombosAsesores() 'Implements IPaginaBase.LlenarCombos
        Me.LlenarComboFormaPagoAsesores()
        Me.LlenarComboAsesores()
        Me.LLenarComboTipoAsesor()
        Me.LLenarComboEstadoAsesor()
    End Sub

    Private Sub LlenarDatosAsesores() 'Implements IPaginaBase.LlenarDatos
        If Me.hGrillaIndicePaginaAsesores.Value.Length = 0 Then
            Me.hGrillaIndicePaginaAsesores.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
        If Me.hCodigoExpedienteAsesor.Value.Length = 0 Then
            Me.hCodigoExpedienteAsesor.Value = ConstantesWeb.ValorConstanteCero.ToString()
        End If
    End Sub

    Private Sub LimpiarControlesDetalleAsesores()
        HelperWeb.SeleccionarItemComboWeb(Me.ddlAsesor, ConstantesWeb.ValorSeleccionar)
        Me.txtAbogado.Text = ""
    End Sub

    Private Sub CargarSeccionFormularioDetalleAsesores()
        Me.LimpiarControlesDetalleAsesores()
        Me.LlenarCombosAsesores()
        Me.CargarModoPaginaAsesores()
    End Sub

    Private Sub VisualizarControlesLitigantesDemandados(ByVal blnEsVisible As Boolean)
        Me.lblResultadoDemandado.Visible = Not blnEsVisible
        Me.lblTotalRegistrosDemandado.Visible = blnEsVisible
    End Sub

    Private Sub ReiniciarControlesLitigantesDemandados()
        Me.VisualizarControlesLitigantesDemandados(False)
    End Sub

    Private Sub VisualizarControlesExpedientesRelacionados(ByVal blnEsVisible As Boolean)
        Me.lblResultadoExpedientesRelacionados.Visible = Not blnEsVisible
        Me.lblTotalRegistrosExpedientesRelacionados.Visible = blnEsVisible
    End Sub

    Private Sub VisualizarControlesLitigantesDemandantes(ByVal blnEsVisible As Boolean)
        Me.lblResultadoDemandante.Visible = Not blnEsVisible
        Me.lblTotalRegistrosDemandante.Visible = blnEsVisible
    End Sub

    Private Sub ReiniciarControlesLitigantesDemandantes()
        Me.VisualizarControlesLitigantesDemandantes(False)
    End Sub

    Private Sub ReiniciarControlesExpedientesRelacionados()
        Me.VisualizarControlesExpedientesRelacionados(False)
    End Sub

    Private Sub LlenarEntidadAdministrativa()
        Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value)
        Dim oBeEntidadDependencia_AreaGestion_TipoExpediente As New BeEntidadDependencia_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeEntidadDependencia_AreaGestion_TipoExpediente.Listar(-1, IdAreaGestion_TipoExpediente, -1)
        Dim CampoValor As String = Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString()
        Dim CampoMostrar As String = Enumeradores.colEntidadDependencia.entic_vNombreEntidadDependencia.ToString()

        HelperWeb.LlenarCombo(Me.ddlEntidadAdministrativaPrincipal, CampoValor, CampoMostrar, dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEntidadAdministrativaPrincipal)

        HelperWeb.LlenarCombo(Me.ddlEntidadAdministrativa, CampoValor, CampoMostrar, dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEntidadAdministrativa)
    End Sub

    Private Sub LlenarAsunto()
        Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.hCodigoAreaGestion_TipoExpediente.Value)
        Dim oBeAsunto_AreaGestion_TipoExpediente As New BeAsunto_AreaGestion_TipoExpediente
        Dim dt As DataTable = oBeAsunto_AreaGestion_TipoExpediente.Listar(IdAreaGestion_TipoExpediente)
        HelperWeb.LlenarCombo(Me.ddlAsunto, Enumeradores.colAsunto_AreaGestion_TipoExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlAsunto)
    End Sub

    Private Sub LlenarEmpresaQuePaga()
        Dim oBePersonaEmpresa As New BePersonaEmpresa
        Dim dt As DataTable = oBePersonaEmpresa.ListarTipoPersona(Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Empresa), Convert.ToInt32(Enumeradores.Tipo_Persona_Empresa.EmpresaDelGrupo))
        HelperWeb.LlenarCombo(Me.ddlEmpresaQuePaga, Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString(), Enumeradores.colPersonaEmpresa.peemc_vNombrePersonaEmpresa.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEmpresaQuePaga)
    End Sub

    Private Sub LlenarTipoProceso()
        'Dim dt As New DataTable
        'Dim oBeAreaGestion_TipoExpediente As New BeAreaGestion_TipoExpediente
        'Dim vTipoExpediente As New StringBuilder()

        'vTipoExpediente.Append(Enumeradores.TipoExpediente.EXPEDIENTE_DANOS_PLANTA_EXTRAJUDICIAL)
        'vTipoExpediente.Append(ConstantesWeb.SignoCOMA)
        'vTipoExpediente.Append(Enumeradores.TipoExpediente.EXPEDIENTE_DANOS_PLANTA_JUDICIAL)

        'dt = oBeAreaGestion_TipoExpediente.Listar(Enumeradores.AreaGestion.AREA_CIVIL, vTipoExpediente.ToString())
        'HelperWeb.LlenarCombo(Me.ddlTipoProceso, Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dt)
        'HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoProceso)
    End Sub

    Private Sub CargarEmpresaQuePaga()
        Dim dtEmpresaQuePaga As DataTable = Me.ListarLitigantes(Convert.ToInt32(Enumeradores.TablaTipoLitigante.EmpresaQueFactura))
        If Not (dtEmpresaQuePaga Is Nothing) Then
            Me.ddlEmpresaQuePaga.SelectedValue = dtEmpresaQuePaga.Rows(0).Item(Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString())
            'HelperWeb.LlenarCombo(Me.ddlEmpresaQuePaga, Enumeradores.colExpediente_Litigante.peemc_iIdPersonaEmpresa.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtEmpresaQuePaga)
        End If
    End Sub

    Private Sub LlenarCombosLitigantes()
        Me.LlenarComboTipoPersona()
        Me.LlenarComboEmpresaContrata()
    End Sub

    Private Sub LlenarCombosExpedientesAdministrativosRelacionados()
        Me.LlenarComboEntidadAdministrativa()
        Me.LlenarComboTipoLitigante()
    End Sub

    Private Sub CargarPrincipal(ByVal IdExpediente As Integer, ByVal iIdAreaGestion_TipoExpediente As Integer)
        Me.hCodigo.Value = Convert.ToString(IdExpediente.ToString())
        Me.hCodigoAreaGestion_TipoExpediente.Value = Convert.ToString(iIdAreaGestion_TipoExpediente.ToString())
        Me.LlenarJScriptPrincipal()
        Me.LlenarCombosPrincipal()
        Me.CargarModoPaginaPrincipal()
    End Sub

    Private Sub CargaUbigeo()
        HelperWeb.LlenarRegiones(Me.ddlRegion)
        HelperWeb.LlenarDepartamento(Me.ddlDepartamento, Me.ddlRegion.SelectedItem.Value)
        HelperWeb.LlenarProvincia(Me.ddlProvincia, Me.ddlDepartamento.SelectedItem.Value)
        HelperWeb.LlenarDistritos(Me.ddlDistrito, Me.ddlDepartamento.SelectedItem.Value, Me.ddlProvincia.SelectedItem.Value)
    End Sub

    Private Sub CargarAsesores()
        Me.LlenarJScriptAsesores()
        Me.LlenarCombosAsesores()
        Me.LlenarDatosAsesores()
        Me.LlenarGrillaAsesores(Me.hGrillaIndicePaginaAsesores.Value)
    End Sub

    Private Sub CargarEjecutores()

    End Sub

    Private Sub CargarLitigantes()
        Me.LlenarCombosLitigantes()
        Me.LlenarGrillaLitigantes()
        Me.CargarEmpresaQuePaga()
    End Sub

    Private Sub CargarExpedientesAdministrativosRelacionados()
        Me.LlenarCombosExpedientesAdministrativosRelacionados()
        Me.LlenarGrillaExpedientesAdministrativosRelacionados()
    End Sub

    Private Sub LlenarComboTipoPersona()
        Dim dtAsesor As DataTable
        Dim oBeTablaTablas As New BeTablaTablas
        dtAsesor = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Empresa, -1, "")
        Me.ddlTipoPersona.DataSource = dtAsesor
        HelperWeb.LlenarCombo(Me.ddlTipoPersona, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtAsesor)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoPersona)
    End Sub

    Private Sub LlenarComboTipoLitigante()
        Dim dtTipoLitigante As DataTable
        Dim oBeAreaGestion_TipoExpediente_Litigante As New BeAreaGestion_TipoExpediente_Litigante
        'dtTipoLitigante = oBeAreaGestion_TipoExpediente_Litigante.Listar(Me.hCodigoAreaGestion_TipoExpediente.Value)
        dtTipoLitigante = oBeAreaGestion_TipoExpediente_Litigante.Listar(Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO))
        HelperWeb.LlenarCombo(Me.ddlTipoLitiganteInvolucrado, Enumeradores.colAreaGestion_TipoExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtTipoLitigante)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlTipoLitiganteInvolucrado)
    End Sub

    Private Sub LlenarComboEntidadAdministrativa()
        Dim dtEntidadAdministrativa As DataTable
        Dim oBeEntidadDependencia_AreaGestion_TipoExpediente As New BeEntidadDependencia_AreaGestion_TipoExpediente
        dtEntidadAdministrativa = oBeEntidadDependencia_AreaGestion_TipoExpediente.Listar(-1, Convert.ToInt32(Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO), -1)
        HelperWeb.LlenarCombo(Me.ddlEntidadAdministrativa, Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString(), Enumeradores.colEntidadDependencia.entic_vNombreEntidadDependencia.ToString(), dtEntidadAdministrativa)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEntidadAdministrativa)
    End Sub

    Private Sub LlenarRegiones()
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarRegiones()
        HelperWeb.LlenarCombo(Me.ddlRegion, Enumeradores.colRegion.regic_vIdRegion.ToString(), Enumeradores.colRegion.regic_vNombre_Region.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlRegion)
    End Sub

    Private Sub LlenarDepartamento(ByVal pdIdRegion As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarDepartamentos(pdIdRegion)
        HelperWeb.LlenarCombo(Me.ddlDepartamento, Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString(), Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDepartamento)
    End Sub

    Private Sub LlenarProvincia(ByVal pdIdDepartamento As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarProvincias(pdIdDepartamento)
        HelperWeb.LlenarCombo(Me.ddlProvincia, Enumeradores.colProvincias.vproc_vIdProvincia.ToString(), Enumeradores.colProvincias.vproc_vNombre.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlProvincia)
    End Sub

    Private Sub LlenarDistritos(ByVal pdIdDepartamento As String, ByVal pdIdProvincia As String)
        Dim oUbigeo As New BeUbigeo
        Dim dt As DataTable = oUbigeo.ListarDistritos(pdIdDepartamento, pdIdProvincia)
        HelperWeb.LlenarCombo(Me.ddlDistrito, Enumeradores.colDistritos.vdisc_vIdDistrito.ToString(), Enumeradores.colDistritos.vdisc_vNombre.ToString(), dt)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlDistrito)
    End Sub

    Private Sub LlenarComboEmpresaContrata()
        Dim dtAsesor As DataTable
        Dim oBeTablaTablas As New BeTablaTablas
        dtAsesor = oBeTablaTablas.ListarTablaTablas(Enumeradores.Cabecera_Tabla_Tablas.Empresa_Contrata, -1, "")
        Me.ddlEmpresaContrata.DataSource = dtAsesor
        HelperWeb.LlenarCombo(Me.ddlEmpresaContrata, Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString(), Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString(), dtAsesor)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlEmpresaContrata)
    End Sub

    Private Sub LlenarGrillaExpedientesRelacionadosEncontrados()
        Me.ReiniciarControlesExpedientesRelacionadosEncontrados()
        Me.LlenarGrillaPaginacionExpedientesRelacionadosEncontrados(Convert.ToInt32(Me.hGrillaIndicePaginaExpedienteRelacionadoEncontrado.Value))
    End Sub

    Private Sub LlenarGrillaPersonaEmpresa()
        Me.ReiniciarControlesLitigantes()
        Me.LlenarGrillaPaginacionPersonaEmpresa(Convert.ToInt32(Me.hGrillaIndicePaginaPersonaEmpresa.Value))
    End Sub

    Private Sub LlenarGrillaExpedientesRelacionados()
        Me.ReiniciarControlesExpedientesRelacionados()
        Me.LlenarGrillaPaginacionExpedientesRelacionados(Convert.ToInt32(Me.hGrillaIndicePaginaExpedienteRelacionadoEncontrado.Value))
    End Sub

    Private Sub ReiniciarControlesLitigantes()
        Me.VisualizarControlesLitigantes(False)
    End Sub

    Private Sub ReiniciarControlesExpedientesRelacionadosEncontrados()
        Me.VisualizarControlesExpedientesRelacionadosEncontrados(False)
    End Sub

    Private Sub VisualizarControlesLitigantes(ByVal blnEsVisible As Boolean)
        Me.lblResultadoPersonaEmpresa.Visible = Not blnEsVisible
        Me.lblTotalRegistrosPersonaEmpresa.Visible = blnEsVisible
    End Sub

    Private Sub VisualizarControlesExpedientesRelacionadosEncontrados(ByVal blnEsVisible As Boolean)
        Me.lblResultadoExpedientesRelacionadosEncontrados.Visible = Not blnEsVisible
        Me.lblTotalRegistrosExpedientesRelacionadosEncontrados.Visible = blnEsVisible
    End Sub

    Private Sub CargarModoModificarAsesor()
        If (Me.LlenarDatoControlesDetalleAsesor() > 0) Then
            Me.ddlAsesor.Enabled = False
            Me.ddlEstadoAsesor.Enabled = False
            Me.pnlDetalle.Visible = True
        End If
    End Sub

    Private Function LlenarDatoControlesDetalleAsesor() As Integer
        Try
            Dim FilaUbicada As DataRow() = dtAsesores.Select("eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente='" & Me.hCodigoExpedienteAsesor.Value.ToString() & "'")
            For Each Item As DataRow In FilaUbicada
                'Me.ddlTipoAsesor.SelectedValue = Item("tablc_iIdCodigoTipoAsesor")                
                If Not Convert.IsDBNull(Item("tablc_iIdCodigoTipoPagoAsesor")) Then
                    'HelperWeb.SeleccionarItemComboWeb(Me.ddlFormaPagoAsesor, Item("tablc_iIdCodigoTipoPagoAsesor").ToString())
                    Me.ddlFormaPagoAsesor.SelectedValue = Item("tablc_iIdCodigoTipoPagoAsesor").ToString()
                End If
                Me.ddlAsesor.SelectedValue = Item("aagtc_iIdAsesor_AreaGestion_TipoExpediente")
                Me.ddlEstadoAsesor.SelectedValue = Item("tablc_iIdCodigoEstadoExpedienteAsesor")
                If Not Me.ddlEstadoAsesor.Enabled Then Me.ddlEstadoAsesor.Enabled = True
                Me.txtAbogado.Text = Item("eaatc_vNombreAbogado")
                Me.calFechaEncargo.SelectedDate = Item("eaatc_dFechaEncargoAsesor")

                Return 1
            Next
            Return 0

        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Function

#End Region

#Region "Métodos públicos"

    Public Sub CargarFormulario(ByVal IdExpediente As Integer, ByVal IdAreaGestion_TipoExpediente As Integer)
        Try
            Me.HacerControlComandoNetAjax()
            Me.ConfigurarAccesoControles()
            Me.CargarPrincipal(IdExpediente, IdAreaGestion_TipoExpediente)
            Me.LlenarJScript()
            Me.CargaUbigeo()
            Me.CargarAsesores()
            Me.CargarLitigantes()
            Me.CargarExpedientesAdministrativosRelacionados()
            HelperWeb.ReiniciarSession()
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

#End Region

#Region "Eventos de Formulario"

    Private Sub LlenarControlesFormulario()
        Dim IdExpediente As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
        Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.Page.Request.Params(Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()))

        '----Llenar Datos Principales
        Dim oBeExpediente As New BeExpediente
        Dim oExpedienteBE As New ExpedienteBE
        oExpedienteBE = oBeExpediente.Detalle(IdExpediente)

        Me.ddlAsunto.SelectedValue = oExpedienteBE.Aatec_iIdAsunto_AreaGestion_TipoExpediente
        Me.ddlEntidadAdministrativaPrincipal.SelectedValue = oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente
        Me.ddlRegion.SelectedValue = oExpedienteBE.Regic_vIdRegion

        Me.LlenarDepartamento(oExpedienteBE.Regic_vIdRegion)
        Me.ddlDepartamento.SelectedValue = oExpedienteBE.Ubigc_vIdDepartamento

        Me.LlenarProvincia(oExpedienteBE.Ubigc_vIdDepartamento)        
        Me.ddlProvincia.SelectedValue = oExpedienteBE.Ubigc_vIdProvincia

        Me.LlenarDistritos(oExpedienteBE.Ubigc_vIdDepartamento, oExpedienteBE.Ubigc_vIdProvincia)
        Me.ddlDistrito.SelectedValue = oExpedienteBE.Ubigc_vIdDistrito

        Me.txtNumeroExpedienteAnterior.Text = oExpedienteBE.Expec_vNumeroExpediente_Anterior
        Me.txtNumeroExpedienteActual.Text = oExpedienteBE.Expec_vNumeroExpediente
        Me.lblCodigoSilmax.Text = oExpedienteBE.Expec_vIdCodigoSilmax
        Me.txtFechaNotificacion.SelectedValue = oExpedienteBE.Expec_dFechaNotificacion
        Me.txtFechaIngresoJuzgado.SelectedValue = oExpedienteBE.Expec_dFechaIngreso
        Me.txtEjecutorCoactivo.Text = oExpedienteBE.Expec_vEjecutorCoactivo
        Me.txtTitularCobranza.Text = oExpedienteBE.Expec_vTitularCobranza
        Me.txtAuxiliarCoactivo.Text = oExpedienteBE.Expec_vAuxiliarCoactivo
        Me.txtEntidadDelegada.Text = oExpedienteBE.Expec_vEntidadDelegada
        Me.txtMontoPretension.Text = oExpedienteBE.Eatpc_nMontoPretensionMoneda

        Me.txtEjecutorCoactivo.Text = oExpedienteBE.Expec_vEjecutorCoactivo
        Me.txtTitularCobranza.Text = oExpedienteBE.Expec_vTitularCobranza
        Me.txtAuxiliarCoactivo.Text = oExpedienteBE.Expec_vAuxiliarCoactivo
        Me.txtEntidadDelegada.Text = oExpedienteBE.Expec_vEntidadDelegada
        If oExpedienteBE.Tablc_iIdCodigoRelevancia.HasValue Then
            Me.ddlRelevancia.SelectedValue = oExpedienteBE.Tablc_iIdCodigoRelevancia
        Else
            Me.ddlRelevancia.SelectedIndex = 0
        End If
        If oExpedienteBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental.HasValue Then
            Me.ddlViaProcedimental.SelectedValue = oExpedienteBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental
        Else
            Me.ddlViaProcedimental.SelectedIndex = 0
        End If
    End Sub

    Protected Sub btnGrabarEmpleadoGrupoTelefonica_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim strModoPagina As String = ModoPaginaProcesoLitigantes
            Select Case strModoPagina
                Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                    If Me.hCodigoPersonaEmpresa.Value.Length > 0 Then
                        Me.AgregarPersonaEmpleado()
                        Me.panelMantenimiento.Visible = False
                    End If
                Case ConstantesWeb.ModoPagina.Modificar.ToString()
                    Me.ModificarPersonaEmpleado()
                    Me.panelMantenimiento.Visible = False
            End Select
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvEmpleadoGrupoTelefonica_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs)
        Try
            Me.hGrillaIndicePaginaPersonaEmpresa.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaPersonaEmpresa()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvEmpleadoGrupoTelefonica_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)

            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvEmpleadoGrupoTelefonica, e)

            Dim IdPersonaEmpresa As Integer = Convert.ToInt32(dr(Enumeradores.colPersonaEmpresa.peemc_iIdPersonaEmpresa.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoPersonaEmpresa.ClientID, IdPersonaEmpresa.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub btnCancelarEmpleadoGrupoTelefonica_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.panelMantenimiento.Visible = False
        Me.gvEmpleadoGrupoTelefonica.DataSource = Nothing
    End Sub

    Protected Sub btnNuevoDemandante_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        'Try
        '    ModoPaginaProcesoLitigantes = ConstantesWeb.ModoPagina.Nuevo.ToString
        '    TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante)
        '    Me.hGrillaIndicePaginaPersonaEmpresa.Value = 0
        '    Me.lblTituloBuscaPersona.Text = "Buscar Persona / Empresa - " & Me.lblDemandante.Text
        '    Me.LimpiarBuscarTipoPersona()
        '    Me.panelMantenimiento.Visible = True
        '    Me.LlenarGrillaPersonaEmpresa()
        'Catch ex As Exception
        '    NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        'End Try
    End Sub

    Protected Sub btnBuscarEmpleadoGrupoTelefonica_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Me.hGrillaIndicePaginaPersonaEmpresa.Value = "0"
            Me.LlenarGrillaPersonaEmpresa()
            Me.LimpiarBuscarTipoPersona()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvDemandante_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs)
        Try
            Me.hGrillaIndicePaginaDemandante.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaLitigantesDemandantes()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvDemandante_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvDemandante, e)

            Dim exlic_iIdExpediente_Litigante As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoDemandante.ClientID, exlic_iIdExpediente_Litigante.ToString())

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub btnModificarDemandante_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If Me.hCodigoDemandante.Value.Length > 0 Then
            TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante)
            ModoPaginaProcesoLitigantes = ConstantesWeb.ModoPagina.Modificar.ToString
            Me.lblTituloBuscaPersona.Text = "Buscar Persona / Empresa - " & Me.lblDemandante.Text
            Me.CargarModoModificarDemandante()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub btnEliminarDemandante_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        'Ejecutantes
        If Me.hCodigoDemandante.Value.Length > 0 Then
            TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante)
            Me.EliminarDemandante()
            Me.hCodigoDemandante.Value = ""
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub btnNuevoDemandado_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        'Obligados
        'Try
        '    ModoPaginaProcesoLitigantes = ConstantesWeb.ModoPagina.Nuevo.ToString
        '    TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado)
        '    Me.hGrillaIndicePaginaPersonaEmpresa.Value = 0
        '    Me.lblTituloBuscaPersona.Text = "Buscar Persona / Empresa - " & Me.lblDemandado.Text
        '    Me.LimpiarBuscarTipoPersona()
        '    Me.panelMantenimiento.Visible = True
        '    Me.LlenarGrillaPersonaEmpresa()
        'Catch ex As Exception
        '    NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        'End Try
    End Sub

    Protected Sub btnModificarDemandado_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If Me.hCodigoDemandado.Value.Length > 0 Then
            TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado)
            ModoPaginaProcesoLitigantes = ConstantesWeb.ModoPagina.Modificar.ToString
            Me.lblTituloBuscaPersona.Text = "Buscar Persona / Empresa - " & Me.lblDemandado.Text
            Me.CargarModoModificarDemandante()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub btnEliminarDemandado_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If Me.hCodigoDemandado.Value.Length > 0 Then
            TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado)
            Me.EliminarDemandante()
            Me.hCodigoDemandado.Value = ""
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub gvDemandado_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs)
        Try
            Me.hGrillaIndicePaginaDemandado.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaLitigantesDemandandos()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvDemandado_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)
            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvDemandado, e)
            'Dim atelc_iIdAreaGestion_TipoExpediente_Litigante As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_Litigante.atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString()))
            Dim exlic_iIdExpediente_Litigante As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_Litigante.exlic_iIdExpediente_Litigante.ToString()))
            'Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoTipoExpediente.ClientID, atelc_iIdAreaGestion_TipoExpediente_Litigante.ToString())
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoDemandado.ClientID, exlic_iIdExpediente_Litigante.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub btnCancelar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
        HistorialWeb.HistorialWebIrPaginaAnterior(Me.Page)
    End Sub

    Protected Sub btnGuardar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGuardar.Click
        Try
            If Me.ValidarCamposPrincipal() Then
                Dim strModoPagina As String = ModoPaginaProceso
                Select Case ModoPaginaProceso
                    Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                        Me.AgregarPrincipal()
                    Case ConstantesWeb.ModoPagina.Modificar.ToString()
                        Me.ModificarPrincipal()
                End Select
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub btnNuevoExpedienteRelacionado_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        'Try
        '    ModoPaginaProcesoExpedientesRelacionados = ConstantesWeb.ModoPagina.Nuevo.ToString
        '    Me.hGrillaIndicePaginaExpedienteRelacionadoEncontrado.Value = 0
        '    Me.panelMantenimientoExpedientesRelacionados.Visible = True
        '    Me.LlenarGrillaExpedientesRelacionadosEncontrados()
        'Catch ex As Exception
        '    NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        'End Try
    End Sub

    Protected Sub btnBuscarExpedientesRelacionados_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Me.hGrillaIndicePaginaExpedienteRelacionadoEncontrado.Value = "0"
            Me.LlenarGrillaExpedientesRelacionadosEncontrados()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub btnCancelarExpedienteRelacionado_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.panelMantenimientoExpedientesRelacionados.Visible = False
    End Sub

    Protected Sub gvExpedientesAdministrativosEncontrados_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs)
        Try
            Me.hGrillaIndicePaginaExpedienteRelacionadoEncontrado.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaExpedientesRelacionadosEncontrados()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvExpedientesAdministrativosEncontrados_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)

            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvExpedientesAdministrativosEncontrados, e)

            Dim IdExpediente As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoExpedienteRelacionadoEncontrado.ClientID, IdExpediente.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub btnGrabarExpedienteRelacionado_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        'Try
        '    Dim strModoPagina As String = ModoPaginaProcesoExpedientesRelacionados
        '    Select Case strModoPagina
        '        Case ConstantesWeb.ModoPagina.Nuevo.ToString()
        '            If Me.hCodigoExpedienteRelacionadoEncontrado.Value.Length > 0 Then
        '                Me.AgregarExpedienteRelacionado()
        '            End If
        '    End Select
        'Catch ex As Exception
        '    NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        'End Try
    End Sub

    Protected Sub gvExpedientesRelacionados_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs)
        Try
            Me.hGrillaIndicePaginaExpedienteRelacionado.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaExpedientesRelacionados()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvExpedientesRelacionados_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)

            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvExpedientesRelacionados, e)

            Dim IdExpediente As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente.expec_iIdExpediente.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoExpedienteRelacionado.ClientID, IdExpediente.ToString())
            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub btnEliminarExpedienteRelacionado_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If Me.hCodigoExpedienteRelacionado.Value.Length > 0 Then
            Me.EliminarExpedienteRelacionado()
            Me.hCodigoExpedienteRelacionado.Value = ""
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub ddlRegion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRegion.SelectedIndexChanged
        Try
            HelperWeb.LlenarDepartamento(Me.ddlDepartamento, Me.ddlRegion.SelectedItem.Value)
            HelperWeb.LlenarProvincia(Me.ddlProvincia, Me.ddlDepartamento.SelectedItem.Value)
            HelperWeb.LlenarDistritos(Me.ddlDistrito, Me.ddlDepartamento.SelectedItem.Value, Me.ddlProvincia.SelectedItem.Value)
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub ddlDepartamento_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDepartamento.SelectedIndexChanged
        Try
            HelperWeb.LlenarProvincia(Me.ddlProvincia, Me.ddlDepartamento.SelectedItem.Value)
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub ddlProvincia_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlProvincia.SelectedIndexChanged
        Try
            HelperWeb.LlenarDistritos(Me.ddlDistrito, Me.ddlDepartamento.SelectedItem.Value, Me.ddlProvincia.SelectedItem.Value)
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub btnNuevoAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        'Try
        '    ModoPaginaProcesoAsesor = ConstantesWeb.ModoPagina.Nuevo.ToString()
        '    Me.CargarSeccionFormularioDetalleAsesores()
        'Catch ex As Exception
        '    NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        'End Try
    End Sub

    Protected Sub btnModificarAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If Me.hCodigoExpedienteAsesor.Value.Length > 0 And Me.hCodigoTipoExpediente.Value.Length > 0 Then
            ModoPaginaProcesoAsesor = ConstantesWeb.ModoPagina.Modificar.ToString
            Me.CargarModoModificarAsesor()
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub btnEliminarAsesor_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If Convert.ToInt32(Me.hCodigoExpedienteAsesor.Value) <= 0 Then
            If Me.hCodigoExpedienteAsesor.Value.Length > 0 And Me.hCodigoTipoExpediente.Value.Length > 0 Then
                Me.EliminarAsesor()
                Me.hCodigoExpedienteAsesor.Value = ""
            Else
                NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
            End If
        Else
            NetAjax.JsMensajeAlert(Me.Page, "El asesor actualmente forma parte del expediente. No se puede eliminar.", ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

    Protected Sub btnGrabarAsesores_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            If (Me.ValidarCamposAsesores()) Then
                Dim strModoPagina As String = ModoPaginaProcesoAsesor
                Select Case strModoPagina
                    Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                        Me.pnlDetalle.Visible = False
                        Me.pnlGrilla.Visible = True
                        If Me.btnNuevoAsesor.Enabled Then
                            'Me.AgregarAsesor()
                            Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
                            ModoPaginaProceso = ModoPagina
                            Select Case ModoPagina
                                Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                                    Me.btnNuevoAsesor.Enabled = False
                            End Select
                        End If
                    Case ConstantesWeb.ModoPagina.Modificar.ToString()
                        Me.pnlDetalle.Visible = False
                        Me.pnlGrilla.Visible = True
                        Me.ModificarAsesor()
                End Select
            End If
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub btnCancelarAsesores_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        'Me.ddlTipoAsesor.Enabled = True
        Me.ddlAsesor.Enabled = True
        Me.pnlGrilla.Visible = True
        Me.pnlDetalle.Visible = False
        Me.LimpiarControlesDetalleAsesor()
    End Sub

    Protected Sub gvActoProcesal_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs)
        Try
            Me.hGrillaIndicePaginaAsesores.Value = e.NewPageIndex.ToString()
            Me.LlenarGrillaAsesores()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub

    Protected Sub gvActoProcesal_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        If Me.hCodigo.Value.ToString().Trim().Length > 0 Then
            Try
                Dim lstrCurrentCommand As String = e.CommandName()
                Dim lintIdExpediente As Integer = Convert.ToInt32(Me.hCodigo.Value)
                Select Case lstrCurrentCommand
                    Case ConstGrillaEventoModificar
                        ModoPaginaProceso = ConstantesWeb.ModoPagina.Modificar.ToString()
                        Me.CargarSeccionFormularioDetalleAsesor()
                    Case ConstGrillaEventoEliminar
                    Case ConstGrillaEventoMostrarDetalle
                End Select
            Catch ex As Exception
                NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
            End Try
        End If
    End Sub

    Protected Sub gvActoProcesal_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If ((e.Row.RowType = ListItemType.AlternatingItem) OrElse (e.Row.RowType = ListItemType.Item)) Then

            Dim drw As DataRowView = CType(e.Row.DataItem, DataRowView)
            Dim dr As DataRow = drw.Row
            e.Row.Height = Unit.Pixel(20)

            e.Row.Cells(0).Text = HelperWeb.ObtenerIndiceRegistroGrilla(Me.gvActoProcesal, e)

            Dim IdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()))
            Dim iIdExpediente_Asesor_AreaGestion_TipoExpediente As Integer = Convert.ToInt32(dr(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString()))
            Dim strJs As String = HelperWeb.AsignarDatoControlHtml(Me.hCodigoTipoExpediente.ClientID, IdAreaGestion_TipoExpediente.ToString())

            strJs += HelperWeb.AsignarDatoControlHtml(Me.hCodigoExpedienteAsesor.ClientID, iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString())

            HelperWeb.SeleccionarItemGrillaOnClickMoverRaton(e, strJs)
        End If
    End Sub

    Protected Sub ddlTipoPersona_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Me.LlenarGrillaPersonaEmpresa()
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End Try
    End Sub
#End Region

    Protected Sub btnActualizarGrillaAsesores_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            If (HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl Is Nothing) Then Return
            Dim dt As DataTable = CType(HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl, DataTable)
            If (Not dt Is Nothing) AndAlso (dt.Rows.Count > 0) Then
                Me.AgregarAsesor(dt)
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
        End Try
    End Sub

    Protected Sub btnActualizarGrillaDemandante_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            If (HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl Is Nothing) Then Return
            Dim dt As DataTable = CType(HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl, DataTable)
            If (Not dt Is Nothing) AndAlso (dt.Rows.Count > 0) Then
                TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandante)
                Me.AgregarDemandante(dt)
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
        End Try
    End Sub

    Protected Sub btnActualizarGrillaDemandado_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            If (HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl Is Nothing) Then Return
            Dim dt As DataTable = CType(HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl, DataTable)
            If (Not dt Is Nothing) AndAlso (dt.Rows.Count > 0) Then
                TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado)
                Me.AgregarDemandado(dt)
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.RegistrarJScript()
    End Sub

    Protected Sub btnActualizarGrillaExpedientesAsociados_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            If (HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl Is Nothing) Then Return
            Dim dt As DataTable = CType(HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl, DataTable)
            If (Not dt Is Nothing) AndAlso (dt.Rows.Count > 0) Then
                TipoLitiganteActivo = Convert.ToInt32(Enumeradores.TablaTipoLitigante.Demandado)
                Me.AgregarExpedienteRelacionado(dt)
            End If
        Catch ex As Exception
            HelperWeb.MostrarMensajeErrorAplicacionWeb_Ajax(Me.Page, ex)
        Finally
            HelperWeb.SessionPasarelaObjetoEntreComponentesWebControl = Nothing
        End Try
    End Sub
End Class
