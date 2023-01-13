using System;
using System.Collections.Generic;
using System.Text;

namespace SILMAX.Common
{
    public class Enumeradores
    {

        /// <summary>
        /// Define que tipo de combo es el combo, para agregar un Item mas
        /// Autor: Gustavo Cuentas
        /// </summary>
        public enum TipoCombo
        {
          ComboTodos,
          ComboSeleccion
        }

        /// <summary>
        /// Define el tipo de tabla que se va a utilizar
        /// Autor: Gustavo Cuentas
        /// </summary>
        public enum TablasCabecera
        {
            ESTADO_REGISTRO = 1,
            AREAS = 5,
            TIPO_EXPEDIENTE = 6
        }



        #region "Columnas Tablas"


        public enum AreaGestion
        {
            AREA_CIVIL = 1,
            AREA_LABORAL = 2,
            AREA_PENAL = 3,
            AREA_ADMINISTRATIVO = 4,
            AREA_TELECOMUNICACIONES = 5,
        }

        public enum TipoExpediente
        {
            EXPEDIENTE_CIVIL = 1,
            EXPEDIENTE_PENAL = 2,
            EXPEDIENTE_LABORAL = 3,
            EXPEDIENTE_ADMINISTRATIVO = 4,
            EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL = 5,
            EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL = 6,
            EXPEDIENTE_DE_CONCILIACION = 7,
            EXPEDIENTE_DE_ARBITRAJE = 8,
            EXPEDIENTE_COACTIVO = 9,           
            EXPEDIENTE_CIVIL_AMPARO = 10,
            EXPEDIENTE_CIVIL_CONTENCIOSO = 11,
        }

        public enum AreaGestionTipoExpediente
        {
            AREA_CIVIL_EXPEDIENTE_CIVIL = 1,
            AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_EXTRAJUDICIAL = 2,
            AREA_CIVIL_EXPEDIENTE_DE_DANOS_A_LA_PLANTA_JUDICIAL = 3,
            AREA_CIVIL_EXPEDIENTE_DE_CONCILIACION = 4,
            AREA_CIVIL_EXPEDIENTE_DE_ARBITRAJE = 5,
            AREA_LABORAL_EXPEDIENTE_ADMINISTRATIVO = 6,
            AREA_LABORAL_EXPEDIENTE_CIVIL_CONTENCIOSO = 7,
            AREA_LABORAL_EXPEDIENTE_CIVIL_AMPARO = 8,
            AREA_LABORAL_EXPEDIENTE_LABORAL = 9,
            AREA_ADMINISTRATIVO_EXPEDIENTE_ADMINISTRATIVO = 10,
            AREA_ADMINISTRATIVO_EXPEDIENTE_COACTIVO = 11,
            AREA_ADMINISTRATIVO_EXPEDIENTE_CIVIL_CONTENCIOSO = 12,
            AREA_PENAL_EXPEDIENTE_PENAL = 13,
            AREA_TELECOMUNICACIONES_EXPEDIENTE_ADMINISTRATIVO = 14,
            AREA_TELECOMUNICACIONES_EXPEDIENTE_CIVIL_CONTENCIOSO = 15,
            AREA_TELECOMUNICACIONES_EXPEDIENTE_DE_ARBITRAJE = 16,
        }

        public enum Tipo_Peritaje
        {
            PeritajeDeParte = 4,
            PeritajeDeOficio = 5,
        }

        public enum Tipo_Egreso
        {
            CAL = 1,
            COSTAS = 2,
            COSTOS = 3,
            HONORARIOS_DE_PERITO = 4,
            INTERESES = 5,
            MULTA = 6,
            PRINCIPAL = 7,
            TASAS = 8,
            TRANSACCIONES_EXTRAS = 9,
            Cedulas = 10,
            Fotocopias = 11,
            //SE AGREGO
            ENTREGAS_A_RENDIR_CUENTA=12,                 
            PAGO_VENTANILLA_UNICA_FONDO_FIJO_Y_REEMBOLSO=3,
        }

        public enum Tipos_Actos_Procesales
        {
            CAMBIA_INSTANCIA_PREFACTURABLE = 1,
            CAMBIA_INSTANCIA_NO_PREFACTURABLE = 2,
            NO_CAMBIA_INSTANCIA_PREFACTURABLE = 3,
            NO_CAMBIA_INSTANCIA_NO_PREFACTURABLE = 4,
            CAMBIA_ESTADO_PREFACTURABLE = 5,
            CAMBIA_ESTADO_NO_PREFACTURABLE = 6,
        }

        public enum Tipo_Persona_Empresa
        {
            Natural = 1,
            Juridica = 2,
            EmpresaDelGrupo = 3,
        }

        public enum Tipo_Provision
        {
            Posible = 1,
            Probable = 2,
            Remoto = 3,
        }

        public enum Tipo_Medida_Cautelar
        {
            Innovativas = 1,
            No_Innovativas = 2,
            Embargos = 3,
        }

        public enum Tipo_Objeto_Embargo
        {
            Dinero_A_Favor = 1,
            Bienes_A_Favor = 2,
            Bienes_En_Contra = 3,
        }

        public enum Cabecera_Tabla_Tablas
        {
            Estado_Registro = 1, // Estado del registro
            Dias_Semana = 2, //Dias de la semana
            Meses_Ano = 3, // Mes del Año
            Asunto = 4,
            Area_Gestion = 5,
            Tipo_Expediente = 6,
            Tipo_Litigante = 7,
            Actos_Procesales = 8,
            Via_Procedimental = 9,
            Tipo_Moneda = 10,
            Tipo_Egreso = 11,
            Tipo_Modalidad = 12,
            Tipo_ActoProcesal = 13,
            Forma_Pago = 14,
            Tipo_MedidaCauterlar = 15,
            Condicion_Embargo = 16,
            Objeto_Embargo = 17,
            Pretension = 18,
            Excepcion = 19,
            Garantias = 20,
            Provision = 21,
            Tipo_Empresa = 22,
            Estado_Expediente = 23,
            Resolucion_Excepcion = 24,
            Entidad_Financiera = 25,
            Documento_Pago = 26,
            Via_Pago = 27,
            Tipo_Resolucion = 28,
            Resultado_Procesal = 29,
            Resultado_Real = 30,
            Estado_Pago = 31,
            Prefactura = 32,
            Relevancia = 33,
            Documento_Identidad = 34,
            Estado_Tipo_Cambio = 35,
            Tipo_Embargo = 36,
            Embargo_Aplicado = 37,
            Tipo_Periodo = 38,
            Estado_Periodo = 39,
            Expediente_Tipo_Asesor = 40,
            Expediente_Estado_Asesor = 41,
            Expediente_Estado_Periodo = 42,
            HonorarioEspecial = 43,
            Instancias = 44,
            Tipo_Entidad_Dependencia = 45,
            Tipo_Ingreso = 46,
            Area_Traslado = 48,
            Empresa_Contrata = 49,
            Estado_Instancia = 50,
            Forma_Finalizacion = 51,
            Peritaje = 52,
            Tipo_Pago_Asesor = 53,
            Estado_Prefactura = 54,
            Consultas_Generales = 56,
            Reportes_Comite = 57,
            Tipo_Marca = 58,
            Clase_Marca = 59,
            Ambito = 60,
            Grupo_Egreso = 61,
            Cuadro_Tasa = 62,
            Concepto_Egreso = 63,   
            Pena = 64,
            Nivel_Instancia = 65,
            UIT = 66,
            Estado_Nota = 68,
            Tipo_Nota = 69,
            Centros_Recaudacion = 70,
        }

