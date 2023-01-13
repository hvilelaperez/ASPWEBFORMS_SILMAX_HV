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
    /// <summary>
    /// Clase intermediaria entre la interface y Acceso a Datos
    /// Autor       : Gustavo Cuentas
    /// </summary>
    public class BeAreaGestion_TipoExpediente_Indicador_Periodo : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_Indicador_Periodo() { }

        public DataTable ListarAreaGestionTipoExpedinte_BolsaIndicadores(int? tablc_iIdCodigoAreaGestion,
                                                                int? peric_iIdPeriodo,
                                                                int? tablc_iIdCodigoEstadoPeriodoAreaGestionTipoExpediente) {
            try
            {
                using (DataAreaGestion_TipoExpediente_IndicadorPeriodo oData = new DataAreaGestion_TipoExpediente_IndicadorPeriodo())
                {
                    return oData.ListarAreaGestionTipoExpedinte_BolsaIndicadores(tablc_iIdCodigoAreaGestion, peric_iIdPeriodo, tablc_iIdCodigoEstadoPeriodoAreaGestionTipoExpediente);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarAreaGestionTipoExpedienteIndicadorPeriodo(int? tablc_iIdCodigoTipoIndicador) 
        {
            try
            {
                using (DataAreaGestion_TipoExpediente_IndicadorPeriodo oData = new DataAreaGestion_TipoExpediente_IndicadorPeriodo())
                {
                    return oData.ListarAreaGestionTipoExpedienteIndicadorPeriodo(tablc_iIdCodigoTipoIndicador, null, null);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarAreaGestionTipoExpedienteIndicadorPeriodo(int? tablc_iIdCodigoTipoIndicador,
                                                    DateTime? atipc_dFechaInicioVigencia,
                                                    DateTime? atipc_dFechaFinVigencia)
        {
            try
            {
                using (DataAreaGestion_TipoExpediente_IndicadorPeriodo oData = new DataAreaGestion_TipoExpediente_IndicadorPeriodo())
                {
                    return oData.ListarAreaGestionTipoExpedienteIndicadorPeriodo(tablc_iIdCodigoTipoIndicador, atipc_dFechaInicioVigencia, atipc_dFechaFinVigencia);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarAreaGestionTipoExpedienteIndicadorPeriodo_PorAreaTipoExpediente
        (
            DateTime? atipc_dFechaInicioVigencia,
            DateTime? atipc_dFechaFinVigencia,
            int? tablc_iIdCodigoAreaGestion,
            int? agtec_iIdAreaGestion_TipoExpediente,
            int? peric_iIdPeriodo,
            int? tablc_iIdCodigoTipoIndicador
        ) {

            try
            {
                using (DataAreaGestion_TipoExpediente_IndicadorPeriodo oData = new DataAreaGestion_TipoExpediente_IndicadorPeriodo())
                {
                    return oData.ListarAreaGestionTipoExpedienteIndicadorPeriodo_PorAreaTipoExpediente
                        (
                            atipc_dFechaInicioVigencia,
                            atipc_dFechaFinVigencia,
                            tablc_iIdCodigoAreaGestion,
                            agtec_iIdAreaGestion_TipoExpediente,
                            peric_iIdPeriodo,
                            tablc_iIdCodigoTipoIndicador
                         );
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataRow ObtenerParametrosIndicadorPeriodo(string tablc_iIdCodigoAreaGestion, string agtec_iIdAreaGestion_TipoExpediente) {
            try
            {
                using (DataAreaGestion_TipoExpediente_IndicadorPeriodo oData = new DataAreaGestion_TipoExpediente_IndicadorPeriodo())
                {
                    return oData.ObtenerParametrosIndicadorPeriodo(tablc_iIdCodigoAreaGestion, agtec_iIdAreaGestion_TipoExpediente);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
               
        public int InsertarAreaGestionTipoExpedienteIndicadorPeriodo(SILMAX.Entity.AreaGestion_TipoExpediente_Indicador_PeriodoBE oEntidad)
        {
            int retorno = 0;
            if (oEntidad != null) {
                Transaccion oTrans = new Transaccion();
                try
                {
                    using (DataAreaGestion_TipoExpediente_IndicadorPeriodo oData = new DataAreaGestion_TipoExpediente_IndicadorPeriodo()){

                        retorno = oData.InsertarAreaGestionTipoExpedienteIndicadorPeriodo(oEntidad, oTrans);
                        if (retorno >= 0)
                        {
                            oTrans.Commit();
                        }
                        else {
                            oTrans.Rollback();  
                        }
                    }
                   
                }
                
                catch (Exception ex)
                {
                    oTrans.Rollback(); 
                    throw ex;
                }
            }
            return retorno;
        }

        public int ActualizarAreaGestionTipoExpedientePeriodo(SILMAX.Entity.AreaGestion_TipoExpediente_Indicador_PeriodoBE oEntidad, Transaccion oTran)
        {
          int retorno = 0;
          if (oEntidad != null)
          {
              Transaccion oTrans = new Transaccion();
              try
              {
                  using (DataAreaGestion_TipoExpediente_IndicadorPeriodo oData = new DataAreaGestion_TipoExpediente_IndicadorPeriodo())
                  {

                      retorno = oData.ActualizarAreaGestionTipoExpedientePeriodo(oEntidad, oTrans);
                      if (retorno >= 0)
                      {
                          oTrans.Commit();
                      }
                      else
                      {
                          oTrans.Rollback();
                      }
                  }
                  
              }
              catch (Exception ex)
              {
                  oTrans.Rollback();  
                  throw ex;
              }
          }
          return retorno;
        }

        public int EliminarAreaGestionTipoExpedientePeriodo(int atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo, int atipc_iIdUsuarioElimina, Transaccion oTran)
        {

            int retorno = 0;
            Transaccion oTrans = new Transaccion();
            try
            {
                using (DataAreaGestion_TipoExpediente_IndicadorPeriodo oData = new DataAreaGestion_TipoExpediente_IndicadorPeriodo())
                {

                    retorno = oData.EliminarAreaGestionTipoExpedientePeriodo (atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo , atipc_iIdUsuarioElimina , oTrans );
                    if (retorno >= 0)
                    {
                        oTrans.Commit();
                    }
                    else
                    {
                        oTrans.Rollback();
                    }
                }
                return retorno;
            }
            catch (Exception ex)
            {
                oTrans.Rollback();
                throw ex;
            }
       
        }

        public int ActualizarInsertarEliminarRegistros(List<AreaGestion_TipoExpediente_Indicador_PeriodoBE> oRegistros)
        {
            int iFilas = 0;
            Transaccion oTrans = new Transaccion(); 
            try {
                if( oRegistros!= null && oRegistros.Count>0){   
                    using (DataAreaGestion_TipoExpediente_IndicadorPeriodo oData = new DataAreaGestion_TipoExpediente_IndicadorPeriodo())
                    {
                        foreach (AreaGestion_TipoExpediente_Indicador_PeriodoBE oEntidad in oRegistros)
                        {
                            if (oEntidad.tablc_iIdCodigoEstadoRegistro == 1)
                            {
                                if(oEntidad.atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo > 0 ){
                                    iFilas += oData.ActualizarAreaGestionTipoExpedientePeriodo(oEntidad, oTrans);     
                                }
                                else{
                                    iFilas += oData.InsertarAreaGestionTipoExpedienteIndicadorPeriodo(oEntidad, oTrans);    
                                }
                            }
                            else {
                                iFilas += oData.EliminarAreaGestionTipoExpedientePeriodo(oEntidad.atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo, oEntidad.atipc_iIdUsuarioElimina, oTrans);  
                            }
                        }
                        oTrans.Commit();  
                    }
                }
                return iFilas;
            }
            catch (Exception ex) { 
                oTrans.Rollback();  
                throw ex;
            }
        
        }
        
        public SILMAX.Entity.AreaGestion_TipoExpediente_Indicador_PeriodoBE  EstablecerDatos (DataRow r)
        {
            // asigna a un objeto SILT_AreaGestion_TipoExpediente_Indicador_Periodo los datos del dataRow indicado
            AreaGestion_TipoExpediente_Indicador_PeriodoBE oSILT_AreaGestion_TipoExpediente_Indicador_Periodo = new AreaGestion_TipoExpediente_Indicador_PeriodoBE();
            //
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo = System.Int32.Parse("0" + r["atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo"].ToString());
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.aatic_iIdAreaGestion_TipoExpediente_Indicador = System.Int32.Parse("0" + r["aatic_iIdAreaGestion_TipoExpediente_Indicador"].ToString());
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.peatc_iIdPeriodo_AreaGestion_TipoExpediente = System.Int32.Parse("0" + r["peatc_iIdPeriodo_AreaGestion_TipoExpediente"].ToString());
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.tablc_iIdTablaCodigoEstadoRegistro = System.Int32.Parse("0" + r["tablc_iIdTablaCodigoEstadoRegistro"].ToString());
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.tablc_iIdCodigoEstadoRegistro = System.Int32.Parse("0" + r["tablc_iIdCodigoEstadoRegistro"].ToString());
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_iIdUsuarioRegistra = System.Int32.Parse("0" + r["atipc_iIdUsuarioRegistra"].ToString());
            try
            {
                oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_dFechaRegistra = DateTime.Parse(r["atipc_dFechaRegistra"].ToString());
            }
            catch{
                oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_dFechaRegistra = DateTime.Now;
            }
            
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_iIdUsuarioModifica = SILMAX.Common.Types.ConvertNullInt32(r["atipc_iIdUsuarioModifica"].ToString());
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_dFechaModifica = SILMAX.Common.Types.ConvertNullDateTime(r["atipc_dFechaModifica"].ToString());
            
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_iIdUsuarioElimina = SILMAX.Common.Types.ConvertNullInt32(r["atipc_iIdUsuarioElimina"].ToString());
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_dFechaElimina = SILMAX.Common.Types.ConvertNullDateTime(r["atipc_dFechaElimina"].ToString());
            
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_iPesoEvaluacion = System.Int32.Parse("0" + r["atipc_iPesoEvaluacion"].ToString());
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_vDescripcionEvaluacion = r["atipc_vDescripcionEvaluacion"].ToString();
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_nPorcentaje = SILMAX.Common.Types.ConvertNullDecimal(r["atipc_nPorcentaje"].ToString());
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.tablc_iIdTablaCodigoUnidadMedida = System.Int32.Parse("0" + r["tablc_iIdTablaCodigoUnidadMedida"].ToString());
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.tablc_iIdCodigoUnidadMedida = System.Int32.Parse("0" + r["tablc_iIdCodigoUnidadMedida"].ToString());
            try{
                oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_dFechaInicioVigencia = DateTime.Parse(r["atipc_dFechaInicioVigencia"].ToString());
            }catch{
                oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_dFechaInicioVigencia = DateTime.Now;
            }

            try{
                oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_dFechaFinVigencia = DateTime.Parse(r["atipc_dFechaFinVigencia"].ToString());
            }catch{
                oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_dFechaFinVigencia = DateTime.Now;
            }
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_iParametroInicial = System.Int32.Parse("0" + r["atipc_iParametroInicial"].ToString());
            oSILT_AreaGestion_TipoExpediente_Indicador_Periodo.atipc_iParametroFinal = System.Int32.Parse("0" + r["atipc_iParametroFinal"].ToString());
            

            return oSILT_AreaGestion_TipoExpediente_Indicador_Periodo;
        }

    }
}
