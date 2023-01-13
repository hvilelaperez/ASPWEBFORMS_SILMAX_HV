using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.EnterpriseServices;
using SILMAX.Common;
using SILMAX.Entity;
using SILMAX.SQLDataLayer;

namespace SILMAX.BusinessLayer
{
    public class BeReporteGeneral : ServicedComponent
    {
        public BeReporteGeneral()
        {
        }

        #region "No Transaccionales"

        public DataTable Reporte_Consolidado_Provision_Pretension(int? piPeric_anio, int? piPeric_mes, int? piAgtpc_iIdAreaGestion_TipoExpediente_Pretension, int? piPrescripcion, string psLocalizacion, int agtec_iIdAreaGestion_TipoExpediente)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Consolidado_Provision_Pretension(piPeric_anio, piPeric_mes, piAgtpc_iIdAreaGestion_TipoExpediente_Pretension, piPrescripcion, psLocalizacion, agtec_iIdAreaGestion_TipoExpediente);
            }
        }

        public DataTable Reporte_Datos_Marca(string psExpec_vNumeroExpediente, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, string psPeemc_iIdPersonaEmpresa, string psAsesc_iIdAsesor, int? piTablc_iIdCodigoTipoMarca, int? piTablc_iIdCodigoClaseMarca, string psDenominacion, DateTime? pdExpec_dFechaVigenciaRegistroInicio, DateTime? pdExpec_dFechaVigenciaRegistroFin, int piAgtec_iIdAreaGestion_TipoExpediente)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Datos_Marca(psExpec_vNumeroExpediente, piAatec_iIdAsunto_AreaGestion_TipoExpediente, piTablc_iIdCodigoLitigante, psPeemc_iIdPersonaEmpresa, psAsesc_iIdAsesor, piTablc_iIdCodigoTipoMarca, piTablc_iIdCodigoClaseMarca, psDenominacion, pdExpec_dFechaVigenciaRegistroInicio, pdExpec_dFechaVigenciaRegistroFin, piAgtec_iIdAreaGestion_TipoExpediente);
            }
        }

        public DataTable Reporte_Egresos(int piAgtec_iIdAreaGestion_TipoExpediente, string psExpec_vNumeroExpediente, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, string psPeemc_iIdPersonaEmpresa, int? piAagtc_iIdAsesor_AreaGestion_TipoExpediente, int? piAtmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso, int? piTablc_iIdCodigoViaPago, int? piAtmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso, int? piAtgec_iIdAreaGestion_TipoExpediente_GrupoEgreso, int? piAtgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa, int? piAgccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto, int? piTablc_iIdCodigoEstadoPago, int? piTablc_iIdCodigoMoneda, DateTime? pdEamec_dFechaInicioModifica, DateTime? pdEamec_dFechaFinModifica)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Egresos(piAgtec_iIdAreaGestion_TipoExpediente, psExpec_vNumeroExpediente, piAatec_iIdAsunto_AreaGestion_TipoExpediente, piTablc_iIdCodigoLitigante, psPeemc_iIdPersonaEmpresa, piAagtc_iIdAsesor_AreaGestion_TipoExpediente, piAtmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso, piTablc_iIdCodigoViaPago, piAtmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso, piAtgec_iIdAreaGestion_TipoExpediente_GrupoEgreso, piAtgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa, piAgccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto, piTablc_iIdCodigoEstadoPago, piTablc_iIdCodigoMoneda, pdEamec_dFechaInicioModifica, pdEamec_dFechaFinModifica);
            }
        }

        public DataTable Reporte_Egresos_PagoFijo(string psAsesc_iIdAsesor, int? piAgtec_iIdAreaGestion_TipoExpediente, int? piEamec_dFechaRegistraInicioAnho, int? piEamec_dFechaRegistraInicioMes, int? piEamec_dFechaRegistraFinAnho, int? piEamec_dFechaRegistraFinMes, int piOrderby)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Egresos_PagoFijo(psAsesc_iIdAsesor, piAgtec_iIdAreaGestion_TipoExpediente, piEamec_dFechaRegistraInicioAnho, piEamec_dFechaRegistraInicioMes, piEamec_dFechaRegistraFinAnho, piEamec_dFechaRegistraFinMes, piOrderby);
            }
        }

        public DataTable Reporte_Excepciones(int? piAgtec_iIdAreaGestion_TipoExpediente, string psAteec_iIdAreaGestion_TipoExpediente_Excepcion, string psPeemc_iIdPersonaEmpresa, string psExpec_vLocalidad, DateTime? pdEatec_dFechaExcepcionInicio, DateTime? pdEatec_dFechaExcepcionFin)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral()) 
            {
                return oDataReporteGeneral.Reporte_Excepciones(piAgtec_iIdAreaGestion_TipoExpediente, psAteec_iIdAreaGestion_TipoExpediente_Excepcion, psPeemc_iIdPersonaEmpresa, psExpec_vLocalidad, pdEatec_dFechaExcepcionInicio, pdEatec_dFechaExcepcionFin);
            }
        }

        public DataTable Reporte_Expedientes_Sensibles_Materia(int piAgtec_iIdAreaGestion_TipoExpediente, string psAtffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion, string psPeemc_iIdPersonaEmpresa, string psUbigc_vIdLocalidad, int piTablc_iCodigoMoneda, int piTablc_iIdCodigoEstadoRegistro)
        {
            using(DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Expedientes_Sensibles_Materia(piAgtec_iIdAreaGestion_TipoExpediente, psAtffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion, psPeemc_iIdPersonaEmpresa, psUbigc_vIdLocalidad, piTablc_iCodigoMoneda, piTablc_iIdCodigoEstadoRegistro);
            }
        }

        public DataTable Reporte_Expedientes_Eliminados(int piAgtec_iIdAreaGestion_TipoExpediente, string psAtffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion, string psPeemc_iIdPersonaEmpresa, string psUbigc_vIdLocalidad, int piTablc_iCodigoMoneda)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral()) 
            {
                return oDataReporteGeneral.Reporte_Expedientes_Eliminados(piAgtec_iIdAreaGestion_TipoExpediente, psAtffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion, psPeemc_iIdPersonaEmpresa, psUbigc_vIdLocalidad, piTablc_iCodigoMoneda);
            }
        }

        public DataTable Reporte_Honorarios_Especiales(int piAgtec_iIdAreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, string psPeemc_iIdPersonaEmpresa, int? piAteic_iIdAreaGestion_TipoExpediente_Intancia, int piTablc_iIdCodigoMoneda, decimal? pdEahec_nMontoTotalMayor, string psAsesc_iIdAsesor, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, decimal? pdEahec_nMontoPagadoMayor)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral()) 
            {
                return oDataReporteGeneral.Reporte_Honorarios_Especiales(piAgtec_iIdAreaGestion_TipoExpediente, piTablc_iIdCodigoLitigante, psPeemc_iIdPersonaEmpresa, piAteic_iIdAreaGestion_TipoExpediente_Intancia, piTablc_iIdCodigoMoneda, pdEahec_nMontoTotalMayor, psAsesc_iIdAsesor, piAatec_iIdAsunto_AreaGestion_TipoExpediente, pdEahec_nMontoPagadoMayor);
            }
        }

        public DataTable Reporte_Tarifario_Pago_Fijo(int piAgtec_iIdAreaGestion_TipoExpediente, int? piAsesc_iIdAsesor)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Tarifario_Pago_Fijo(piAgtec_iIdAreaGestion_TipoExpediente, piAsesc_iIdAsesor);
            }
        }

        public DataTable Reporte_Sentencias_Excluidas(int piTablc_vAnio, int? piTablc_vMes, int? piTablc_vExcluido) 
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral()) 
            {
                return oDataReporteGeneral.Reporte_Sentencias_Excluidas(piTablc_vAnio, piTablc_vMes, piTablc_vExcluido);
            }
        }

        public DataTable Reporte_Notas
            (
            int piTablc_iIdCodigoTipoEmbargo,
            string psExpec_vNumeroExpediente,
            string psPeemc_vNombrePersonaEmpresa,
            int? piTablc_iIdCodigoCentroRecaudacion,
            string psPeemc_vDemandante,
            int? piTablc_iIdCodigoPersonaEmpresa,
            string psEatmc_vNumeroDocumento,
            int? piEntic_iIdEntidadDependencia,
            string psEatec_vJuzgado,
            int piAgtec_iIdAreaGestion_TipoExpediente,
            string psRegic_vIdRegion,
            string psUbigc_vIdProvincia,
            int? piTablc_iIdCodigoEstadoExpediente,
            int? piTablc_iIdCodigoTipoNota,
            DateTime? pdEatmc_dFechaMedidaCautelarInicio,
            DateTime? pdEatmc_dFechaMedidaCautelarFin,
            int? piPeemc_iIdPersonaEmpresa,
            string psEatmc_vDescripcion,
            int? piEntcc_iIdEntidadDependencia_CuentaCorriente,
            int? piAagtc_iIdAsesor_AreaGestion_TipoExpediente,
            string psUbigc_vIdDepartamento,
            string psUbigc_vIdDistrito,
            int? piTablc_iIdCodigoEstadoNota
            ) 
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral()) 
            {
                return oDataReporteGeneral.Reporte_Notas(piTablc_iIdCodigoTipoEmbargo, psExpec_vNumeroExpediente, psPeemc_vNombrePersonaEmpresa, piTablc_iIdCodigoCentroRecaudacion, psPeemc_vDemandante, piTablc_iIdCodigoPersonaEmpresa, psEatmc_vNumeroDocumento, piEntic_iIdEntidadDependencia, psEatec_vJuzgado, piAgtec_iIdAreaGestion_TipoExpediente, psRegic_vIdRegion, psUbigc_vIdProvincia, piTablc_iIdCodigoEstadoExpediente, piTablc_iIdCodigoTipoNota, pdEatmc_dFechaMedidaCautelarInicio, pdEatmc_dFechaMedidaCautelarFin, piPeemc_iIdPersonaEmpresa, psEatmc_vDescripcion, piEntcc_iIdEntidadDependencia_CuentaCorriente, piAagtc_iIdAsesor_AreaGestion_TipoExpediente, psUbigc_vIdDepartamento, psUbigc_vIdDistrito, piTablc_iIdCodigoEstadoNota);
            }
        }

        public DataTable Reporte_Ultima_Actuacion_Expediente_Materia(int piAgtec_iIdAreaGestion_TipoExpediente, string psPeemc_iIdPersonaEmpresa, int? piTablc_iIdCodigoEstadoExpediente, string psUbigc_vIdLocalidad) 
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral()) 
            {
                return oDataReporteGeneral.Reporte_Ultima_Actuacion_Expediente_Materia(piAgtec_iIdAreaGestion_TipoExpediente, psPeemc_iIdPersonaEmpresa, piTablc_iIdCodigoEstadoExpediente, psUbigc_vIdLocalidad);
            }
        }

        public DataTable Reporte_Situacion_Expediente(int piAgtec_iIdAreaGestion_TipoExpediente, string psExpec_vNumeroExpediente, int? piAteic_iIdAreaGestion_TipoExpediente_Instancia, int? piAtapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal, DateTime? pdEatac_dFechaActoProcesal_Inicio, DateTime? pdEatac_dFechaActoProcesal_Fin, int? piTablc_iIdCodigoEstadoPrefactura, int? piAttrc_iIdAreaGestion_TipoExpediente_TipoResolucion, DateTime? pdAtarc_dFechaResolucion_Inicio, DateTime? pdAtarc_dFechaResolucion_Fin, int? piEtarc_iIndApelacion, DateTime? pdEtarc_dFechaApelacion_Inicio, DateTime? pdEtarc_dFechaApelacion_Fin, int? piTablc_iIdCodigoResultadoReal, int? piEtarc_iIndResolucionConsentida)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Situacion_Expediente(piAgtec_iIdAreaGestion_TipoExpediente, psExpec_vNumeroExpediente, piAteic_iIdAreaGestion_TipoExpediente_Instancia, piAtapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal, pdEatac_dFechaActoProcesal_Inicio, pdEatac_dFechaActoProcesal_Fin, piTablc_iIdCodigoEstadoPrefactura, piAttrc_iIdAreaGestion_TipoExpediente_TipoResolucion, pdAtarc_dFechaResolucion_Inicio, pdAtarc_dFechaResolucion_Fin, piEtarc_iIndApelacion, pdEtarc_dFechaApelacion_Inicio, pdEtarc_dFechaApelacion_Fin, piTablc_iIdCodigoResultadoReal, piEtarc_iIndResolucionConsentida);
            }
        }

        public DataTable Reporte_Prefactura(int? piTipoPrefactura, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, int? piAagtc_iIdAsesor_AreaGestion_TipoExpediente, int? piPeemc_iIdPersonaEmpresa, DateTime? peric_dFechaInicioPeriodo, DateTime? peric_dFechaFinPeriodo, int? piAgtec_iIdAreaGestion_TipoExpediente, int? piTipo_Honorario, int? piTablc_iIdCodigoEstadoPrefactura, int? piTablc_iIdCodigoTipoAsesor, decimal? pdMontoPaquetePrefactura)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Prefactura(piTipoPrefactura, piAatec_iIdAsunto_AreaGestion_TipoExpediente, piAagtc_iIdAsesor_AreaGestion_TipoExpediente, piPeemc_iIdPersonaEmpresa, peric_dFechaInicioPeriodo, peric_dFechaFinPeriodo, piAgtec_iIdAreaGestion_TipoExpediente, piTipo_Honorario, piTablc_iIdCodigoEstadoPrefactura, piTablc_iIdCodigoTipoAsesor, pdMontoPaquetePrefactura);
            }
        }

        public DataTable Reporte_ExpedientesPorInstancia(int piAgtec_iIdAreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, string psPeemc_iIdPersonaEmpresa, string psAagtc_iIdAsesor_AreaGestion_TipoExpediente, int? piEatec_iIdEntidadDependencia_AreaGestion_TipoExpediente, int? piAteic_iIdAreaGestion_TipoExpediente_Instancia, string piAtapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal, int? piTablc_iIdCodigoEstadoExpediente, int? piAgvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental, int? piTablc_iIdCodigoResultadoReal, string psLocalidad)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_ExpedientesPorInstancia(piAgtec_iIdAreaGestion_TipoExpediente, piTablc_iIdCodigoLitigante, piAatec_iIdAsunto_AreaGestion_TipoExpediente, psPeemc_iIdPersonaEmpresa, psAagtc_iIdAsesor_AreaGestion_TipoExpediente, piEatec_iIdEntidadDependencia_AreaGestion_TipoExpediente, piAteic_iIdAreaGestion_TipoExpediente_Instancia, piAtapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal, piTablc_iIdCodigoEstadoExpediente, piAgvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental, piTablc_iIdCodigoResultadoReal, psLocalidad);
            }
        }

        public DataTable Reporte_Ingreso(int piAgtec_iIdAreaGestion_TipoExpediente, string psExpec_vNumeroExpediente, int piTablc_iIdCodigoLitigante, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, string psPeemc_iIdPersonaEmpresa, string psAagtc_iIdAsesor_AreaGestion_TipoExpediente, string piAttic_iIdAreaGestion_TipoExpediente_TipoIngreso, int? piTablc_iIdCodigoDocumentoPago, string psEttic_vNumeroDocumento, DateTime? pdEttic_dFechaRegistra_Inicio, DateTime? pdEttic_dFechaRegistra_Fin, int piTablc_iIdCodigoMoneda)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Ingreso(piAgtec_iIdAreaGestion_TipoExpediente, psExpec_vNumeroExpediente, piTablc_iIdCodigoLitigante, piAatec_iIdAsunto_AreaGestion_TipoExpediente, psPeemc_iIdPersonaEmpresa, psAagtc_iIdAsesor_AreaGestion_TipoExpediente, piAttic_iIdAreaGestion_TipoExpediente_TipoIngreso, piTablc_iIdCodigoDocumentoPago, psEttic_vNumeroDocumento, pdEttic_dFechaRegistra_Inicio, pdEttic_dFechaRegistra_Fin, piTablc_iIdCodigoMoneda);
            }
        }

        public DataTable Reporte_Consulta_Expedientes(int piAgtec_iIdAreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, string psPeemc_iIdPersonaEmpresa, string psExpec_vNumeroExpediente, string psLocalidad)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Consulta_Expedientes(piAgtec_iIdAreaGestion_TipoExpediente, piTablc_iIdCodigoLitigante, piAatec_iIdAsunto_AreaGestion_TipoExpediente, psPeemc_iIdPersonaEmpresa, psExpec_vNumeroExpediente, psLocalidad);
            }
        }

        public DataTable Reporte_Ficha_Expediente(int piExpec_iIdExpediente)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Ficha_Expediente(piExpec_iIdExpediente);
            }
        }

        public DataTable Reporte_Ficha_Expediente_Asesor(int iIdExpediente_Asesor_AreaGestion_TipoExpediente, int iIdAsesor_AreaGestion_TipoExpediente, int iIdExpediente)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Ficha_Expediente_Asesor(iIdExpediente_Asesor_AreaGestion_TipoExpediente, iIdAsesor_AreaGestion_TipoExpediente, iIdExpediente);
            }
        }
        public DataTable Reporte_Ficha_Expediente_Litigante(int expec_iIdExpediente, int agtec_iIdAreaGestion_TipoExpediente, int tablc_iIdTablaCodigoLitigante, int tablc_iIdCodigoLitigante)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Ficha_Expediente_Litigante(expec_iIdExpediente, agtec_iIdAreaGestion_TipoExpediente, tablc_iIdTablaCodigoLitigante, tablc_iIdCodigoLitigante);
            }
        }
        public DataTable Reporte_Ficha_Expediente_Situacion(int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal, int iIdExpediente_Asesor_AreaGestion_TipoExpediente, int iIdAreaGestion_TipoExpediente_ActoProcesal, int iIdEntidadDependencia_AreaGestion_TipoExpediente, int iIdExpediente_AreaGestion_TipoExpediente_Instancia, int iIdExpediente)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Ficha_Expediente_Situacion(iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal, iIdExpediente_Asesor_AreaGestion_TipoExpediente, iIdAreaGestion_TipoExpediente_ActoProcesal, iIdEntidadDependencia_AreaGestion_TipoExpediente, iIdExpediente_AreaGestion_TipoExpediente_Instancia, iIdExpediente);
            }
        }
        public DataTable Reporte_Ficha_Expediente_Resultados(int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion, int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Ficha_Expediente_Resultados(iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion, iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal);
            }
        }
        public ExpedienteBE Reporte_Ficha_Expediente_Acumulativo(int idExpediente)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Ficha_Expediente_Acumulativo(idExpediente);
            }
        }
        public DataTable Reporte_Ficha_Expediente_Seguimiento(int piIdExpediente)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Ficha_Expediente_Seguimiento(piIdExpediente);
            }
        }

        public DataTable Reporte_ExpedientesPorUltimoActo(int piAgtec_iIdAreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, string psPeemc_iIdPersonaEmpresa, string psLocalidad, string psAagtc_iIdAsesor_AreaGestion_TipoExpediente, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, int? piAgvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental, int? piTablc_iIdCodigoResultadoReal, int? piAtrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal, DateTime? fecha_inicio, DateTime? fecha_fin, int? piTablc_iIdCodigoEstadoExpediente, decimal? eatpc_nMontoPretension, int tablc_iIdCodigoMoneda, string agrupado)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_ExpedientesPorUltimoActo(piAgtec_iIdAreaGestion_TipoExpediente, piTablc_iIdCodigoLitigante, psPeemc_iIdPersonaEmpresa, psLocalidad, psAagtc_iIdAsesor_AreaGestion_TipoExpediente, piAatec_iIdAsunto_AreaGestion_TipoExpediente, piAgvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental, piTablc_iIdCodigoResultadoReal, piAtrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal, fecha_inicio, fecha_fin, piTablc_iIdCodigoEstadoExpediente, eatpc_nMontoPretension, tablc_iIdCodigoMoneda, agrupado);
            }
        }

        public DataTable Reporte_Tasa(int piAgtec_iIdAreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, string psPeemc_iIdPersonaEmpresa, string psLocalidad, string psExpec_vNumeroExpediente, decimal? monto, DateTime? fecha_inicio_registro, DateTime? fecha_fin_registro, DateTime? fecha_inicio_liquidacion, DateTime? fecha_fin_liquidacion, string agrupado, string ordenado)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Tasa(piAgtec_iIdAreaGestion_TipoExpediente, piTablc_iIdCodigoLitigante, psPeemc_iIdPersonaEmpresa, psLocalidad, psExpec_vNumeroExpediente, monto, fecha_inicio_registro, fecha_fin_registro, fecha_inicio_liquidacion, fecha_fin_liquidacion, agrupado, ordenado);
            }
        }

        public DataTable Reporte_Provision_Tipo_Generada_Opcion_Detalle(int agtec_iIdAreaGestion_TipoExpediente, int? periodo_anio, int? periodo_mes, int? tablc_iIdCodigoMoneda, int? empresa, int iTipoProvision)
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Provision_Tipo_Generada_Opcion_Detalle(agtec_iIdAreaGestion_TipoExpediente, periodo_anio, periodo_mes, tablc_iIdCodigoMoneda, empresa, iTipoProvision);
            }
        }

        public DataTable Reporte_Embargos
            (
            int piTablc_iIdCodigoTipoEmbargo,
            string psExpec_vNumeroExpediente,
            string psPeemc_vNombrePersonaEmpresa,
            int? piTablc_iIdCodigoCentroRecaudacion,
            string psPeemc_vDemandante,
            int? piTablc_iIdCodigoPersonaEmpresa,
            string psEatmc_vNumeroDocumento,
            int? piEntic_iIdEntidadDependencia,
            string psEatec_vJuzgado,
            int piAgtec_iIdAreaGestion_TipoExpediente,
            string psRegic_vIdRegion,
            string psUbigc_vIdProvincia,
            int? piTablc_iIdCodigoEstadoExpediente,
            int? piTablc_iIdCodigoTipoNota,
            DateTime? pdEatmc_dFechaMedidaCautelarInicio,
            DateTime? pdEatmc_dFechaMedidaCautelarFin,
            int? piPeemc_iIdPersonaEmpresa,
            string psEatmc_vDescripcion,
            int? piEntcc_iIdEntidadDependencia_CuentaCorriente,
            int? piAagtc_iIdAsesor_AreaGestion_TipoExpediente,
            string psUbigc_vIdDepartamento,
            string psUbigc_vIdDistrito,
            int? piTablc_iIdCodigoEstadoNota
            )
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral())
            {
                return oDataReporteGeneral.Reporte_Embargos(piTablc_iIdCodigoTipoEmbargo, psExpec_vNumeroExpediente, psPeemc_vNombrePersonaEmpresa, piTablc_iIdCodigoCentroRecaudacion, psPeemc_vDemandante, piTablc_iIdCodigoPersonaEmpresa, psEatmc_vNumeroDocumento, piEntic_iIdEntidadDependencia, psEatec_vJuzgado, piAgtec_iIdAreaGestion_TipoExpediente, psRegic_vIdRegion, psUbigc_vIdProvincia, piTablc_iIdCodigoEstadoExpediente, piTablc_iIdCodigoTipoNota, pdEatmc_dFechaMedidaCautelarInicio, pdEatmc_dFechaMedidaCautelarFin, piPeemc_iIdPersonaEmpresa, psEatmc_vDescripcion, piEntcc_iIdEntidadDependencia_CuentaCorriente, piAagtc_iIdAsesor_AreaGestion_TipoExpediente, psUbigc_vIdDepartamento, psUbigc_vIdDistrito, piTablc_iIdCodigoEstadoNota);
            }
        }

        public DataTable Reporte_Pretensiones_Laborales_Pagadas(int piAgtec_iIdAreaGestion_TipoExpediente, int? piAgtpc_iIdAreaGestion_TipoExpediente_Pretension, int? piEappc_iIndPrescripcion, string psExpec_vLocalidad, DateTime? pdAtarc_dFechaResolucionInicio, DateTime? pdAtarc_dFechaResolucionFin) 
        {
            using (DataReporteGeneral oDataReporteGeneral = new DataReporteGeneral()) 
            {
                return oDataReporteGeneral.Reporte_Pretensiones_Laborales_Pagadas(piAgtec_iIdAreaGestion_TipoExpediente, piAgtpc_iIdAreaGestion_TipoExpediente_Pretension, piEappc_iIndPrescripcion, psExpec_vLocalidad, pdAtarc_dFechaResolucionInicio, pdAtarc_dFechaResolucionFin);
            }
        }

       #endregion      

    }
}