        public enum TipoPagoAsesor
        {
            POR_TABLAS = 1,
            POR_HONORARIOS_ESPECIALES = 2,
        }

        public enum TextoMostrarCombo
        {
            Ninguno = 0,
            Seleccionar = 1,
            Todos = 2,
            Libre = 3
        }

        public enum Moneda
        {
            Soles = 1,
            Dolares = 2,
            Euros = 3
        }

        public enum TipoResolucion
        {
            Auto = 1,
            AuntoFinProceso = 2,
            Decreto = 3,
            Sentencia = 4
        }

        public enum ResolucionConsentida
        {
            Si = 1,
            No = 2
        }

        public enum TablaTipoLitigante
        {
            Demandante = 1,
            Demandado = 2,
            /*Solicitante = 3,
            Emplazado = 4,
            Denunciante = 5,
            Denunciado = 6,*/
            EmpresaQueFactura = 3,
            /*Ejecutantes = 8, 
            Obligados = 9,
            TipoEjecutor = 10,*/
        }

        public enum TablaTipoEjecutorCoactivo
        {
            EjecutorCoactivo = 1,
            AuxiliarCoactivo = 2,
        }

        public enum TablaEstadoAsesor
        {
            AsesorActivo = 1,
            AsesorCesado = 2,
        }

        public enum TipoDeEmbargos
        {
            Bancos = 1,
            CentrosDeRecaudacion = 2,
            Clientes = 3,
            MontosDuplicados,
        }

        public enum TablaTipoAsesor
        {
            AsesorEncargado = 1,
            AsesorDeApoyo = 2,
            Perito = 3,
        }

        #endregion

        #region "Expedientes"

        public enum colAreaGestion_TipoExpediente_CamposReporte
        {
            atcrc_iIdAreaGestion_TipoExpediente_CamposReporte,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoCampoReporte,
            tablc_iIdCodigoCampoReporte,
            atcrc_vCampoReporte,
            tablc_TablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atcrc_iIdUsuarioRegistra,
            atcrc_dFechaRegistra,
            atcrc_iIdUsuarioModifica,
            atcrc_dFechaModifica,
            atcrc_iIdUsuarioElimina,
            atcrc_dFechaElimina,

        }

        public enum colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros
        {
            ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros,
            ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso,
            ettcc_nMontoPago,
            ettcc_dFechaVencimiento,
            ettcc_dFechaPago,
            tablc_iIdTablaCodigoDocumentoPago,
            tablc_iIdCodigoDocumentoPago,
            ettcc_vNumeroDocumento,
            ticac_iIdTipoCambio,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            ettcc_vNumeroAbono,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            ettcc_iIdUsuarioRegistra,
            ettcc_dFechaRegistra,
            ettcc_iIdUsuarioModifica,
            ettcc_dFechaModifica,
            ettcc_iIdUsuarioElimina,
            ettcc_dFechaElimina,
        }

        public enum colExpediente_AreaGestion_TipoExpediente_Instancia
        {
            eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia,
            expec_iIdExpediente,
            ateic_iIdAreaGestion_TipoExpediente_Instancia,
            tablc_iIdTablaCodigoEstadoInstancia,
            tablc_iIdCodigoEstadoInstancia,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            eatic_iIdUsuarioRegistra,
            eatic_dFechaRegistra,
            eatic_iIdUsuarioModifica,
            eatic_dFechaModifica,
            eatic_iIdUsuarioElimina,
            eatic_dFechaElimina,
        }

        public enum colAreaGestion_TipoExpediente_TipoIngreso
        {
            attic_iIdAreaGestion_TipoExpediente_TipoIngreso,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoTipoIngreso,
            tablc_iIdCodigoTipoIngreso,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            attic_iIdUsuarioRegistra,
            attic_dFechaRegistra,
            attic_iIdUsuarioModifica,
            attic_dFechaModifica,
            attic_iIdUsuarioElimina,
            attic_dFechaElimina,
        }

        public enum colExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso
        {
            ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso,
            eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente,
            expec_iIdExpediente,
            attic_iIdAreaGestion_TipoExpediente_TipoIngreso,
            tablc_iIdTablaCodigoDocumentoPago,
            tablc_iIdCodigoDocumentoPago,
            ettic_vNumeroDocumento,
            ettic_nMontoIngreso,
            ticac_iIdTipoCambio,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            ettic_nMontoIngresoSoles,
            ettic_nMontoIngresoDolares,
            ettic_dFechaIngreso,
            ettic_dFechaConsignacion,
            ettic_dFechaEndose,
            ettic_dFechaRecojoCertificado,
            ettic_dFechaDeposito,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            ettic_iIdUsuarioRegistra,
            ettic_dFechaRegistra,
            ettic_iIdUsuarioModifica,
            ettic_dFechaModifica,
            ettic_iIdUsuarioElimina,
            ettic_dFechaElimina

        }

        public enum colExpediente_AreaGestion_TipoExpediente_Excepcion
        {
            eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion,
            ateec_iIdAreaGestion_TipoExpediente_Excepcion,
            expec_iIdExpediente,
            eatec_dFechaExcepcion,
            eatec_dFechaAbsolucion,
            tablc_iIdTablaCodigoResolucionExcepcion,
            tablc_iIdCodigoResolucionExcepcion,
            eatec_vNumeroResolucion,
            eatec_iIndPresentaApelacion,
            eatec_iIndPresentaDefensa,
            eatec_dFechaPresentaDefensa,
            eatec_vObservacionExcepcion,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            eatec_iIdUsuarioRegistra,
            eatec_dFechaRegistra,
            eatec_iIdUsuarioModifica,
            eatec_dFechaModifica,
            eatec_iIdUsuarioElimina,
            eatec_dFechaElimina
        }

