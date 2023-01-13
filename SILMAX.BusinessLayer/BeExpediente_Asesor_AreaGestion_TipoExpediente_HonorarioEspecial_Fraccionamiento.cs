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
    public class BeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento: ServicedComponent
    {
        public BeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento()
        {

        }
        #region "NoTransaccionales" 

        public DataTable Listar(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.Listar(piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial);
            }
        }

        public Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE Detalle(int eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.Detalle(eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento);
            }
        }
         

        #endregion "NoTransaccionales"



        #region "Transaccionales"

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE, Transaccion oTransaccion)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE, oTransaccion);
        }

        public int Eliminar(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento, int piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial, int tablc_iIdUsuarioElimina, Transaccion oTransaccion)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.Eliminar(piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento, piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial, tablc_iIdUsuarioElimina, oTransaccion);
        }



        #endregion "Transaccionales"

    }
}
