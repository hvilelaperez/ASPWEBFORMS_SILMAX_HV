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
    public class BeExpediente_AreaGestion_TipoExpediente_Garantia : ServicedComponent
    {
        public BeExpediente_AreaGestion_TipoExpediente_Garantia()
            {
            }

        #region "No Transaccionales"
        public Expediente_AreaGestion_TipoExpediente_GarantiaBE Detalle(int piIdExpediente_AreaGestion_TipoExpediente_Garantia)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_Garantia oDataExpediente_AreaGestion_TipoExpediente_Garantia = new DataExpediente_AreaGestion_TipoExpediente_Garantia())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_Garantia.Detalle(piIdExpediente_AreaGestion_TipoExpediente_Garantia);
            }
        }

        public DataTable Listar(int piIdExpediente)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_Garantia oDataExpediente_AreaGestion_TipoExpediente_Garantia = new DataExpediente_AreaGestion_TipoExpediente_Garantia())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_Garantia.Listar(piIdExpediente);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Modificar(Expediente_AreaGestion_TipoExpediente_GarantiaBE oExpediente_AreaGestion_TipoExpediente_GarantiaBE)
        {
            DataExpediente_AreaGestion_TipoExpediente_Garantia oDataExpediente_AreaGestion_TipoExpediente_Garantia = new DataExpediente_AreaGestion_TipoExpediente_Garantia();
            return oDataExpediente_AreaGestion_TipoExpediente_Garantia.Modificar(oExpediente_AreaGestion_TipoExpediente_GarantiaBE);
        }

        public int Insertar(Expediente_AreaGestion_TipoExpediente_GarantiaBE oExpediente_AreaGestion_TipoExpediente_GarantiaBE)
        {
            DataExpediente_AreaGestion_TipoExpediente_Garantia oDataExpediente_AreaGestion_TipoExpediente_Garantia = new DataExpediente_AreaGestion_TipoExpediente_Garantia();
            return oDataExpediente_AreaGestion_TipoExpediente_Garantia.Insertar(oExpediente_AreaGestion_TipoExpediente_GarantiaBE);
        }

        public int Eliminar(Expediente_AreaGestion_TipoExpediente_GarantiaBE oExpediente_AreaGestion_TipoExpediente_GarantiaBE)
        {
            DataExpediente_AreaGestion_TipoExpediente_Garantia oDataExpediente_AreaGestion_TipoExpediente_Garantia = new DataExpediente_AreaGestion_TipoExpediente_Garantia();
            return oDataExpediente_AreaGestion_TipoExpediente_Garantia.Eliminar(oExpediente_AreaGestion_TipoExpediente_GarantiaBE);
        }

        #endregion


        }
}