        public enum colExpediente_AreaGestion_TipoExpediente_Garantia
        {
            eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia,
            ategc_iIdAreaGestion_TipoExpediente_Garantia,
            expec_iIdExpediente,
            eatgc_vNumeroFianza,
            eatgc_nMontoFianza,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            eatgc_dFechaVencimientoFianza,
            tablc_iIdTablaCodigoEntidadFinanciera,
            tablc_iIdCodigoEntidadFinanciera,
            eatg_vCondicionFianza,
            ticac_iIdTipoCambio,
            eatgc_nMontoFianzaSoles,
            eatgc_nMontoFianzaDolares,
            tablc_iIdTablaEstadoRegistro,
            tablc_iIdEstadoRegistro,
            eatgc_iIdUsuarioRegistra,
            eatgc_dFechaRegistra,
            eatgc_iIdUsuarioModifica,
            eatgc_dFechaModifica,
            eatgc_iIdUsuarioElimina,
            eatgc_dFechaElimina
        }

        public enum colExpediente_AreaGestion_TipoExpediente_MedidaCautelar
        {
            eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar,
            expec_iIdExpediente,
            atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar,
            eatmc_vDescripcion,
            eatmc_dFechaMedidaCautelar,
            eatmc_vObservacion,
            tablc_iIdTablaCodigoObjetoEmbargo,
            tablc_iIdCodigoObjetoEmbargo,
            tablc_iIdCodigoTablaTipoEmbargo,
            tablc_iIdCodigoTipoEmbargo,
            tablc_iIdTablaCodigoEmbargoAplicado,
            tablc_iIdCodigoEmbargoAplicado,
            eatmc_dFechaOdenamiento,
            eatmc_nMontoOrdenado,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            ticac_iIdTipoCambio,
            eatmc_nMontoOrdenadoSoles,
            eatmc_nMontoOrdenadoDolares,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            eatmc_iIdUsuarioRegistra,
            eatmc_dFechaRegistra,
            eatmc_iIdUsuarioModifica,
            eatmc_dFechaModifica,
            eatmc_iIdUsuarioElimina,
            eatmc_dFechaElimina,

        }

        public enum colExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento
        {
            eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento,
            eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar,
            tablc_iIdTablaCodigoCondicionEmbargo,
            tablc_iIdCodigoCondicionEmbargo,
            eatfc_nMonto,
            eatfc_nMontoSoles,
            eatfc_nMontoDolares,
            eatfc_dFechaEjecucion,
            tablc_iIdTablaCodigoEntidadFinanciera,
            tablc_iIdCodigoEntidadFinanciera,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            eatfc_iIdUsuarioRegistra,
            eatfc_dFechaRegistra,
            eatfc_iIdUsuaioModifica,
            eatfc_dFechaModifica,
            eatfc_iIdUsuarioElimina,
            eatfc_dFechaElimina,
            ticac_iIdTipoCambio,
            CondicionEmbargo,
            EntidadFinanciera
        }

        public enum colExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
        {
            eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso,
            expec_iIdExpediente,
            atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso,
            tablc_iIdTablaCodigoViaPago,
            tablc_iIdCodigoViaPago,
            tablc_iIdTablaCodigoDocumentoPago,
            tablc_iIdCodigoDocumentoPago,
            eamec_vNumeroDocumento,
            eamec_nMontoEgreso,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            tablc_iIdTablaCodigoEstadoPago,
            tablc_iIdCodigoEstadoPago,
            eamec_dFechaLiquidacionPago,
            ticac_iIdTipoCambio,
            eamec_nMontoEgresoSoles,
            eamec_nMontoEgresoDolares,
            eamec_vChequeEmitidoA,
            eamec_dFechaChequeEmitido,
            eamec_vObservacionEgreso,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            eamec_iIdUsuarioRegistra,
            eamec_dFechaRegistra,
            eamec_iIdUsuarioModifica,
            eamec_dFechaModifica,
            eamec_iIdUsuarioElimina,
            eamec_dFechaElimina,
            tablc_iIdTablaCodigoUIT,
            tablc_iIdCodigoUIT,
            eamec_nPorcentajeUIT,
            eamec_dFechaEgreso,
            tablc_iIdTablaCodigoFormaPago,
            tablc_iIdCodigoFormaPago,
            eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente,
            atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso,
            atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa,
            agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto,
        }

        public enum colExpediente_AreaGestion_TipoExpediente_Pretension
        {
            eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension,
            expec_iIdExpediente,
            agtpc_iIdAreaGestion_TipoExpediente_Pretension,
            eatpc_nMontoPretension,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            ticac_iIdTipoCambio,
            eatpc_nMontoPretensionSoles,
            eatpc_nMontoPretensionDolares,
            eatpc_vObservacionPretension,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            eatpc_iIdUsuarioRegistra,
            eatpc_dFechaRegistra,
            eatpc_iIdUsuarioModifica,
            eatpc_dFechaModifica,
            eatpc_iIdUsuarioElimina,
            eatpc_dFechaElimina,
            vPretension
        }

        public enum colExpediente_AreaGestion_TipoExpediente_Pretension_Provision
        {
            eappc_iIdExpediente_AreaGestion_TipoExpediente_Pretension_Provision,
            eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension,
            peatc_iIdPeriodo_AreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoTipoProvision,
            tablc_iIdCodigoProvision,
            eappc_nMontoProvision,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            ticac_iIdTipoCambio,
            eappc_nMontoProvisionSoles,
            eappc_nMontoProvisionDolares,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            eappc_iIdUsuarioRegista,
            eappc_dFechaRegistra,
            eappc_iIdUsuarioModifica,
            eappc_dFechaModifica,
            eappc_iIdUsuarioElimina,
            eappc_dFechaElimina,
            eappc_iIndContingencia,
            eappc_nPorcentaje,
            eappc_iIndPrescripcion,
            eappc_nPorcentajePrescripcion,
            eappc_iIndOverridePretension,
            eappc_iIndRelevanciaProvision,
            eappc_iIdUsuarioGeneraProvision,
            eappc_dFechaGeneraProvision,
            eappc_nProvisionInteres,
        }

