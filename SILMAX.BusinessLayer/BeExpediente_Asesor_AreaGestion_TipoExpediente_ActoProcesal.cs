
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
    public class BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal : ServicedComponent
    {
        public BeExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal()
            {
            }

        #region "No Transaccionales"

        public Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE Detalle(int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Detalle(iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal);
            }
        }

        public DataTable Listar(int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal, int iIdExpediente_Asesor_AreaGestion_TipoExpediente, int iIdAreaGestion_TipoExpediente_ActoProcesal, int iIdEntidadDependencia_AreaGestion_TipoExpediente, int iIdExpediente_AreaGestion_TipoExpediente_Instancia, int iIdExpediente)
        {
            using (DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal())
            {
                return oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Listar(iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal,iIdExpediente_Asesor_AreaGestion_TipoExpediente,iIdAreaGestion_TipoExpediente_ActoProcesal,iIdEntidadDependencia_AreaGestion_TipoExpediente,iIdExpediente_AreaGestion_TipoExpediente_Instancia, iIdExpediente);
            }
        }

        #endregion

        #region "Transaccionales"

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, null);
        }
        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, Expediente_AreaGestion_TipoExpediente_InstanciaBE oExpediente_AreaGestion_TipoExpediente_InstanciaBE, Expediente_AreaGestion_TipoExpediente_InstanciaBE oInstanciaActualBE, ExpedienteBE oExpedienteBE, Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE, int intTipoActoProcesal, int intRequiereResolucion)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                int retorno = 0;
               
                if (oExpedienteBE != null)
                {
                    DataExpediente oDataExpediente = new DataExpediente();
                    retorno = oDataExpediente.ModificarDependencia(oExpedienteBE, oTransaccion);
                }
                if (oExpediente_Asesor_AreaGestion_TipoExpedienteBE != null)
                {
                    DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();
                    retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente.Insertar(oExpediente_Asesor_AreaGestion_TipoExpedienteBE, oTransaccion);
                }
                if (retorno > 0)
                {
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPerito = Types.ConvertNullInt32(retorno);                
                 }

                 DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal();
                 retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Insertar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, oTransaccion);
                
                if (intRequiereResolucion == 2)
                {
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.CAMBIA_INSTANCIA_PREFACTURABLE))
                    {
                        DataExpediente_AreaGestion_TipoExpediente_Instancia oDataExpediente_AreaGestion_TipoExpediente_Instancia = new DataExpediente_AreaGestion_TipoExpediente_Instancia();
                        retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.Insertar(oExpediente_AreaGestion_TipoExpediente_InstanciaBE, oTransaccion);
                        if (oInstanciaActualBE != null)
                        {
                            retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.Modificar(oInstanciaActualBE, oTransaccion);
                        }
                    }
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.CAMBIA_INSTANCIA_NO_PREFACTURABLE))
                    {
                        DataExpediente_AreaGestion_TipoExpediente_Instancia oDataExpediente_AreaGestion_TipoExpediente_Instancia = new DataExpediente_AreaGestion_TipoExpediente_Instancia();
                        retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.Insertar(oExpediente_AreaGestion_TipoExpediente_InstanciaBE, oTransaccion);
                        if (oInstanciaActualBE != null)
                        {
                            retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.Modificar(oInstanciaActualBE, oTransaccion);
                        }
                    }
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.NO_CAMBIA_INSTANCIA_PREFACTURABLE))
                    {
                        //NO HACE NADA!!!
                    }
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.NO_CAMBIA_INSTANCIA_NO_PREFACTURABLE))
                    {
                        //NO HACE NADA!!!
                    }
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.CAMBIA_ESTADO_PREFACTURABLE))
                    {
                        DataExpediente oDataExpediente = new DataExpediente();
                        retorno = oDataExpediente.ModificarEstadoExpediente(oExpedienteBE, oTransaccion);
                    }
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.CAMBIA_ESTADO_NO_PREFACTURABLE))
                    {
                        DataExpediente oDataExpediente = new DataExpediente();
                        retorno = oDataExpediente.ModificarEstadoExpediente(oExpedienteBE, oTransaccion);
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

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, Expediente_AreaGestion_TipoExpediente_InstanciaBE oExpediente_AreaGestion_TipoExpediente_InstanciaBE, Expediente_AreaGestion_TipoExpediente_InstanciaBE oInstanciaActualBE, ExpedienteBE oExpedienteBE, Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE, int intTipoActoProcesal, int intRequiereResolucion)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();
                int retorno = 0;
                if (oExpedienteBE != null)
                {
                    DataExpediente oDataExpediente = new DataExpediente();
                    retorno = oDataExpediente.ModificarDependencia(oExpedienteBE, oTransaccion);
                }
                if (oExpediente_Asesor_AreaGestion_TipoExpedienteBE != null)
                {
                    DataExpediente_Asesor_AreaGestion_TipoExpediente oDataExpediente_Asesor_AreaGestion_TipoExpediente = new DataExpediente_Asesor_AreaGestion_TipoExpediente();
                    retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente.Insertar(oExpediente_Asesor_AreaGestion_TipoExpedienteBE, oTransaccion);
                }
                if (retorno > 0)
                {
                    oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE.Eatac_iIdPerito = Types.ConvertNullInt32(retorno);
                }

                DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal();
                retorno = oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Modificar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, oTransaccion);
                
                if (intRequiereResolucion == 2)
                {
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.CAMBIA_INSTANCIA_PREFACTURABLE))
                    {
                        DataExpediente_AreaGestion_TipoExpediente_Instancia oDataExpediente_AreaGestion_TipoExpediente_Instancia = new DataExpediente_AreaGestion_TipoExpediente_Instancia();
                        retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.Insertar(oExpediente_AreaGestion_TipoExpediente_InstanciaBE, oTransaccion);
                        if (oInstanciaActualBE != null)
                        {
                            retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.ModificarEstadoInstancia(oInstanciaActualBE, oTransaccion);
                        }
                    }
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.CAMBIA_INSTANCIA_NO_PREFACTURABLE))
                    {
                        DataExpediente_AreaGestion_TipoExpediente_Instancia oDataExpediente_AreaGestion_TipoExpediente_Instancia = new DataExpediente_AreaGestion_TipoExpediente_Instancia();
                        retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.Insertar(oExpediente_AreaGestion_TipoExpediente_InstanciaBE, oTransaccion);
                        if (oInstanciaActualBE != null)
                        {
                            retorno = oDataExpediente_AreaGestion_TipoExpediente_Instancia.ModificarEstadoInstancia(oInstanciaActualBE, oTransaccion);
                        }
                    }
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.NO_CAMBIA_INSTANCIA_PREFACTURABLE))
                    {
                        //NO HACE NADA!!!
                    }
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.NO_CAMBIA_INSTANCIA_NO_PREFACTURABLE))
                    {
                        //NO HACE NADA!!!
                    }
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.CAMBIA_ESTADO_PREFACTURABLE))
                    {
                        DataExpediente oDataExpediente = new DataExpediente();
                        retorno = oDataExpediente.ModificarEstadoExpediente(oExpedienteBE, oTransaccion);
                    }
                    if (intTipoActoProcesal == Convert.ToInt32(Enumeradores.Tipos_Actos_Procesales.CAMBIA_ESTADO_NO_PREFACTURABLE))
                    {
                        DataExpediente oDataExpediente = new DataExpediente();
                        retorno = oDataExpediente.ModificarEstadoExpediente(oExpedienteBE, oTransaccion);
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

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Modificar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, null);
        }
        
        public int Eliminar(Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE)
        {
            DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = new DataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal();
            return oDataExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal.Eliminar(oExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesalBE, null);
        }

        #endregion

        }
}
