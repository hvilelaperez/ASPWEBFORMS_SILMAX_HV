using System;
using System.EnterpriseServices;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;

using SILMAX.Common;
using SILMAX.Entity;

namespace SILMAX.SQLDataLayer
{
    [Transaction(TransactionOption.Supported)]
    public sealed class DataConsultasGenerales : ServicedComponent
    {
        public DataConsultasGenerales()
        {
        }

        #region "NoTransaccionales"

        public DataTable ListarConsultaEgresos(int agtec_iIdAreaGestion_TipoExpediente, int tablc_iIdCodigoModalidadEgreso, int tablc_iIdCodigoTipoEgreso, int aatec_iIdAsunto_AreaGestion_TipoExpediente, string expec_vNumeroExpediente, int tablc_iIdCodigoEstadoPago, DateTime eamec_dFechaRegistra_inicio, DateTime eamec_dFechaRegistra_fin)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_CONSULTA_EGRESOS";

                SqlParameter[] prm = new SqlParameter[8];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = agtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoModalidadEgreso", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoModalidadEgreso;

                prm[2] = new SqlParameter("@tablc_iIdCodigoTipoEgreso", SqlDbType.Int);
                prm[2].Value = tablc_iIdCodigoTipoEgreso;                

                prm[3] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[3].Value = aatec_iIdAsunto_AreaGestion_TipoExpediente;                

                prm[4] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.VarChar, 20);
                prm[4].Value = expec_vNumeroExpediente;  

                prm[5] = new SqlParameter("@tablc_iIdCodigoEstadoPago", SqlDbType.Int);
                prm[5].Value = tablc_iIdCodigoEstadoPago;  

                prm[6] = new SqlParameter("@eamec_dFechaRegistra_inicio", SqlDbType.DateTime);
                prm[6].Value = eamec_dFechaRegistra_inicio;  

