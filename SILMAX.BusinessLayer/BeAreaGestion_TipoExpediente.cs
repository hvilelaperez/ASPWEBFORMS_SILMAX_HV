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
    public class BeAreaGestion_TipoExpediente: ServicedComponent
    {
        public BeAreaGestion_TipoExpediente()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar(int piIdCodigoAreaGestion, String piIdCodigoTipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente oDataAreaGestion_TipoExpediente = new DataAreaGestion_TipoExpediente())
            {
                return oDataAreaGestion_TipoExpediente.Listar(piIdCodigoAreaGestion, piIdCodigoTipoExpediente);
            }
        }

        public int Retornar_IdAreaGestion_TipoExpediente(int piIdCodigoAreaGestion, String piIdCodigoTipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente oDataAreaGestion_TipoExpediente = new DataAreaGestion_TipoExpediente())
            {
                return oDataAreaGestion_TipoExpediente.Retornar_IdAreaGestion_TipoExpediente(piIdCodigoAreaGestion, piIdCodigoTipoExpediente);
            }
        }

        public DataTable ListarAreaGestion_Por_TipoExpediente(int piIdCodigoTipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente oDataAreaGestion_TipoExpediente = new DataAreaGestion_TipoExpediente())
            {
                return oDataAreaGestion_TipoExpediente.ListarAreaGestion_Por_TipoExpediente(piIdCodigoTipoExpediente);
            }
        }

        /// <summary>
        /// Autor       : Gustavo Cuentas
        /// </summary>
        /// <param name="tablc_iIdCodigoAreaGestion"></param>
        /// <returns></returns>
        public DataTable ListarAreaGestionTipoExpedientePorArea_Activos(int? tablc_iIdCodigoAreaGestion)
        {

            try
            {
                using (DataAreaGestion_TipoExpediente oData = new DataAreaGestion_TipoExpediente())
                {
                    return oData.ListarAreaGestionTipoExpedientePorArea_Activos(tablc_iIdCodigoAreaGestion);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion "NoTransaccionales"

        #region "Transaccionales"
      

        #endregion "Transaccionales"

    }
}
