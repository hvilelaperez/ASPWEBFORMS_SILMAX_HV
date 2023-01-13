Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleExpedienteActosProcesalesResoluciones
    Inherits WebPaginaBasePopup
    Implements IPaginaBase
    Implements IPaginaMantenimiento

#Region "Constantes"

#End Region

#Region "IPaginaBase"

    Public Sub ConfigurarAccesoControles() Implements IPaginaBase.ConfigurarAccesoControles

    End Sub

    Public Sub HacerControlComandoNetAjax() Implements IPaginaBase.HacerControlComandoNetAjax

    End Sub

    Public Sub HistorialWebIrPaginaSiguiente() Implements IPaginaBase.HistorialWebIrPaginaSiguiente

    End Sub

    Public Sub HistorialWebRestablecerPagina() Implements IPaginaBase.HistorialWebRestablecerPagina

    End Sub

    Public Sub LlenarCombos() Implements IPaginaBase.LlenarCombos
        Me.LlenarComboFormaFinalizacion()
        Me.LlenarComboMoneda()
        'Me.LlenarComboMontoTipoCambioDetalle()
        Me.LlenarComboTipoResolucion()
        Me.LlenarComboResultadoProcesal()
        Me.LlenarMontoCuantificable()
        Me.LlenarResolucionConsentida()
        Me.LlenarApelacion()
        Me.LlenarComboResultadoReal()
        Me.LlenarComboPena()
    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos

    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion

    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript
        Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " window.close(); return false;")

        Me.rfvTipoResolucion.ErrorMessage = "Seleccione el Tipo Resolucion"
        Me.rfvTipoResolucion.ToolTip = "Seleccione el Tipo Resolucion"
        Me.rfvTipoResolucion.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvResultadoProcesal.ErrorMessage = "Selecione el Resultado Procesal"
        Me.rfvResultadoProcesal.ToolTip = "Selecione el Resultado Procesal"
        Me.rfvResultadoProcesal.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvResultadoReal.ErrorMessage = "Selecione el Resultado Real"
        Me.rfvResultadoReal.ToolTip = "Selecione el Resultado Real"
        Me.rfvResultadoReal.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        If Me.filaNumeroResolucion.Visible = True Then
            Me.rfvNumeroResolucion.ErrorMessage = "Ingrese el numero de resolucion"
            Me.rfvNumeroResolucion.ToolTip = "Ingrese el numero de resolucion"
            Me.rfvNumeroResolucion.InitialValue = ConstantesWeb.VACIO
        End If

        If Me.filaPena.Visible = True Then
            Me.rfvValorPena.ErrorMessage = "Seleccione la Pena Impuesta"
            Me.rfvValorPena.ToolTip = "Seleccione la Pena Impuesta"
            Me.rfvValorPena.InitialValue = ConstantesWeb.ValorConstanteMenosUno
        End If

    End Sub

    Public Sub RegistrarJScript() Implements IPaginaBase.RegistrarJScript
        'Dim strNombreMetodoActualizar As String = Convert.ToString(Me.Page.Request.Params("BtnfuncionControl")) '"ActulizarSeccionListadoSeguimientoExpediente"
        'Dim JsActua As String = "function " + strNombreMetodoActualizar + "()" + ConstantesWeb.SaltoLinea
        'JsActua += "{" + ConstantesWeb.SaltoLinea
        'JsActua += "  window.opener." + strNombreMetodoActualizar + "();" + ConstantesWeb.SaltoLinea
        'JsActua += "  alert('Los datos se grabaron con Exito');" + ConstantesWeb.SaltoLinea
        'JsActua += "  window.close();" + ConstantesWeb.SaltoLinea
        'JsActua += "}" + ConstantesWeb.SaltoLinea
        'HelperWeb.RegistrarJavaScriptEnHead(Me.Page, strNombreMetodoActualizar, JsActua)

        HelperWeb.RefresRegistrarJS_PaginaPopupComandoBoton(Me.Page)

    End Sub

    Public Function ValidarFiltros() As Boolean Implements IPaginaBase.ValidarFiltros

    End Function

    Private Sub LimpiarControles()
        Me.calFechaResolucion.Text = ConstantesWeb.VACIO
        Me.calFechaNotificacion.Text = ConstantesWeb.VACIO
        Me.ddlResultadoProcesal.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlResultadoReal.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.nbMontoSentencia.Text = ConstantesWeb.VACIO
        Me.ddlMoneda.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlTipoCambio.Items.Clear()
        Me.ddlMontoCuantificable.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlResolucionConsentida.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.ddlApelacion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.calFechaApelacion.Text = ConstantesWeb.VACIO
        Me.ddlFormaFinalizacion.SelectedValue = ConstantesWeb.ValorConstanteMenosUno
        Me.calFechaVerificacion.Text = ConstantesWeb.VACIO
        Me.calFechaArchivamiento.Text = ConstantesWeb.VACIO
        Me.txtObservacionResolucion.Text = ConstantesWeb.VACIO
        'Me.txtObservacionResolucion.Visible = True
    End Sub

