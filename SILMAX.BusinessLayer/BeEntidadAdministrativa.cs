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
    public class BeEntidadAdministrativa : ServicedComponent
    {
        public BeEntidadAdministrativa()
        {

        }
        #region "NoTransaccionales"

        public DataTable ListarEntidadAdministrativaAreaGestionTipoExpediente(int piIdAreaGestion_TipoExpediente, int piIdCodigoAreaGestion)
        {
            using (DataEntidadAdministrativa oEntidadAdministrativa = new DataEntidadAdministrativa())
            {
                return oEntidadAdministrativa.ListarEntidadAdministrativaAreaGestionTipoExpediente(piIdAreaGestion_TipoExpediente, piIdCodigoAreaGestion);
            }
        }


        #endregion "NoTransaccionales"



        #region "Transaccionales"


        #endregion "Transaccionales"

    }
}
