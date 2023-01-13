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
    public class BePreFacturada
    {
        public BePreFacturada()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int pagtec_iIdAreaGestion_TipoExpediente, int? piTipoPrefactura, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, int? piAagtc_iIdAsesor_AreaGestion_TipoExpediente, int? piPeemc_iIdPersonaEmpresa, DateTime? peric_dFechaInicioPeriodo, DateTime? peric_dFechaFinPeriodo, int piTipo_honorario)
        {
            using (DataPrefacturada oDataPrefacturada = new DataPrefacturada())
            {
                return oDataPrefacturada.Listar(pagtec_iIdAreaGestion_TipoExpediente, piTipoPrefactura, piAatec_iIdAsunto_AreaGestion_TipoExpediente, piAagtc_iIdAsesor_AreaGestion_TipoExpediente, piPeemc_iIdPersonaEmpresa, peric_dFechaInicioPeriodo, peric_dFechaFinPeriodo, piTipo_honorario);
            }
        }

        public PrefacturaBE Detalle(int piPrefc_iIdPreFactura)
        {
            using (DataPrefacturada oDataPrefacturada = new DataPrefacturada())
            {
                return oDataPrefacturada.Detalle(piPrefc_iIdPreFactura);
            }
        }


        #endregion

        #region "Transaccionales"

        public int Insertar(System.Collections.Generic.List<PrefacturaBE> oPrefacturaBE)
        {
            Transaccion oTransaccion = null;
            try
            {
                int retorno = 0;
                if ((oPrefacturaBE != null) && (oPrefacturaBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataPrefacturada oDataPrefacturada = new DataPrefacturada())
                    {
                        int CodigoPaquetePrefacturacion = oDataPrefacturada.RetornarCodigoPaquetePreFacturacion();
                        foreach (PrefacturaBE BE in oPrefacturaBE)
                        {
                            BE.Prefc_iPaquetePrefactura = CodigoPaquetePrefacturacion;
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

        public int Modificar(PrefacturaBE  oPrefacturaBE)
        {
            using (DataPrefacturada oDataPrefacturada = new DataPrefacturada())
            {
                return oDataPrefacturada.Modificar(oPrefacturaBE);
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