#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar

        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion As BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion
        Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE As Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE
        Dim IdActoProcesal As Integer = Convert.ToInt32(Me.IdExpedienteActoProcesal()) 'Me.hCodigo.Value)

        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE = New Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaNotificacion = Types.ConvertNullDateTime(Me.calFechaNotificacion.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaResolucion = Types.ConvertNullDateTime(Me.calFechaResolucion.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion = Types.ConvertNullInt32(Me.ddlFormaFinalizacion.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal = Types.ConvertNullInt32(Me.ddlResultadoProcesal.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Attrc_iIdAreaGestion_TipoExpediente_TipoResolucion = Convert.ToInt32(Me.ddlTipoResolucion.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaApelacion = Types.ConvertNullDateTime(Me.calFechaApelacion.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaArchivamiento = Types.ConvertNullDateTime(Me.calFechaArchivamiento.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaVerificacion = Types.ConvertNullDateTime(Me.calFechaVerificacion.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndApelacion = Types.ConvertNullInt32(Me.ddlApelacion.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndMontoCuantificable = Types.ConvertNullInt32(Me.ddlMontoCuantificable.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndResolucionConsentida = Types.ConvertNullInt32(Me.ddlResolucionConsentida.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentencia = Types.ConvertNullDecimal(Me.nbMontoSentencia.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vObservacionResolucion = Convert.ToString(Me.txtObservacionResolucion.Text)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoMoneda = Types.ConvertNullInt32(Me.ddlMoneda.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoResultadoReal = Types.ConvertNullInt32(Me.ddlResultadoReal.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Ticac_iIdTipoCambio = Types.ConvertNullInt32(Me.ddlTipoCambio.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIdUsuarioRegistra = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())

        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = IdActoProcesal

        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdTablaCodigoPena = Types.ConvertNullInt32(Enumeradores.Cabecera_Tabla_Tablas.Pena)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoPena = Types.ConvertNullInt32(Me.ddlValorPena.SelectedValue)
        oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vNumeroResolucion = Types.ConvertNullString(Me.txtNumeroResolucion.Text)

        oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion

        Dim intResult As Integer = 0

        Dim oEntInstanciaNueva As New Expediente_AreaGestion_TipoExpediente_InstanciaBE
        Dim oEntModificaInstancia As New Expediente_AreaGestion_TipoExpediente_InstanciaBE

        'If Me.hCodigoInstanciaActual.Value.Length > 0 And Me.hCodigoInstanciaNueva.Value.Length > 0 Then
        Dim valor_IdCodigoInstanciaActual As Integer = Convert.ToInt32(Me.IdCodigoInstanciaActual())
        Dim valor_IdCodigoInstanciaNueva As Integer = Convert.ToInt32(Me.IdCodigoInstanciaNueva())

        If valor_IdCodigoInstanciaActual > 0 And valor_IdCodigoInstanciaNueva > 0 Then

            oEntInstanciaNueva.Expec_iIdExpediente = Convert.ToInt32(Me.IdExpediente()) 'Me.hCodigoExpediente.Value)
            oEntInstanciaNueva.Ateic_iIdAreaGestion_TipoExpediente_Instancia = valor_IdCodigoInstanciaNueva 'Convert.ToInt32(Me.hCodigoInstanciaNueva.Value)
            oEntInstanciaNueva.Tablc_iIdTablaCodigoEstadoInstancia = Enumeradores.Cabecera_Tabla_Tablas.Estado_Instancia
            oEntInstanciaNueva.Tablc_iIdCodigoEstadoInstancia = ConstantesWeb.ValorConstanteUno
            oEntInstanciaNueva.Tablc_iIdTablaCodigoEstadoRegistro = Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro
            oEntInstanciaNueva.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
            oEntInstanciaNueva.Eatic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession

            oEntModificaInstancia.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia = valor_IdCodigoInstanciaActual 'Convert.ToInt32(Me.hCodigoInstanciaActual.Value)
            oEntModificaInstancia.Expec_iIdExpediente = Convert.ToInt32(Me.IdExpediente()) 'Convert.ToInt32(Me.hCodigoExpediente.Value)
            oEntModificaInstancia.Ateic_iIdAreaGestion_TipoExpediente_Instancia = valor_IdCodigoInstanciaActual 'Convert.ToInt32(Me.hCodigoInstanciaActual.Value)
            oEntModificaInstancia.Tablc_iIdTablaCodigoEstadoInstancia = Enumeradores.Cabecera_Tabla_Tablas.Estado_Instancia
            oEntModificaInstancia.Tablc_iIdCodigoEstadoInstancia = ConstantesWeb.ValorConstanteDos
            oEntModificaInstancia.Tablc_iIdTablaCodigoEstadoRegistro = Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro
            oEntModificaInstancia.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
            oEntModificaInstancia.Eatic_iIdUsuarioModifica = HelperWeb.CuIdUsuarioInicioSession
        Else
            oEntModificaInstancia = Nothing
            oEntInstanciaNueva = Nothing
        End If

        Dim iTipoResolucion As Integer = Convert.ToInt32(Me.ddlTipoResolucion.SelectedIndex) + ConstantesWeb.ValorConstanteUno

        intResult = oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Insertar(oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE, oEntInstanciaNueva, oEntModificaInstancia, iTipoResolucion)

        If (intResult > 0) Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If

    End Sub

    Public Sub CargarModoConsulta() Implements IPaginaMantenimiento.CargarModoConsulta

    End Sub

    Public Sub CargarModoModificar() Implements IPaginaMantenimiento.CargarModoModificar
        Me.LlenarControlesFormulario()
    End Sub

    Public Sub CargarModoNuevo() Implements IPaginaMantenimiento.CargarModoNuevo

    End Sub

    Public Sub CargarModoPagina() Implements IPaginaMantenimiento.CargarModoPagina
        Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
        Select Case ModoPagina
            Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                Me.CargarModoNuevo()
            Case ConstantesWeb.ModoPagina.Modificar.ToString()
                Me.CargarModoModificar()
            Case ConstantesWeb.ModoPagina.Consultar.ToString()
                Me.CargarModoConsulta()
        End Select
    End Sub

    Public Sub Eliminar() Implements IPaginaMantenimiento.Eliminar

    End Sub

    Public Sub Modificar() Implements IPaginaMantenimiento.Modificar
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion As BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion
        Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE As Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE
        Dim iIdActoProcesal As Integer = Convert.ToInt32(Me.IdExpedienteActoProcesal()) 'Me.hCodigo.Value)

        'If Me.hCodigoActoProcesalResolucion.Value.Length() > 0 Then
        Dim valor_IdExpedienteActoProcesal As Integer = Convert.ToInt32(Me.IdActoProcesalResolucion())
        If valor_IdExpedienteActoProcesal > 0 Then

            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE = New Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE = New Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaNotificacion = Types.ConvertNullDateTime(Me.calFechaNotificacion.Text)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaResolucion = Convert.ToDateTime(Me.calFechaResolucion.Text)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion = Types.ConvertNullInt32(Me.ddlFormaFinalizacion.SelectedValue)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal = Types.ConvertNullInt32(Me.ddlResultadoProcesal.SelectedValue)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Attrc_iIdAreaGestion_TipoExpediente_TipoResolucion = Types.ConvertNullInt32(Me.ddlTipoResolucion.SelectedValue)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaApelacion = Types.ConvertNullDateTime(Me.calFechaApelacion.Text)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaArchivamiento = Types.ConvertNullDateTime(Me.calFechaArchivamiento.Text)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaVerificacion = Types.ConvertNullDateTime(Me.calFechaVerificacion.Text)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndApelacion = Types.ConvertNullInt32(Me.ddlApelacion.SelectedValue)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndMontoCuantificable = Types.ConvertNullInt32(Me.ddlMontoCuantificable.SelectedValue)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndResolucionConsentida = Me.ddlResolucionConsentida.SelectedValue
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentencia = Types.ConvertNullDecimal(Me.nbMontoSentencia.Text)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vObservacionResolucion = Convert.ToString(Me.txtObservacionResolucion.Text)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoMoneda = Types.ConvertNullInt32(Me.ddlMoneda.SelectedValue)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoResultadoReal = Types.ConvertNullInt32(Me.ddlResultadoReal.SelectedValue)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Ticac_iIdTipoCambio = Types.ConvertNullInt32(Me.ddlTipoCambio.SelectedValue)

            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIdUsuarioModifica = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession())
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = iIdActoProcesal
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = valor_IdExpedienteActoProcesal 'Me.hCodigoActoProcesalResolucion.Value

            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdTablaCodigoPena = Types.ConvertNullInt32(Enumeradores.Cabecera_Tabla_Tablas.Pena)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoPena = Types.ConvertNullInt32(Me.ddlValorPena.SelectedValue)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vNumeroResolucion = Types.ConvertNullString(Me.txtNumeroResolucion.Text)

            oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion

            Dim intResult As Integer = 0
            Dim oEntInstanciaNueva As New Expediente_AreaGestion_TipoExpediente_InstanciaBE
            Dim oEntModificaInstancia As New Expediente_AreaGestion_TipoExpediente_InstanciaBE

            'If Me.hCodigoInstanciaActual.Value.Length > 0 And Me.hCodigoInstanciaNueva.Value.Length > 0 Then
            Dim valor_IdCodigoInstanciaActual As Integer = Convert.ToInt32(Me.IdCodigoInstanciaActual())
            Dim valor_IdCodigoInstanciaNueva As Integer = Convert.ToInt32(Me.IdCodigoInstanciaNueva())

            If valor_IdCodigoInstanciaActual > 0 And valor_IdCodigoInstanciaNueva > 0 Then

                oEntInstanciaNueva.Expec_iIdExpediente = Convert.ToInt32(Me.IdExpediente()) 'Convert.ToInt32(Me.hCodigoExpediente.Value)
                oEntInstanciaNueva.Ateic_iIdAreaGestion_TipoExpediente_Instancia = valor_IdCodigoInstanciaNueva 'Convert.ToInt32(Me.hCodigoInstanciaNueva.Value)
                oEntInstanciaNueva.Tablc_iIdTablaCodigoEstadoInstancia = Enumeradores.Cabecera_Tabla_Tablas.Estado_Instancia
                oEntInstanciaNueva.Tablc_iIdCodigoEstadoInstancia = ConstantesWeb.ValorConstanteUno
                oEntInstanciaNueva.Tablc_iIdTablaCodigoEstadoRegistro = Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro
                oEntInstanciaNueva.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
                oEntInstanciaNueva.Eatic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession
                oEntModificaInstancia.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia = valor_IdCodigoInstanciaActual 'Convert.ToInt32(Me.hCodigoInstanciaActual.Value)
                oEntModificaInstancia.Expec_iIdExpediente = Convert.ToInt32(Me.IdExpediente()) 'Convert.ToInt32(Me.hCodigoExpediente.Value)
                oEntModificaInstancia.Ateic_iIdAreaGestion_TipoExpediente_Instancia = valor_IdCodigoInstanciaActual 'Convert.ToInt32(Me.hCodigoInstanciaActual.Value)
                oEntModificaInstancia.Tablc_iIdTablaCodigoEstadoInstancia = Enumeradores.Cabecera_Tabla_Tablas.Estado_Instancia
                oEntModificaInstancia.Tablc_iIdCodigoEstadoInstancia = ConstantesWeb.ValorConstanteDos
                oEntModificaInstancia.Tablc_iIdTablaCodigoEstadoRegistro = Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro
                oEntModificaInstancia.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
                oEntModificaInstancia.Eatic_iIdUsuarioModifica = HelperWeb.CuIdUsuarioInicioSession
            Else
                oEntModificaInstancia = Nothing
                oEntInstanciaNueva = Nothing
            End If
            Dim iTipoResolucion As Integer = Convert.ToInt32(Me.ddlTipoResolucion.SelectedIndex) + ConstantesWeb.ValorConstanteUno
            intResult = oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Modificar(oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE, oEntInstanciaNueva, oEntModificaInstancia, iTipoResolucion)

            If intResult > 0 Then
                Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
            End If
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeSeleccioneRegistro.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If

    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
        Return True
    End Function

#End Region

#Region "Metodos Privados"

    Protected Sub ddlMoneda_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMoneda.SelectedIndexChanged
        Me.LlenarComboMontoTipoCambioDetalle()
    End Sub

    Protected Sub ddlTipoResolucion_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTipoResolucion.SelectedIndexChanged
        Dim iIdTipoResolucion As Integer = Convert.ToInt32(Me.ddlTipoResolucion.SelectedIndex)
        Me.MostrarCamposUCControl(iIdTipoResolucion + 1)
    End Sub

    Private Function LlenarControlesFormulario() As Integer
        Try
            Me.MostrarCamposUCControl(ConstantesWeb.ValorConstanteCero)
            Dim oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE As New Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE
            Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalResolucion As New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion
            Dim iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalResolucion As Integer = Convert.ToInt32(Me.IdActoProcesalResolucion()) 'Me.hCodigoActoProcesalResolucion.Value)
            oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE = oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalResolucion.Detalle(iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalResolucion, ConstantesWeb.ValorConstanteMenosUno)
            If Not (oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE Is Nothing) Then

                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndApelacion.HasValue Then
                    Me.ddlApelacion.SelectedValue = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndApelacion
                End If
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.HasValue Then
                    Me.ddlFormaFinalizacion.SelectedValue = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.ToString()
                End If
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoMoneda.HasValue Then
                    Me.ddlMoneda.SelectedValue = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoMoneda.ToString()
                End If
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndMontoCuantificable.HasValue Then
                    Me.ddlMontoCuantificable.SelectedValue = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndMontoCuantificable.ToString()
                End If
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndResolucionConsentida.HasValue Then
                    Me.ddlResolucionConsentida.SelectedValue = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndResolucionConsentida.ToString()
                End If
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal.HasValue Then
                    Me.ddlResultadoProcesal.SelectedValue = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal.ToString()
                End If
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoResultadoReal.HasValue Then
                    Me.ddlResultadoReal.SelectedValue = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoResultadoReal.ToString()
                End If

                Dim dFecha As DateTime = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaRegistra.Date

                LlenarComboMontoTipoCambioDetalle(dFecha.Date)
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Ticac_iIdTipoCambio.HasValue Then
                    Me.ddlTipoCambio.SelectedValue = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Ticac_iIdTipoCambio.ToString()
                End If

                Me.ddlTipoResolucion.SelectedValue = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Attrc_iIdAreaGestion_TipoExpediente_TipoResolucion.ToString()
                Me.txtObservacionResolucion.Text = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vObservacionResolucion.ToString()
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaApelacion.HasValue Then
                    Me.calFechaApelacion.Text = Convert.ToDateTime(oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaApelacion).Date
                End If
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaArchivamiento.HasValue Then
                    Me.calFechaArchivamiento.Text = Convert.ToDateTime(oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaArchivamiento).Date
                End If
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentencia.HasValue Then
                    Me.nbMontoSentencia.Text = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_nMontoSentencia.ToString()
                End If
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaNotificacion.HasValue Then
                    Me.calFechaNotificacion.Text = Convert.ToDateTime(oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaNotificacion).Date
                End If
                Me.calFechaResolucion.Text = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Atarc_dFechaResolucion.Date
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaVerificacion.HasValue Then
                    Me.calFechaVerificacion.Text = Convert.ToDateTime(oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_dFechaVerificacion).Date
                End If
                If oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoPena.HasValue Then
                    HelperWeb.SeleccionarItemComboWeb(Me.ddlValorPena, oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Tablc_iIdCodigoPena.ToString())
                End If
                If Not IsDBNull(oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vNumeroResolucion) Then
                    Me.txtNumeroResolucion.Text = oEntExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_vNumeroResolucion
                End If
                Me.MostrarCamposUCControl(Convert.ToInt32(Me.IdCodigoTipoResolucion())) 'Me.hCodigoTipoResolucion.Value))
                Return 1
            End If
            Return 0
        Catch ex As Exception
            NetAjax.JsMensajeAlert(Me.Page, HelperWeb.MensajeError(ex, "E00001"), ConstantesWeb.MensajeNombre.ToString())
        End Try

    End Function


    Private Sub MostrarFilas(ByVal iIdAreaGestionTipoExpediente As Integer)
        Select Case iIdAreaGestionTipoExpediente
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_CIVIL
                Me.filaPena.Visible = False
                Me.filaNumeroResolucion.Visible = False
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_ARBITRAJE
               
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_CONCILIACION
               
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL
               
            Case Enumeradores.AreaGestionTipoExpediente.AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL
               
            Case Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO
                Me.filaPena.Visible = False
                Me.filaNumeroResolucion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_CIVIL_CONTENCIOSO

            Case Enumeradores.AreaGestionTipoExpediente.AREA_ADMINISTRATIVO_EXPEDIENTE_COACTIVO

            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_ADMINISTRATIVO
                Me.filaPena.Visible = False
                Me.filaNumeroResolucion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_AMPARO
            
            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_CIVIL_CONTENCIOSO

            Case Enumeradores.AreaGestionTipoExpediente.AREA_LABORAL_EXPEDIENTE_LABORAL
             
            Case Enumeradores.AreaGestionTipoExpediente.AREA_PENAL_EXPEDIENTE_PENAL
                Me.filaPena.Visible = True
                Me.filaNumeroResolucion.Visible = False
            Case Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_ADMINISTRATIVO
                Me.filaPena.Visible = False
                Me.filaNumeroResolucion.Visible = True
            Case Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_CIVIL_CONTENCIOSO
              
            Case Enumeradores.AreaGestionTipoExpediente.AREA_TELECOMUNICACIONES_EXPEDIENTE_DE_ARBITRAJE
               
        End Select

    End Sub


    Private Sub MostrarCamposUCControl(ByVal iIdTipoResolucion As Integer)
        Select Case iIdTipoResolucion.ToString()
            Case Enumeradores.TipoResolucion.Auto
                Me.filaFechaResolucion.Visible = True
                Me.filaFechaNotificacion.Visible = True
                Me.filaResultadoProcesal.Visible = True
                Me.filaResultadoReal.Visible = True
                Me.filaMontoSentencia.Visible = False
                Me.filaMoneda.Visible = False
                Me.filaTipoCambio.Visible = False
                Me.filaMontoCuantificable.Visible = False
                Me.filaResolucionConsentida.Visible = False
                Me.filaApelacion.Visible = True
                Me.filaFechaApelacion.Visible = True
                Me.filaFormaFinalizacion.Visible = False
                Me.filaFechaVerificacion.Visible = False
                Me.filaFechaArchivamiento.Visible = False
                Me.filaObservacionResolucion.Visible = True
            Case Enumeradores.TipoResolucion.AuntoFinProceso
                Me.filaFechaResolucion.Visible = True
                Me.filaFechaNotificacion.Visible = False
                Me.filaResultadoProcesal.Visible = False
                Me.filaResultadoReal.Visible = False
                Me.filaMontoSentencia.Visible = True
                Me.filaMoneda.Visible = True
                Me.filaTipoCambio.Visible = True
                Me.filaMontoCuantificable.Visible = False
                Me.filaResolucionConsentida.Visible = False
                Me.filaApelacion.Visible = False
                Me.filaFechaApelacion.Visible = False
                Me.filaFormaFinalizacion.Visible = True
                Me.filaFechaVerificacion.Visible = True
                Me.filaFechaArchivamiento.Visible = True
                Me.filaObservacionResolucion.Visible = True
            Case Enumeradores.TipoResolucion.Decreto
                Me.filaFechaResolucion.Visible = True
                Me.filaFechaNotificacion.Visible = True
                Me.filaResultadoProcesal.Visible = True
                Me.filaResultadoReal.Visible = True
                Me.filaMontoSentencia.Visible = False
                Me.filaMoneda.Visible = False
                Me.filaTipoCambio.Visible = False
                Me.filaMontoCuantificable.Visible = False
                Me.filaResolucionConsentida.Visible = False
                Me.filaApelacion.Visible = False
                Me.filaFechaApelacion.Visible = False
                Me.filaFormaFinalizacion.Visible = False
                Me.filaFechaVerificacion.Visible = False
                Me.filaFechaArchivamiento.Visible = False
                Me.filaObservacionResolucion.Visible = True
            Case Enumeradores.TipoResolucion.Sentencia
                Me.filaFechaResolucion.Visible = True
                Me.filaFechaNotificacion.Visible = True
                Me.filaResultadoProcesal.Visible = True
                Me.filaResultadoReal.Visible = True
                Me.filaMontoSentencia.Visible = True
                Me.filaMoneda.Visible = True
                Me.filaTipoCambio.Visible = True
                Me.filaMontoCuantificable.Visible = True
                Me.filaResolucionConsentida.Visible = True
                Me.filaApelacion.Visible = False
                Me.filaFechaApelacion.Visible = False
                Me.filaFormaFinalizacion.Visible = False
                Me.filaFechaVerificacion.Visible = False
                Me.filaFechaArchivamiento.Visible = False
                Me.filaObservacionResolucion.Visible = True
            Case ConstantesWeb.ValorConstanteCero
                Me.filaFechaResolucion.Visible = False
                Me.filaFechaNotificacion.Visible = False
                Me.filaResultadoProcesal.Visible = False
                Me.filaResultadoReal.Visible = False
                Me.filaMontoSentencia.Visible = False
                Me.filaMoneda.Visible = False
                Me.filaTipoCambio.Visible = False
                Me.filaMontoCuantificable.Visible = False
                Me.filaResolucionConsentida.Visible = False
                Me.filaApelacion.Visible = False
                Me.filaFechaApelacion.Visible = False
                Me.filaFormaFinalizacion.Visible = False
                Me.filaFechaVerificacion.Visible = False
                Me.filaFechaArchivamiento.Visible = False
                Me.filaObservacionResolucion.Visible = False
        End Select
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.HacerControlComandoNetAjax()
            Me.RegistrarJScript()
            If Not (Me.IsPostBack) Then
                Me.ConfigurarAccesoControles()
                Me.MostrarFilas(IdAreaGestionTipoExpediente())
                Me.LlenarJScript()
                Me.LlenarCombos()
                Me.LlenarDatos()
                Me.MostrarCamposUCControl(ConstantesWeb.ValorConstanteUno)
                Me.HistorialWebRestablecerPagina()
                Me.CargarModoPagina()
                'Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
            End If
        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Protected Sub btnGrabar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGrabar.Click
        Try
            If Me.IsValid Then
                If Me.ValidarCampos() Then
                    Dim ModoPagina As String = Me.Page.Request.Params(ConstantesWeb.KEYMODOPAGINA).ToString()
                    Select Case ModoPagina
                        Case ConstantesWeb.ModoPagina.Nuevo.ToString()
                            Me.Agregar()
                        Case ConstantesWeb.ModoPagina.Modificar.ToString()
                            Me.Modificar()
                    End Select
                End If
            End If

        Catch ex As Exception
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(ex.Message)
        End Try
    End Sub

    Public Sub LlenarComboPena()
        Dim tablc_iIdTablaCodigo As Integer = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Pena)
        HelperWeb.LlenarComboTablaTablas(Me.ddlValorPena, tablc_iIdTablaCodigo)
        HelperWeb.ComboAddItemSeleccionar(Me.ddlValorPena)
    End Sub

    Public Sub LlenarComboResultadoReal()
        Dim oListItem As ListItem
        HelperWeb.LlenarComboTablaTablas(Me.ddlResultadoReal, Enumeradores.Cabecera_Tabla_Tablas.Resultado_Real)
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlResultadoReal.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarResolucionConsentida()
        Dim oListItem As ListItem
        Me.ddlResolucionConsentida.Items.Clear()
        HelperWeb.ComboLlenarDatosSiNo(Me.ddlResolucionConsentida)
        Me.ddlResolucionConsentida.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlResolucionConsentida.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarApelacion()
        Dim oListItem As ListItem
        Me.ddlApelacion.Items.Clear()
        HelperWeb.ComboLlenarDatosSiNo(Me.ddlApelacion)
        Me.ddlApelacion.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlApelacion.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarMontoCuantificable()
        Dim oListItem As ListItem
        Me.ddlMontoCuantificable.Items.Clear()
        HelperWeb.ComboLlenarDatosSiNo(Me.ddlMontoCuantificable)
        Me.ddlMontoCuantificable.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlMontoCuantificable.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarComboMoneda()
        Dim oListItem As ListItem
        HelperWeb.LlenarComboTablaTablas(Me.ddlMoneda, Enumeradores.Cabecera_Tabla_Tablas.Tipo_Moneda)
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlMoneda.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarComboTipoResolucion()
        Dim dt As New DataTable
        Dim oBeAreaGestion_TipoExpediente_TipoResolucion As New BeAreaGestion_TipoExpediente_TipoResolucion
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente()) 'Me.hCodigoAreaGestion_TipoExpediente.Value
        Me.ddlTipoCambio.Items.Clear()
        dt = oBeAreaGestion_TipoExpediente_TipoResolucion.Listar(iIdAreaGestion_TipoExpediente)
        If Not dt Is Nothing Then
            Me.ddlTipoResolucion.DataSource = dt
            Me.ddlTipoResolucion.DataValueField = Enumeradores.colAreagestion_Tipoexpediente_TipoResolucion.attrc_iIdAreaGestion_TipoExpediente_TipoResolucion.ToString()
            Me.ddlTipoResolucion.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.ddlTipoResolucion.DataBind()
        End If
    End Sub

    Public Sub LlenarComboFormaFinalizacion()
        Dim dt As New DataTable
        Dim oListItem As ListItem
        Dim oBeAreaGestion_TipoExpediente_FormaFinalizacion As New BeAreaGestion_TipoExpediente_FormaFinalizacion
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(Me.IdAreaGestionTipoExpediente()) 'Me.hCodigoAreaGestion_TipoExpediente.Value
        Me.ddlTipoCambio.Items.Clear()
        dt = oBeAreaGestion_TipoExpediente_FormaFinalizacion.Listar(iIdAreaGestion_TipoExpediente)
        If Not dt Is Nothing Then
            Me.ddlFormaFinalizacion.DataSource = dt
            Me.ddlFormaFinalizacion.DataValueField = Enumeradores.colAreagestion_Tipoexpediente_Formafinalizacion.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion.ToString()
            Me.ddlFormaFinalizacion.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.ddlFormaFinalizacion.DataBind()
        End If
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlFormaFinalizacion.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarComboResultadoProcesal()
        Dim dt As New DataTable
        Dim oListItem As ListItem
        Dim oBeAreaGestion_TipoExpediente_ResultadoProcesal As New BeAreaGestion_TipoExpediente_ResultadoProcesal
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente()) 'Me.hCodigoAreaGestion_TipoExpediente.Value
        Me.ddlResultadoProcesal.Items.Clear()
        dt = oBeAreaGestion_TipoExpediente_ResultadoProcesal.Listar(iIdAreaGestion_TipoExpediente)
        If Not dt Is Nothing Then
            Me.ddlResultadoProcesal.DataSource = dt
            Me.ddlResultadoProcesal.DataValueField = Enumeradores.colAreagestion_Tipoexpediente_Resultadoprocesal.atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal.ToString()
            Me.ddlResultadoProcesal.DataTextField = Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()
            Me.ddlResultadoProcesal.DataBind()
        End If
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())

        Me.ddlResultadoProcesal.Items.Insert(0, oListItem)
    End Sub

    Public Sub LlenarComboMontoTipoCambioDetalle()
        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim iIdCodigoMoneda As Integer = Me.ddlMoneda.SelectedValue
        Me.ddlTipoCambio.Items.Clear()
        dt = oBeTipoCambio.Listar(iIdCodigoMoneda)
        If Not dt Is Nothing Then
            Me.ddlTipoCambio.DataSource = dt
            Me.ddlTipoCambio.DataValueField = Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString()
            Me.ddlTipoCambio.DataTextField = Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString()
            Me.ddlTipoCambio.DataBind()
        End If
    End Sub

    Private Sub LlenarComboMontoTipoCambioDetalle(ByVal Fecha As Date)
        Me.ddlTipoCambio.Items.Clear()
        Dim dt As New DataTable
        Dim oBeTipoCambio As New BeTipoCambio
        Dim iIdCodigoMoneda As Integer = Convert.ToInt32(Me.ddlMoneda.SelectedValue)
        Dim dtFecha As Date = Fecha
        Dim intEstadoTipoCambio As Integer = Convert.ToInt32(ConstantesWeb.ValorConstanteUno.ToString())
        dt = oBeTipoCambio.Listar(dtFecha, intEstadoTipoCambio, iIdCodigoMoneda)
        If (Not (dt Is Nothing)) AndAlso dt.Rows.Count > 0 Then
            HelperWeb.LlenarCombo(Me.ddlTipoCambio, Enumeradores.colTipoCambio.ticac_iIdTipoCambio.ToString(), Enumeradores.colTipoCambio.ticac_nMontoTipoCambio.ToString(), dt)
        Else
            NetAjax.JsMensajeAlert(Me.Page, ConstantesWeb.MensajeAlertaTipoCambio.ToString(), ConstantesWeb.MensajeNombre.ToString())
        End If
    End Sub

#End Region

#Region "Funciones Recuperan Parametros"

    Private Function IdActoProcesalResolucion() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.ToString())
        Return Id
    End Function

    Private Function IdExpedienteActoProcesal() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString())
        Return Id
    End Function

    Private Function IdExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente.expec_iIdExpediente.ToString())
        Return Id
    End Function

    Private Function IdAreaGestionTipoExpediente() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colAreaGestion_TipoExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString())
        Return Id
    End Function

    Private Function IdCodigoInstanciaActual() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Instancia.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString())
        Return Id
    End Function

    Private Function IdCodigoInstanciaNueva() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_AreaGestion_TipoExpediente_Instancia.eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia.ToString())
        Return Id
    End Function

    Private Function IdCodigoTipoResolucion() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colAreagestion_Tipoexpediente_TipoResolucion.tablc_iIdCodigoTipoResolucion.ToString())
        Return Id
    End Function

#End Region

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

End Class

