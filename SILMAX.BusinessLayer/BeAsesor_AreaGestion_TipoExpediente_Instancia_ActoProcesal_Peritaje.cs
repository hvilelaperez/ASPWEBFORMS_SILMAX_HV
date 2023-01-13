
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
    public class BeAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje : ServicedComponent
    {
        public BeAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje()
            {
            }

        #region "No Transaccionales"

        public DataTable Listar(int iIdAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje, int iIdAsesor_AreaGestion_TipoExpediente, int iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal)
        {
            using (DataAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje oDataAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje = new DataAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje())
            {
                return oDataAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje.Listar(iIdAsesor_AreaGestion_TipoExpediente_Instancia_ActoProcesal_Peritaje, iIdAsesor_AreaGestion_TipoExpediente, iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal);
            }
        }

        #endregion

        #region "Transaccionales"
       

        #endregion


        }
}

