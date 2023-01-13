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
    public class BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso : ServicedComponent
    {
        public BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso()
        {
        }

        #region "No Transaccionales"

        public Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE Detalle(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Detalle(piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso);
            }
        }

        public DataTable Listar(
                int piIdExpediente_Asesor_AreaGestion_TipoExpediente,
                int piIdExpediente,
                int piIdAreaGestion_TipoExpediente_TipoIngreso)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Listar(
                        piIdExpediente_Asesor_AreaGestion_TipoExpediente,
                        piIdExpediente,
                        piIdAreaGestion_TipoExpediente_TipoIngreso);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE);
        }

        public int Eliminar(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Eliminar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE);
        }

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso.Modificar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE);
        }

        #endregion
    }
}
