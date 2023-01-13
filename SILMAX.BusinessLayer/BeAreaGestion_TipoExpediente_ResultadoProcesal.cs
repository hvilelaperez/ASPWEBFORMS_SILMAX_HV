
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
    public class BeAreaGestion_TipoExpediente_ResultadoProcesal: ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_ResultadoProcesal()
        {

        }
        #region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_ResultadoProcesal oDataAreaGestion_TipoExpediente_ResultadoProcesal = new DataAreaGestion_TipoExpediente_ResultadoProcesal())
            {
                return oDataAreaGestion_TipoExpediente_ResultadoProcesal.Listar(piIdAreaGestion_TipoExpediente);
            }
        }
        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psResultadoProcesal, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_ResultadoProcesal oDataAreaGestion_TipoExpediente_ResultadoProcesal= new DataAreaGestion_TipoExpediente_ResultadoProcesal())
            {
                return oDataAreaGestion_TipoExpediente_ResultadoProcesal.Listar_Detalle(piIdAreaGestion_TipoExpediente, psResultadoProcesal, piOpcion);

            }
        }



        #endregion "NoTransaccionales"

        #region "Transaccionales"

        public int Insertar(System.Collections.Generic.List<Areagestion_Tipoexpediente_ResultadoprocesalBE> oAreaGestion_TipoExpediente_ResultadoProcesalBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGestion_TipoExpediente_ResultadoProcesalBE != null) && (oAreaGestion_TipoExpediente_ResultadoProcesalBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_ResultadoProcesal oDataAreaGestion_TipoExpediente_ResultadoProcesal = new DataAreaGestion_TipoExpediente_ResultadoProcesal())
                    {
                        foreach (Areagestion_Tipoexpediente_ResultadoprocesalBE BE in oAreaGestion_TipoExpediente_ResultadoProcesalBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_ResultadoProcesal.Insertar(BE, oTransaccion);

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
        public int Eliminar(Areagestion_Tipoexpediente_ResultadoprocesalBE oAreaGestion_TipoExpediente_ResultadoProcesalBE)
        {
            using (DataAreaGestion_TipoExpediente_ResultadoProcesal oDataAreaGestion_TipoExpediente_ResultadoProcesal = new DataAreaGestion_TipoExpediente_ResultadoProcesal())
            {
                return oDataAreaGestion_TipoExpediente_ResultadoProcesal.Eliminar(oAreaGestion_TipoExpediente_ResultadoProcesalBE);


            }
        }

#endregion

    }
}
