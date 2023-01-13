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
    public class BeAsunto: ServicedComponent
    {
        public BeAsunto()
        {

        }
        #region "NoTransaccionales"

        public DataTable ListarAsuntoAreaGestionTipoExpediente(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAsunto oDataAsunto = new DataAsunto())
            {
                return oDataAsunto.ListarAsuntoAreaGestionTipoExpediente(piIdAreaGestion_TipoExpediente);
            }
        }
        
        #endregion "NoTransaccionales"
        
        #region "Transaccionales"
      
        #endregion "Transaccionales"
    }
}
