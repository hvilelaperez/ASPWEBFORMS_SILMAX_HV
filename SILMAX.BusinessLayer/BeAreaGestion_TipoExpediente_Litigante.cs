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
    public class BeAreaGestion_TipoExpediente_Litigante : ServicedComponent    
    {
        public BeAreaGestion_TipoExpediente_Litigante()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int agtec_iIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_Litigante oDataAreaGestion_TipoExpediente_Litigante = new DataAreaGestion_TipoExpediente_Litigante())
            {
                return oDataAreaGestion_TipoExpediente_Litigante.Listar(agtec_iIdAreaGestion_TipoExpediente);
            }
        }

        public DataTable Listar(int piIdAreaGestion_TipoExpediente, string psDescripcion, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_Litigante oDataAreaGestion_TipoExpediente_Litigante = new DataAreaGestion_TipoExpediente_Litigante())
            {
                return oDataAreaGestion_TipoExpediente_Litigante.Listar(piIdAreaGestion_TipoExpediente, psDescripcion, piOpcion);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Insertar(System.Collections.Generic.List<AreaGestion_TipoExpediente_LitiganteBE> oAreaGestion_TipoExpediente_LitiganteBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGestion_TipoExpediente_LitiganteBE != null) && (oAreaGestion_TipoExpediente_LitiganteBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_Litigante oDataAreaGestion_TipoExpediente_Litigante = new DataAreaGestion_TipoExpediente_Litigante())
                    {
                        foreach (AreaGestion_TipoExpediente_LitiganteBE BE in oAreaGestion_TipoExpediente_LitiganteBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_Litigante.Insertar(BE, oTransaccion);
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

        public int Eliminar(AreaGestion_TipoExpediente_LitiganteBE oAreaGestion_TipoExpediente_LitiganteBE)
        {        
            using (DataAreaGestion_TipoExpediente_Litigante oDataAreaGestion_TipoExpediente_Litigante = new DataAreaGestion_TipoExpediente_Litigante())
            {
                return oDataAreaGestion_TipoExpediente_Litigante.Eliminar(oAreaGestion_TipoExpediente_LitiganteBE);
            }
        }

        #endregion "Transaccionales"

    }
}
