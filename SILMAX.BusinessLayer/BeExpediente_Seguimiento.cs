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
    public class BeExpediente_Seguimiento : ServicedComponent
    {
        public BeExpediente_Seguimiento()
        {
        }

        #region "No Transaccionales"

        public Expediente_SeguimientoBE Detalle(int piIdExpediente_Seguimiento)
        {
            using (DataExpediente_Seguimiento oDataExpediente_Seguimiento = new DataExpediente_Seguimiento())
            {
                return oDataExpediente_Seguimiento.Detalle(piIdExpediente_Seguimiento);
            }
        }

        public DataTable Listar(int piIdExpediente)
        {
            using (DataExpediente_Seguimiento oDataExpediente_Seguimiento = new DataExpediente_Seguimiento())
            {
                return oDataExpediente_Seguimiento.Listar(piIdExpediente);
            }
        }

        #endregion 

        #region "Transaccionales"

        public int Insertar(Expediente_SeguimientoBE oExpediente_SeguimientoBE)
        {
            DataExpediente_Seguimiento oDataExpediente_Seguimiento = new DataExpediente_Seguimiento();
            return oDataExpediente_Seguimiento.Insertar(oExpediente_SeguimientoBE);
        }

        public int Eliminar(Expediente_SeguimientoBE oExpediente_Seguimiento)
        {
            DataExpediente_Seguimiento oDataExpediente_Seguimiento = new DataExpediente_Seguimiento();
            return oDataExpediente_Seguimiento.Eliminar(oExpediente_Seguimiento);
        }

        public int Modificar(Expediente_SeguimientoBE oExpediente_Seguimiento)
        {
            DataExpediente_Seguimiento oDataExpediente_Seguimiento = new DataExpediente_Seguimiento();
            return oDataExpediente_Seguimiento.Modificar(oExpediente_Seguimiento);
        }

#endregion

    }
}
