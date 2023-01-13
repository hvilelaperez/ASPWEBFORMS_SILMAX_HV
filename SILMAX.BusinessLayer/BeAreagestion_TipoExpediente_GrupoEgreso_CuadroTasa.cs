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
    public class BeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa: ServicedComponent
    {
        public BeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar(int piAtgec_iIdAreaGestion_TipoExpediente_GrupoEgreso)
        {
            using (DataAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa oDataAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa = new DataAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa())
            {
                return oDataAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa.Listar(piAtgec_iIdAreaGestion_TipoExpediente_GrupoEgreso);
            }
        }
        
        #endregion "NoTransaccionales"


        #region "Transaccionales"
      
        #endregion "Transaccionales"

    }
}

