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
    public class BeAreaGestion_TipoExpediente_FormaFinalizacion: ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_FormaFinalizacion()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_FormaFinalizacion oDataAreaGestion_TipoExpediente_FormaFinalizacion = new DataAreaGestion_TipoExpediente_FormaFinalizacion())
            {
                return oDataAreaGestion_TipoExpediente_FormaFinalizacion.Listar(piIdAreaGestion_TipoExpediente);
            }
        }

        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psTipoIngreso, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_FormaFinalizacion oDataAreaGestion_TipoExpediente_FormaFinalizacion = new DataAreaGestion_TipoExpediente_FormaFinalizacion())
            {
                return oDataAreaGestion_TipoExpediente_FormaFinalizacion.Listar_Detalle(piIdAreaGestion_TipoExpediente, psTipoIngreso, piOpcion);

            }
        }

        #endregion "NoTransaccionales"

        #region "Transaccionales"


        public int Insertar(System.Collections.Generic.List<Areagestion_Tipoexpediente_FormafinalizacionBE> oAreaGestion_TipoExpediente_FormaFinalizacionBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGestion_TipoExpediente_FormaFinalizacionBE != null) && (oAreaGestion_TipoExpediente_FormaFinalizacionBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_FormaFinalizacion oDataAreaGestion_TipoExpediente_FormaFinalizacion = new DataAreaGestion_TipoExpediente_FormaFinalizacion())
                    {
                        foreach (Areagestion_Tipoexpediente_FormafinalizacionBE BE in oAreaGestion_TipoExpediente_FormaFinalizacionBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_FormaFinalizacion.Insertar(BE, oTransaccion);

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
        public int Eliminar(Areagestion_Tipoexpediente_FormafinalizacionBE oAreaGestion_TipoExpediente_FormaFinalizacionBE)
        {
            using (DataAreaGestion_TipoExpediente_FormaFinalizacion oDataAreaGestion_TipoExpediente_FormaFinalizacion = new DataAreaGestion_TipoExpediente_FormaFinalizacion())
            {
                return oDataAreaGestion_TipoExpediente_FormaFinalizacion.Eliminar(oAreaGestion_TipoExpediente_FormaFinalizacionBE);
            }
        }

        #endregion

    }
}
