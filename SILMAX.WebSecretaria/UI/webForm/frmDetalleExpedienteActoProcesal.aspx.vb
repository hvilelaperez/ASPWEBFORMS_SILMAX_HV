Imports System.Data
Imports SILMAX.Common
Imports SILMAX.BusinessLayer
Imports SILMAX.Entity

Partial Class UI_webForm_frmDetalleExpedienteActoProcesal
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
        Me.LlenarComboAsesorExpediente()
        Me.LlenarComboActoProcesal()
        Me.LlenarComboEntidadDependencia()
        Me.LlenarComboNumeroDependencia()
        Me.LlenarComboInstancia()
        Me.LlenarComboPerito()
        Me.LlenarComboUbicacion()
        Me.LlenarComboResultadoPeritaje()
    End Sub

    Public Sub LlenarDatos() Implements IPaginaBase.LlenarDatos
        If Me.ddlInstancia.SelectedItem.Selected = True Then
            Dim iIdExpediente_AreaGestion_TipoExpediente_Instancia As Integer = Convert.ToInt32(Me.ddlInstancia.SelectedValue)
            Me.MostrarNivelInstancia(iIdExpediente_AreaGestion_TipoExpediente_Instancia)
        End If
    End Sub

    Public Sub LlenarGrilla() Implements IPaginaBase.LlenarGrilla

    End Sub

    Public Sub LlenarGrillaOrdenamiento(ByVal indicePagina As String) Implements IPaginaBase.LlenarGrillaOrdenamiento

    End Sub

    Public Sub LlenarGrillaOrdenamientoPaginacion(ByVal columnaOrdenar As String, ByVal indicePagina As Integer) Implements IPaginaBase.LlenarGrillaOrdenamientoPaginacion

    End Sub

    Public Sub LlenarJScript() Implements IPaginaBase.LlenarJScript
        '*********************************

        '*********************************
        Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " window.close(); return false;")
        'Me.btnCancelar.Attributes.Add(ConstantesWeb.JsEventoOnClick, " ActualizarFormulario();")

        Me.rfvObservacionActoProcesa.ErrorMessage = "Ingrese la observacion del Acto Procesal"
        Me.rfvObservacionActoProcesa.ToolTip = "Ingrese la observacion del Acto Procesal"

        Me.rfvActoProcesal.ErrorMessage = "Selecione el Acto Procesal"
        Me.rfvActoProcesal.ToolTip = "Selecione el Acto Procesal"
        Me.rfvActoProcesal.InitialValue = ConstantesWeb.VACIO.ToString()

        Me.rfvAsesor.ErrorMessage = "Selecione el Asesor"
        Me.rfvAsesor.ToolTip = "Selecione el Asesor"
        Me.rfvAsesor.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvEntidadDependencia.ErrorMessage = "Selecione la Dependencia"
        Me.rfvEntidadDependencia.ToolTip = "Selecione la Dependencia"
        Me.rfvEntidadDependencia.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

        Me.rfvFechaActoProcesal.ErrorMessage = "Ingrese la fecha del Acto Procesal"
        Me.rfvFechaActoProcesal.ToolTip = "Ingrese la fecha del Acto Procesal"
        Me.rfvFechaActoProcesal.InitialValue = ConstantesWeb.VACIO.ToString()

        Me.rfvInstancia.ErrorMessage = "Seleccion la instancia"
        Me.rfvInstancia.ToolTip = "Seleccion la instancia"
        Me.rfvInstancia.InitialValue = ConstantesWeb.ValorConstanteMenosUno.ToString()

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

#End Region

