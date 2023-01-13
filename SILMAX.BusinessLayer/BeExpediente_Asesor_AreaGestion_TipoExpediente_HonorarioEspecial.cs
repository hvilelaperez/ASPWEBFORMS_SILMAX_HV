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
    public class BeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial: ServicedComponent
    {
        public BeExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente_MedidaCautelar, int piIdExpediente)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.Listar(piIdAreaGestion_TipoExpediente_MedidaCautelar, piIdExpediente);
            }
        }

        public Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE Detalle(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.Detalle(piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial);
            }
        }


        #endregion "NoTransaccionales"



        #region "Transaccionales"

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE, List<Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE> oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE, int piIdUsuarioModifica)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();

                int retorno = 0;

                // Eliminamos los fraccionamientos
                DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento();

                oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.Eliminar(-1, oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial, piIdUsuarioModifica, oTransaccion);

                int idHonorarioEspecial = 0;

                DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial();
                retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.Modificar(oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE, oTransaccion);

                idHonorarioEspecial = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial;

                foreach (Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE item in oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE)
                {
                    item.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = idHonorarioEspecial;
                    oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.Insertar(item, oTransaccion);

                }

                if (idHonorarioEspecial > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }

                return retorno;


            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }

        }


        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE, List<Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE> oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE, int tablc_iIdUsuarioRegistra)
        {

            Transaccion oTransaccion = null;

            try
            {
                oTransaccion = new Transaccion();
                //int retorno = 0;

                // Eliminamos los fraccionamientos
                DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento();

                oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.Eliminar(-1, oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial, tablc_iIdUsuarioRegistra, oTransaccion);

                int idHonorarioEspecial = 0;
                DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial();

                idHonorarioEspecial = oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE, oTransaccion);

                foreach (Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE item in oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE)
                {
                    item.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = idHonorarioEspecial;
                    oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.Insertar(item, oTransaccion);
                }

                if (idHonorarioEspecial > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }

                return idHonorarioEspecial;


            }
            catch (Exception ex)
            {
                if (oTransaccion != null)
                {
                    oTransaccion.Rollback();
                }
                throw new Exception(ex.Message);
            }
            finally
            {
                oTransaccion = null;
            }

        }


        public int Eliminar(int piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial, int piIdUsuarioElimina)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial.Eliminar(piIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial, piIdUsuarioElimina);
        }

        #endregion "Transaccionales"

    }
}
