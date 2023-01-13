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
    public class BeAsesor_AreaGestion_TipoExpediente: ServicedComponent
    {
        public BeAsesor_AreaGestion_TipoExpediente()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar(int iIdAsesor_AreaGestion_TipoExpediente,int iIdAreaGestion_TipoExpediente, int iIdAsesor)
        {
            using (DataAsesor_AreaGestion_TipoExpediente oDataAsesor_AreaGestion_TipoExpediente = new DataAsesor_AreaGestion_TipoExpediente())
            {
                return oDataAsesor_AreaGestion_TipoExpediente.Listar(iIdAsesor_AreaGestion_TipoExpediente,iIdAreaGestion_TipoExpediente, iIdAsesor);
            }
        }

        #endregion "NoTransaccionales"



        #region "Transaccionales"
      

        #endregion "Transaccionales"

    }
}
