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
    public class BePreFacturadaHonorarioEspecial
    {
        public BePreFacturadaHonorarioEspecial()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(string pvIdCodigoSilmax, string pvNumeroExpediente, int? piIdAsunto_AreaGestion_TipoExpediente, int? piIdAsesor_AreaGestion_TipoExpediente, int? piIdPersonaEmpresa, DateTime? pdFechaInicio, DateTime? pdFechaFin, int? piIdAreaGestion_TipoExpediente, int? piIdCodigoHonorarioEspecial)
        {
            using (DataPrefacturadaHonorarioEspecial oDataPrefacturadaHE = new DataPrefacturadaHonorarioEspecial())
            {
                return oDataPrefacturadaHE.Listar(pvIdCodigoSilmax, pvNumeroExpediente, piIdAsunto_AreaGestion_TipoExpediente, piIdAsesor_AreaGestion_TipoExpediente, piIdPersonaEmpresa, pdFechaInicio, pdFechaFin, piIdAreaGestion_TipoExpediente, piIdCodigoHonorarioEspecial);
            }
        }

        public int Detalle()
        {
            using (DataPrefacturadaHonorarioEspecial oDataPrefacturadaHE = new DataPrefacturadaHonorarioEspecial())
            {
                return oDataPrefacturadaHE.Detalle();
            }
        }


        #endregion

        #region "Transaccionales"

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE,List<Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE> oHonorarioBE, List<Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE> oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE, int tablc_iIdUsuarioRegistra)
        {
            Transaccion oTransaccion = null;
            try
            {
                
                int retorno = 0;
                if ((oHonorarioBE != null) && (oHonorarioBE.Count > 0))
                {
                    oTransaccion = new Transaccion();
                    using (DataPrefacturadaHonorarioEspecial oDataPrefacturadaHE = new DataPrefacturadaHonorarioEspecial())
                    {
                        DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = new DataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento();        
                        int CodigoPaquetePrefacturacion = oDataPrefacturadaHE.RetornarCodigoPaquetePreFacturacion();
                        foreach (Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE BE in oHonorarioBE)
                        {

                            BE.Eahec_iIdUsuarioRegistra = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdUsuarioRegistra;
                            //BE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;
                            BE.Eahec_vConcepto = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vConcepto;
                            BE.Eahec_iIdCodigoHonorarioEspecial = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_iIdCodigoHonorarioEspecial;
                            BE.Tablc_iIdCodigoFormaPago = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoFormaPago;
                            BE.Eahec_nMontoAcordado = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_nMontoAcordado;
                            BE.Tablc_iIdCodigoMoneda = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Tablc_iIdCodigoMoneda;
                            BE.Eahec_dFechaAcuerdo = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_dFechaAcuerdo;
                            BE.Eahec_vCondicionPago = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vCondicionPago;
                            BE.Eahec_vBloqueHonorarioEspecial  = oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE.Eahec_vBloqueHonorarioEspecial;

                            retorno = oDataPrefacturadaHE.Insertar(BE, oTransaccion);
                            if (retorno < 0) break;

                            foreach (Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE item in oExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE)
                            {
                                item.Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = retorno;
                                oDataExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento.Insertar(item, oTransaccion);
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

        //public int Modificar(Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE  oHonorarioBE)
        //{
        //    using (DataPrefacturadaHonorarioEspecial oDataPrefacturadaHE = new DataPrefacturadaHonorarioEspecial())
        //    {
        //        return oDataPrefacturadaHE.Modificar(oHonorarioBE);
        //    }
        //}

        public int Eliminar(int prefc_iIdPrefactura, int prefc_iIdUsuarioElimina)
        {
            using (DataPrefacturadaHonorarioEspecial oDataPrefacturadaHE = new DataPrefacturadaHonorarioEspecial())
            {
                return oDataPrefacturadaHE.Eliminar(prefc_iIdPrefactura, prefc_iIdUsuarioElimina);
            }
        }

       
        #endregion "Transaccionales"

    }
}
