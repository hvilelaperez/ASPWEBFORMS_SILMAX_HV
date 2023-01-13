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
    public class BeReporteComite : ServicedComponent
    {
        public BeReporteComite()
        {
        }

        #region "No Transaccionales"

        public DataTable ListarReporteProcesosArchivados(
                int piIdAreaGestion_TipoExpediente,
                int? piIdAreaGestion_TipoExpediente_Litigante,
                string pvIdDepartamento,
                int? piIdAsunto_AreaGestion_TipoExpediente,
                decimal? pdMontoSentencia,
                int? piIdCodigoPena,
                DateTime? pdFechaArchivamiento_inicio,
                DateTime? pdFechaArchivamiento_fin,
                int? piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                int? piIdCodigoEstadoExpediente)

        {
            using (DataReporteComite oDataReporteComite = new DataReporteComite())
            {
                return oDataReporteComite.ListarReporteProcesosArchivados(
                        piIdAreaGestion_TipoExpediente,
                        piIdAreaGestion_TipoExpediente_Litigante,
                        pvIdDepartamento,
                        piIdAsunto_AreaGestion_TipoExpediente,
                        pdMontoSentencia,
                        piIdCodigoPena,
                        pdFechaArchivamiento_inicio,
                        pdFechaArchivamiento_fin,
                        piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                        piIdCodigoEstadoExpediente);
            }
        }

        public DataTable ListarReporteArchivadoAgrupado(
                        int piIdAreaGestion_TipoExpediente,
                        int? piIdAreaGestion_TipoExpediente_Litigante,
                        string pvIdDepartamento,
                        int? piIdAsunto_AreaGestion_TipoExpediente,
                        decimal? pnMontoSentencia,
                        int? piIdCodigoPena,
                        DateTime? pdFechaArchivamiento_inicio,
                        DateTime? pdFechaArchivamiento_fin,
                        int? piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                        int? piIdCodigoEstadoExpediente)
        {
            using (DataReporteComite oDataReporteComite = new DataReporteComite())
            {
                return oDataReporteComite.ListarReporteArchivadoAgrupado(
                        piIdAreaGestion_TipoExpediente,
                        piIdAreaGestion_TipoExpediente_Litigante,
                        pvIdDepartamento,
                        piIdAsunto_AreaGestion_TipoExpediente,
                        pnMontoSentencia,
                        piIdCodigoPena,                            
                        pdFechaArchivamiento_inicio,
                        pdFechaArchivamiento_fin,
                        piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                        piIdCodigoEstadoExpediente);
            }
        }

        public DataTable ListarReporteProcesosJudicialesAnio(
                         int piIdAreaGestion_TipoExpediente,
                         int? piIdAreaGestion_TipoExpediente_Litigante,
                         string pvIdDepartamento,
                         int? piIdAsunto_AreaGestion_TipoExpediente,
                         int? piIdCodigoPena,
                         int? piAnioCurso,
                         int? pimes_inicio,
                         int? pimes_fin,
                         int? piIdCodigoEstadoExpediente
            )
        {
            using (DataReporteComite oDataReporteComite = new DataReporteComite())
            {
                return oDataReporteComite.ListarReporteProcesosJudicialesAnio
                    (
                         piIdAreaGestion_TipoExpediente,
                         piIdAreaGestion_TipoExpediente_Litigante,
                         pvIdDepartamento,
                         piIdAsunto_AreaGestion_TipoExpediente,
                         piIdCodigoPena,
                         piAnioCurso,
                         pimes_inicio,
                         pimes_fin,
                         piIdCodigoEstadoExpediente
                 );
            }
        }

        public DataTable ListarReporteProcedimientosAdministrativosPorcentaje(
                int piIdAreaGestion_TipoExpediente,
                int? piIdTipoCompetencia,
                string pvIdDepartamento,
                int? piIdAsunto_AreaGestion_TipoExpediente,
                decimal? pdMontoSentencia,
                int? piIdCodigoPena,
                DateTime? pdFechaArchivamiento_inicio,
                DateTime? pdFechaArchivamiento_fin,
                int? piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                int? piIdCodigoEstadoExpediente)
        {
            using (DataReporteComite oDataReporteComite = new DataReporteComite())
            {
                return oDataReporteComite.ListarReporteProcedimientosAdministrativosPorcentaje(
                        piIdAreaGestion_TipoExpediente,
                        piIdTipoCompetencia,
                        pvIdDepartamento,
                        piIdAsunto_AreaGestion_TipoExpediente,
                        pdMontoSentencia,
                        piIdCodigoPena,
                        pdFechaArchivamiento_inicio,
                        pdFechaArchivamiento_fin,
                        piIdAreaGestion_TipoExpediente_FormaFinalizacion,
                        piIdCodigoEstadoExpediente);
            }
        }

        #endregion

    }
}
