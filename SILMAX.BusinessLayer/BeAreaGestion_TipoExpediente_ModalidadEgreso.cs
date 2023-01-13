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
    public class BeAreaGestion_TipoExpediente_ModalidadEgreso : ServicedComponent
    {

        public BeAreaGestion_TipoExpediente_ModalidadEgreso()
        { 
        }

        public DataTable Listar(int piIdAreaGestion_TipoExpediente)
        {
            using (DataAreaGestion_TipoExpediente_ModalidadEgreso oDataAreaGestion_TipoExpediente_ModalidadEgreso = new DataAreaGestion_TipoExpediente_ModalidadEgreso())
            {
                return oDataAreaGestion_TipoExpediente_ModalidadEgreso.Listar(piIdAreaGestion_TipoExpediente);
            }
        }

        public DataTable Listar(int piIdAreaGestion_TipoExpediente, string psDescripcionAsunto, int piOpcion)
        {
            using (DataAreaGestion_TipoExpediente_ModalidadEgreso oDataAreaGestion_TipoExpediente_ModalidadEgreso = new DataAreaGestion_TipoExpediente_ModalidadEgreso())
            {
                return oDataAreaGestion_TipoExpediente_ModalidadEgreso.Listar(piIdAreaGestion_TipoExpediente, psDescripcionAsunto, piOpcion);
            }
        }


#region "Transaccionales"

        public int Insertar(System.Collections.Generic.List<AreaGetion_TipoExpediente_ModalidadEgresoBE> oAreaGetion_TipoExpediente_ModalidadEgresoBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oAreaGetion_TipoExpediente_ModalidadEgresoBE != null) && (oAreaGetion_TipoExpediente_ModalidadEgresoBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataAreaGestion_TipoExpediente_ModalidadEgreso oDataAreaGestion_TipoExpediente_ModalidadEgreso = new DataAreaGestion_TipoExpediente_ModalidadEgreso())
                    {
                        foreach (AreaGetion_TipoExpediente_ModalidadEgresoBE BE in oAreaGetion_TipoExpediente_ModalidadEgresoBE)
                        {
                            retorno = oDataAreaGestion_TipoExpediente_ModalidadEgreso.Insertar(BE, oTransaccion);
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

        public int Eliminar(AreaGetion_TipoExpediente_ModalidadEgresoBE oAreaGetion_TipoExpediente_ModalidadEgresoBE)
        {
            using (DataAreaGestion_TipoExpediente_ModalidadEgreso oDataAreaGestion_TipoExpediente_ModalidadEgreso = new DataAreaGestion_TipoExpediente_ModalidadEgreso())
            {
                return oDataAreaGestion_TipoExpediente_ModalidadEgreso.Eliminar(oAreaGetion_TipoExpediente_ModalidadEgresoBE);
            }
        }

#endregion
    }
}
