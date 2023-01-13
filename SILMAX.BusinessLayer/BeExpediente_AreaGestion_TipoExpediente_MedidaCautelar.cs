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
    public class BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar : ServicedComponent
    {
        public BeExpediente_AreaGestion_TipoExpediente_MedidaCautelar()
        {

        }
        
        #region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente_MedidaCautelar, int piIdExpediente)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Listar(piIdAreaGestion_TipoExpediente_MedidaCautelar, piIdExpediente);
            }
        }

        public Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE Detalle(int piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Detalle(piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar);
            }
        }

        #endregion "NoTransaccionales"



        #region "Transaccionales"


        //public int Modificar(Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE)
        //{
        //    DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar();
        //    return oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Modificar(oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE);
        //}

        public int Modificar(Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE, List<Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE> oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE, int piIdUsuarioModifica)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();

                int retorno = 0;

                // Eliminamos los fraccionamientos
                DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento();

                oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.Eliminar(-1, oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar,piIdUsuarioModifica, oTransaccion);

                int idMedidaCautelar = 0;

                DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar();
                retorno = oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Modificar(oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE, oTransaccion);

                idMedidaCautelar = oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar;

                foreach (Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE item in oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE)
                {
                   item.Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar = idMedidaCautelar;
                   oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.Insertar(item, oTransaccion);
                    
                }

                if (idMedidaCautelar > 0)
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

        //public int Insertar(Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE)
        //{
        //    DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar();
        //    return oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Insertar(oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE,null);
        //}


        public int Insertar(Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE, List<Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE> oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE, int tablc_iIdUsuarioRegistra)
        {

            Transaccion oTransaccion = null;
                
            try
            {
                oTransaccion = new Transaccion();
                //int retorno = 0;

                // Eliminamos los fraccionamientos
                DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento();

                oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.Eliminar(-1, oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE.Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar, tablc_iIdUsuarioRegistra,oTransaccion);

                int idMedidaCautelar = 0;
                DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar();

                idMedidaCautelar = oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Insertar(oExpediente_AreaGestion_TipoExpediente_MedidaCautelarBE, oTransaccion);

                foreach (Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE item in oExpediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE)
                {
                   item.Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar = idMedidaCautelar;
                   oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento.Insertar(item, oTransaccion);
                }

                if (idMedidaCautelar > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
                }

                return idMedidaCautelar;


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


        public int Eliminar(int piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar, int tablc_iIdUsuarioElimina)
        {
            DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar = new DataExpediente_AreaGestion_TipoExpediente_MedidaCautelar();
            return oDataExpediente_AreaGestion_TipoExpediente_MedidaCautelar.Eliminar(piIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar, tablc_iIdUsuarioElimina);
        }


        #endregion "Transaccionales"

    }
}
