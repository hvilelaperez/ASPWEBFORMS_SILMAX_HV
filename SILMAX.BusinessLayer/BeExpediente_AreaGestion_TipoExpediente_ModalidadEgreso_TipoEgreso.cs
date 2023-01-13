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
    public class BeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
    {
        public BeExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso()
        {
        }

        #region "No Transaccionales"
        public Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE Detalle(int piIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = new DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Detalle(piIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso);
            }
        }


        public DataTable Listar(int piIdExpediente, int piIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = new DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Listar(piIdExpediente, piIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso);
            }
        }
        #endregion

        #region "Transaccionales"
        public int Insertar(Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso)
        {
            DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = new DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso();
            return oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Insertar(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso);
        }

        public int Modificar(Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso)
        {
            DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = new DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso();
            return oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Modificar(oExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso);
        }

        public int Eliminar(
                int piIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso,
                int piIdUsuarioElimina)
        {
            DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = new DataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso();
            return oDataExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso.Eliminar(piIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso, piIdUsuarioElimina);
        }

        #endregion
    }
}
