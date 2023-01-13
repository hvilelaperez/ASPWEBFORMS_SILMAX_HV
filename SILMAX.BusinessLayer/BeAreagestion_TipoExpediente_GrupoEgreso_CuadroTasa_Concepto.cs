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
    public class BeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto: ServicedComponent
    {
        public BeAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar(int piAtgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa)
        {
            using (DataAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto oDataAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto = new DataAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto())
            {
                return oDataAreagestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto.Listar(piAtgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa);
            }
        }
        
        #endregion "NoTransaccionales"


        #region "Transaccionales"
      
        #endregion "Transaccionales"

    }
}

