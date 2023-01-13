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
    public class BeExpediente_AreaGestion_TipoExpediente_Excepcion : ServicedComponent
    {
        public BeExpediente_AreaGestion_TipoExpediente_Excepcion()
        {
        }

        #region "No Transaccionales"

        public Expediente_AreaGestion_TipoExpediente_ExcepcionBE Detalle(int piIdExpediente_Seguimiento)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_Excepcion oDataExpediente_AreaGestion_TipoExpediente_Excepcion = new DataExpediente_AreaGestion_TipoExpediente_Excepcion())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_Excepcion.Detalle(piIdExpediente_Seguimiento);
            }
        }

        public DataTable Listar(int piIdExpediente, int piIdAreaGestion_TipoExpediente)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_Excepcion oDataExpediente_AreaGestion_TipoExpediente_Excepcion = new DataExpediente_AreaGestion_TipoExpediente_Excepcion())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_Excepcion.Listar(piIdExpediente, piIdAreaGestion_TipoExpediente);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Insertar(Expediente_AreaGestion_TipoExpediente_ExcepcionBE oExpediente_AreaGestion_TipoExpediente_Excepcion)
        {
            DataExpediente_AreaGestion_TipoExpediente_Excepcion oDataExpediente_AreaGestion_TipoExpediente_Excepcion = new DataExpediente_AreaGestion_TipoExpediente_Excepcion();
            return oDataExpediente_AreaGestion_TipoExpediente_Excepcion.Insertar(oExpediente_AreaGestion_TipoExpediente_Excepcion);
        }

        public int Eliminar(Expediente_AreaGestion_TipoExpediente_ExcepcionBE oExpediente_AreaGestion_TipoExpediente_Excepcion)
        {
            DataExpediente_AreaGestion_TipoExpediente_Excepcion oDataExpediente_AreaGestion_TipoExpediente_Excepcion = new DataExpediente_AreaGestion_TipoExpediente_Excepcion();
            return oDataExpediente_AreaGestion_TipoExpediente_Excepcion.Eliminar(oExpediente_AreaGestion_TipoExpediente_Excepcion);
        }

        public int Modificar(Expediente_AreaGestion_TipoExpediente_ExcepcionBE oExpediente_AreaGestion_TipoExpediente_Excepcion)
        {
            DataExpediente_AreaGestion_TipoExpediente_Excepcion oDataExpediente_AreaGestion_TipoExpediente_Excepcion = new DataExpediente_AreaGestion_TipoExpediente_Excepcion();
            return oDataExpediente_AreaGestion_TipoExpediente_Excepcion.Modificar(oExpediente_AreaGestion_TipoExpediente_Excepcion);
        }

        #endregion

    }
}
