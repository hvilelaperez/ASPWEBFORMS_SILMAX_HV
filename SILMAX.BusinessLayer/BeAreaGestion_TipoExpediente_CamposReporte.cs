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
    public class BeAreaGestion_TipoExpediente_CamposReporte : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_CamposReporte()
        {
        }

        #region "No Transaccionales"
        public DataTable Listar(int piIdCodigoTipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_CamposReporte oDataAreaGestion_TipoExpediente_CamposReporte = new DataAreaGestion_TipoExpediente_CamposReporte())
            {
                return oDataAreaGestion_TipoExpediente_CamposReporte.Listar(piIdCodigoTipoExpediente);
            }
        }

        #endregion

    }
}
