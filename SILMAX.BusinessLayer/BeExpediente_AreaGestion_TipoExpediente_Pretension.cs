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
    public class BeExpediente_AreaGestion_TipoExpediente_Pretension : ServicedComponent
    {
        public BeExpediente_AreaGestion_TipoExpediente_Pretension()
        {
        }

        #region "No Transaccionales"
        public Expediente_AreaGestion_TipoExpediente_PretensionBE Detalle(int piIdExpediente_AreaGestion_TipoExpediente_Pretension)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_Pretension oDataExpediente_AreaGestion_TipoExpediente_Pretension = new DataExpediente_AreaGestion_TipoExpediente_Pretension())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_Pretension.Detalle(piIdExpediente_AreaGestion_TipoExpediente_Pretension);
            }
        }

        public DataTable Listar(int piIdExpediente, int piIdAreaGestion_TipoExpediente)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_Pretension oDataExpediente_AreaGestion_TipoExpediente_Pretension = new DataExpediente_AreaGestion_TipoExpediente_Pretension())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_Pretension.Listar(piIdExpediente,piIdAreaGestion_TipoExpediente);
            }
        }

        #endregion

        #region "Transaccionales"
        public int Insertar(Expediente_AreaGestion_TipoExpediente_PretensionBE oExpediente_AreaGestion_TipoExpediente_PretensionBE)
        {
            DataExpediente_AreaGestion_TipoExpediente_Pretension oDataExpediente_AreaGestion_TipoExpediente_Pretension = new DataExpediente_AreaGestion_TipoExpediente_Pretension();
            return oDataExpediente_AreaGestion_TipoExpediente_Pretension.Insertar(oExpediente_AreaGestion_TipoExpediente_PretensionBE);
        }

        public int Eliminar(Expediente_AreaGestion_TipoExpediente_PretensionBE oExpediente_AreaGestion_TipoExpediente_PretensionBE)
        {
            DataExpediente_AreaGestion_TipoExpediente_Pretension oDataExpediente_AreaGestion_TipoExpediente_Pretension = new DataExpediente_AreaGestion_TipoExpediente_Pretension();
            return oDataExpediente_AreaGestion_TipoExpediente_Pretension.Eliminar(oExpediente_AreaGestion_TipoExpediente_PretensionBE);
        }

        public int Modificar(Expediente_AreaGestion_TipoExpediente_PretensionBE oExpediente_AreaGestion_TipoExpediente_PretensionBE)
        {
            DataExpediente_AreaGestion_TipoExpediente_Pretension oDataExpediente_AreaGestion_TipoExpediente_Pretension = new DataExpediente_AreaGestion_TipoExpediente_Pretension();
            return oDataExpediente_AreaGestion_TipoExpediente_Pretension.Modificar(oExpediente_AreaGestion_TipoExpediente_PretensionBE);
        }

        #endregion

    }
}
