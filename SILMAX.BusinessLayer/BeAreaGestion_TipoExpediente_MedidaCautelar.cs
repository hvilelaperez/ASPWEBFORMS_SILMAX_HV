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
    public class BeAreaGestion_TipoExpediente_MedidaCautelar : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_MedidaCautelar()
        {

        }
        
        #region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente, int piIdExpediente)
        {
            using (DataAreaGestion_TipoExpediente_MedidaCautelar oDataAreaGestion_TipoExpediente_MedidaCautelar = new DataAreaGestion_TipoExpediente_MedidaCautelar())
            {
                return oDataAreaGestion_TipoExpediente_MedidaCautelar.Listar(piIdAreaGestion_TipoExpediente,  piIdExpediente);
            }
        }

        #endregion "NoTransaccionales"



        #region "Transaccionales"


        #endregion "Transaccionales"

    }
}
