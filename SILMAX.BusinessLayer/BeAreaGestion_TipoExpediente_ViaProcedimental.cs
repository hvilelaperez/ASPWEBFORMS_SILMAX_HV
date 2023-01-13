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
    public class BeAreaGestion_TipoExpediente_ViaProcedimental : ServicedComponent    
    {
        public BeAreaGestion_TipoExpediente_ViaProcedimental()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int agtec_iIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_ViaProcedimental oDataAreaGestion_TipoExpediente_ViaProcedimental = new DataAreaGestion_TipoExpediente_ViaProcedimental())
            {
                return oDataAreaGestion_TipoExpediente_ViaProcedimental.Listar(agtec_iIdAreaGestion_TipoExpediente);
            }
        }
        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psViaProcedimental, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_ViaProcedimental oDataAreaGestion_TipoExpediente_ViaProcedimental = new DataAreaGestion_TipoExpediente_ViaProcedimental())
            {
                return oDataAreaGestion_TipoExpediente_ViaProcedimental.Listar_Detalle(piIdAreaGestion_TipoExpediente, psViaProcedimental, piOpcion);

            }
        }

        #endregion

        #region "Transaccionales"


        public int Insertar(System.Collections.Generic.List<AreaGestion_TipoExpediente_ViaProcedimentalBE> oAreaGestion_TipoExpediente_ViaProcedimentalBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGestion_TipoExpediente_ViaProcedimentalBE != null) && (oAreaGestion_TipoExpediente_ViaProcedimentalBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_ViaProcedimental oDataAreaGestion_TipoExpediente_ViaProcedimental = new DataAreaGestion_TipoExpediente_ViaProcedimental())
                    {
                        foreach (AreaGestion_TipoExpediente_ViaProcedimentalBE BE in oAreaGestion_TipoExpediente_ViaProcedimentalBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_ViaProcedimental.Insertar(BE, oTransaccion);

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
        public int Eliminar(AreaGestion_TipoExpediente_ViaProcedimentalBE oAreaGestion_TipoExpediente_ViaProcedimentalBE)
        {
            using (DataAreaGestion_TipoExpediente_ViaProcedimental oDataAreaGestion_TipoExpediente_ViaProcedimental = new DataAreaGestion_TipoExpediente_ViaProcedimental())
            {
                return oDataAreaGestion_TipoExpediente_ViaProcedimental.Eliminar(oAreaGestion_TipoExpediente_ViaProcedimentalBE);


            }
        }

        #endregion

    }
}
