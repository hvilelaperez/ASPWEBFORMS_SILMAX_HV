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
    public class BeAreaGestion_TipoExpediente_Instancia : ServicedComponent    
    {
        public BeAreaGestion_TipoExpediente_Instancia()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int agtec_iIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_Instancia oDataAreaGestion_TipoExpediente_Instancia = new DataAreaGestion_TipoExpediente_Instancia())
            {
                return oDataAreaGestion_TipoExpediente_Instancia.Listar(agtec_iIdAreaGestion_TipoExpediente);
            }
        }
        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psInstancia, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_Instancia oDataAreaGestion_TipoExpediente_Instancia = new DataAreaGestion_TipoExpediente_Instancia())
            {
                return oDataAreaGestion_TipoExpediente_Instancia.Listar_Detalle(piIdAreaGestion_TipoExpediente,psInstancia, piOpcion);

            }
        }

        #endregion

        #region "Transaccionales"


        public int Insertar(System.Collections.Generic.List<AreaGestion_TipoExpediente_InstanciaBE> oAreaGestion_TipoExpediente_InstanciaBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGestion_TipoExpediente_InstanciaBE != null) && (oAreaGestion_TipoExpediente_InstanciaBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_Instancia oDataAreaGestion_TipoExpediente_Instancia = new DataAreaGestion_TipoExpediente_Instancia())
                    {
                        foreach (AreaGestion_TipoExpediente_InstanciaBE BE in oAreaGestion_TipoExpediente_InstanciaBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_Instancia.Insertar(BE, oTransaccion);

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
        public int Eliminar(AreaGestion_TipoExpediente_InstanciaBE oAreaGestion_TipoExpediente_InstanciaBE)
        {
            using (DataAreaGestion_TipoExpediente_Instancia oDataAreaGestion_TipoExpediente_Instancia = new DataAreaGestion_TipoExpediente_Instancia())
            {
                return oDataAreaGestion_TipoExpediente_Instancia.Eliminar(oAreaGestion_TipoExpediente_InstanciaBE);
            }
        }

        #endregion

    }
}
