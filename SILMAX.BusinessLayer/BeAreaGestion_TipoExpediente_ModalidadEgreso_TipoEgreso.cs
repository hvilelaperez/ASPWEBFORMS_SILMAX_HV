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
    public class BeAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso()
        {
        }

        #region "No Transaccionales"
        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = new DataAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Listar(piIdAreaGestion_TipoExpediente);
            }
        }

        #endregion

        #region "Transaccionales"
        #endregion
    }
}
