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
    public class BeAreaGestion_TipoExpediente_Evaluador : ServicedComponent
    {
        public BeAreaGestion_TipoExpediente_Evaluador()
        {

        }

       #region "No Transaccionales"

       
       public DataTable Listar(int? tablc_iIdCodigoAreaGestion, int? tablc_iIdCodigoTipoExpediente)
       {
           using (DataAreaGestion_TipoExpediente_Evaluador oDataAreaGestion_TipoExpediente_Evaluador = new DataAreaGestion_TipoExpediente_Evaluador())
                   
          {
              return oDataAreaGestion_TipoExpediente_Evaluador.Listar(tablc_iIdCodigoAreaGestion,tablc_iIdCodigoTipoExpediente);
                                                        
          }
      }

      /// <summary>
      /// Obtiene una lista de las Evaluaciones programadas
      /// </summary>
      /// <param name="tablc_iIdCodigoAreaGestion"></param>
      /// <param name="peric_iIdPeriodo"></param>
      /// <returns></returns>
      public DataTable ListarEvaluacionesProgramadas(int? tablc_iIdCodigoAreaGestion, int? peric_iIdPeriodo)
      {
          try
          {
              using (DataAreaGestion_TipoExpediente_Evaluador oData = new DataAreaGestion_TipoExpediente_Evaluador())
              {
                  return oData.ListarEvaluacionesProgramadas(tablc_iIdCodigoAreaGestion, peric_iIdPeriodo);
              }
          }
          catch (Exception ex)
          {
              throw ex;
          }
      }

      public AreaGestion_TipoExpediente_EvaluadorBE ObtenerTipoExpedienteEvaluador(int atevc_iIdAreaGestion_TipoExpediente_Evaluador)
      {
          DataTable dt = new DataTable();
          try
          {
              using (DataAreaGestion_TipoExpediente_Evaluador oData = new DataAreaGestion_TipoExpediente_Evaluador())
              {
                  dt = oData.ObtenerTipoExpedienteEvaluador(atevc_iIdAreaGestion_TipoExpediente_Evaluador);
                  AreaGestion_TipoExpediente_EvaluadorBE oEntidad = null;
                  if (dt != null || dt.Rows.Count > 0)
                  {
                      DataRow dr = dt.Rows[dt.Rows.Count - 1];
                      oEntidad = EstablecerDatos(dr);
                  }
                  return oEntidad;
              }
          }
          catch (Exception ex)
          {
              throw ex;
          }
      }

      /// <summary>
      /// Mapea los datos y obtiene la AreaGestion_TipoExpediente_EvaluadorBE.
      /// </summary>
      /// <param name="dr">
      /// DataRow que contiene los datos.
      /// </param>
      /// <returns></returns>
      private AreaGestion_TipoExpediente_EvaluadorBE EstablecerDatos(DataRow dr)
      {
          AreaGestion_TipoExpediente_EvaluadorBE oEntidad = new AreaGestion_TipoExpediente_EvaluadorBE();


          oEntidad.atevc_iIdAreaGestion_TipoExpediente_Evaluador = Convert.ToInt32(dr["atevc_iIdAreaGestion_TipoExpediente_Evaluador"].ToString());
          oEntidad.peatc_iIdPeriodo_AreaGestion_TipoExpediente = Convert.ToInt32(dr["peatc_iIdPeriodo_AreaGestion_TipoExpediente"].ToString());
          try
          {
              oEntidad.atevc_iIndParticipaIndicadorCualitativo = Convert.ToInt32(dr["atevc_iIndParticipaIndicadorCualitativo"].ToString());
          }
          catch
          {
              oEntidad.atevc_iIndParticipaIndicadorCualitativo = null;
          }
          try
          {
              oEntidad.atevc_nPorcentajeValoracionIndicadorCaulitativo = Convert.ToDecimal(dr["atevc_nPorcentajeValoracionIndicadorCaulitativo"].ToString());
          }
          catch
          {
              oEntidad.atevc_nPorcentajeValoracionIndicadorCaulitativo = null;
          }
          try
          {
              oEntidad.taevc_iIndParticipaIndicadorCuantitativo = Convert.ToInt32(dr["taevc_iIndParticipaIndicadorCuantitativo"].ToString());
          }
          catch
          {
              oEntidad.taevc_iIndParticipaIndicadorCuantitativo = null;
          }
          try
          {
              oEntidad.atevc_nPorcentajeValoracionIndicadorCauntitativo = Convert.ToDecimal(dr["atevc_nPorcentajeValoracionIndicadorCauntitativo"].ToString());
          }
          catch
          {
              oEntidad.atevc_nPorcentajeValoracionIndicadorCauntitativo = null;
          }
          oEntidad.atevc_vComentarios = dr["atevc_vComentarios"].ToString();
          oEntidad.regic_vIdRegion = dr["regic_vIdRegion"].ToString();
          oEntidad.ubigc_vIdUbigeoAsesor = dr["ubigc_vIdUbigeoAsesor"].ToString();

          try
          {
              oEntidad.tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(dr["tablc_iIdTablaCodigoEstadoRegistro"].ToString());
          }
          catch
          {
              oEntidad.tablc_iIdTablaCodigoEstadoRegistro = 1;
          }

          try
          {
              oEntidad.tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(dr["tablc_iIdCodigoEstadoRegistro"].ToString());
          }
          catch
          {
              oEntidad.tablc_iIdCodigoEstadoRegistro = 0;
          }

          try
          {
              oEntidad.atevc_iIdUsuarioRegistra = Convert.ToInt32(dr["atevc_iIdUsuarioRegistra"].ToString());

          }
          catch
          {
              oEntidad.atevc_iIdUsuarioRegistra = 0;
          }


          try
          {
              oEntidad.atevc_dFechaRegistra = Convert.ToDateTime(dr["atevc_dFechaRegistra"].ToString());
          }
          catch
          {
              oEntidad.atevc_dFechaRegistra = DateTime.Now;
          }


          try
          {
              oEntidad.atevc_iIdUsuarioModifica = Convert.ToInt32(dr["atevc_iIdUsuarioModifica"].ToString());
          }
          catch
          {
              oEntidad.atevc_iIdUsuarioModifica = null;
          }

          try
          {
              oEntidad.atevc_dFechaModifica = Convert.ToDateTime(dr["atevc_dFechaModifica"].ToString());
          }
          catch
          {
              oEntidad.atevc_dFechaModifica = null;
          }

          try
          {
              oEntidad.atevc_iIdUsuarioElimina = Convert.ToInt32(dr["atevc_iIdUsuarioElimina"].ToString());
          }
          catch
          {
              oEntidad.atevc_iIdUsuarioElimina = null;
          }

          try
          {
              oEntidad.atevc_dFechaElimina = Convert.ToDateTime(dr["atevc_dFechaElimina"].ToString());
          }
          catch
          {
              oEntidad.atevc_dFechaElimina = null;
          }

          return oEntidad;

      }

      public DataTable ListarEvaluadoresPorTipoExpediente(int agtec_iIdAreaGestion_TipoExpediente)
      {

          try
          {
              using (DataAreaGestion_TipoExpediente_Evaluador oData = new DataAreaGestion_TipoExpediente_Evaluador())
              {
                  return oData.ListarEvaluadoresPorTipoExpediente(agtec_iIdAreaGestion_TipoExpediente);
              }
          }
          catch (Exception ex)
          {
              throw ex;
          }
      } 



        #endregion

     
    }
}