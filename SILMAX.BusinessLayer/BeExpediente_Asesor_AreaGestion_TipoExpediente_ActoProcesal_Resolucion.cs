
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
    public class BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion : ServicedComponent
    {
        public BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion()
            {
            }

        #region "No Transaccionales"

        public Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE Detalle(int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion, int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Detalle(iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion, iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal);
            }
        }

        public DataTable Listar(int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion, int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Listar(iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion, iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE, null);
        }


        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE, Expediente_AreaGestion_TipoExpediente_InstanciaBE oInstanciaNuevaBE, Expediente_AreaGestion_TipoExpediente_InstanciaBE oInstanciaActualBE, int iTipoResolucion)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                int retorno = 0;
                int iConsentida = 0;
                iConsentida = Convert.ToInt32(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndResolucionConsentida);
                DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion();
                retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE, oTransaccion);
                if (iTipoResolucion == Convert.ToInt32(Enumeradores.TipoResolucion.Sentencia) && iConsentida == Convert.ToInt32(Enumeradores.ResolucionConsentida.No) && oInstanciaNuevaBE != null)
                {
                    DataExpediente_AreaGestion_TipoExpediente_Instancia oDataExpediente_AreaGestion_TipoExpediente_Instancia = new DataExpediente_AreaGestion_TipoExpediente_Instancia();
                    retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.Insertar(oInstanciaNuevaBE, oTransaccion);
                    if (oInstanciaActualBE != null)
                    {
                        retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.ModificarEstadoInstancia(oInstanciaActualBE, oTransaccion);
                    }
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

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE, Expediente_AreaGestion_TipoExpediente_InstanciaBE oInstanciaNuevaBE, Expediente_AreaGestion_TipoExpediente_InstanciaBE oInstanciaActualBE, int iTipoResolucion)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                int retorno = 0;
                int iConsentida = 0;
                iConsentida = Convert.ToInt32(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE.Etarc_iIndResolucionConsentida);
                DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion();
                retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Modificar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE, oTransaccion);
                if (iTipoResolucion == Convert.ToInt32(Enumeradores.TipoResolucion.Sentencia) && iConsentida == Convert.ToInt32(Enumeradores.ResolucionConsentida.No) && oInstanciaNuevaBE != null)
                {
                    DataExpediente_AreaGestion_TipoExpediente_Instancia oDataExpediente_AreaGestion_TipoExpediente_Instancia = new DataExpediente_AreaGestion_TipoExpediente_Instancia();
                    retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.Insertar(oInstanciaNuevaBE, oTransaccion);
                    if (oInstanciaActualBE != null)
                    {
                        retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.ModificarEstadoInstancia(oInstanciaActualBE, oTransaccion);
                    }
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

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Modificar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE, null);
        }
        

        public int Eliminar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion.Eliminar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE);
        }

        #endregion


        }
}
