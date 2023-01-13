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
    public class BeReportePorMateria: ServicedComponent
    {
        public BeReportePorMateria()
        { 
        }

        public DataTable ListarReporteMateriaLaboral
                            (
                                string pvselect,
                                int piIdAreaGestion_TipoExpediente,	
                                int piIdAreaGestion_TipoExpediente_Litigante,	
                                string pvIdDepartamento, 
                                string pvIdProvincia, 
                                int piIdAreaGestion_TipoExpediente_Pretension,
                                DateTime pdFechaActoProcesalInicio, 
                                DateTime pdFechaActoProcesalFin, 
                                int piIdAsunto_AreaGestion_TipoExpediente, 
                                int piIdCodigoEstadoExpediente,
                                int piIdAreaGestion_TipoExpediente_Instancia, 
                                int piIdAsesor_AreaGestion_TipoExpediente, 
                                DateTime pdFechaNotificacionInicio,
                                DateTime pdFechaNotificacionFin, 
                                DateTime pdFechaIngresoInicio, 
                                DateTime pdFechaIngresoFin,
                                int piIdAreaGestion_TipoExpediente_ViaProcedimental, 
                                int piIdAreaGestion_TipoExpediente_ResultadoProcesal, 
                                int piIdAreaGestion_TipoExpediente_FormaFinalizacion, 
                                int piIdExpedienteAcumula, 
                                decimal pnMontoPretensionDesde, 
                                decimal pnMontoPretensionHasta, 
                                int piIdCodigoRelevancia, 
                                int piIndPrescripcion, 
                                int piIndPersonaEmpleadoSindicato,	
                                DateTime pdFechaCeseEmpleadoInicio, 
                                DateTime pdFechaCeseEmpleadoFin, 
                                int piIdCodigoPersonaEmpresa, 
                                int piIdCodigoEstadoRegistro 
                            )
        {
            using (DataReportePorMateria oDataReportePorMateria = new DataReportePorMateria())
            {
                return oDataReportePorMateria.ListarReporteMateriaLaboral
                    (
                                pvselect,
                                piIdAreaGestion_TipoExpediente,	
                                piIdAreaGestion_TipoExpediente_Litigante,	
                                pvIdDepartamento, 
                                pvIdProvincia, 
                                piIdAreaGestion_TipoExpediente_Pretension,
                                pdFechaActoProcesalInicio, 
                                pdFechaActoProcesalFin, 
                                piIdAsunto_AreaGestion_TipoExpediente, 
                                piIdCodigoEstadoExpediente,
                                piIdAreaGestion_TipoExpediente_Instancia, 
                                piIdAsesor_AreaGestion_TipoExpediente, 
                                pdFechaNotificacionInicio,
                                pdFechaNotificacionFin, 
                                pdFechaIngresoInicio, 
                                pdFechaIngresoFin,
                                piIdAreaGestion_TipoExpediente_ViaProcedimental, 
                                piIdAreaGestion_TipoExpediente_ResultadoProcesal, 
                                piIdAreaGestion_TipoExpediente_FormaFinalizacion, 
                                piIdExpedienteAcumula, 
                                pnMontoPretensionDesde, 
                                pnMontoPretensionHasta, 
                                piIdCodigoRelevancia, 
                                piIndPrescripcion, 
                                piIndPersonaEmpleadoSindicato,	
                                pdFechaCeseEmpleadoInicio, 
                                pdFechaCeseEmpleadoFin, 
                                piIdCodigoPersonaEmpresa, 
                                piIdCodigoEstadoRegistro 

                    );
            }
        }


        public DataTable ListarReporteMateriaPenal
                    (
                        string pvSelect,
                        int piIdAreaGestion_TipoExpediente,	
                        int piIdAreaGestion_TipoExpediente_Litigante,	
                        string pvIdDepartamento, 
                        string pvIdProvincia, 
                        int piIdAreaGestion_TipoExpediente_Pretension,
                        DateTime pdFechaActoProcesalInicio, 
                        DateTime pdFechaActoProcesalFin, 
                        int piIdAsunto_AreaGestion_TipoExpediente, 
                        int piIdCodigoEstadoExpediente,
                        int piIdAreaGestion_TipoExpediente_Instancia, 
                        int piIdAsesor_AreaGestion_TipoExpediente, 
                        DateTime pdFechaEncargoAsesorInicio, 
                        DateTime pdFechaEncargoAsesorFin, 
                        DateTime pdFechaIngresoInicio, 
                        DateTime pdFechaIngresoFin, 
                        int piIdAreaGestion_TipoExpediente_ViaProcedimental, 
                        int piIdAreaGestion_TipoExpediente_ResultadoProcesal, 
                        int piIdAreaGestion_TipoExpediente_FormaFinalizacion, 
                        int piIdCodigoAreaTraslado
                    )
        {
            using (DataReportePorMateria oDataReportePorMateria = new DataReportePorMateria())
            {
                return oDataReportePorMateria.ListarReporteMateriaPenal
                    (
                        pvSelect,
                        piIdAreaGestion_TipoExpediente,	
                        piIdAreaGestion_TipoExpediente_Litigante,	
                        pvIdDepartamento, 
                        pvIdProvincia, 
                        piIdAreaGestion_TipoExpediente_Pretension,
                        pdFechaActoProcesalInicio, 
                        pdFechaActoProcesalFin, 
                        piIdAsunto_AreaGestion_TipoExpediente, 
                        piIdCodigoEstadoExpediente,
                        piIdAreaGestion_TipoExpediente_Instancia, 
                        piIdAsesor_AreaGestion_TipoExpediente, 
                        pdFechaEncargoAsesorInicio, 
                        pdFechaEncargoAsesorFin, 
                        pdFechaIngresoInicio, 
                        pdFechaIngresoFin, 
                        piIdAreaGestion_TipoExpediente_ViaProcedimental, 
                        piIdAreaGestion_TipoExpediente_ResultadoProcesal, 
                        piIdAreaGestion_TipoExpediente_FormaFinalizacion, 
                        piIdCodigoAreaTraslado
                    );
            }
        }


        public DataTable ListarReporteMateriaAdministrativo
                    (
                        string pvselect,
                        int piIdAreaGestion_TipoExpediente,
                        int piIdAreaGestion_TipoExpediente_Litigante,
                        string pvIdDepartamento,
                        string pvIdProvincia,
                        int piIdAreaGestion_TipoExpediente_Pretension,
                        DateTime pdFechaActoProcesalInicio,
                        DateTime pdFechaActoProcesalFin,
                        int piIdAsunto_AreaGestion_TipoExpediente,
                        int piIdCodigoEstadoExpediente,
                        int piIdAreaGestion_TipoExpediente_Instancia,
                        int piIdAsesor_AreaGestion_TipoExpediente,
                        int piIdAreaGestion_TipoExpediente_ResultadoProcesal,
                        int piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                        DateTime pdFechaNotificacionInicio,
                        DateTime pdFechaNotificacionFin,
                        Decimal pnMontoPretensionDesde,
                        Decimal pnMontoPretensionHasta,
                        Decimal pnMontoSentenciaDesde,
                        Decimal pnMontoSentenciaHasta,
                        DateTime pdFechaRegistraInicio,
                        DateTime pdFechaRegistraFin
                    )
        {
            using (DataReportePorMateria oDataReportePorMateria = new DataReportePorMateria())
            {
                return oDataReportePorMateria.ListarReporteMateriaAdministrativo
                    (
                        pvselect,
                        piIdAreaGestion_TipoExpediente,
                        piIdAreaGestion_TipoExpediente_Litigante,
                        pvIdDepartamento,
                        pvIdProvincia,
                        piIdAreaGestion_TipoExpediente_Pretension,
                        pdFechaActoProcesalInicio,
                        pdFechaActoProcesalFin,
                        piIdAsunto_AreaGestion_TipoExpediente,
                        piIdCodigoEstadoExpediente,
                        piIdAreaGestion_TipoExpediente_Instancia,
                        piIdAsesor_AreaGestion_TipoExpediente,
                        piIdAreaGestion_TipoExpediente_ResultadoProcesal,
                        piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                        pdFechaNotificacionInicio,
                        pdFechaNotificacionFin,
                        pnMontoPretensionDesde,
                        pnMontoPretensionHasta,
                        pnMontoSentenciaDesde,
                        pnMontoSentenciaHasta,
                        pdFechaRegistraInicio,
                        pdFechaRegistraFin
                    );
            }
        }

        public DataTable ListarReporteMateriaDañosAlaPlanta
            (
                        string pvselect,
                        int piIdAreaGestion_TipoExpediente,
                        int piIdAreaGestion_TipoExpediente_Litigante,
                        string pvIdDepartamento,
                        string pvIdProvincia,
                        int piIdAreaGestion_TipoExpediente_Pretension,
                        DateTime pdFechaActoProcesalInicio,
                        DateTime pdFechaActoProcesalFin,
                        int piIdAsunto_AreaGestion_TipoExpediente,
                        int piIdCodigoEstadoExpediente,
                        int piIdAreaGestion_TipoExpediente_Instancia,
                        int piIdAsesor_AreaGestion_TipoExpediente,
                        DateTime pdFechaEncargoAsesorInicio,
                        DateTime pdFechaEncargoAsesorFin,
                        DateTime pdFechaSiniestroInicio,
                        DateTime pdFechaSiniestroFin,
                        int piIdAreaGestion_TipoExpediente_ViaProcedimental,
                        int piIdAreaGestion_TipoExpediente_ResultadoProcesal,
                        int pidCodigoAreaTraslado,
                        int piIdAreaGestion_TipoExpediente_FormaFinalizacion
            )
        {
            using (DataReportePorMateria oDataReportePorMateria = new DataReportePorMateria())
            {
                return oDataReportePorMateria.ListarReporteMateriaDañosAlaPlanta
                    (
                        pvselect,
                        piIdAreaGestion_TipoExpediente,
                        piIdAreaGestion_TipoExpediente_Litigante,
                        pvIdDepartamento,
                        pvIdProvincia,
                        piIdAreaGestion_TipoExpediente_Pretension,
                        pdFechaActoProcesalInicio,
                        pdFechaActoProcesalFin,
                        piIdAsunto_AreaGestion_TipoExpediente,
                        piIdCodigoEstadoExpediente,
                        piIdAreaGestion_TipoExpediente_Instancia,
                        piIdAsesor_AreaGestion_TipoExpediente,
                        pdFechaEncargoAsesorInicio,
                        pdFechaEncargoAsesorFin,
                        pdFechaSiniestroInicio,
                        pdFechaSiniestroFin,
                        piIdAreaGestion_TipoExpediente_ViaProcedimental,
                        piIdAreaGestion_TipoExpediente_ResultadoProcesal,
                        pidCodigoAreaTraslado,
                        piIdAreaGestion_TipoExpediente_FormaFinalizacion
                    );
            }
        }

        public DataTable ListarReporteMateriaCivil
            (
                string pvselect,
                int piIdAreaGestion_TipoExpediente,
                int piIdAreaGestion_TipoExpediente_Litigante,
                string pvIdDepartamento,
                string pvIdProvincia,
                int piIdAreaGestion_TipoExpediente_Pretension,
                DateTime pdFechaActoProcesalInicio,
                DateTime pdFechaActoProcesalFin,
                int piIdAsunto_AreaGestion_TipoExpediente,
                int piIdCodigoEstadoExpediente,
                int piIdAreaGestion_TipoExpediente_Instancia,
                int piIdAsesor_AreaGestion_TipoExpediente,
                DateTime pdFechaNotificacionInicio,
                DateTime pdFechaNotificacionFin,
                DateTime pdFechaIngresoInicio,
                DateTime pdFechaIngresoFin,
                DateTime pdFechaEncargoAsesorInicio,
                DateTime pdFechaEncargoAsesorFin,
                int piIdAreaGestion_TipoExpediente_ViaProcedimental,
                int piIdAreaGestion_TipoExpediente_ResultadoProcesal,
                int piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                int piIdExpedienteAcumula,
                decimal pnMontoPretensionDesde,
                decimal pnMontoPretensionHasta,
                int piIdCodigoRelevancia,
                int piIndPrescripcion
            )
        {
            using (DataReportePorMateria oDataReportePorMateria = new DataReportePorMateria())
            {
                return oDataReportePorMateria.ListarReporteMateriaCivil
                    (
                        pvselect,
                        piIdAreaGestion_TipoExpediente,
                        piIdAreaGestion_TipoExpediente_Litigante,
                        pvIdDepartamento,
                        pvIdProvincia,
                        piIdAreaGestion_TipoExpediente_Pretension,
                        pdFechaActoProcesalInicio,
                        pdFechaActoProcesalFin,
                        piIdAsunto_AreaGestion_TipoExpediente,
                        piIdCodigoEstadoExpediente,
                        piIdAreaGestion_TipoExpediente_Instancia,
                        piIdAsesor_AreaGestion_TipoExpediente,
                        pdFechaNotificacionInicio,
                        pdFechaNotificacionFin,
                        pdFechaIngresoInicio,
                        pdFechaIngresoFin,
                        pdFechaEncargoAsesorInicio,
                        pdFechaEncargoAsesorFin,
                        piIdAreaGestion_TipoExpediente_ViaProcedimental,
                        piIdAreaGestion_TipoExpediente_ResultadoProcesal,
                        piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                        piIdExpedienteAcumula,
                        pnMontoPretensionDesde,
                        pnMontoPretensionHasta,
                        piIdCodigoRelevancia,
                        piIndPrescripcion                    
                );
            }
        }

    }
}
