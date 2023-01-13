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
    public class BePeriodo_AreaGestion_TipoExpediente
    {
        public BePeriodo_AreaGestion_TipoExpediente()
        {
        }

        #region "No Transaccionales"

        public Periodo_AreaGestion_TipoExpedienteBE RecuperaPeriodoActivo(int piIdAreaGestion_TipoExpediente)
        {
            using (DataPeriodo_AreaGestion_TipoExpediente oDataPeriodo_AreaGestion_TipoExpediente = new DataPeriodo_AreaGestion_TipoExpediente())
            {
                return oDataPeriodo_AreaGestion_TipoExpediente.RecuperaPeriodoActivo(piIdAreaGestion_TipoExpediente);
            }
        }


        #endregion

        #region "Transaccionales"

        #endregion

    }
}
