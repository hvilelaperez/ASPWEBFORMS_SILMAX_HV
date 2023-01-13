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
    public class BeConsultasGenerales: ServicedComponent
    {

        public BeConsultasGenerales()
        {
        }

        #region "NoTransaccionales"

        public DataTable ListarConsultaEgresos(int agtec_iIdAreaGestion_TipoExpediente, int tablc_iIdCodigoModalidadEgreso, int tablc_iIdCodigoTipoEgreso, int aatec_iIdAsunto_AreaGestion_TipoExpediente, string expec_vNumeroExpediente, int tablc_iIdCodigoEstadoPago, DateTime eamec_dFechaRegistra_inicio, DateTime eamec_dFechaRegistra_fin)
        {           
            using (DataConsultasGenerales oDataConsultasGenerales = new DataConsultasGenerales())
            {
                return oDataConsultasGenerales.ListarConsultaEgresos(agtec_iIdAreaGestion_TipoExpediente, tablc_iIdCodigoModalidadEgreso, tablc_iIdCodigoTipoEgreso, aatec_iIdAsunto_AreaGestion_TipoExpediente, expec_vNumeroExpediente, tablc_iIdCodigoEstadoPago, eamec_dFechaRegistra_inicio, eamec_dFechaRegistra_fin);
            }
        }

        public DataTable ListarConsultaExpediente(ExpedienteBE oExpedienteBE, String Localidad, String FormaFinalizacion, DateTime CambioEstadoAFecha, String UltimoActoProcesal, DateTime FechaUltimoActoProcesal, int Pretension, int Instancia, int Asesor, String NombreLitigante, int TipoPersonaEmpresa, int TipoLitigante, int CambioEstado, int CambioEstadoMes, int CambioEstadoAnio, int EstadoAcumulado, String NumeroJuzgado)
        {
            using (DataConsultasGenerales oDataConsultasGenerales = new DataConsultasGenerales())
            {
                return oDataConsultasGenerales.ListarConsultaExpediente(oExpedienteBE, Localidad, FormaFinalizacion, CambioEstadoAFecha, UltimoActoProcesal, FechaUltimoActoProcesal, Pretension, Instancia, Asesor, NombreLitigante, TipoPersonaEmpresa, TipoLitigante, CambioEstado, CambioEstadoMes, CambioEstadoAnio, EstadoAcumulado, NumeroJuzgado);
            }
        }

        public DataTable ListarConsultaPrefactura(int pagtec_iIdAreaGestion_TipoExpediente, int? piTipoPrefactura, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, int? piAagtc_iIdAsesor_AreaGestion_TipoExpediente, int? piPeemc_iIdPersonaEmpresa, DateTime? peric_dFechaInicioPeriodo, DateTime? peric_dFechaFinPeriodo, int piTipo_honorario, int tablc_iIdCodigoEstadoPrefactura)
        {
            using (DataConsultasGenerales oDataConsultasGenerales = new DataConsultasGenerales())
            {
                return oDataConsultasGenerales.ListarConsultaPrefactura(pagtec_iIdAreaGestion_TipoExpediente, piTipoPrefactura, piAatec_iIdAsunto_AreaGestion_TipoExpediente, piAagtc_iIdAsesor_AreaGestion_TipoExpediente, piPeemc_iIdPersonaEmpresa, peric_dFechaInicioPeriodo, peric_dFechaFinPeriodo, piTipo_honorario, tablc_iIdCodigoEstadoPrefactura);
            }
        }

        #endregion "NoTransaccionales"

    }

}
