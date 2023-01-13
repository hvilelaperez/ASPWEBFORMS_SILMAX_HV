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
    public class BeExpediente_AreaGestion_TipoExpediente_Pretension_Provision : ServicedComponent
    {
        public BeExpediente_AreaGestion_TipoExpediente_Pretension_Provision()
        {
        }

        #region "No Transaccionales"

        public Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE Detalle(int piIdExpediente_AreaGestion_TipoExpediente_Pretension)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision = new DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Detalle(piIdExpediente_AreaGestion_TipoExpediente_Pretension);
            }
        }

        public DataTable Listar(int piIdExpediente)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision = new DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Listar(piIdExpediente);
            }
        }

        public DataTable ListarManual(int piIdExpediente_AreaGestion_TipoExpediente_Pretension)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision = new DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision.ListarManual(piIdExpediente_AreaGestion_TipoExpediente_Pretension);
            }
        }

        public DataTable ListarValidacion(int piIdExpediente_AreaGestion_TipoExpediente_Pretension)
        {
            using (DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision = new DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision())
            {
                return oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision.ListarValidacion(piIdExpediente_AreaGestion_TipoExpediente_Pretension);
            }
        }

        #endregion

        #region "Transaccionales"
        
        public int Insertar(List<Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE> oExpediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                int retorno = 0;

                DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision = new DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision();

                foreach (Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE item in oExpediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE)
                {                    
                    retorno = oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Insertar(item, oTransaccion);
                    if (retorno < 1) break;
                }

                if (retorno > 0)
                {
                    oTransaccion.Commit();
                }
                else
                {
                    oTransaccion.Rollback();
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
              
        public int Eliminar(Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE oExpediente_AreaGestion_TipoExpediente_Pretension_Provision)
        {
            DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision = new DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision();
            return oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Eliminar(oExpediente_AreaGestion_TipoExpediente_Pretension_Provision);
        }

        public int Modificar(Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE oExpediente_AreaGestion_TipoExpediente_Pretension_Provision)
        {
            DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision = new DataExpediente_AreaGestion_TipoExpediente_Pretension_Provision();
            return oDataExpediente_AreaGestion_TipoExpediente_Pretension_Provision.Modificar(oExpediente_AreaGestion_TipoExpediente_Pretension_Provision);
        }

        #endregion

    }
}
