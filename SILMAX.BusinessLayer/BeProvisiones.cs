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
    public class BeProvisiones
    {
        public BeProvisiones()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int IdAreaGestion, int pagtec_TipoProceso, DateTime? peric_dFechaInicioN, DateTime? peric_dFechaFinN, string pvNumExpediente, int? piAsunto, int? piAsesor, string piDepartamento, string piProvincia, string demandante, string demandado, int? EntidadAdm, int? idPretension)
        {
           
                using (DataProvisiones oDataProvisiones = new DataProvisiones())
                {
                    return oDataProvisiones.Listar(IdAreaGestion, pagtec_TipoProceso, peric_dFechaInicioN, peric_dFechaFinN, pvNumExpediente, piAsunto, piAsesor, piDepartamento, piProvincia, demandante, demandado, EntidadAdm, idPretension);
                }
            
                       
        }

        //public ProvisionesBE Detalle(int pagtec_TipoProceso)
        //{
        //    using (DataProvisiones oDataProvisiones = new DataProvisiones())
        //    {
        //        return oDataProvisiones.Detalle(pagtec_TipoProceso);
        //    }
        //}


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
