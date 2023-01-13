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
    public class BeAreaGestion_TipoExpediente_TipoIngreso : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_TipoIngreso()
        {

        }

        #region "No Transaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_TipoIngreso oDataAreaGestion_TipoExpediente_TipoIngreso = new DataAreaGestion_TipoExpediente_TipoIngreso())
            {
                return oDataAreaGestion_TipoExpediente_TipoIngreso.Listar(piIdAreaGestion_TipoExpediente);
            }
        }
        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psTipoIngreso, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_TipoIngreso oDataAreaGestion_TipoExpediente_TipoIngreso = new DataAreaGestion_TipoExpediente_TipoIngreso())
                   
            {
                return oDataAreaGestion_TipoExpediente_TipoIngreso.Listar_Detalle(piIdAreaGestion_TipoExpediente,psTipoIngreso,piOpcion);
                                                        
            }
        }


        #endregion

        #region "Transaccionales"


        public int Insertar(System.Collections.Generic.List<AreaGestion_TipoExpediente_TipoIngresoBE> oAreaGestion_TipoExpediente_TipoIngresoBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGestion_TipoExpediente_TipoIngresoBE != null) && (oAreaGestion_TipoExpediente_TipoIngresoBE.Count > 0))
               
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_TipoIngreso oDataAreaGestion_TipoExpediente_tipoIngreso = new DataAreaGestion_TipoExpediente_TipoIngreso())
                           
                    {
                        foreach ( AreaGestion_TipoExpediente_TipoIngresoBE BE in  oAreaGestion_TipoExpediente_TipoIngresoBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_tipoIngreso.Insertar(BE, oTransaccion);
                                      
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
      public int Eliminar(AreaGestion_TipoExpediente_TipoIngresoBE oAreaGestion_TipoExpediente_TipoIngresoBE)
  
        {
            using (DataAreaGestion_TipoExpediente_TipoIngreso oDataAreaGestion_TipoExpediente_TipoIngreso = new DataAreaGestion_TipoExpediente_TipoIngreso())
            {
                return oDataAreaGestion_TipoExpediente_TipoIngreso.Eliminar(oAreaGestion_TipoExpediente_TipoIngresoBE);
                                                                            
                       
            }
        }

        #endregion
    }
}
