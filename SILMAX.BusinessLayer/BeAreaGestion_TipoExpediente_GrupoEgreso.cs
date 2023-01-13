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
    public class BeAreaGestion_TipoExpediente_GrupoEgreso : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_GrupoEgreso()
        { 
        }
        
#region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_GrupoEgreso oDataAreaGestion_TipoExpediente_GrupoEgreso = new DataAreaGestion_TipoExpediente_GrupoEgreso())
            {
                return oDataAreaGestion_TipoExpediente_GrupoEgreso.Listar(piIdAreaGestion_TipoExpediente);
            }
        }

        public DataTable Listar_Detalle(int piIdAreaGestion_TipoExpediente, string psGrupoEgreso, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_GrupoEgreso oDataAreaGestion_TipoExpediente_GrupoEgreso = new DataAreaGestion_TipoExpediente_GrupoEgreso())
            {
                return oDataAreaGestion_TipoExpediente_GrupoEgreso.Listar_Detalle(piIdAreaGestion_TipoExpediente, psGrupoEgreso, piOpcion);
            }
        }
#endregion "NoTransaccionales"


#region "Transaccionales"

        public int Insertar(System.Collections.Generic.List<AreaGestion_TipoExpediente_GrupoEgresoBE> oAreaGestion_TipoExpediente_GrupoEgresoBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGestion_TipoExpediente_GrupoEgresoBE != null) && (oAreaGestion_TipoExpediente_GrupoEgresoBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_GrupoEgreso oDataAreaGestion_TipoExpediente_GrupoEgreso = new DataAreaGestion_TipoExpediente_GrupoEgreso())
                    {
                        foreach (AreaGestion_TipoExpediente_GrupoEgresoBE BE in oAreaGestion_TipoExpediente_GrupoEgresoBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_GrupoEgreso.Insertar(BE, oTransaccion);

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


        public int Eliminar(AreaGestion_TipoExpediente_GrupoEgresoBE oAreaGestion_TipoExpediente_GrupoEgresoBE)
        {
            using (DataAreaGestion_TipoExpediente_GrupoEgreso oDataAreaGestion_TipoExpediente_GrupoEgreso = new DataAreaGestion_TipoExpediente_GrupoEgreso())
            {
                return oDataAreaGestion_TipoExpediente_GrupoEgreso.Eliminar(oAreaGestion_TipoExpediente_GrupoEgresoBE);


            }
        }

#endregion "Transaccionales"         

    }

}
