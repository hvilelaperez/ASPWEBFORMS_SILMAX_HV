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
    public class BeAreaGestion_TipoExpediente_Excepcion : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_Excepcion()
        { 
        }


        #region "No Transaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_Excepcion oDataAreaGestion_TipoExpediente_Excepcion = new DataAreaGestion_TipoExpediente_Excepcion())
            {
                return oDataAreaGestion_TipoExpediente_Excepcion.Listar(piIdAreaGestion_TipoExpediente);
            }
        }
        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psExcepcion, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_Excepcion oDataAreaGestion_TipoExpediente_Excepcion = new DataAreaGestion_TipoExpediente_Excepcion())
            {
                return oDataAreaGestion_TipoExpediente_Excepcion.Listar_Detalle(piIdAreaGestion_TipoExpediente, psExcepcion, piOpcion);

            }
        }


        #endregion

        #region "Transaccionales"


        public int Insertar(System.Collections.Generic.List<AreaGestion_TipoExpediente_ExcepcionBE> oAreaGestion_TipoExpediente_ExcepcionBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGestion_TipoExpediente_ExcepcionBE != null) && (oAreaGestion_TipoExpediente_ExcepcionBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_Excepcion oDataAreaGestion_TipoExpediente_Excepcion = new DataAreaGestion_TipoExpediente_Excepcion())
                    {
                        foreach (AreaGestion_TipoExpediente_ExcepcionBE BE in oAreaGestion_TipoExpediente_ExcepcionBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_Excepcion.Insertar(BE, oTransaccion);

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
        public int Eliminar(AreaGestion_TipoExpediente_ExcepcionBE oAreaGestion_TipoExpediente_ExcepcionBE)
        {
            using (DataAreaGestion_TipoExpediente_Excepcion oDataAreaGestion_TipoExpediente_Excepcion = new DataAreaGestion_TipoExpediente_Excepcion())
            {
                return oDataAreaGestion_TipoExpediente_Excepcion.Eliminar(oAreaGestion_TipoExpediente_ExcepcionBE);


            }
        }

        #endregion

    }
}
