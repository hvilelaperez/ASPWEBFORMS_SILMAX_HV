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
    public class BeAreaGestion_TipoExpediente_Garantia : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_Garantia()
        { 
        }
        
#region "NoTransaccionales"

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_Garantia oDataAreaGestion_TipoExpediente_Garantia = new DataAreaGestion_TipoExpediente_Garantia())
            {
                return oDataAreaGestion_TipoExpediente_Garantia.Listar(piIdAreaGestion_TipoExpediente);
            }
        }

        public DataTable Listar(int piIdAreaGestion_TipoExpediente, string psDescripcion, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_Garantia oDataAreaGestion_TipoExpediente_Garantia = new DataAreaGestion_TipoExpediente_Garantia())
            {
                return oDataAreaGestion_TipoExpediente_Garantia.Listar(piIdAreaGestion_TipoExpediente, psDescripcion, piOpcion);
            }
        }
#endregion "NoTransaccionales"


#region "Transaccionales"

        public int Insertar(System.Collections.Generic.List<AreaGestion_TipoExpediente_GarantiaBE> oAreaGestion_TipoExpediente_GarantiaBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGestion_TipoExpediente_GarantiaBE != null) && (oAreaGestion_TipoExpediente_GarantiaBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_Garantia oDataAreaGestion_TipoExpediente_Garantia = new DataAreaGestion_TipoExpediente_Garantia())
                    {
                        foreach (AreaGestion_TipoExpediente_GarantiaBE BE in oAreaGestion_TipoExpediente_GarantiaBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_Garantia.Insertar(BE, oTransaccion);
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


        public int Eliminar(int piAgtec_iIdAreaGestion_TipoExpediente, int piAtegc_iIdAreaGestion_TipoExpediente_Garantia, int piAtegc_iIdUsuarioElimina)
        {
            using (DataAreaGestion_TipoExpediente_Garantia oDataAreaGestion_TipoExpediente_Garantia = new DataAreaGestion_TipoExpediente_Garantia())
            {
                return oDataAreaGestion_TipoExpediente_Garantia.Eliminar(piAgtec_iIdAreaGestion_TipoExpediente, piAtegc_iIdAreaGestion_TipoExpediente_Garantia, piAtegc_iIdUsuarioElimina);
            }
        }

#endregion "Transaccionales"         

    }

}