                prm[7] = new SqlParameter("@eamec_dFechaRegistra_fin", SqlDbType.DateTime);
                prm[7].Value = eamec_dFechaRegistra_fin;  
                
                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if ((ds != null) && (ds.Tables.Count > 0) && (ds.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = ds.Tables[0];
                    return dt;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarConsultaExpediente(ExpedienteBE oExpedienteBE, String Localidad, String FormaFinalizacion, DateTime CambioEstadoAFecha, String UltimoActoProcesal, DateTime FechaUltimoActoProcesal, int Pretension, int Instancia, int Asesor, String NombreLitigante, int TipoPersonaEmpresa, int TipoLitigante, int CambioEstado, int CambioEstadoMes, int CambioEstadoAnio, int EstadoAcumulado, String NumeroJuzgado)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_CONSULTA_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[62];

                prm[0] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = oExpedienteBE.Aatec_iIdAsunto_AreaGestion_TipoExpediente;
                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente;
                prm[2] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int);
                prm[2].Value = oExpedienteBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;
                prm[3] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[3].Value = oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;
                prm[4] = new SqlParameter("@expec_iIdExpedienteAcumula", SqlDbType.Int);
                prm[4].Value = oExpedienteBE.Expec_iIdExpedienteAcumula;
                prm[5] = new SqlParameter("@expec_iIdExpedienteCoactivo", SqlDbType.Int);
                prm[5].Value = oExpedienteBE.Expec_iIdExpedienteCoactivo;
                prm[6] = new SqlParameter("@expec_iIdExpedienteOrigen", SqlDbType.Int);
                prm[6].Value = oExpedienteBE.Expec_iIdExpedienteOrigen;
                prm[7] = new SqlParameter("@expec_vIdCodigoSilmax", SqlDbType.VarChar, 15);
                prm[7].Value = oExpedienteBE.Expec_vIdCodigoSilmax;
                prm[8] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.VarChar, 20);
                prm[8].Value = oExpedienteBE.Expec_vNumeroExpediente;
                prm[9] = new SqlParameter("@expec_vNumeroExpediente_Anterior", SqlDbType.VarChar, 20);
                prm[9].Value = oExpedienteBE.Expec_vNumeroExpediente_Anterior;
                prm[10] = new SqlParameter("@expec_dFechaIngreso", SqlDbType.DateTime);
                prm[10].Value = oExpedienteBE.Expec_dFechaIngreso;
                prm[11] = new SqlParameter("@expec_dFechaNotificacion", SqlDbType.DateTime);
                prm[11].Value = oExpedienteBE.Expec_dFechaNotificacion;
                prm[12] = new SqlParameter("@expec_dFechaNotificacionFin", SqlDbType.DateTime);
                prm[12].Value = oExpedienteBE.Expec_dFechaNotificacionFin;
                prm[13] = new SqlParameter("@tablc_iIdTablaCodigoRelevancia", SqlDbType.Int);
                prm[13].Value = oExpedienteBE.Tablc_iIdTablaCodigoRelevancia;
                prm[14] = new SqlParameter("@tablc_iIdCodigoRelevancia", SqlDbType.Int);
                prm[14].Value = oExpedienteBE.Tablc_iIdCodigoRelevancia;
                prm[15] = new SqlParameter("@regic_vIdRegion", SqlDbType.VarChar, 2);
                prm[15].Value = oExpedienteBE.Regic_vIdRegion;
                prm[16] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[16].Value = oExpedienteBE.Ubigc_vIdDepartamento;
                prm[17] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar, 6);
                prm[17].Value = oExpedienteBE.Ubigc_vIdProvincia;
                prm[18] = new SqlParameter("@ubigc_vIdDistrito", SqlDbType.VarChar, 6);
                prm[18].Value = oExpedienteBE.Ubigc_vIdDistrito;
                prm[19] = new SqlParameter("@expec_vNumeroSiniestro", SqlDbType.VarChar, 20);
                prm[19].Value = oExpedienteBE.Expec_vNumeroSiniestro;
                prm[20] = new SqlParameter("@expec_dFechaSiniestro", SqlDbType.DateTime);
                prm[20].Value = oExpedienteBE.Expec_dFechaSiniestro;
                prm[21] = new SqlParameter("@expec_dFechaSiniestroFin", SqlDbType.DateTime);
                prm[21].Value = oExpedienteBE.Expec_dFechaSiniestroFin;
                prm[22] = new SqlParameter("@expec_vLugarSiniestro", SqlDbType.VarChar, 250);
                prm[22].Value = oExpedienteBE.Expec_vLugarSiniestro;
                prm[23] = new SqlParameter("@tablc_iIdTablaCodigoAreaTraslado", SqlDbType.Int);
                prm[23].Value = oExpedienteBE.Tablc_iIdTablaCodigoAreaTraslado;
                prm[24] = new SqlParameter("@tablc_iIdCodigoAreaTraslado", SqlDbType.Int);
                prm[24].Value = oExpedienteBE.Tablc_iIdCodigoAreaTraslado;
                prm[25] = new SqlParameter("@expec_vObservacionExpediente", SqlDbType.VarChar, 2000);
                prm[25].Value = oExpedienteBE.Expec_vObservacionExpediente;
                prm[26] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpediente", SqlDbType.Int);
                prm[26].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente;
                prm[27] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[27].Value = oExpedienteBE.Tablc_iIdCodigoEstadoExpediente;
                prm[28] = new SqlParameter("@expec_vEjecutorCoactivo", SqlDbType.VarChar, 100);
                prm[28].Value = oExpedienteBE.Expec_vEjecutorCoactivo;
                prm[29] = new SqlParameter("@expec_vTitularCobranza", SqlDbType.VarChar, 100);
                prm[29].Value = oExpedienteBE.Expec_vTitularCobranza;
                prm[30] = new SqlParameter("@expec_vAuxiliarCoactivo", SqlDbType.VarChar, 100);
                prm[30].Value = oExpedienteBE.Expec_vAuxiliarCoactivo;
                prm[31] = new SqlParameter("@expec_vEntidadDelegada", SqlDbType.VarChar, 100);
                prm[31].Value = oExpedienteBE.Expec_vEntidadDelegada;
                prm[32] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int);
                prm[32].Value = oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;
                prm[33] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[33].Value = oExpedienteBE.Tablc_iIdCodigoEstadoRegistro;
                prm[34] = new SqlParameter("@expec_iIdUsuarioRegistra", SqlDbType.Int);
                prm[34].Value = oExpedienteBE.Expec_iIdUsuarioRegistra;

                prm[35] = new SqlParameter("@tablc_iIdTablaCodigoTipoMarca", SqlDbType.Int);
                prm[35].Value = oExpedienteBE.Tablc_iIdTablaCodigoTipoMarca;
                prm[36] = new SqlParameter("@tablc_iIdCodigoTipoMarca", SqlDbType.Int);
                prm[36].Value = oExpedienteBE.Tablc_iIdCodigoTipoMarca;
                prm[37] = new SqlParameter("@expec_vDescripcionMarca", SqlDbType.VarChar, 200);
                prm[37].Value = oExpedienteBE.Expec_vDescripcionMarca;
                prm[38] = new SqlParameter("@tablc_iIdTablaCodigoClaseMarca", SqlDbType.Int);
                prm[38].Value = oExpedienteBE.Tablc_iIdTablaCodigoClaseMarca;
                prm[39] = new SqlParameter("@tablc_iIdCodigoClaseMarca", SqlDbType.Int);
                prm[39].Value = oExpedienteBE.Tablc_iIdCodigoClaseMarca;
                prm[40] = new SqlParameter("@expec_vTitularMarca", SqlDbType.VarChar, 100);
                prm[40].Value = oExpedienteBE.Expec_vTitularMarca;
                prm[41] = new SqlParameter("@expec_vUsuarioMarca", SqlDbType.VarChar, 100);
                prm[41].Value = oExpedienteBE.Expec_vUsuarioMarca;
                prm[42] = new SqlParameter("@expec_vNumeroCertificado", SqlDbType.VarChar, 15);
                prm[42].Value = oExpedienteBE.Expec_vNumeroCertificado;
                prm[43] = new SqlParameter("@expec_dFechaVigenciaRegistro", SqlDbType.DateTime);
                prm[43].Value = oExpedienteBE.Expec_dFechaVigenciaRegistro;

                prm[44] = new SqlParameter("@tablc_iIdTablaCodigoAmbito", SqlDbType.Int);
                prm[44].Value = oExpedienteBE.Tablc_iIdTablaCodigoAmbito;
                prm[45] = new SqlParameter("@tablc_iIdCodigoAmbito", SqlDbType.Int);
                prm[45].Value = oExpedienteBE.Tablc_iIdCodigoAmbito;

                //int CambioEstadoMes, int CambioEstadoAnio, int EstadoAcumulado
                prm[46] = new SqlParameter("@Localidad", SqlDbType.VarChar, 600);
                prm[46].Value = Localidad;
                prm[47] = new SqlParameter("@CodigoFormaFinalizacion", SqlDbType.VarChar, 600);
                prm[47].Value = FormaFinalizacion;
                prm[48] = new SqlParameter("@CambioEstadoAFecha", SqlDbType.DateTime);
                prm[48].Value = CambioEstadoAFecha;
                prm[49] = new SqlParameter("@UltimoActoProcesal", SqlDbType.VarChar, 100);
                prm[49].Value = UltimoActoProcesal;
                prm[50] = new SqlParameter("@FechaUltimoActoProcesal", SqlDbType.DateTime);
                prm[50].Value = FechaUltimoActoProcesal;
                prm[51] = new SqlParameter("@Pretension", SqlDbType.Int);
                prm[51].Value = Pretension;
                prm[52] = new SqlParameter("@Instancia", SqlDbType.Int);
                prm[52].Value = Instancia;
                prm[53] = new SqlParameter("@Asesor", SqlDbType.Int);
                prm[53].Value = Asesor;
                prm[54] = new SqlParameter("@NombreLitigante", SqlDbType.VarChar, 100);
                prm[54].Value = NombreLitigante;
                prm[55] = new SqlParameter("@TipoPersonaEmpresa", SqlDbType.Int);
                prm[55].Value = TipoPersonaEmpresa;
                prm[56] = new SqlParameter("@TipoLitigante", SqlDbType.Int);
                prm[56].Value = TipoLitigante;
                prm[57] = new SqlParameter("@CambioEstado", SqlDbType.Int);
                prm[57].Value = CambioEstado;
                prm[58] = new SqlParameter("@CambioEstadoMes", SqlDbType.Int);
                prm[58].Value = CambioEstadoMes;
                prm[59] = new SqlParameter("@CambioEstadoAnio", SqlDbType.Int);
                prm[59].Value = CambioEstadoAnio;
                prm[60] = new SqlParameter("@EstadoAcumulado", SqlDbType.Int);
                prm[60].Value = EstadoAcumulado;
                prm[61] = new SqlParameter("@NumeroJuzgado", SqlDbType.VarChar,20);
                prm[61].Value = NumeroJuzgado;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if ((ds != null) && (ds.Tables.Count > 0) && (ds.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = ds.Tables[0];
                    return dt;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarConsultaPrefactura(int pagtec_iIdAreaGestion_TipoExpediente, int? piTipoPrefactura, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, int? piAagtc_iIdAsesor_AreaGestion_TipoExpediente, int? piPeemc_iIdPersonaEmpresa, DateTime? peric_dFechaInicioPeriodo, DateTime? peric_dFechaFinPeriodo, int piTipo_honorario, int tablc_iIdCodigoEstadoPrefactura)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_CONSULTA_PREFACTURA";

                SqlParameter[] prm = new SqlParameter[9];

                prm[0] = new SqlParameter("@TipoPrefactura", SqlDbType.Int);
                prm[0].Value = piTipoPrefactura;

                prm[1] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = piAatec_iIdAsunto_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[2].Value = piAagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[3] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[3].Value = piPeemc_iIdPersonaEmpresa;

                prm[4] = new SqlParameter("@peric_dFechaInicioPeriodo", SqlDbType.DateTime);
                prm[4].Value = peric_dFechaInicioPeriodo;

                prm[5] = new SqlParameter("@peric_dFechaFinPeriodo", SqlDbType.DateTime);
                prm[5].Value = peric_dFechaFinPeriodo;

                prm[6] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[6].Value = pagtec_iIdAreaGestion_TipoExpediente;

                prm[7] = new SqlParameter("@tipo_Honorario", SqlDbType.Int);
                prm[7].Value = piTipo_honorario;

                prm[8] = new SqlParameter("@tablc_iIdCodigoEstadoPrefactura", SqlDbType.Int);
                prm[8].Value = tablc_iIdCodigoEstadoPrefactura;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if ((ds != null) && (ds.Tables.Count > 0) && (ds.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = ds.Tables[0];
                    return dt;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion "NoTransaccionales"

    }
}
