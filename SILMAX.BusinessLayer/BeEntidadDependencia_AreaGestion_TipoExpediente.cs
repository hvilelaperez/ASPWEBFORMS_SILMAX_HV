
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
    public class BeEntidadDependencia_AreaGestion_TipoExpediente : ServicedComponent
    {
        public BeEntidadDependencia_AreaGestion_TipoExpediente()
            {
            }

        #region "No Transaccionales"

        public EntidadDependencia_AreaGestion_TipoExpedienteBE Detalle(int iIdEntidadDependencia_AreaGestion_TipoExpediente, int iIdAreaGestion_TipoExpediente, int iIdEntidadDependencia)
        {
            using (DataEntidadDependencia_AreaGestion_TipoExpediente oDataEntidadDependencia_AreaGestion_TipoExpediente = new DataEntidadDependencia_AreaGestion_TipoExpediente())
            {
                return oDataEntidadDependencia_AreaGestion_TipoExpediente.Detalle(iIdEntidadDependencia_AreaGestion_TipoExpediente, iIdAreaGestion_TipoExpediente, iIdEntidadDependencia);
            }
        }

        public DataTable Listar(int iIdEntidadDependencia_AreaGestion_TipoExpediente, int iIdAreaGestion_TipoExpediente, int iIdEntidadDependencia)
        {
            using (DataEntidadDependencia_AreaGestion_TipoExpediente oDataEntidadDependencia_AreaGestion_TipoExpediente = new DataEntidadDependencia_AreaGestion_TipoExpediente())
            {
                return oDataEntidadDependencia_AreaGestion_TipoExpediente.Listar(iIdEntidadDependencia_AreaGestion_TipoExpediente, iIdAreaGestion_TipoExpediente, iIdEntidadDependencia);
            }
        }

        public DataTable Listar()
        {
            using (DataEntidadDependencia_AreaGestion_TipoExpediente oDataEntidadDependencia_AreaGestion_TipoExpediente = new DataEntidadDependencia_AreaGestion_TipoExpediente())
            {
                return oDataEntidadDependencia_AreaGestion_TipoExpediente.Listar();
            }
        }

        #endregion

        #region "Transaccionales"

        public int Insertar(EntidadDependencia_AreaGestion_TipoExpedienteBE oEntidadDependencia_AreaGestion_TipoExpedienteBE)
        {
            DataEntidadDependencia_AreaGestion_TipoExpediente oDataEntidadDependencia_AreaGestion_TipoExpediente = new DataEntidadDependencia_AreaGestion_TipoExpediente();
            return oDataEntidadDependencia_AreaGestion_TipoExpediente.Insertar(oEntidadDependencia_AreaGestion_TipoExpedienteBE);
        }

        public int Modificar(EntidadDependencia_AreaGestion_TipoExpedienteBE oEntidadDependencia_AreaGestion_TipoExpedienteBE)
        {
            DataEntidadDependencia_AreaGestion_TipoExpediente oDataEntidadDependencia_AreaGestion_TipoExpediente = new DataEntidadDependencia_AreaGestion_TipoExpediente();
            return oDataEntidadDependencia_AreaGestion_TipoExpediente.Modificar(oEntidadDependencia_AreaGestion_TipoExpedienteBE);
        }

        public int Eliminar(EntidadDependencia_AreaGestion_TipoExpedienteBE oEntidadDependencia_AreaGestion_TipoExpedienteBE)
        {
            DataEntidadDependencia_AreaGestion_TipoExpediente oDataEntidadDependencia_AreaGestion_TipoExpediente = new DataEntidadDependencia_AreaGestion_TipoExpediente();
            return oDataEntidadDependencia_AreaGestion_TipoExpediente.Eliminar(oEntidadDependencia_AreaGestion_TipoExpedienteBE);
        }

        #endregion


        }
}