        public enum colExpediente_Asesor_AreaGestion_TipoExpediente
        {
            eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente,
            expec_iIdExpediente,
            aagtc_iIdAsesor_AreaGestion_TipoExpediente,
            eaatc_vNombreAbogado,
            tablc_iIdTablaCodigoTipoAsesor,
            tablc_iIdCodigoTipoAsesor,
            tablc_iIdTablaCodigoEstadoExpedienteAsesor,
            tablc_iIdCodigoEstadoExpedienteAsesor,
            eaatc_dFechaEncargoAsesor,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            eaatc_iIdUsuarioRegistra,
            eaatc_dFechaRegistra,
            eaatc_iIdUsuarioModifica,
            eaatc_dFechaModifica,
            eaatc_iIdUsuarioElimina,
            eaatc_dFechaElimina,
            EstadoAsesor,
            eaatc_dFechaEncargoAsesorNumerico,
            tablc_iIdTablaCodigoTipoPagoAsesor,
            tablc_iIdCodigoTipoPagoAsesor,
            Tablc_vDescripcion,
            Tablc_vDescripcionTipoPago,
        }

        public enum colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
        {
            eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal,
            eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente,
            atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal,
            eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente,
            eatac_vNumeroDependencia,
            eatac_dFechaActoProcesal,
            eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia,
            eatac_iIdPerito,
            eatac_iIdPeritaje,
            eatac_dFechaPeritaje,
            ubigc_vIdDepartamento,
            eatac_iIndResultadoPeritaje,
            eatac_vObservacionActoProcesal,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            eatac_iIdUsuarioRegistra,
            eatac_dFechaRegistra,
            eatac_iIdUsuarioModifica,
            eatac_dFechaModifica,
            eatac_iIdUsuarioElimina,
            eatac_dFechaElimina,
        }

        public enum colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento
        {
            eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento,
            eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial,
            eahfc_vNumeroCT,
            eahfc_vNumeroFile,
            tablc_iIdTablaCodigoDocumentoPago,
            tablc_iIdCodigoDocumentoPago,
            eahfc_vNumeroDocumento,
            eahfc_dFechaDocumento,
            eahfc_nMontoPago,
            eahfc_dFechaPago,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            ticac_iIdTipoCambio,
            eahfc_vCondicionPago,
            eahfc_nMontoPagoSoles,
            eahfc_nMontoPagoDolares,
            patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago,
            tablc_iIdTablaCodigoEstadoPago,
            tablc_iIdCodigoEstadoPago,
            eahfc_vNumeroCarta,
            eahfc_dFechaCarta,
            eahfc_nMontoCarta,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoRegistro,
            eahfc_iIdUsuarioRegistra,
            eahfc_dFechaRegistra,
            eahfc_iIdUsuarioModifica,
            eahfc_dFechaModifica,
            eahfc_iIdUsuarioElimina,
            eahfc_dFechaElimina,
            eahfc_vMoneda,
            eahfc_vEstadopago
        }

        public enum colExpediente_Litigante
        {
            exlic_iIdExpediente_Litigante,
            expec_iIdExpediente,
            peemc_iIdPersonaEmpresa,
            atelc_iIdAreaGestion_TipoExpediente_Litigante,
            tablc_iIdTablaCodigoContrata,
            tablc_iIdCodigoContrata,
            exlic_iIndTerceroResponsable,
            exlic_vObservaciones,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            exlic_iIdUsuarioRegistra,
            exlic_dFechaRegistra,
            exlic_iIdUsuarioModifica,
            exlic_dFechaModifica,
            exlic_iIdUsuarioElimina,
            exlic_dFechaElimina
        }

        public enum colExpediente_Seguimiento
        {
            exsec_iIdExpediente_Seguimiento,
            expec_iIdExpediente,
            exsec_dFechaSeguimiento,
            exsec_vDescripcionSeguimiento,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            exsec_iIdUsuarioRegistra,
            exsec_dFechaRegistra,
            exsec_iIdUsuarioModifica,
            exsec_dFechaModifica,
            exsec_iIdUsuarioElimina,
            exsec_dFechaElimina
        }

        public enum colExpediente
        {
            expec_iIdExpediente,
            aatec_iIdAsunto_AreaGestion_TipoExpediente,
            agtec_iIdAreaGestion_TipoExpediente,
            agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental,
            eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente,
            expec_iIdExpedienteAcumula,
            expec_iIdExpedienteCoactivo,
            expec_iIdExpedienteOrigen,
            expec_vIdCodigoSilmax,
            expec_vNumeroExpediente,
            expec_vNumeroExpediente_Anterior,
            expec_dFechaIngreso,
            expec_dFechaNotificacion,
            tablc_iIdTablaCodigoRelevancia,
            tablc_iIdCodigoRelevancia,
            regic_vIdRegion,
            ubigc_vIdDepartamento,
            ubigc_vIdProvincia,
            ubigc_vIdDistrito,
            expec_vNumeroSiniestro,
            expec_dFechaSiniestro,
            expec_vLugarSiniestro,
            tablc_iIdTablaCodigoAreaTraslado,
            tablc_iIdCodigoAreaTraslado,
            expec_vObservacionExpediente,
            tablc_iIdTablaCodigoEstadoExpediente,
            tablc_iIdCodigoEstadoExpediente,
            expec_vEjecutorCoactivo,
            expec_vTitularCobranza,
            expec_vAuxiliarCoactivo,
            expec_vEntidadDelegada,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            expec_iIdUsuarioRegistra,
            expec_dFechaRegistra,
            expec_iIdUsuarioModifica,
            expec_dFechaModifica,
            expec_iIdUsuarioElimina,
            expec_dFechaElimina,
            eatpc_nMontoPretension,
            eatpc_nMontoPretensionMoneda,
            tablc_iIdTablaCodigoTipoMarca,
            tablc_iIdCodigoTipoMarca,
            expec_vDescripcionMarca,
            tablc_iIdTablaCodigoClaseMarca,
            tablc_iIdCodigoClaseMarca,
            expec_vTitularMarca,
            expec_vUsuarioMarca,
            expec_vNumeroCertificado,
            expec_dFechaVigenciaRegistro,
            tablc_iIdTablaCodigoAmbito,
            tablc_iIdCodigoAmbito,
        }

