Imports System

Public NotInheritable Class ConstantesWeb
    Public Shared ReadOnly ESPACIO As String = " "
    Public Shared ReadOnly EspacioEnBlancoHTML As String = "&nbsp;"
    Public Shared ReadOnly EspacioEnBlancoVS As String = " "
    Public Shared ReadOnly JsEventoOnBlur As String = "OnBlur"
    Public Shared ReadOnly JsEventoOnChange As String = "OnChange"
    Public Shared ReadOnly JsEventoOnClick As String = "OnClick"
    Public Shared ReadOnly JsEventoOndblclick As String = "Ondblclick"
    Public Shared ReadOnly JsEventoOnFocus As String = "OnFocus"
    Public Shared ReadOnly JsEventoOnKeydown As String = "OnKeydown"
    Public Shared ReadOnly JsEventoOnKeypress As String = "OnKeypress"
    Public Shared ReadOnly JsEventoOnKeyup As String = "OnKeyup"
    Public Shared ReadOnly JsEventoOnMouseDown As String = "OnMouseDown"
    Public Shared ReadOnly JsEventoOnMousemove As String = "OnMousemove"
    Public Shared ReadOnly JsEventoOnMouseout As String = "OnMouseout"
    Public Shared ReadOnly JsEventoOnMouseover As String = "OnMouseover"
    Public Shared ReadOnly JsEventoOnSubmit As String = "OnSubmit"
    Public Shared ReadOnly KEYMODOPAGINA As String = "Modo"
    Public Shared ReadOnly LINEA As String = "-"
    'Public Shared ReadOnly Palotes As String = "|"
    Public Shared ReadOnly SaltoLinea As String = System.Convert.ToChar(13) '& System.Convert.ToChar(10)
    Public Shared ReadOnly SEPARADOR As String = " " & System.Convert.ToChar(166) & " "
    Public Shared ReadOnly SEPARADORFECHA As String = "/"
    Public Shared ReadOnly SignoABREPARANTESIS As String = "("
    Public Shared ReadOnly SignoAMPERSON As String = "&"
    Public Shared ReadOnly SignoCIERRAPARANTESIS As String = ")"
    Public Shared ReadOnly SignoCOMA As String = ","
    Public Shared ReadOnly SignoCOMILLADOBLE As String = """"
    Public Shared ReadOnly SignoCOMILLASIMPLE As String = "'"
    Public Shared ReadOnly SignoDIFERENTEQUE As String = "<>"
    Public Shared ReadOnly SignoIGUAL As String = "="
    Public Shared ReadOnly SignoINTERROGACION As String = "?"
    Public Shared ReadOnly SignoLINEAVERTICAL As String = "|"
    Public Shared ReadOnly SignoGUIONBAJO As String = "_"

    Public Shared ReadOnly SignoMAS As String = "+"
    Public Shared ReadOnly SignoMAYOR As String = ">"
    Public Shared ReadOnly SignoMAYORIGUAL As String = ">="
    Public Shared ReadOnly SignoMENOR As String = "<"
    Public Shared ReadOnly SignoMENORIGUAL As String = "<="
    Public Shared ReadOnly SignoPORCENTAJE As String = "%"
    Public Shared ReadOnly SignoPUNTOYCOMA As String = ";"
    Public Shared ReadOnly SignoX As String = "X"
    Public Shared ReadOnly SignoPUNTO As String = "."
    Public Shared ReadOnly Tabulacion As String = System.Convert.ToChar(9)
    Public Shared ReadOnly TEXTOTOTAL As String = "TOTAL"
    Public Shared ReadOnly TotalRegistrosEncontrados As String = "Total Registros Encontrados: "
    Public Shared ReadOnly NumeroExpediente As String = "Numero de Expediente: "
    Public Shared ReadOnly VACIO As String = ""
    Public Shared ReadOnly VALORCERO As String = "0.00"
    Public Shared ReadOnly BotonPorDefectoPaginaWeb As String = "__EVENTTARGET"
    Public Shared ReadOnly TotalRegistrosCombo As String = "1000"
    Public Shared ReadOnly VALORVERDADERO As Boolean = True
    Public Shared ReadOnly VALORFALSO As Boolean = False

#Region "Contantes"
    Public Shared ReadOnly TextoNinguno As String = "Ninguno"
    Public Shared ReadOnly TextoSeleccionar As String = "-Seleccionar-"
    Public Shared ReadOnly TextoLibre As String = "<- LIBRES ->"
    Public Shared ReadOnly TextoTodos As String = "-Todos-"
    Public Shared ReadOnly TextoTodosRBL As String = "Todos"


    Public Shared ReadOnly ValorSeleccionar As String = "%%"
    Public Shared ReadOnly ValorLibre As String = "$%"
    Public Shared ReadOnly ValorTodos As String = "-1"
    Public Shared ReadOnly ValorNinguno As String = "0%"

    Public Shared ReadOnly FormatoNumerico1 As String = "###,###,###,##0"
    Public Shared ReadOnly FormatoNumerico2 As String = "###,###,###,##0.0"
    Public Shared ReadOnly FormatoNumerico3 As String = "###,###,###,##0.00"

    Public Shared ReadOnly FormatoFecha1 As String = "dd/MM/yyyy"
    Public Shared ReadOnly FormatoFecha2 As String = "yyyy-MM-dd"
    Public Shared ReadOnly FORMATOHORA1 As String = "HH:mm:ss"

    'Public Shared ReadOnly OrderCriterioASC As String = "ASC"
    'Public Shared ReadOnly OrderCriterioDESC As String = "DESC"

    Public Shared ReadOnly ColorItemGrillaSelect As String = "#ffffcc"
    Public Shared ReadOnly ColorItemGrillaNoSelect As String = "#ffffff"

    Public Shared ReadOnly FechaInicioBusqueda As String = "01/01/1901"
    Public Shared ReadOnly FechaFinBusqueda As String = "01/01/3000"

#End Region

    Public Shared ReadOnly SIMBOLOPUNTO As String = "."
    Public Shared ReadOnly SIGNOMICHI As String = "#"
    Public Shared ReadOnly VALORCONFIRMACIONREGISTRO As Integer = 1
    Public Shared ReadOnly FORMATODECIMAL2 As String = "##0.00"
    Public Shared ReadOnly FORMATODECIMAL3 As String = "##0.000"
    Public Shared ReadOnly FORMATODECIMAL4 As String = "#,###,###,##0.00"
    Public Shared ReadOnly FORMATODECIMAL5 As String = "# ### ### ### ##0"
    Public Shared ReadOnly FORMATODECIMAL6 As String = "# ### ### ##0.00"
    Public Shared ReadOnly FORMATOFECHA As String = "dddd MMM dd"
    Public Shared ReadOnly FORMATOFECHA3 As String = "dd-MM-yyyy"
    Public Shared ReadOnly FORMATOFECHA4 As String = "dd/MM/yyyy"
    Public Shared ReadOnly FORMATOFECHA5 As String = "dd/MM/yyyy HH:mm:ss"
    Public Shared ReadOnly FORMATOHORA As String = "HH:mm:ss"
    Public Shared ReadOnly FORMATOANNO As String = "yyyy"
    Public Shared ReadOnly ValorConstanteMenosUno As Integer = -1 'Numero Cero
    Public Shared ReadOnly ValorConstanteCero As Integer = 0 'Numero Cero
    Public Shared ReadOnly ValorConstanteUno As Integer = 1 ' Numero Uno
    Public Shared ReadOnly ValorConstanteDos As Integer = 2 ' Numero Dos
    Public Shared ReadOnly ValorConstanteTres As Integer = 3 ' Numero Tres
    Public Shared ReadOnly ValorConstanteCuatro As Integer = 4 ' Numero Cuatro
    Public Shared ReadOnly ValorConstanteCinco As Integer = 5
    Public Shared ReadOnly ValorConstanteSeis As Integer = 6
    Public Shared ReadOnly ValorConstanteSiete As Integer = 7
    Public Shared ReadOnly ValorConstanteOcho As Integer = 8


    Public Shared ReadOnly KeyWebCadenaConeccionBDSql As String = "CadenaConeccionBDSql"
    Public Shared ReadOnly EVENTOCLICK As String = "onclick"
    Public Shared ReadOnly EVENTODBLCLICK As String = "ondblclick"
    Public Shared ReadOnly EVENTOMOUSEDOWN As String = "onmousedown"
    Public Shared ReadOnly EVENTOONKEYDOWN As String = "onkeydown"
    Public Shared ReadOnly EVENTOONKEYUP As String = "onkeyup"
    Public Shared ReadOnly TIPOCURSORMANO As String = "'hand'"
    Public Shared ReadOnly EVENTOCLOSE As String = "window.close(); "

    Public Shared ReadOnly KEYQMENSAJEPAGINAERRROR As String = "MensajePaginaError"
    Public Shared ReadOnly URLPaginaEnConstruccion As String = "PaginaEnConstruccion.aspx"
    'Public Shared ReadOnly URLPaginaDefault As String = "/WebSilmax/Default.aspx"
    Public Shared ReadOnly OrdenamientoSortASC As String = "ASC"
    Public Shared ReadOnly OrdenamientoSortDESC As String = "DESC"
    Public Shared ReadOnly KeyControlLiteralNombre As String = "ltlMensaje"
    Public Shared ReadOnly MensajeError As String = "MensajeError"
    Public Shared ReadOnly CadenaCorte As String = "xlxlxl"
    Public Shared ReadOnly KEYSNOMBREARCHIVOEXPORTAR As String = "archivoExportar"


#Region "Constantes de Variables de Sesiones"
    Public Shared ReadOnly KEYSesionSORT As String = "SILMAX2009SesionSort"
    Public Shared ReadOnly KEYSesionDIRECCIONSORT As String = "SILMAX2009SessionDireccionSort"
    Public Shared ReadOnly KEYSesionSortAsc As String = "SILMAX2009SesionASC"
    Public Shared ReadOnly KEYSesionSortDesc As String = "SILMAX2009SesionDesc"
    Public Shared ReadOnly KEYSesionHistorialWebUrlControlsForms As String = "SILMAX2009HistorialWebUrlControlesFormulario"
    Public Shared ReadOnly KEYSesionHistorialWebControlsForms As String = "SILMAX2009HistorialWebControlesFormulario"
    Public Shared ReadOnly KEYSesionHistorialWebUrlPaginaAnterior As String = "SILMAX2009HistorialWebUrlPaginaAnterior"
    Public Shared ReadOnly KEYSesionSeleccionarRegionDepartProvLocalidad As String = "SILMAX2009SeleccionarRegionDepartProvLocalidad"
    Public Shared ReadOnly KEYSesionPasarelaObjetoEntreComponentesWebControl As String = "SILMAX2009PasarelaObjetoEntreComponentesWebControl"

#End Region

#Region "Constantes de Cultura"
    Public Shared ReadOnly CULTUREINFOEspanishPeru As String = "es-Pe"
    Public Shared ReadOnly CULTUREINFOFrenchFrance As String = "fr-FR"
#End Region

#Region "Configuracion"

    Public Enum ModoPagina
        Nuevo
        Modificar
        Consultar        
    End Enum

    Public Enum EventosJavaScript
        OnClick
        OnMouseDown
        OnMouseout
        OnMouseover
        OnMousemove
        Ondblclick
        OnKeydown
        OnKeypress
        OnKeyup
        OnChange
        OnFocus
        OnBlur
        SinEvento
    End Enum

    Public Enum GENValorNumeros
        Cero = 0
        Uno = 1
        Dos = 2
        Tres = 3
        Cuatro = 4
        Cinco = 5
        Seis = 6
        Siete = 7
        Ocho = 8
        Nueve = 9
    End Enum

    Public Enum GeneralColumnasTDias
        IdDia
        NombreDia
    End Enum

    Public Enum GeneralColumnasTMeses
        idMes
        NombreMes
    End Enum

    Public Enum GeneralColumnasTAnos
        idAno
        NombreAno
    End Enum

    Public Enum ExportarFormato
        Excel
        Word
        PDF
    End Enum

    Public Enum GeneralColumnasTHoras
        IdHora
        varHora
    End Enum

    Public Enum GeneralColumnasTMinutos
        IdMinuto
        varMinutos
    End Enum

    Public Enum GeneralValorProceso
        Exito = 1
        Fracaso = 0
    End Enum


    Public Enum CCTCombo
        intCodigo
        varCodigo
        varDescripcion
        varNombre
    End Enum

#End Region

#Region "Mensajes"
   
    Public Shared ReadOnly MensajeConfirmacionRegistro As String = "Se registro con exito..."
    Public Shared ReadOnly MensajeConfirmacionModifica As String = "Se modifico el registro con exito..."
    Public Shared ReadOnly MensajeConfirmacionElimina As String = "Se elimino el registro con exito..."

    Public Shared ReadOnly MensajeConfirmacionSeleccionaTipoProceso As String = "Seleccione tipo de proceso"
    Public Shared ReadOnly MensajeErrorException As String = "Se produjo un error en el servidor"

    Public Shared ReadOnly MensajeErrorElimina As String = "Se produjo un error al eliminar..."
    Public Shared ReadOnly MensajeErrorModifica As String = "Se produjo un error al modificar..."
    Public Shared ReadOnly MensajeErrorRegistra As String = "Se produjo un error al registrar..."

    Public Shared ReadOnly MensajeNombre As String = "MensajeAlerta"

    Public Shared ReadOnly MensajeSeleccioneRegistro As String = "Falta seleccionar un registro..."
    Public Shared ReadOnly MensajeSeleccioneTipoMedidaCautelar As String = "Falta seleccionar un Tipo de Medida Cautelar..."
    Public Shared ReadOnly MensajeSeleccioneTipoAsesor As String = "Falta seleccionar el Tipo de Asesor..."
    Public Shared ReadOnly MensajeSeleccioneAsesor As String = "Falta seleccionar el Asesor..."
    Public Shared ReadOnly MensajeSeleccioneEstadoAsesor As String = "Falta seleccionar el Estado del Asesor..."
    Public Shared ReadOnly MensajeSeleccioneFechaEncargo As String = "Falta seleccionar la Fecha de Encargo..."
    Public Shared ReadOnly MensajeConfirmaElimina As String = "Desea eliminar el registro?"
    Public Shared ReadOnly MensajeConfirmaAnulaPrefactura As String = "Desea ANULAR la Prefactura?"
    Public Shared ReadOnly MensajeErrorGrabarFraccionamiento As String = "La Suma de de los montos fraccionados es distinta al Monto Inicial"
    Public Shared ReadOnly MensajeAlertaProvision As String = "Para provisionar se tiene que ingresar una pretension"
    Public Shared ReadOnly MensajeAlertaPeriodo As String = "No se ha asignado un Periodo a este Tipo de Expediente"
    Public Shared ReadOnly MensajeProvisionExistente As String = "Tipo provision existente"
    Public Shared ReadOnly MensajeAlertaTipoCambio As String = "No se ha ingresado el tipo de cambio del dia"
    Public Shared ReadOnly MensajeExpedienteAcumulativoNo As String = "No Acumulado a Ningun Expediente"
    Public Shared ReadOnly MensajeExpedienteAcumulativoSi As String = "Acumulado a otros Expediente"

#End Region

    Public Shared ReadOnly KeyRefresPaginaParametro As String = "ParamRefrescarPaginaWeb"
    Public Shared ReadOnly SimaxVentaPupup As String = "FSILDetY"
    Public Shared ReadOnly RutaImagenesTabs As String = "~/Images/Controls/Tabs/"

#Region "Modalidad Egreso"

    Public Shared ReadOnly ME_ActuacionesPrefacturadas As String = "ACTUACIONES_PREFACTURADAS"
    Public Shared ReadOnly ME_EntregasRendirCuenta As String = "ENTREGAS_A_RENDIR_CUENTA"
    Public Shared ReadOnly ME_PagoVentanillaUnica As String = "PAGO_VENTANILLA_UNICA,_FONDO_FIJO_Y_REEMBOLSO"

    Public Enum TipoEgreso
        CAL
        COSTAS
        COSTOS
        HONORARIOS_DE_PERITO
        INTERESES
        MULTA
        PRINCIPAL
        TASAS
        TRANSACCIONES_EXTRAS
        Cedulas
        Fotocopias
    End Enum

#Region "Via Pago"
    Public Shared ReadOnly VP_FondoFijo As String = "FONDO_FIJO"
    Public Shared ReadOnly ME_Reembolso As String = "REEMBOLSO"
    Public Shared ReadOnly ME_VentanillaUnica As String = "VENTANILLA_UNICA"

#End Region

#Region "Tipo Honorario Especial"

    Public Enum TipoHonorarioEspecial
        POR_CONCEPTO = 1
        COMPLEJIDAD_DE_EXPEDIENTE = 2
        PROCESOS_INICIADOS_EN_EL_MES = 3
        PROCESOS_EN_GIRO_EN_EL_MES = 4
    End Enum

#End Region

#End Region


End Class

