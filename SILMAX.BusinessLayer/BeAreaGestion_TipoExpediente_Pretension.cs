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
    public class BeAreaGestion_TipoExpediente_Pretension : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_Pretension()
        {
        }
        /************************************************************************************/
        #region "No Transaccionales"

        public DataTable Listar(int piIdExpediente, int piIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_Pretension oDataAreaGestion_TipoExpediente_Pretension = new DataAreaGestion_TipoExpediente_Pretension())
            {
                return oDataAreaGestion_TipoExpediente_Pretension.Listar(piIdExpediente, piIdAreaGestion_TipoExpediente);
            }
        }

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_Pretension oDataAreaGestion_TipoExpediente_Pretension = new DataAreaGestion_TipoExpediente_Pretension())
            {
                return oDataAreaGestion_TipoExpediente_Pretension.Listar(piIdAreaGestion_TipoExpediente);
            }
        }

        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psPretension, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_Pretension oDataAreaGestion_TipoExpediente_Pretension = new DataAreaGestion_TipoExpediente_Pretension())
            {
                return oDataAreaGestion_TipoExpediente_Pretension.Listar_Detalle(piIdAreaGestion_TipoExpediente, psPretension, piOpcion);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Insertar(System.Collections.Generic.List<AreaGestion_TipoExpediente_PretensionBE> oAreaGestion_TipoExpediente_PretensionBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGestion_TipoExpediente_PretensionBE != null) && (oAreaGestion_TipoExpediente_PretensionBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_Pretension oDataAreaGestion_TipoExpediente_Pretension = new DataAreaGestion_TipoExpediente_Pretension())
                    {
                        foreach (AreaGestion_TipoExpediente_PretensionBE BE in oAreaGestion_TipoExpediente_PretensionBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_Pretension.Insertar(BE, oTransaccion);
                            if (retorno < 0) break;
                        }
                        if (retorno >= 0)
                        {
                            oTransaccion.Commit();
                        }
                        else
                        {
                            oTransaccion.Rollback();
                        }

                        return retorno;
                    }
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

        public int Eliminar(AreaGestion_TipoExpediente_PretensionBE oAreaGestion_TipoExpediente_PretensionBE)
        {
            using (DataAreaGestion_TipoExpediente_Pretension oDataAreaGestion_TipoExpediente_Pretension = new DataAreaGestion_TipoExpediente_Pretension())
            {
                return oDataAreaGestion_TipoExpediente_Pretension.Eliminar(oAreaGestion_TipoExpediente_PretensionBE);
                
            }
        }

        #endregion
    }
}
