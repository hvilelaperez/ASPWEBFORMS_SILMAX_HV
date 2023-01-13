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
    public class BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros :  ServicedComponent
    {
        public BeExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros()
        {
        }

        #region "No Transaccionales"

        public Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE Detalle(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros();
            //using (DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Detalle(piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros);
            }
        }

        public DataTable Listar(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros();
            //using (DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Listar(piIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE);
        }

        public int Eliminar(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Eliminar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE);
        }

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = new DataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros.Modificar(oExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE);
        }

        #endregion

    }
}