#Region "IPaginaMantenimiento"

    Public Sub Agregar() Implements IPaginaMantenimiento.Agregar

        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal As BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
        Dim oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE As Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE
        Dim iIdExpediente As Integer = Convert.ToInt32(IdExpediente())

        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE = New Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAsesor.SelectedValue)

        Dim vCadena As String = ConstantesWeb.VACIO
        Dim strCodigo As String = ConstantesWeb.VACIO
        strCodigo = Me.ddlActoProcesal.SelectedValue
        'If strCodigo.Length > ConstantesWeb.ValorConstanteCero Then
        Dim str() As String = strCodigo.Split(ConstantesWeb.CadenaCorte, ConstantesWeb.ValorConstanteTres, StringSplitOptions.RemoveEmptyEntries)
        'If (str.Length > 0) Then
        vCadena = str(ConstantesWeb.ValorConstanteCero).ToString()
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal = Convert.ToInt32(vCadena)
        'End If
        'Else
        '    Return
        'End If
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlEntidadDependencia.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vNumeroDependencia = Convert.ToString(Me.ddlNumeroDependencia.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaActoProcesal = Convert.ToDateTime(Me.calFechaActoProcesal.Text)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia = Convert.ToInt32(Me.ddlInstancia.SelectedValue)
        '//***Campos adicionados***
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPerito = Types.ConvertNullInt32(Me.ddlPerito.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPeritaje = Types.ConvertNullInt32(Me.ddlPeritaje.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaPeritaje = Types.ConvertNullDateTime(Me.calFechaPeritaje.Text)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Ubigc_vIdDepartamento = Types.ConvertNullString(Me.ddlUbicacion.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIndResultadoPeritaje = Types.ConvertNullInt32(Me.ddlResultadoPeritaje.SelectedValue)
        '//************************
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vObservacionActoProcesal = Convert.ToString(Me.txtObservacionActoProcesal.Text)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(ConstantesWeb.ValorConstanteUno)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdUsuarioRegistra = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession)
        oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
        Dim oExpediente_Asesor_AreaGestion_TipoExpedienteBE As New Expediente_Asesor_AreaGestion_TipoExpedienteBE
        If Convert.ToInt32(Me.ddlPerito.SelectedValue) > 0 Then
            'oExpediente_Asesor_AreaGestion_TipoExpedienteBE.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente()
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Expec_iIdExpediente = Types.ConvertNullInt32(IdExpediente())
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlPerito.SelectedValue)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_vNombreAbogado = Types.ConvertNullString(ConstantesWeb.VACIO)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoAsesor = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Expediente_Tipo_Asesor)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoAsesor = ConstantesWeb.ValorConstanteTres
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoExpedienteAsesor = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Expediente_Estado_Asesor)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoExpedienteAsesor = ConstantesWeb.ValorConstanteUno
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_dFechaEncargoAsesor = Date.Now.Date
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoPagoAsesor = Types.ConvertNullInt32(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Pago_Asesor)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoPagoAsesor = Types.ConvertNullInt32(Enumeradores.TipoPagoAsesor.POR_HONORARIOS_ESPECIALES)
        Else
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE = Nothing
        End If
        Dim dt As DataTable
        Dim oBeAreaGestion_TipoExpediente_Instancia_ActoProcesal As New BeAreaGestion_TipoExpediente_Instancia_ActoProcesal
        Dim oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE As AreaGestion_TipoExpediente_Instancia_ActoProcesalBE
        oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE = oBeAreaGestion_TipoExpediente_Instancia_ActoProcesal.Detalle(Convert.ToInt32(vCadena))
        Dim intTipoActoProcesal As Integer = 0
        Dim intRequiereResolucion As Integer = 0
        If Not oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE Is Nothing Then
            intTipoActoProcesal = oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE.Tablc_iIdCodigoTipoActoProcesal
            intRequiereResolucion = oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE.Atapc_iIndRequiereResolucion
        End If
        oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
        dt = oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Listar(ConstantesWeb.ValorConstanteMenosUno, _
                            ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, _
                            ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno)
        Dim iIdAreaGestion_TipoExpediente_Instancia_Nueva As Integer = 0
        Dim iIdExpediente_AreaGestion_TipoExpediente_Instancia_Actual As Integer = 0
        If Not dt Is Nothing Then
            iIdAreaGestion_TipoExpediente_Instancia_Nueva = Convert.ToInt32(dt.Rows(ConstantesWeb.ValorConstanteCero).Item("InstanciaNueva".ToString()))
            iIdExpediente_AreaGestion_TipoExpediente_Instancia_Actual = Convert.ToInt32(dt.Rows(ConstantesWeb.ValorConstanteCero).Item("InstanciaActual".ToString()))
        End If
        '/***Cambiar Instancia
        Dim oExpediente_AreaGestion_TipoExpediente_InstanciaBE As New Expediente_AreaGestion_TipoExpediente_InstanciaBE
        'oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia = 1
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Expec_iIdExpediente = Convert.ToInt32(IdExpediente())
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia = iIdAreaGestion_TipoExpediente_Instancia_Nueva
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoInstancia = Enumeradores.Cabecera_Tabla_Tablas.Estado_Instancia
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoInstancia = ConstantesWeb.ValorConstanteUno
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoRegistro = Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession
        '/***Actualizar Instancia Anterior
        Dim oInstanciaActualBE As New Expediente_AreaGestion_TipoExpediente_InstanciaBE
        oInstanciaActualBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia = iIdExpediente_AreaGestion_TipoExpediente_Instancia_Actual
        oInstanciaActualBE.Expec_iIdExpediente = Convert.ToInt32(IdExpediente())
        oInstanciaActualBE.Tablc_iIdTablaCodigoEstadoInstancia = Enumeradores.Cabecera_Tabla_Tablas.Estado_Instancia
        oInstanciaActualBE.Tablc_iIdCodigoEstadoInstancia = ConstantesWeb.ValorConstanteDos
        oInstanciaActualBE.Eatic_iIdUsuarioModifica = HelperWeb.CuIdUsuarioInicioSession
        '***Actualizar el Estado del Expediente
        Dim oExpedienteBE As New ExpedienteBE
        oExpedienteBE.Expec_iIdExpediente = Convert.ToInt32(IdExpediente())

        oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente)
        '//MODIFICAR LINEA DE CODIGO
        oExpedienteBE.Tablc_iIdCodigoEstadoExpediente = ConstantesWeb.ValorConstanteUno
        oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
        oExpedienteBE.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
        oExpedienteBE.Expec_iIdUsuarioModifica = HelperWeb.CuIdUsuarioInicioSession
        oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Types.ConvertNullInt32(Me.ddlEntidadDependencia.SelectedValue)

        Dim retorno As Integer = 0
        retorno = oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, _
                oExpediente_AreaGestion_TipoExpediente_InstanciaBE, oInstanciaActualBE, oExpedienteBE, oExpediente_Asesor_AreaGestion_TipoExpedienteBE, _
                intTipoActoProcesal, intRequiereResolucion)
        If (retorno > 0) Then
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
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal As BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
        Dim oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE As Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE
        Dim iIdExpediente As Integer = Convert.ToInt32(IdExpediente())

        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE = New Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = Convert.ToInt32(IdExpedienteActoProcesal())
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlAsesor.SelectedValue)
        Dim vCadena As String = ConstantesWeb.VACIO
        Dim strCodigo As String = ConstantesWeb.VACIO
        strCodigo = Me.ddlActoProcesal.SelectedValue
        'If strCodigo.Length > ConstantesWeb.ValorConstanteCero Then
        Dim str() As String = strCodigo.Split(ConstantesWeb.CadenaCorte, ConstantesWeb.ValorConstanteTres, StringSplitOptions.RemoveEmptyEntries)
        'If (str.Length > 0) Then
        vCadena = str(ConstantesWeb.ValorConstanteCero).ToString()
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal = Convert.ToInt32(vCadena)
        'End If
        'Else
        '    Return
        'End If
        'oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal = Convert.ToInt32(Me.ddlActoProcesal.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlEntidadDependencia.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vNumeroDependencia = Convert.ToString(Me.ddlNumeroDependencia.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaActoProcesal = Convert.ToDateTime(Me.calFechaActoProcesal.Text)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia = Convert.ToInt32(Me.ddlInstancia.SelectedValue)
        '//***Campos adicionados***
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPerito = Types.ConvertNullInt32(Me.ddlPerito.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPeritaje = Types.ConvertNullInt32(Me.ddlPeritaje.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaPeritaje = Types.ConvertNullDateTime(Me.calFechaPeritaje.Text)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Ubigc_vIdDepartamento = Types.ConvertNullString(Me.ddlUbicacion.SelectedValue)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIndResultadoPeritaje = Types.ConvertNullInt32(Me.ddlResultadoPeritaje.SelectedValue)
        '//************************
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vObservacionActoProcesal = Convert.ToString(Me.txtObservacionActoProcesal.Text)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(ConstantesWeb.ValorConstanteUno)
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdUsuarioModifica = Convert.ToInt32(HelperWeb.CuIdUsuarioInicioSession)
        oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
        Dim oExpediente_Asesor_AreaGestion_TipoExpedienteBE As New Expediente_Asesor_AreaGestion_TipoExpedienteBE
        If Convert.ToInt32(Me.ddlPerito.SelectedValue) > 0 Then
            'oExpediente_Asesor_AreaGestion_TipoExpedienteBE.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente()
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Expec_iIdExpediente = Types.ConvertNullInt32(IdExpediente())
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente = Convert.ToInt32(Me.ddlPerito.SelectedValue)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_vNombreAbogado = Types.ConvertNullString(ConstantesWeb.VACIO)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoAsesor = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Expediente_Tipo_Asesor)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoAsesor = ConstantesWeb.ValorConstanteTres
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoExpedienteAsesor = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Expediente_Estado_Asesor)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoExpedienteAsesor = ConstantesWeb.ValorConstanteUno
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_dFechaEncargoAsesor = Date.Now.Date
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoPagoAsesor = Types.ConvertNullInt32(Enumeradores.Cabecera_Tabla_Tablas.Tipo_Pago_Asesor)
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoPagoAsesor = Types.ConvertNullInt32(Enumeradores.TipoPagoAsesor.POR_HONORARIOS_ESPECIALES)
        Else
            oExpediente_Asesor_AreaGestion_TipoExpedienteBE = Nothing
        End If
        Dim dt As DataTable
        Dim oBeAreaGestion_TipoExpediente_Instancia_ActoProcesal As New BeAreaGestion_TipoExpediente_Instancia_ActoProcesal
        Dim oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE As AreaGestion_TipoExpediente_Instancia_ActoProcesalBE
        oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE = oBeAreaGestion_TipoExpediente_Instancia_ActoProcesal.Detalle(Convert.ToInt32(vCadena)) 'Me.ddlActoProcesal.SelectedValue))
        Dim intTipoActoProcesal As Integer = 0
        Dim intRequiereResolucion As Integer = 0
        If Not oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE Is Nothing Then
            intTipoActoProcesal = oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE.Tablc_iIdCodigoTipoActoProcesal
            intRequiereResolucion = oAreaGestion_TipoExpediente_Instancia_ActoProcesalBE.Atapc_iIndRequiereResolucion
        End If
        oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
        dt = oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Listar(ConstantesWeb.ValorConstanteMenosUno, _
                            ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno, _
                            ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno)
        Dim iIdAreaGestion_TipoExpediente_Instancia_Nueva As Integer = 0
        Dim iIdExpediente_AreaGestion_TipoExpediente_Instancia_Actual As Integer = 0
        If Not dt Is Nothing Then
            iIdAreaGestion_TipoExpediente_Instancia_Nueva = Convert.ToInt32(dt.Rows(ConstantesWeb.ValorConstanteCero).Item("InstanciaNueva".ToString()))
            iIdExpediente_AreaGestion_TipoExpediente_Instancia_Actual = Convert.ToInt32(dt.Rows(ConstantesWeb.ValorConstanteCero).Item("InstanciaActual".ToString()))
        End If
        '/***Cambiar Instancia
        Dim oExpediente_AreaGestion_TipoExpediente_InstanciaBE As New Expediente_AreaGestion_TipoExpediente_InstanciaBE
        'oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia = 1
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Expec_iIdExpediente = Convert.ToInt32(IdExpediente())
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Ateic_iIdAreaGestion_TipoExpediente_Instancia = iIdAreaGestion_TipoExpediente_Instancia_Nueva
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoInstancia = Enumeradores.Cabecera_Tabla_Tablas.Estado_Instancia
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoInstancia = ConstantesWeb.ValorConstanteUno
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdTablaCodigoEstadoRegistro = Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
        oExpediente_AreaGestion_TipoExpediente_InstanciaBE.Eatic_iIdUsuarioRegistra = HelperWeb.CuIdUsuarioInicioSession
        '/***Actualizar Instancia Anterior
        Dim oInstanciaActualBE As New Expediente_AreaGestion_TipoExpediente_InstanciaBE
        oInstanciaActualBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia = iIdExpediente_AreaGestion_TipoExpediente_Instancia_Actual
        oInstanciaActualBE.Expec_iIdExpediente = Convert.ToInt32(IdExpediente())
        oInstanciaActualBE.Tablc_iIdTablaCodigoEstadoInstancia = Enumeradores.Cabecera_Tabla_Tablas.Estado_Instancia
        oInstanciaActualBE.Tablc_iIdCodigoEstadoInstancia = ConstantesWeb.ValorConstanteDos
        oInstanciaActualBE.Eatic_iIdUsuarioModifica = HelperWeb.CuIdUsuarioInicioSession
        '***Actualizar el Estado del Expediente
        Dim oExpedienteBE As New ExpedienteBE
        oExpedienteBE.Expec_iIdExpediente = Convert.ToInt32(IdExpediente())
        oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Expediente)
        '//MODIFICAR LINEA DE CODIGO
        oExpedienteBE.Tablc_iIdCodigoEstadoExpediente = ConstantesWeb.ValorConstanteUno
        oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(Enumeradores.Cabecera_Tabla_Tablas.Estado_Registro)
        oExpedienteBE.Tablc_iIdCodigoEstadoRegistro = ConstantesWeb.ValorConstanteUno
        oExpedienteBE.Expec_iIdUsuarioModifica = Types.ConvertNullInt32(HelperWeb.CuIdUsuarioInicioSession)
        oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Types.ConvertNullInt32(Me.ddlEntidadDependencia.SelectedValue)
        Dim retorno As Integer = 0
        retorno = oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Modificar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, _
                oExpediente_AreaGestion_TipoExpediente_InstanciaBE, oInstanciaActualBE, oExpedienteBE, oExpediente_Asesor_AreaGestion_TipoExpedienteBE, intTipoActoProcesal, intRequiereResolucion)

        If retorno > 0 Then
            Me.ltlMensaje.Text = Me.ActualizarVentanaPadre()
        End If
    End Sub

    Public Function ValidarCampos() As Boolean Implements IPaginaMantenimiento.ValidarCampos
        If (Me.txtObservacionActoProcesal.Text.Trim().Length = 0) Then
            Me.ltlMensaje.Text = HelperWeb.JsMensajeAlert(Me.rfvObservacionActoProcesa.ErrorMessage.ToString())
            Return False
        End If
        Return True
    End Function

