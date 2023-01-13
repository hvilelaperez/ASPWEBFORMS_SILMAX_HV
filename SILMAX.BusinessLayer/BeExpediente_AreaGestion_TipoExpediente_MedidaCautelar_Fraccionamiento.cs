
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
    public class BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento: ServicedComponent
    {
        public BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar(int piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.Listar(piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar);
            }
        }

        #endregion "NoTransaccionales"

        #region "Transaccionales"

        public int Insertar(Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE, Transaccion oTransaccion)
        {
            DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento();
            return oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.Insertar(oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE, oTransaccion);
        }

        public int Eliminar(int piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento, int piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar, int tablc_iIdUsuarioElimina, Transaccion oTransaccion)
        {
            DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento();
            return oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.Eliminar(piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento, piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar, tablc_iIdUsuarioElimina, oTransaccion);
        }


        #endregion "Transaccionales"

    }
}
