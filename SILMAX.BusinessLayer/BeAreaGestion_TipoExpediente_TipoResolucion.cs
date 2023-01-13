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
    public class BeAreaGestion_TipoExpediente_TipoResolucion: ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_TipoResolucion()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_TipoResolucion oDataAreaGestion_TipoExpediente_TipoResolucion = new DataAreaGestion_TipoExpediente_TipoResolucion())
            {
                return oDataAreaGestion_TipoExpediente_TipoResolucion.Listar(piIdAreaGestion_TipoExpediente);
            }
        }
        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psTipoResolucion, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_TipoResolucion oDataAreaGestion_TipoExpediente_TipoResolucion = new DataAreaGestion_TipoExpediente_TipoResolucion())
            {
                return oDataAreaGestion_TipoExpediente_TipoResolucion.Listar_Detalle(piIdAreaGestion_TipoExpediente,psTipoResolucion,piOpcion);

            }
        }



        #endregion "NoTransaccionales"

        #region "Transaccionales"


        public int Insertar(System.Collections.Generic.List<Areagestion_Tipoexpediente_TiporesolucionBE> oAreaGestion_TipoExpediente_TipoResolucionBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGestion_TipoExpediente_TipoResolucionBE != null) && (oAreaGestion_TipoExpediente_TipoResolucionBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_TipoResolucion oDataAreaGestion_TipoExpediente_TipoResolucion = new DataAreaGestion_TipoExpediente_TipoResolucion())
                    {
                        foreach (Areagestion_Tipoexpediente_TiporesolucionBE BE in oAreaGestion_TipoExpediente_TipoResolucionBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_TipoResolucion.Insertar(BE, oTransaccion);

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
        public int Eliminar(Areagestion_Tipoexpediente_TiporesolucionBE oAreaGestion_TipoExpediente_TipoResolucionBE)
        {
            using (DataAreaGestion_TipoExpediente_TipoResolucion oDataAreaGestion_TipoExpediente_TipoResolucion = new DataAreaGestion_TipoExpediente_TipoResolucion())
            {
                return oDataAreaGestion_TipoExpediente_TipoResolucion.Eliminar(oAreaGestion_TipoExpediente_TipoResolucionBE);


            }
        }

        #endregion

    }
}
