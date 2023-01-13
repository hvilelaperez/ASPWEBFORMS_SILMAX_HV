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
    public class BeIndicadores
    {
        public BeIndicadores()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar()
        {
                using (DataIndicadores oDataIndicadores = new DataIndicadores())
                {
                    return oDataIndicadores.Listar();
                }
        }

              

        public DataTable Reporte_Tabla_Mando(int piAgtec_iIdAreaGestion, int pi_anio, int pi_mes, int pi_Asesor)
        {
            using (DataIndicadores oDataReporteGeneral = new DataIndicadores())
            {
                return oDataReporteGeneral.Reporte_Tabla_Mando(piAgtec_iIdAreaGestion, pi_anio, pi_mes, pi_Asesor);
            }
        }

        /// <summary>
        /// Autor           : Gustavo Cuentas
        /// </summary>
        /// <param name="tablc_iIdCodigoAreaGestion"></param>
        /// <param name="tablc_iIdCodigoTipoIndicador"></param>
        /// <returns></returns>
        public DataTable ListarIndicadoresPorArea(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoIndicador)
        {
            using (DataIndicadores oData = new DataIndicadores())
            {
                return oData.ListarIndicadoresPorArea(tablc_iIdCodigoAreaGestion, null, tablc_iIdCodigoTipoIndicador);
            }
        }

        /// <summary>
        /// Autor           : Gustavo Cuentas
        /// </summary>
        /// <param name="tablc_iIdCodigoAreaGestion"></param>
        /// <returns></returns>
        public DataTable ListarAreaGestionTipoExpedientePorArea_Activos(int? tablc_iIdCodigoAreaGestion)
        {

            try
            {
                using (DataAreaGestion_TipoExpediente oData = new DataAreaGestion_TipoExpediente())
                {
                    return oData.ListarAreaGestionTipoExpedientePorArea_Activos(tablc_iIdCodigoAreaGestion);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        #endregion

        #region "Transaccionales"

        public int Insertar(System.Collections.Generic.List<IndicadorBE> oIndicadorBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oIndicadorBE != null) && (oIndicadorBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataIndicadores oDataPrefacturada = new DataIndicadores())
                    {
                        //int CodigoPaquetePrefacturacion = oDataPrefacturada.RetornarCodigoPaquetePreFacturacion();
                        foreach (IndicadorBE BE in oIndicadorBE)
                        {
                            //BE.Prefc_iPaquetePrefactura = CodigoPaquetePrefacturacion;
                            retorno = oDataPrefacturada.Insertar(BE, oTransaccion);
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

        public int Modificar(List<IndicadorBE> oIndicadorBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                oTransaccion = new Transaccion();

                int retorno = 0;

                // Eliminamos los fraccionamientos
                DataIndicadores oDataIndicadores = new DataIndicadores();

                foreach (IndicadorBE item in oIndicadorBE)
                {
                    retorno = oDataIndicadores.Modificar(item, oTransaccion);
                    if (retorno == 0)
                    {
                       break;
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

        public int Eliminar(int prefc_iIdPrefactura, int prefc_iIdUsuarioElimina)
        {
            using (DataPrefacturada oDataPrefacturada = new DataPrefacturada())
            {
                return oDataPrefacturada.Eliminar(prefc_iIdPrefactura, prefc_iIdUsuarioElimina);
            }
        }

       
        #endregion "Transaccionales"

    }
}
