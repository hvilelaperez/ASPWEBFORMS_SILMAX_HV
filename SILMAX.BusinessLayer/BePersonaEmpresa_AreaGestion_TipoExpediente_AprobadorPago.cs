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
    public class BePersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago: ServicedComponent
    {
        public BePersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago oDataPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago = new DataPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago())
            {
                return oDataPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago.Listar(piIdAreaGestion_TipoExpediente);
            }
        }

        #endregion "NoTransaccionales"

        #region "Transaccionales"


        #endregion "Transaccionales"

    }
}