        public enum colExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion
        {
            etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion,
            eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal,
            attrc_iIdAreaGestion_TipoExpediente_TipoResolucion,
            atarc_dFechaResolucion,
            atarc_dFechaNotificacion,
            atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal,
            tablc_iIdTablaCodigoResultadoReal,
            tablc_iIdCodigoResultadoReal,
            etarc_nMontoSentencia,
            ticac_iIdTipoCambio,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            etarc_nMontoSentenciaSoles,
            etarc_nMontoSentenciaDolares,
            etarc_iIndMontoCuantificable,
            etarc_iIndResolucionConsentida,
            etarc_iIndApelacion,
            etarc_dFechaApelacion,
            atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion,
            etarc_dFechaVerificacion,
            etarc_dFechaArchivamiento,
            etarc_vObservacionResolucion,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            etarc_iIdUsuarioRegistra,
            etarc_dFechaRegistra,
            etarc_iIdUsuarioModifica,
            etarc_dFechaModifica,
            etarc_iIdUsuarioElimina,
            etarc_dFechaElimina,
            tablc_iIdTablaCodigoPena,
            tablc_iIdCodigoPena,
            etarc_vNumeroResolucion,
            etarc_vresultadoreal,
        }

        public enum colExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial
        {
            eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial,
            eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente,
            eahec_vConcepto,
            eahec_iIdTablaCodigoHonorarioEspecial,
            eahec_iIdCodigoHonorarioEspecial,
            tablc_iIdTablaCodigoFormaPago,
            tablc_iIdCodigoFormaPago,
            eahec_nMontoAcordado,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            eahec_dFechaAcuerdo,
            eahec_nMontoAcordadoSoles,
            eahec_nMontoAcordadoDolares,
            eahec_vCondicionPago,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoRegistro,
            eahec_iIdUsuarioRegistra,
            eahec_dFechaRegistra,
            eahec_iIdUsuarioModifica,
            eahec_dFechaModifica,
            eahec_iIdUsuarioElimina,
            eahec_dFechaElimina,
            eahec_vBloqueHonorarioEspecial,
            eahfc_nMontoPago
        }

        public enum colAsunto
        {
            aatec_iIdAsunto_AreaGestion_TipoExpediente,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoAsunto,
            tablc_iIdCodigoAsunto,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            aatec_iIdUsuarioRegistra,
            aatec_dFechaRegistra,
            aatec_iIdUsuarioModifica,
            aatec_dFechaModifica,
            aatec_iIdUsuarioElimina,
            aatec_dFechaElimina,
            tablc_vDescripcion,

        }

        #endregion

        #region "Configuracion"

        public enum colAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje
        {
            aapec_iIdAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje,
            aagtc_iIdAsesor_AreaGestion_TipoExpediente,
            atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal,
            tablc_idTablaCodigoPeritaje,
            tablc_iIdCodigoPeritaje,
            tabllc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            aapec_iIdUsuarioRegista,
            aapec_dFechaRegistra,
            aapec_iIdUsuarioModifica,
            aapec_dFechaModifica,
            aapec_iIdUsuarioElimina,
            aapec_dFechaElimina,

        }

        public enum colAreaGestion_TipoExpediente
        {
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoAreaGestion,
            tablc_iIdCodigoAreaGestion,
            tablc_iIdTablaCodigoTipoExpediente,
            tablc_iIdCodigoTipoExpediente,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            agtec_iIdUsuarioRegistra,
            agtec_dFechaRegistra,
            agtec_iIdUsuarioModifica,
            agtec_dFechaModifica,
            agtec_iIdUsuarioElimina,
            agtec_dFechaElimina
        }

        public enum colAreaGestion_TipoExpediente_GrupoEgreso
        {
            atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoGrupoEgreso,
            tablc_iIdCodigoGrupoEgreso,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atgec_iIdUsuarioRegistra,
            atgec_dFechaRegistra,
            atgec_iIdUsuarioModifica,
            atgec_dFechaModifica,
            atgec_iIdUsuarioElimina,
            atgec_dFechaElimina,
        }

        public enum colAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa
        {
            atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa,
            atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso,
            tablc_iIdTablaCodigoCuadroTasa,
            tablc_iIdCodigoCuadroTasa,
            tablc_iIdTablaCodigoEstadoResgitro,
            tablc_iIdCodigoEstadoRegistro,
            atgcc_iIdUsuarioRegistra,
            atgcc_dFechaRegistra,
            atgcc_iIdUsuarioModifica,
            atgcc_dFechaModifica,
            atgcc_iIdUsuarioElimina,
            atgcc_dFechaElimina,
        }

        public enum colAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto
        {
            agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto,
            atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa,
            tablc_iIdTablaCodigoConceptoEgreso,
            tablc_iIdCodigoConceptoEgreso,
            agccc_nProcentajeURP,
            agccc_nMonto,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            agccc_iIdUsuarioRegistra,
            agccc_dFechaRegistra,
            agccc_iIdUsuarioModifica,
            agccc_dFechaModifica,
            agccc_iIdUsuarioElimina,
            agccc_dFechaElimina,
        }

        public enum colAreaGestion_TipoExpediente_ViaProcedimental
        {
            agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoViaProcedimental,
            tablc_iIdCodigoViaProcedimental,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            agvpc_iIdUsuarioRegistra,
            agvpc_dFechaRegistra,
            agvpc_iIdUsuarioModifica,
            agvpc_dFechaModifica,
            agvpc_iIdUsuarioElimina,
            agvpc_dFechaElimina
        }

        public enum colAreaGestion_TipoExpediente_Litigante
        {
            atelc_iIdAreaGestion_TipoExpediente_Litigante,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoLitigante,
            tablc_iIdCodigoLitigante,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atelc_iIdUsuarioRegistra,
            atelc_dFechaRegistra,
            atelc_iIdIdUsuarioModifica,
            atelc_dFechaModifica,
            atelc_iIdUsuarioElimina,
            atelc_dFechaElimina
        }

        public enum colAreaGestion_TipoExpediente_Instancia
        {
            ateic_iIdAreaGestion_TipoExpediente_Instancia,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoInstancia,
            tablc_iIdCodigoInstancia,
            vInstancia,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            ateic_iIdUsuarioRegistra,
            ateic_dFechaRegistra,
            ateic_iIdUsuarioModifica,
            ateic_dFechaModifica,
            ateic_iIdUsuarioElimina,
            ateic_dFechaElimina,
            tablc_iIdTablaCodigoNivelInstancia,
            tablc_iIdCodigoNivelInstancia,
        }

        public enum colAreaGestion_TipoExpediente_Instancia_ActoProcesal
        {
            atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal,
            ateic_iIdAreaGestion_TipoExpediente_Instancia,
            tablc_iIdTablaCodigoActoProcesal,
            tablc_iIdCodigoActoProcesal,
            tablc_iIdTablaCodigoTipoActoProcesal,
            tablc_iIdCodigoTipoActoProcesal,
            atapc_iIndRequiereResolucion,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atapc_iIdUsuarioRegistra,
            atapc_dFechaRegistra,
            atapc_iIdusuarioModifica,
            atapc_dFechaModifica,
            atapc_iIdUsuarioElimina,
            atapc_dFechaElimina,