#End Region

#Region "Metodos Privados"


    Private Function LlenarControlesFormulario() As Integer
        Dim oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE As Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal As New BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
        Dim iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal As Integer = Convert.ToInt32(IdExpedienteActoProcesal())
        oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE = oBeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Detalle(iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal)
        If Not (oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE Is Nothing) Then
            Dim vCadena As String = ConstantesWeb.VACIO
            Dim strCodigo As String = ConstantesWeb.VACIO

            Dim str() As String = Nothing
            Me.ddlActoProcesal.SelectedIndex = 0

            For i As Integer = 1 To Me.ddlActoProcesal.Items.Count - 1
                strCodigo = Me.ddlActoProcesal.Items(i).Value
                str = strCodigo.Split(ConstantesWeb.CadenaCorte, ConstantesWeb.ValorConstanteTres, StringSplitOptions.RemoveEmptyEntries)
                vCadena = str(ConstantesWeb.ValorConstanteCero)
                If Convert.ToInt32(vCadena) = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal.ToString() Then
                    Me.ddlActoProcesal.Items(0).Selected = False
                    Me.ddlActoProcesal.Items(i).Selected = True
                    Exit For
                End If
            Next
            Me.MostrarFilasModificar(Me.ddlActoProcesal.SelectedValue)
            'Me.ddlActoProcesal.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal.ToString()
            HelperWeb.SeleccionarItemComboWeb(Me.ddlAsesor, oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString())
            'Me.ddlAsesor.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString()
            HelperWeb.SeleccionarItemComboWeb(Me.ddlEntidadDependencia, oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString())
            'Me.ddlEntidadDependencia.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString()
            HelperWeb.SeleccionarItemComboWeb(Me.ddlNumeroDependencia, oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vNumeroDependencia.ToString())
            'Me.ddlNumeroDependencia.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vNumeroDependencia.ToString()
            HelperWeb.SeleccionarItemComboWeb(Me.ddlInstancia, oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia.ToString())
            'Me.ddlInstancia.SelectedValue = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia.ToString()

            Me.calFechaActoProcesal.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaActoProcesal.Date
            If oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPerito.HasValue Then
                'Me.ddlPerito.SelectedValue = Types.ConvertNullInt32(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPerito)
                HelperWeb.SeleccionarItemComboWeb(Me.ddlPerito, Types.ConvertNullInt32(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPerito))
                Me.LlenarComboPeritaje(Convert.ToInt32(Me.ddlPerito.SelectedValue))
                If oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPeritaje.HasValue Then
                    'Me.ddlPeritaje.SelectedValue = Types.ConvertNullInt32(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPeritaje)
                    HelperWeb.SeleccionarItemComboWeb(Me.ddlPeritaje, Types.ConvertNullInt32(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPeritaje))
                End If
                If oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaPeritaje.HasValue Then
                    Me.calFechaPeritaje.Text = Types.ConvertNullDateTime(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_dFechaPeritaje)
                End If
                If oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Ubigc_vIdDepartamento.Length > 0 Then
                    'Me.ddlUbicacion.SelectedValue = Types.ConvertNullString(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Ubigc_vIdDepartamento)
                    HelperWeb.SeleccionarItemComboWeb(Me.ddlUbicacion, Types.ConvertNullString(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Ubigc_vIdDepartamento))
                End If
                If oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIndResultadoPeritaje.HasValue Then
                    'Me.ddlResultadoPeritaje.SelectedValue = Types.ConvertNullInt32(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIndResultadoPeritaje)
                    HelperWeb.SeleccionarItemComboWeb(Me.ddlResultadoPeritaje, Types.ConvertNullInt32(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIndResultadoPeritaje))
                End If
            End If
            Me.txtObservacionActoProcesal.Text = oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_vObservacionActoProcesal.ToString()
            Return 1
        End If
        Return 0

    End Function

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
                Me.CargarModoPagina()
                ' Me.LlenarGrillaOrdenamientoPaginacion(Me.hGrillaColumnaOrdenamiento.Value, Convert.ToInt32(Me.hGrillaIndicePagina.Value))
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

    Private Sub OcultarCamposPeritaje(ByVal bool As Boolean)
        Me.filaPerito.Visible = bool
        Me.filaPeritaje.Visible = bool
        Me.filaFechaPeritaje.Visible = bool
        Me.filaUbicacion.Visible = bool
        Me.filaResultadoPeritaje.Visible = bool
    End Sub

    Protected Sub ddlPerito_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlPerito.SelectedIndexChanged

        Dim iIdPerito As Integer = Convert.ToInt32(Me.ddlPerito.SelectedValue)
        If iIdPerito > 0 Then
            Me.LlenarComboPeritaje(iIdPerito)
        End If
    End Sub

    Private Sub LlenarComboAsesorExpediente()
        Me.ddlAsesor.Items.Clear()
        Dim dt As New DataTable
        Dim oBeExpediente_Asesor_AreaGestion_TipoExpediente As New BeExpediente_Asesor_AreaGestion_TipoExpediente
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente())
        Dim iIdExpediente As Integer = Convert.ToInt32(IdExpediente())
        dt = oBeExpediente_Asesor_AreaGestion_TipoExpediente.Listar(-1, -1, iIdExpediente)
        If Not dt Is Nothing Then
            Me.ddlAsesor.DataSource = dt
            Me.ddlAsesor.DataValueField = Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString()
            Me.ddlAsesor.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        End If
        Me.ddlAsesor.DataBind()
    End Sub

    Private Sub LlenarComboActoProcesal()
        Me.ddlActoProcesal.Items.Clear()
        Dim dt As DataTable
        Dim oBeExpediente_AreaGestion_TipoExpediente_Instancia As New BeExpediente_AreaGestion_TipoExpediente_Instancia
        Dim oBeAreaGestion_TipoExpediente_Instancia_ActoProcesal As New BeAreaGestion_TipoExpediente_Instancia_ActoProcesal
        Dim iIdExpediente As Integer = Convert.ToInt32(IdExpediente())
        Dim iIdInstancia As Integer = 0
        dt = New DataTable
        dt = oBeExpediente_AreaGestion_TipoExpediente_Instancia.Listar(ConstantesWeb.ValorConstanteMenosUno, iIdExpediente, ConstantesWeb.ValorConstanteMenosUno)
        iIdInstancia = Convert.ToInt32(dt.Rows(ConstantesWeb.ValorConstanteCero).Item(Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.ateic_iIdAreaGestion_TipoExpediente_Instancia.ToString()))
        'Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente())
        dt = New DataTable
        dt = oBeAreaGestion_TipoExpediente_Instancia_ActoProcesal.Listar(ConstantesWeb.ValorConstanteMenosUno, iIdInstancia)
        If Not dt Is Nothing Then
            Me.ddlActoProcesal.DataSource = dt
            Me.ddlActoProcesal.DataValueField = "CodigoCombo".ToString() 'Enumeradores.colAreaGestion_TipoExpediente_Instancia_ActoProcesal.atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal.ToString() '"CodigoCombo".ToString()
            'Dim strCodigo As String = "ActoProcesal".ToString()
            'Dim val As String = ConstantesWeb.VACIO
            'Dim str() As String = strCodigo.Split(ConstantesWeb.CadenaCorte)
            'If (str.Length > 0) Then
            '    Val = str(3).ToString()
            'End If
            Me.ddlActoProcesal.DataTextField = "ActoProcesal".ToString() 'Corregir esta linea
        End If
        Me.ddlActoProcesal.DataBind()
        HelperWeb.ComboAddItemSeleccionarVacio(ddlActoProcesal)
    End Sub

    Private Sub LlenarComboEntidadDependencia()
        Me.ddlEntidadDependencia.Items.Clear()
        Dim dt As New DataTable
        Dim oBeEntidadDependencia_AreaGestion_TipoExpediente As New BeEntidadDependencia_AreaGestion_TipoExpediente
        Dim iIdAreaGestion_TipoExpediente As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente())
        dt = oBeEntidadDependencia_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, iIdAreaGestion_TipoExpediente, ConstantesWeb.ValorConstanteMenosUno)
        If Not dt Is Nothing Then
            Me.ddlEntidadDependencia.DataSource = dt
            Me.ddlEntidadDependencia.DataValueField = Enumeradores.colEntidadDependencia_AreaGestion_TipoExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString()
            Me.ddlEntidadDependencia.DataTextField = Enumeradores.colEntidadDependencia.entic_vNombreEntidadDependencia.ToString()
        End If
        Me.ddlEntidadDependencia.DataBind()
        HelperWeb.ComboAddItemSeleccionar(ddlEntidadDependencia)
    End Sub

    Private Sub LlenarComboNumeroDependencia()
        Me.ddlNumeroDependencia.Items.Clear()
        HelperWeb.ComboLlenarDatosNumeroDependencia(Me.ddlNumeroDependencia)
    End Sub

    Private Sub LlenarComboInstancia()
        Me.ddlInstancia.Items.Clear()
        Dim dt As New DataTable
        Dim oBeExpediente_AreaGestion_TipoExpediente_Instancia As New BeExpediente_AreaGestion_TipoExpediente_Instancia
        Dim iIdExpediente As Integer = Convert.ToInt32(IdExpediente())
        dt = oBeExpediente_AreaGestion_TipoExpediente_Instancia.Listar(ConstantesWeb.ValorConstanteMenosUno, iIdExpediente, ConstantesWeb.ValorConstanteMenosUno)
        If Not dt Is Nothing Then
            Dim dw As DataView
            dw = dt.DefaultView
            Dim filtro As String = Enumeradores.colExpediente_AreaGestion_TipoExpediente_Instancia.tablc_iIdCodigoEstadoInstancia.ToString()
            filtro += ConstantesWeb.SignoIGUAL
            filtro += ConstantesWeb.ValorConstanteUno.ToString()
            dw.RowFilter = filtro
            Me.ddlInstancia.DataSource = dw
            Me.ddlInstancia.DataValueField = Enumeradores.colExpediente_AreaGestion_TipoExpediente_Instancia.eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia.ToString()
            Me.ddlInstancia.DataTextField = "NombreInstancia".ToString()
        End If
        Me.ddlInstancia.DataBind()
    End Sub

    Private Sub MostrarNivelInstancia(ByVal iIdExpediente_AreaGestion_TipoExpediente_Instancia As Integer)
        Dim dt As New DataTable
        Dim oBeExpediente_AreaGestion_TipoExpediente_Instancia As New BeExpediente_AreaGestion_TipoExpediente_Instancia
        dt = oBeExpediente_AreaGestion_TipoExpediente_Instancia.Listar(iIdExpediente_AreaGestion_TipoExpediente_Instancia, ConstantesWeb.ValorConstanteMenosUno, ConstantesWeb.ValorConstanteMenosUno)
        If Not dt Is Nothing Then
            Me.lblNivelInstancia.Text = dt.Rows(0).Item("vNivelInstancia")
        End If

    End Sub

    Private Sub LlenarComboPerito()
        Me.ddlPerito.Items.Clear()
        Me.ddlPeritaje.Items.Clear()
        Dim dt As New DataTable
        Dim oBeAsesor_AreaGestion_TipoExpediente As New BeAsesor_AreaGestion_TipoExpediente
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente())
        dt = oBeAsesor_AreaGestion_TipoExpediente.Listar(ConstantesWeb.ValorConstanteMenosUno, iIdAreaGestionTipoExpediente, ConstantesWeb.ValorConstanteMenosUno)
        If Not dt Is Nothing Then
            Me.ddlPerito.DataSource = dt
            Me.ddlPerito.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()
            Me.ddlPerito.DataTextField = Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()
        End If
        Me.ddlPerito.DataBind()
        HelperWeb.ComboAddItemSeleccionar(ddlPerito)
    End Sub

    Private Sub LlenarComboPeritaje(ByVal iIdPerito As Integer)
        Me.ddlPeritaje.Items.Clear()
        Dim oListItem As ListItem
        Dim dt As New DataTable
        Dim oBeAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje As New BeAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje
        dt = oBeAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje.Listar(ConstantesWeb.ValorConstanteMenosUno, iIdPerito, ConstantesWeb.ValorConstanteMenosUno)
        If Not dt Is Nothing Then
            Me.ddlPeritaje.DataSource = dt
            Me.ddlPeritaje.DataValueField = Enumeradores.colAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje.aapec_iIdAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje.ToString()
            Me.ddlPeritaje.DataTextField = "DescripcionPeritaje".ToString()
        End If
        Me.ddlPeritaje.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.ValorConstanteMenosUno.ToString())
        Me.ddlPeritaje.Items.Insert(0, oListItem)
    End Sub

    Private Sub LlenarComboUbicacion()
        Me.ddlUbicacion.Items.Clear()
        Dim oListItem As ListItem
        Dim dt As New DataTable
        Dim oBeUbigeo As New BeUbigeo
        Dim iIdAreaGestionTipoExpediente As Integer = Convert.ToInt32(IdAreaGestionTipoExpediente())
        dt = oBeUbigeo.ListarDepartamentos(ConstantesWeb.VACIO)
        If Not dt Is Nothing Then
            Me.ddlUbicacion.DataSource = dt
            Me.ddlUbicacion.DataValueField = Enumeradores.colUbigeo.ubigc_vIdUbigeo.ToString()
            Me.ddlUbicacion.DataTextField = Enumeradores.colUbigeo.ubigc_vNombre_Ubigeo.ToString()
        End If
        Me.ddlUbicacion.DataBind()
        oListItem = New ListItem(ConstantesWeb.TextoSeleccionar, ConstantesWeb.VACIO.ToString())
        Me.ddlUbicacion.Items.Insert(0, oListItem)
    End Sub

    Private Sub LlenarComboResultadoPeritaje()
        Me.ddlResultadoPeritaje.Items.Clear()
        HelperWeb.ComboLlenarDatosResultadoProcesal(Me.ddlResultadoPeritaje)
    End Sub

    Protected Sub ddlActoProcesal_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlActoProcesal.SelectedIndexChanged
        'Me.pnlDetalle.Visible = True
        'Me.ModalPopupExtender1.Show()
        Dim val As String = ConstantesWeb.VACIO
        Dim strCodigo As String = Me.ddlActoProcesal.SelectedValue
        Me.MostrarFilasModificar(strCodigo)
    End Sub


    Private Sub MostrarFilasModificar(ByVal vActoProcesal As String)
        Dim val As String = ConstantesWeb.VACIO
        Dim strCodigo As String = vActoProcesal
        Dim str() As String = strCodigo.Split(ConstantesWeb.CadenaCorte, ConstantesWeb.ValorConstanteTres, StringSplitOptions.RemoveEmptyEntries)
        If (str.Length > 0) Then
            val = str(ConstantesWeb.ValorConstanteDos).ToString()
            If val = Enumeradores.Tipo_Peritaje.PeritajeDeParte Or val = Enumeradores.Tipo_Peritaje.PeritajeDeOficio Then
                Me.OcultarCamposPeritaje(True)
            Else
                Me.OcultarCamposPeritaje(False)
            End If
        End If
    End Sub

#Region "Funciones Recuperan Parametros"

    Private Function IdExpedienteActoProcesal() As Integer
        Dim Id As Integer = Me.Page.Request.Params(Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.ToString())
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

#End Region

    Private Function ActualizarVentanaPadre() As String
        Return HelperWeb.RefresRetornarJS_FunccionRefresPaginaPadre(Me.Page)
    End Function

#End Region


End Class
