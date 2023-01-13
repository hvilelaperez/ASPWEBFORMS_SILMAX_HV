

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
    public class BeExpediente_AreaGestion_TipoExpediente_Instancia : ServicedComponent
    {
        public BeExpediente_AreaGestion_TipoExpediente_Instancia()
            {
            }

        #region "No Transaccionales"


        public DataTable Listar(int iIdExpediente_AreaGestion_TipoExpediente_Instancia, int iIdExpediente, int iIdAreaGestion_TipoExpediente_Instancia)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_Instancia oDataExpediente_AreaGestion_TipoExpediente_Instancia = new DataExpediente_AreaGestion_TipoExpediente_Instancia())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_Instancia.Listar(iIdExpediente_AreaGestion_TipoExpediente_Instancia, iIdExpediente, iIdAreaGestion_TipoExpediente_Instancia);
            }
        }

        #endregion

        #region "Transaccionales"

        //public int Insertar(Expediente_AreaGestion_TipoExpediente_InstanciaBE oExpediente_AreaGestion_TipoExpediente_InstanciaBE)
        //{
        //    DataExpediente_AreaGestion_TipoExpediente_Instancia oDataExpediente_AreaGestion_TipoExpediente_Instancia = new DataExpediente_AreaGestion_TipoExpediente_Instancia();
        //    return oDataExpediente_AreaGestion_TipoExpediente_Instancia.Insertar(oExpediente_AreaGestion_TipoExpediente_InstanciaBE);
        //}

        #endregion

    }
}