            //Descripcion del Acto Procesal
            ActoProcesal,
        }

        public enum colAreaGestion_TipoExpediente_Evaluador
        {
            atevc_iIdAreaGestion_TipoExpediente_Evaluador,
            peemc_iIdPersonaEmpresa,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atevc_iIdUsuarioRegistra,
            atevc_dFechaRegistra,
            atevc_iIdUsuarioModifica,
            atevc_dFechaModifica,
            atevc_iIdUsuarioElimina,
            atevc_dFechaElimina
        }

        public enum colAreaGestion_TipoExpediente_Indicador
        {
            aatic_iIdAreaGestion_TipoExpediente_Indicador,
            indic_iIdIndicador,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iidCodigoEstadoRegistro,
            aatic_iIdUsuarioRegistra,
            aatic_dFechaRegistra,
            aatic_iIdUsuarioModifica,
            aatic_dFechaModifica,
            aatic_iIdUsuarioElimina,
            aatic_dFechaElimina
        }

        public enum colAreaGestion_TipoExpediente_Evaluador_Periodo
        {
            atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo,
            atevc_iIdAreaGestion_TipoExpediente_Evaluador,
            peric_iIdPeriodo,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atepc_iIdUsuarioRegistra,
            atepc_dFechaRegistra,
            atepc_iIdUsuarioModifica,
            atepc_dFechaModifica,
            atepc_iIdUsuarioElimina,
            atepc_dFechaElimina,

        }

        public enum colAreaGestion_TipoExpediente_Excepcion
        {
            ateec_iIdAreaGestion_TipoExpediente_Excepcion,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoExcepcion,
            tablc_iIdCodigoExcepcion,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            ateec_iIdUsuarioRegistra,
            ateec_dFechaRegistra,
            ateec_iIdUsuarioModifica,
            ateec_dFechaModifica,
            ateec_iIdUsuarioElimina,
            ateec_dFechaElimina

        }

        public enum colAreaGestion_TipoExpediente_Garantia
        {
            ategc_iIdAreaGestion_TipoExpediente_Garantia,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoGarantia,
            tablc_iIdCodigoGarantia,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            ategc_iIdUsuarioRegistra,
            ategc_dFechaRegistra,
            ategc_iIdUsuarioModifica,
            ategc_dFechaModifica,
            ategc_iIdUsuarioElimina,
            ategc_dFechaElimina
        }

        public enum colAreaGestion_TipoExpediente_Indicador_Periodo
        {
            atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo,
            aatic_iIdAreaGestion_TipoExpediente_Indicador,
            peric_iIdPeriodo,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atipc_iIdUsuarioRegistra,
            atipc_dFechaRegistra,
            atipc_iIdUsuarioModifica,
            atipc_dFechaModifica,
            atipc_iIdUsuarioElimina,
            atipc_dFechaElimina
        }

        public enum colAreaGestion_TipoExpediente_MedidaCautelar
        {
            atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoMedidaCautelar,
            tablc_iIdCodigoMedidaCautelar,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atmcc_iIdUsuarioRegistra,
            atmcc_dFechaRegistra,
            atmcc_iIdUsuarioModifica,
            atmcc_dFechaModifica,
            atmcc_iIdUsuarioElimina,
            atmcc_dFechaElimina

        }

        public enum colAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
        {
            atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso,
            atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso,
            tablc_iIdTablaCodigoTipoEgreso,
            tablc_iIdCodigoTipoEgreso,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atmtc_iIdUsuarioRegistra,
            atmtc_dFechaRegistra,
            atmtc_iIdUsuarioModifica,
            atmtc_dFechaModifica,
            atmtc_iIdUsuarioElimina,
            atmtc_dFechaElimina
        }

        public enum colAreaGestion_TipoExpediente_Pretension
        {
            agtpc_iIdAreaGestion_TipoExpediente_Pretension,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoPretension,
            tablc_iIdCodigoPretension,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            agtpc_iIdUsuarioRegistra,
            agtpc_dFechaRegistra,
            agtpc_iIdUsuarioModifica,
            agtpc_dFechaModifica,
            agtpc_iIdUsuarioElimina,
            agtpc_dFechaElimina,
            vpretension
        }

        public enum colAreaGestion_ViaProcedimental
        {
            agvpc_iIdAreaGetion_ViaProcedimental,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoViaProcedimental,
            tablc_iIdCodigoViaProcedimental,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            agvpc_iIdUsuarioRegistra,
            agvpc_dFechaRegistra,
            agvpc_iIdUsuarioModifica,
            agvpc_dFechaModifica,
            agvpc_iIdUsuarioElimina,
            agvpc_dFechaElimina
        }

        public enum colAreaGestion_TipoExpediente_ModalidadEgreso
        {
            atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoModalidadEgreso,
            tablc_iIdCodigoModalidadEgreso,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atmec_iIdUsuarioRegistra,
            atmec_dFechaRegistra,
            atmec_iIdUsuarioModifica,
            atmec_dFechaModifica,
            atmec_iIdUsarioElimina,
            atmec_dFechaElimina
        }

        public enum colAsesor_AreaGestion_TipoExpediente
        {
            aagtc_iIdAsesor_AreaGestion_TipoExpediente,
            asesc_iIdAsesor,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            aagtc_iIdUsuarioRegistra,
            aagtc_dFechaRegistra,
            aagtc_iIdUsuarioModifica,
            aagtc_dFechaModifica,
            aagtc_iIdUsuarioElimina,
            aagtc_dFechaElimina
        }

        public enum colAreagestion_Tipoexpediente_Resultadoprocesal
        {
            atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoResultaProcesal,
            tablc_iIdCodigoResultadoProcesal,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atrpc_iIdUsuarioRegistra,
            atrpc_dFechaRegistra,
            atrpc_iIdUsuarioModifica,
            atrpc_dFechaModifica,
            atrpc_iIdUsuarioElimina,
            atrpc_dFechaElimina
        }

        public enum colAreagestion_Tipoexpediente_Formafinalizacion
        {
            atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoFormaFinalizacion,
            tablc_iIdCodigoFormaFinalizacion,
            tablc_iIdTablaCodigoEstadoRegistro,
            vFormaFinalizada,
            tablc_iIdCodigoEstadoRegistro,
            atffc_iIdUsuarioRegistra,
            atffc_dFechaRegistra,
            atffc_iIdUsuarioModifica,
            atffc_dFechaModifica,
            atffc_iIdUsuarioElimina,
            atffc_dFechaElimina
        }

        public enum colAreagestion_Tipoexpediente_TipoResolucion
        {
            attrc_iIdAreaGestion_TipoExpediente_TipoResolucion,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoTipoResolucion,
            tablc_iIdCodigoTipoResolucion,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            attrc_iIdUsuarioRegistra,
            attrc_dFechaRegistra,
            attrc_iIdUsuarioModifica,
            attrc_dFechaModifica,
            attrc_iIdUsuarioElimina,
            attrc_dFechaElimina
        }

        public enum colAsunto_AreaGestion_TipoExpediente
        {
            aatec_iIdAsunto_AreaGestion_TipoExpediente,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoAsunto,
            tablc_iIdCodigoAsunto,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            aatec_iIdUsuarioRegistra,
            aatec_dFechaRegistra,
            aatec_iIdUsuarioModifica,
            aatec_dFechaModifica,
            aatec_iIdUsuarioElimina,
            aatec_dFechaElimina
        }

        public enum colEntidadDependencia_AreaGestion_TipoExpediente
        {
            eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente,
            agtec_iIdAreaGestion_TipoExpediente,
            entic_iIdEntidadDependencia,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            eatec_iIdUsuarioRegistra,
            eatec_dFechaRegistra,
            eatec_iIdUsuarioModifica,
            eatec_dFechaModifica,
            eatec_iIdUsuarioElimina,
            eatec_dFechaElimina,
        }

        public enum colPeriodo_AreaGestion_TipoExpediente
        {
            peatc_iIdPeriodo_AreaGestion_TipoExpediente,
            peric_iIdPeriodo,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoEstadoPeriodoAreaGestionTipoExpediente,
            tablc_iIdCodigoEstadoPeriodoAreaGestionTipoExpediente,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            peatc_iIdUsuarioRegistra,
            peatc_dFechaRegistra,
            peatc_iIdUsuarioModifica,
            peatc_dFechaModifica,
            peat_iIdUsuarioElimina,
            peatc_dFechaElimina,
        }

        public enum colTabla_Tablas
        {
            tablc_iIdTablaCodigo,
            tablc_iCodigo,
            tablc_vDescripcion,
            tablc_vDescripcion_Detalle,
            tablc_vAbreviatura1,
            tablc_vAbreviatura2,
            tablc_nValor1,
            tablc_nValor2,
            tablc_iOrden,
            tablc_iEstado,
            tablc_iEditable,
            tablc_iIdUsuarioRegistra,
            tablc_dFechaRegistra,
            tablc_iIdUsuarioModifica,
            tablc_dFechaModifica,
            tablc_iIdUsuarioElimina,
            tablc_dFechaElimina
        }

        #endregion

        public enum colProvincias
        {
            vproc_vIdProvincia,
            vproc_vNombre
        }

        public enum colDistritos
        {
            vdisc_vIdDistrito,
            vdisc_vNombre
        }

        public enum colTarifas
        {
            taric_iIdTarifas,
            aagtc_iIdAsesor_AreaGestion_TipoExpediente,
            atapc_iIdAreaGestion_TipoExpediente_ActoProcesal,
            taric_nMontoTarifa,
            taric_dFechaAcuerdoTarifa,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            ticac_iIdTipoCambio,
            taric_nMontoTarifaSoles,
            taric_nMontoTarifaDolares,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            taric_iIdUsuarioRegistra,
            taric_dFechaRegistra,
            taric_iIdUsuarioModifica,
            taric_dFechaModifica,
            taric_iIdUsuarioElimina,
            taric_dFechaElimina
        }

        public enum colTipoCambio
        {
            ticac_iIdTipoCambio,
            ticac_nMontoTipoCambio,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            tablc_TablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            ticac_iIdUsuarioRegistra,
            ticac_dFechaRegistra,
            ticac_iIdUsuarioModifica,
            ticac_dFechaModifica,
            ticac_iIdUsuarioElimina,
            ticac_dFechaElimina
        }

        public enum colUbigeo
        {
            ubigc_vIdUbigeo,
            ubigc_vNombre_Ubigeo
        }

        public enum colAsesor
        {
            asesc_iIdAsesor,
            asesc_vNombreAsesor,
            asesc_vDireccionAsesor,
            asesc_vTelefonoAsesor,
            asesc_vRucAsesor,
            regic_vIdRegion,
            ubigc_vIdDepartamento,
            ubigc_vIdProvincia,
            ubigc_vIdDistrito,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            asesc_iIdUsuarioRegistra,
            asesc_dFechaRegistra,
            asesc_iIdUsuarioModifica,
            asesc_dFechaModifica,
            asesc_iIdUsuarioElimina,
            asesc_dFechaElimina
        }

        public enum colAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion
        {
            ataec_iIdAsesor_AreaGestion_TipoExpediente_Asesor_Evaluacion,
            aagtc_iIdAsesor_AreaGestion_TipoExpediente,
            atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo,
            atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo,
            tablc_iIdTablaCodigoValorEvaluacion,
            tablc_iIdCodigoValorEvaluacion,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            ataec_iIdUsuarioRegistra,
            ataec_dFechaRegistra,
            atae_iIdUsuarioModifica,
            ataec_dFechaModifica,
            ataec_iIdUsuarioElimina,
            ataec_dFechaElimina
        }

        public enum colEntidadDependencia
        {
            entic_iIdEntidadDependencia,
            entic_vNombreEntidadDependencia,
            tablc_iIdTablaCodigoTipoEntidadDependencia,
            tablc_iIdCodigoTipoEntidadDependencia,
            regic_vIdRegion,
            ubigc_vIdDepartamento,
            ubigc_vIdProvincia,
            ubigc_vIdDistrito,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            entic_iIdUsuarioRegistra,
            entic_dFechaRegistra,
            entic_iIdUsuarioModifica,
            entic_dFechaModifica,
            entic_iIdUsuarioElimina,
            entic_dFechaElimina,
        }

        public enum colEntidadDependencia_CuentaCorriente 
        {
            entcc_iIdEntidadDependencia_CuentaCorriente,
            entic_iIdEntidadDependencia,
            entcc_vNumeroCuenta,
            entcc_iIdUsuarioRegistra,
            entcc_dFechaRegistra,
            entcc_iIdUsuarioModifica,
            entcc_dFechaModifica,
            entcc_iIdUsuarioElimina,
            entcc_dFechaElimina,
        }

        public enum colPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago
        {
            patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago,
            agtec_iIdAreaGestion_TipoExpediente,
            peemc_iIdPersonaEmpresa,
            tablc_iIdTablaCodigoEstadoAprobadorPago,
            tablc_iIdCodigoEstadoAprobadorPago,
            tablc_iITablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            patac_IIdUsuarioRegistra,
            patac_dFechaRegistra,
            patac_iIdUsuarioModifica,
            patac_dFechaModifica,
            patac_iIdUsuarioElimina,
            patac_dFechaElimina
        }

        public enum colIndicador
        {
            indic_iIdIndicador,
            indic_vNombreIndicador,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            indic_iIdUsuarioRegistra,
            indic_dFechaRegistra,
            indic_iIdUsuarioModifica,
            indic_dFechaModifica,
            indic_iIdUsuarioElimina,
            indic_dFechaElimina

        }

        public enum colPeriodo
        {
            peric_iIdPeriodo,
            peric_vNombrePeriodo,
            peric_dFechaInicioPeriodo,
            peric_dFechaFinPeriodo,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            peric_iIdUsuarioRegistra,
            peric_dFechaRegistra,
            peric_iIdUsuarioModifica,
            peric_dFechaModifica,
            peric_iIdUsuarioElimina,
            peric_dFechaElimina
        }

        public enum colPersonaEmpresa
        {
            peemc_iIdPersonaEmpresa,
            peemc_iIdPersonaEmpresaEmpleado,
            peemc_vNombrePersonaEmpresa,
            tablc_iIdTablaCodigoDocumentoIdentidad,
            tablc_iIdCodigoDocumentoIdentidad,
            peemc_vNumeroDocumentoIdentidad,
            peemc_vNumeroCodigoCIP,
            peemc_dFechaIngresoEmpleado,
            peemc_dFechaCeseEmpleado,
            peemc_iIndPersonaEmpleadoSindicato,
            tablc_iIdTablaCodigoPersonaEmpresa,
            tablc_iIdCodigoPersonaEmpresa,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            peemc_iIdUsuarioRegistra,
            peemc_dFechaRegistra,
            peemc_iIdUsuarioModifica,
            peemc_dFechaModifica,
            peemc_iIdUsuarioElimina,
            peemc_dFechaElimina
        }

        public enum ColAreaGestion_TipoExpdiente_GrupoEgreso
        {
            atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso,
            agtec_iIdAreaGestion_TipoExpediente,
            tablc_iIdTablaCodigoGrupoEgreso,
            tablc_iIdCodigoGrupoEgreso,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            atgec_iIdUsuarioRegistra,
            atgec_dFechaRegistra,
            atgec_iIdUsuarioModifica,
            atgec_dFechaModifica,
            atgec_iIdUsuarioElimina,
            atgec_dFechaElimina
        }

        public enum ColAreaGestion_TipoExpdiente_GrupoEgreso_CuadroTasa
        {
            atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa,
            atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso,
            tablc_iIdTablaCodigoCuadroTasa,
            tablc_iIdCodigoCuadroTasa,
            tablc_iIdTablaCodigoEstadoResgitro,
            tablc_iIdCodigoEstadoRegistro,
            atgcc_iIdUsuarioRegistra,
            atgcc_dFechaRegistra,
            atgcc_iIdUsuarioModifica,
            atgcc_dFechaModifica,
            atgcc_iIdUsuarioElimina,
            atgcc_dFechaElimina
        }

        public enum ColAreaGestion_TipoExpdiente_GrupoEgreso_CuadroTasa_Concepto
        {
            agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto,
            atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa,
            tablc_iIdTablaCodigoConceptoEgreso,
            tablc_iIdCodigoConceptoEgreso,
            agccc_nProcentajeURP,
            agccc_nMonto,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            agccc_iIdUsuarioRegistra,
            agccc_dFechaRegistra,
            agccc_iIdUsuarioModifica,
            agccc_dFechaModifica,
            agccc_iIdUsuarioElimina,
            agccc_dFechaElimina
        }

        public enum colPrefactura
        {
            prefc_iIdPrefactura,
            eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal,
            ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros,
            eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento,
            peatc_iIdPeriodo_AreaGestion_TipoExpediente,
            prefc_iPaquetePrefactura,
            tablc_iIdTablaCodigoPrefactura,
            tablc_iIdCodigoPrefactura,
            prefc_nMontoPrefatura,
            prefc_dFechaPrefactura,
            tablc_iIdTablaCodigoMoneda,
            tablc_iIdCodigoMoneda,
            ticac_iIdTipoCambio,
            tablc_nMontoPrefacturaSoles,
            tablc_nMontoPrefacturaDolares,
            tablc_iIdTablaCodigoEstadoRegistro,
            tablc_iIdCodigoEstadoRegistro,
            prefc_iIdUsuarioRegistra,
            prefc_dFechaRegistra,
            prefc_iIdUsuarioModifica,
            prefc_dFechaModifica,
            prefc_iIdUsuarioElimina,
            prefc_dFechaElimina,
            tipoPrefactura,
            tablc_iIdTablaCodigoEstadoPrefactura,
            tablc_iIdCodigoEstadoPrefactura,

            //Se agrego los campos para la consulta detalle
            idPrefacturaTipo,
            peric_dFechaInicioPeriodoP,
            peric_dFechaFinPeriodoP,
            asesc_vNombreAsesorP,
            peemc_vNombrePersonaEmpresaP,
            abreviaturaMonedaP
        }

        public enum colProvisiones
        {
            expec_iIdExpediente,
            agtec_iIdAreaGestion_TipoExpediente,
            aatec_iIdAsunto_AreaGestion_TipoExpediente,
            expec_vIdCodigoSilmax,
            expec_vNumeroExpediente,
            expec_dFechaNotificacion,
            exlic_iIdExpediente_Litigante,
            Denunciante,
            Denunciado,
            Local,
            eappc_iIndRelevanciaProvision,
            ubigc_vIdDepartamento,
            ubigc_vIdProvincia
        }


        public enum colRegion
        {
            regic_vIdRegion,
            regic_vNombre_Region
        }

        public enum colRegion_Ubigeo
        {
            regic_vIdRegion,
            ubigc_vIdUbigeo
        }

        public enum colIndicadores
        {
            atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo,
            indic_vNombreIndicador,
            atipc_vDescripcionEvaluacion,
            atipc_iPesoEvaluacion,
            tablc_iIdTablaCodigoUnidadMedida,
            tablc_iIdCodigoUnidadMedida,
            indic_iIdIndicador,
            tablc_iIdCodigoTipoIndicador,
            tablc_iIdCodigoEstadoRegistro

        }
    }

}
