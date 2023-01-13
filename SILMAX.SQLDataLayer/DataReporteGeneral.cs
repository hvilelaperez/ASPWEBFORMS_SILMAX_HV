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

    public sealed class DataReporteGeneral : ServicedComponent
    {
        public DataReporteGeneral()
        {
        }

        #region "No transaccionales"

        public DataTable Reporte_Consolidado_Provision_Pretension(int? piPeric_anio, int? piPeric_mes, int? piAgtpc_iIdAreaGestion_TipoExpediente_Pretension, int? piPrescripcion, string psLocalizacion, int agtec_iIdAreaGestion_TipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_CONSOLIDADO_PROVISION_PRETENSION";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@peric_anio", SqlDbType.Int);
                prm[0].Value = piPeric_anio;

                prm[1] = new SqlParameter("@peric_mes", SqlDbType.Int);
                prm[1].Value = piPeric_mes;

                prm[2] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[2].Value = piAgtpc_iIdAreaGestion_TipoExpediente_Pretension;

                prm[3] = new SqlParameter("@prescripcion", SqlDbType.Int);
                prm[3].Value = piPrescripcion;

                prm[4] = new SqlParameter("@localizacion", SqlDbType.Text, 2000);
                prm[4].Value = psLocalizacion;

                prm[5] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[5].Value = agtec_iIdAreaGestion_TipoExpediente;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_Datos_Marca(string psExpec_vNumeroExpediente, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, string psPeemc_iIdPersonaEmpresa, string psAsesc_iIdAsesor, int? piTablc_iIdCodigoTipoMarca, int? piTablc_iIdCodigoClaseMarca, string psDenominacion, DateTime? pdExpec_dFechaVigenciaRegistroInicio, DateTime? pdExpec_dFechaVigenciaRegistroFin, int piAgtec_iIdAreaGestion_TipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_DATOS_MARCA";

                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text,20);
                prm[0].Value = psExpec_vNumeroExpediente;

                prm[1] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = piAatec_iIdAsunto_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int);
                prm[2].Value = piTablc_iIdCodigoLitigante;

                prm[3] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Text,2000);
                prm[3].Value = psPeemc_iIdPersonaEmpresa;

                prm[4] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Text, 2000);
                prm[4].Value = psAsesc_iIdAsesor;

                prm[5] = new SqlParameter("@tablc_iIdCodigoTipoMarca", SqlDbType.Int);
                prm[5].Value = piTablc_iIdCodigoTipoMarca;

                prm[6] = new SqlParameter("@tablc_iIdCodigoClaseMarca", SqlDbType.Int);
                prm[6].Value = piTablc_iIdCodigoClaseMarca;

                prm[7] = new SqlParameter("@denominacion", SqlDbType.Text, 2000);
                prm[7].Value = psDenominacion;

                prm[8] = new SqlParameter("@expec_dFechaVigenciaRegistroInicio", SqlDbType.DateTime);
                prm[8].Value = pdExpec_dFechaVigenciaRegistroInicio;

                prm[9] = new SqlParameter("@expec_dFechaVigenciaRegistroFin", SqlDbType.DateTime);
                prm[9].Value = pdExpec_dFechaVigenciaRegistroFin;

                prm[10] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[10].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    dt.TableName = "DtDatosMarca";
                    return dt;
                }
                return null;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Reporte_Egresos(int piAgtec_iIdAreaGestion_TipoExpediente, string psExpec_vNumeroExpediente, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, string psPeemc_iIdPersonaEmpresa, int? piAagtc_iIdAsesor_AreaGestion_TipoExpediente, int? piAtmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso, int? piTablc_iIdCodigoViaPago, int? piAtmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso, int? piAtgec_iIdAreaGestion_TipoExpediente_GrupoEgreso, int? piAtgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa, int? piAgccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto, int? piTablc_iIdCodigoEstadoPago, int? piTablc_iIdCodigoMoneda, DateTime? pdEamec_dFechaInicioModifica, DateTime? pdEamec_dFechaFinModifica)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_EGRESOS";

                SqlParameter[] prm = new SqlParameter[16];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[1].Value = psExpec_vNumeroExpediente;

                prm[2] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[2].Value = piAatec_iIdAsunto_AreaGestion_TipoExpediente;

                prm[3] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int);
                prm[3].Value = piTablc_iIdCodigoLitigante;

                prm[4] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Text, 2000);
                prm[4].Value = psPeemc_iIdPersonaEmpresa;

                prm[5] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[5].Value = piAagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[6] = new SqlParameter("@atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso", SqlDbType.Int);
                prm[6].Value = piAtmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso;

                prm[7] = new SqlParameter("@tablc_iIdCodigoViaPago", SqlDbType.Int);
                prm[7].Value = piTablc_iIdCodigoViaPago;

                prm[8] = new SqlParameter("@atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso", SqlDbType.Int);
                prm[8].Value = piAtmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;

                prm[9] = new SqlParameter("@atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso", SqlDbType.Int);
                prm[9].Value = piAtgec_iIdAreaGestion_TipoExpediente_GrupoEgreso;

                prm[10] = new SqlParameter("@atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa", SqlDbType.Int);
                prm[10].Value = piAtgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa;

                prm[11] = new SqlParameter("@agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto", SqlDbType.Int);
                prm[11].Value = piAgccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto;

                prm[12] = new SqlParameter("@tablc_iIdCodigoEstadoPago", SqlDbType.Int);
                prm[12].Value = piTablc_iIdCodigoEstadoPago;

                prm[13] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[13].Value = piTablc_iIdCodigoMoneda;

                prm[14] = new SqlParameter("@eamec_dFechaModifica_inicio", SqlDbType.DateTime);
                prm[14].Value = pdEamec_dFechaInicioModifica;

                prm[15] = new SqlParameter("@eamec_dFechaModifica_fin", SqlDbType.DateTime);
                prm[15].Value = pdEamec_dFechaFinModifica;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_Egresos_PagoFijo(string psAsesc_iIdAsesor, int? piAgtec_iIdAreaGestion_TipoExpediente, int? piEamec_dFechaRegistraInicioAnho, int? piEamec_dFechaRegistraInicioMes, int? piEamec_dFechaRegistraFinAnho, int? piEamec_dFechaRegistraFinMes, int piOrderby)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */

            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_EGRESOS_PAGOFIJO";

                SqlParameter[] prm = new SqlParameter[7];

                prm[0] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Text, 2000);
                prm[0].Value = psAsesc_iIdAsesor;

                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@eamec_dFechaRegistraInicioAnho", SqlDbType.Int);
                prm[2].Value = piEamec_dFechaRegistraInicioAnho;

                prm[3] = new SqlParameter("@eamec_dFechaRegistraInicioMes", SqlDbType.Int);
                prm[3].Value = piEamec_dFechaRegistraInicioMes;

                prm[4] = new SqlParameter("@eamec_dFechaRegistraFinAnho", SqlDbType.Int);
                prm[4].Value = piEamec_dFechaRegistraFinAnho;

                prm[5] = new SqlParameter("@eamec_dFechaRegistraFinMes", SqlDbType.Int);
                prm[5].Value = piEamec_dFechaRegistraFinMes;

                prm[6] = new SqlParameter("@orderby", SqlDbType.Int);
                prm[6].Value = piOrderby;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_Excepciones(int? piAgtec_iIdAreaGestion_TipoExpediente, string psAteec_iIdAreaGestion_TipoExpediente_Excepcion, string psPeemc_iIdPersonaEmpresa, string psExpec_vLocalidad, DateTime? pdEatec_dFechaExcepcionInicio, DateTime? pdEatec_dFechaExcepcionFin)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	03/03/2009
             */

            try 
            {
                string NombreProcedimiento = "SILSS_REPORTE_EXCEPCIONES";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@ateec_iIdAreaGestion_TipoExpediente_Excepcion", SqlDbType.VarChar, 8000);
                prm[1].Value = psAteec_iIdAreaGestion_TipoExpediente_Excepcion;

                prm[2] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.VarChar, 8000);
                prm[2].Value = psPeemc_iIdPersonaEmpresa;

                prm[3] = new SqlParameter("@expec_vLocalidad", SqlDbType.VarChar, 8000);
                prm[3].Value = psExpec_vLocalidad;

                prm[4] = new SqlParameter("@eatec_dFechaExcepcionInicio", SqlDbType.DateTime);
                prm[4].Value = pdEatec_dFechaExcepcionInicio;

                prm[5] = new SqlParameter("@eatec_dFechaExcepcionFin", SqlDbType.DateTime);
                prm[5].Value = pdEatec_dFechaExcepcionFin;

                DataSet ds;
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    dt.TableName = "DtDetalle";
                    return dt;
                }

                return null;
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public DataTable Reporte_Expedientes_Sensibles_Materia(int piAgtec_iIdAreaGestion_TipoExpediente, string psAtffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion, string psPeemc_iIdPersonaEmpresa, string psUbigc_vIdLocalidad, int piTablc_iCodigoMoneda, int piTablc_iIdCodigoEstadoRegistro)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	06/03/2009
             */

            try 
            {
                string NombreProcedimiento = "SILSS_REPORTE_EXPEDIENTES_SENSIBLES_MATERIA";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.VarChar, 8000);
                prm[1].Value = psAtffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion;

                prm[2] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.VarChar, 8000);
                prm[2].Value = psPeemc_iIdPersonaEmpresa;

                prm[3] = new SqlParameter("@ubigc_vIdLocalidad", SqlDbType.VarChar, 8000);
                prm[3].Value = psUbigc_vIdLocalidad;

                prm[4] = new SqlParameter("@tablc_iCodigoMoneda", SqlDbType.Int);
                prm[4].Value = piTablc_iCodigoMoneda;

                prm[5] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int);
                prm[5].Value = piTablc_iIdCodigoEstadoRegistro;

                DataSet ds;
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    dt.TableName = "DtDetalle";
                    return dt;
                }

                return null;
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public DataTable Reporte_Expedientes_Eliminados(int piAgtec_iIdAreaGestion_TipoExpediente, string psAtffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion, string psPeemc_iIdPersonaEmpresa, string psUbigc_vIdLocalidad, int piTablc_iCodigoMoneda)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	06/03/2009
             */

            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_EXPEDIENTES_ELIMINADOS";

                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion", SqlDbType.VarChar, 8000);
                prm[1].Value = psAtffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion;

                prm[2] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.VarChar, 8000);
                prm[2].Value = psPeemc_iIdPersonaEmpresa;

                prm[3] = new SqlParameter("@ubigc_vIdLocalidad", SqlDbType.VarChar, 8000);
                prm[3].Value = psUbigc_vIdLocalidad;

                prm[4] = new SqlParameter("@tablc_iCodigoMoneda", SqlDbType.Int);
                prm[4].Value = piTablc_iCodigoMoneda;

                DataSet ds;
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    dt.TableName = "DtDetalle";
                    return dt;
                }

                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Reporte_Honorarios_Especiales(int piAgtec_iIdAreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, string psPeemc_iIdPersonaEmpresa, int? piAteic_iIdAreaGestion_TipoExpediente_Intancia, int piTablc_iIdCodigoMoneda, decimal? pdEahec_nMontoTotalMayor, string psAsesc_iIdAsesor, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, decimal? pdEahec_nMontoPagadoMayor)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	06/03/2009
             */

            try 
            {
                string NombreProcedimiento = "SILSS_REPORTE_HONORARIOS_ESPECIALES";

                SqlParameter[] prm = new SqlParameter[9];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int);
                prm[1].Value = piTablc_iIdCodigoLitigante;

                prm[2] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.VarChar, 8000);
                prm[2].Value = psPeemc_iIdPersonaEmpresa;

                prm[3] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Intancia", SqlDbType.Int);
                prm[3].Value = piAteic_iIdAreaGestion_TipoExpediente_Intancia;

                prm[4] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[4].Value = piTablc_iIdCodigoMoneda;

                prm[5] = new SqlParameter("@eahec_nMontoTotalMayor", SqlDbType.Decimal,23);
                prm[5].Value = pdEahec_nMontoTotalMayor;

                prm[6] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.VarChar, 8000);
                prm[6].Value = psAsesc_iIdAsesor;

                prm[7] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[7].Value = piAatec_iIdAsunto_AreaGestion_TipoExpediente;

                prm[8] = new SqlParameter("@eahec_nMontoPagadoMayor", SqlDbType.Decimal,23);
                prm[8].Value = pdEahec_nMontoPagadoMayor;

                DataSet ds;
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                if ((ds != null) && (ds.Tables.Count > 0) && (ds.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = ds.Tables[0];
                    dt.TableName = "DtDetalle";
                    return dt;
                }

                return null;

            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public DataTable Reporte_Tarifario_Pago_Fijo(int piAgtec_iIdAreaGestion_TipoExpediente, int? piAsesc_iIdAsesor) 
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	11/03/2009
             */

            try 
            {
                string NombreProcedimiento = "SILSS_REPORTE_TARIFARIO_PAGO_FIJO";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Int);
                prm[1].Value = piAsesc_iIdAsesor;

                DataSet ds;
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    dt.TableName = "DtDetalle";
                    return dt;
                }

                return null;
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public DataTable Reporte_Sentencias_Excluidas(int piTablc_vAnio, int? piTablc_vMes, int? piTablc_vExcluido) 
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/03/2009
             */

            try 
            {
                string NombreProcedimiento = "SILSS_REPORTE_SENTENCIAS_EXCLUIDAS";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@tablc_vAnio", SqlDbType.Int);
                prm[0].Value = piTablc_vAnio;

                prm[1] = new SqlParameter("@tablc_vMes", SqlDbType.Int);
                prm[1].Value = piTablc_vMes;

                prm[2] = new SqlParameter("@tablc_vExcluido", SqlDbType.Int);
                prm[2].Value = piTablc_vExcluido;

                DataSet ds;
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    dt.TableName = "DtDetalle";
                    return dt;
                }

                return null;
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public DataTable Reporte_Notas
            (
            int piTablc_iIdCodigoTipoEmbargo,
            string psExpec_vNumeroExpediente,
            string psPeemc_vNombrePersonaEmpresa,
            int? piTablc_iIdCodigoCentroRecaudacion,
            string psPeemc_vDemandante,
            int? piTablc_iIdCodigoPersonaEmpresa,
            string psEatmc_vNumeroDocumento,
            int? piEntic_iIdEntidadDependencia,
            string psEatec_vJuzgado,
            int piAgtec_iIdAreaGestion_TipoExpediente,
            string psRegic_vIdRegion,
            string psUbigc_vIdProvincia,
            int? piTablc_iIdCodigoEstadoExpediente,
            int? piTablc_iIdCodigoTipoNota,
            DateTime? pdEatmc_dFechaMedidaCautelarInicio,
            DateTime? pdEatmc_dFechaMedidaCautelarFin,
            int? piPeemc_iIdPersonaEmpresa,
            string psEatmc_vDescripcion,
            int? piEntcc_iIdEntidadDependencia_CuentaCorriente,
            int? piAagtc_iIdAsesor_AreaGestion_TipoExpediente,
            string psUbigc_vIdDepartamento,
            string psUbigc_vIdDistrito,
            int? piTablc_iIdCodigoEstadoNota
            ) 
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/03/2009
             */
            try 
            {
                string NombreProcedimiento = "SILSS_REPORTE_NOTAS";

                SqlParameter[] prm = new SqlParameter[23];

                prm[0] = new SqlParameter("@tablc_iIdCodigoTipoEmbargo", SqlDbType.Int);
                prm[0].Value = piTablc_iIdCodigoTipoEmbargo;

                prm[1] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.VarChar, 20);
                prm[1].Value = psExpec_vNumeroExpediente;

                prm[2] = new SqlParameter("@peemc_vNombrePersonaEmpresa", SqlDbType.VarChar, 100);
                prm[2].Value = psPeemc_vNombrePersonaEmpresa;

                prm[3] = new SqlParameter("@tablc_iIdCodigoCentroRecaudacion", SqlDbType.Int);
                prm[3].Value = piTablc_iIdCodigoCentroRecaudacion;

                prm[4] = new SqlParameter("@peemc_vDemandante", SqlDbType.VarChar, 100);
                prm[4].Value = psPeemc_vDemandante;

                prm[5] = new SqlParameter("@tablc_iIdCodigoPersonaEmpresa", SqlDbType.Int);
                prm[5].Value = piTablc_iIdCodigoPersonaEmpresa;

                prm[6] = new SqlParameter("@eatmc_vNumeroDocumento", SqlDbType.VarChar, 20);
                prm[6].Value = psEatmc_vNumeroDocumento;

                prm[7] = new SqlParameter("@entic_iIdEntidadDependencia", SqlDbType.Int);
                prm[7].Value = piEntic_iIdEntidadDependencia;

                prm[8] = new SqlParameter("@eatec_vJuzgado", SqlDbType.VarChar, 150);
                prm[8].Value = psEatec_vJuzgado;

                prm[9] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[9].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[10] = new SqlParameter("@regic_vIdRegion", SqlDbType.VarChar, 2);
                prm[10].Value = psRegic_vIdRegion;

                prm[11] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar, 6);
                prm[11].Value = psUbigc_vIdProvincia;

                prm[12] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[12].Value = piTablc_iIdCodigoEstadoExpediente;

                prm[13] = new SqlParameter("@tablc_iIdCodigoTipoNota", SqlDbType.Int);
                prm[13].Value = piTablc_iIdCodigoTipoNota;

                prm[14] = new SqlParameter("@eatmc_dFechaMedidaCautelarInicio", SqlDbType.DateTime);
                prm[14].Value = pdEatmc_dFechaMedidaCautelarInicio;

                prm[15] = new SqlParameter("@eatmc_dFechaMedidaCautelarFin", SqlDbType.DateTime);
                prm[15].Value = pdEatmc_dFechaMedidaCautelarFin;

                prm[16] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[16].Value = piPeemc_iIdPersonaEmpresa;

                prm[17] = new SqlParameter("@eatmc_vDescripcion", SqlDbType.VarChar, 250);
                prm[17].Value = psEatmc_vDescripcion;

                prm[18] = new SqlParameter("@entcc_iIdEntidadDependencia_CuentaCorriente", SqlDbType.Int);
                prm[18].Value = piEntcc_iIdEntidadDependencia_CuentaCorriente;

                prm[19] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[19].Value = piAagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[20] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                prm[20].Value = psUbigc_vIdDepartamento;

                prm[21] = new SqlParameter("@ubigc_vIdDistrito", SqlDbType.VarChar, 6);
                prm[21].Value = psUbigc_vIdDistrito;

                prm[22] = new SqlParameter("tablc_iIdCodigoEstadoNota", SqlDbType.Int);
                prm[22].Value = piTablc_iIdCodigoEstadoNota;

                DataSet ds;
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    dt.TableName = "DtDetalle";
                    return dt;
                }

                return null;
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public DataTable Reporte_Ultima_Actuacion_Expediente_Materia(int piAgtec_iIdAreaGestion_TipoExpediente,string psPeemc_iIdPersonaEmpresa, int? piTablc_iIdCodigoEstadoExpediente,string psUbigc_vIdLocalidad) 
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/03/2009
             */
            try 
            {
                string NombreProcedimiento = "SILSS_REPORTE_ULTIMA_ACTUACION_EXPEDIENTE_MATERIA";

                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.VarChar, 8000);
                prm[1].Value = psPeemc_iIdPersonaEmpresa;

                prm[2] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[2].Value = piTablc_iIdCodigoEstadoExpediente;

                prm[3] = new SqlParameter("@ubigc_vIdLocalidad", SqlDbType.VarChar, 8000);
                prm[3].Value = psUbigc_vIdLocalidad;

                DataSet ds;
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    dt.TableName = "DtDetalle";
                    return dt;
                }

                return null;
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        public DataTable Reporte_Situacion_Expediente(int piAgtec_iIdAreaGestion_TipoExpediente, string psExpec_vNumeroExpediente, int? piAteic_iIdAreaGestion_TipoExpediente_Instancia, int? piAtapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal, DateTime? pdEatac_dFechaActoProcesal_Inicio, DateTime? pdEatac_dFechaActoProcesal_Fin, int? piTablc_iIdCodigoEstadoPrefactura, int? piAttrc_iIdAreaGestion_TipoExpediente_TipoResolucion, DateTime? pdAtarc_dFechaResolucion_Inicio, DateTime? pdAtarc_dFechaResolucion_Fin, int? piEtarc_iIndApelacion, DateTime? pdEtarc_dFechaApelacion_Inicio, DateTime? pdEtarc_dFechaApelacion_Fin, int? piTablc_iIdCodigoResultadoReal, int? piEtarc_iIndResolucionConsentida)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/03/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_SITUACION_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[15];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[1].Value = psExpec_vNumeroExpediente;

                prm[2] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int);
                prm[2].Value = piAteic_iIdAreaGestion_TipoExpediente_Instancia;

                prm[3] = new SqlParameter("@atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal", SqlDbType.Int);
                prm[3].Value = piAtapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;

                prm[4] = new SqlParameter("@eatac_dFechaActoProcesal_Inicio", SqlDbType.DateTime);
                prm[4].Value = pdEatac_dFechaActoProcesal_Inicio;

                prm[5] = new SqlParameter("@eatac_dFechaActoProcesal_Fin", SqlDbType.DateTime);
                prm[5].Value = pdEatac_dFechaActoProcesal_Fin;

                prm[6] = new SqlParameter("@tablc_iIdCodigoEstadoPrefactura", SqlDbType.Int);
                prm[6].Value = piTablc_iIdCodigoEstadoPrefactura;

                prm[7] = new SqlParameter("@attrc_iIdAreaGestion_TipoExpediente_TipoResolucion", SqlDbType.Int);
                prm[7].Value = piAttrc_iIdAreaGestion_TipoExpediente_TipoResolucion;

                prm[8] = new SqlParameter("@atarc_dFechaResolucion_Inicio", SqlDbType.DateTime);
                prm[8].Value = pdAtarc_dFechaResolucion_Inicio;

                prm[9] = new SqlParameter("@atarc_dFechaResolucion_Fin", SqlDbType.DateTime);
                prm[9].Value = pdAtarc_dFechaResolucion_Fin;

                prm[10] = new SqlParameter("@etarc_iIndApelacion", SqlDbType.Int);
                prm[10].Value = piEtarc_iIndApelacion;

                prm[11] = new SqlParameter("@etarc_dFechaApelacion_Inicio", SqlDbType.DateTime);
                prm[11].Value = pdEtarc_dFechaApelacion_Inicio;

                prm[12] = new SqlParameter("@etarc_dFechaApelacion_Fin", SqlDbType.DateTime);
                prm[12].Value = pdEtarc_dFechaApelacion_Fin;

                prm[13] = new SqlParameter("@tablc_iIdCodigoResultadoReal", SqlDbType.Int);
                prm[13].Value = piTablc_iIdCodigoResultadoReal;

                prm[14] = new SqlParameter("@etarc_iIndResolucionConsentida", SqlDbType.Int);
                prm[14].Value = piEtarc_iIndResolucionConsentida;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_Prefactura(int? piTipoPrefactura, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, int? piAagtc_iIdAsesor_AreaGestion_TipoExpediente, int? piPeemc_iIdPersonaEmpresa, DateTime? peric_dFechaInicioPeriodo, DateTime? peric_dFechaFinPeriodo, int? piAgtec_iIdAreaGestion_TipoExpediente, int? piTipo_Honorario, int? piTablc_iIdCodigoEstadoPrefactura, int? piTablc_iIdCodigoTipoAsesor, decimal? pdMontoPaquetePrefactura)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_PREFACTURA";

                SqlParameter[] prm = new SqlParameter[11];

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
                prm[6].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[7] = new SqlParameter("@tipo_Honorario", SqlDbType.Int);
                prm[7].Value = piTipo_Honorario;

                prm[8] = new SqlParameter("@tablc_iIdCodigoEstadoPrefactura", SqlDbType.Int);
                prm[8].Value = piTablc_iIdCodigoEstadoPrefactura;

                prm[9] = new SqlParameter("@tablc_iIdCodigoTipoAsesor", SqlDbType.Int);
                prm[9].Value = piTablc_iIdCodigoTipoAsesor;

                prm[10] = new SqlParameter("@MontoPaquetePrefactura", SqlDbType.Decimal);
                prm[10].Value = pdMontoPaquetePrefactura;               

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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


        public DataTable Reporte_ExpedientesPorInstancia(int piAgtec_iIdAreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, string psPeemc_iIdPersonaEmpresa, string psAagtc_iIdAsesor_AreaGestion_TipoExpediente, int? piEatec_iIdEntidadDependencia_AreaGestion_TipoExpediente, int? piAteic_iIdAreaGestion_TipoExpediente_Instancia, string piAtapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal, int? piTablc_iIdCodigoEstadoExpediente, int? piAgvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental, int? piTablc_iIdCodigoResultadoReal, string psLocalidad)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_EXPEDIENTES_POR_INSTANCIA";

                SqlParameter[] prm = new SqlParameter[12];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int);
                prm[1].Value = piTablc_iIdCodigoLitigante;

                prm[2] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[2].Value = piAatec_iIdAsunto_AreaGestion_TipoExpediente;

                prm[3] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Text, 2000);
                prm[3].Value = psPeemc_iIdPersonaEmpresa;

                prm[4] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Text, 2000);
                prm[4].Value = psAagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[5] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[5].Value = piEatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;

                prm[6] = new SqlParameter("@ateic_iIdAreaGestion_TipoExpediente_Instancia", SqlDbType.Int);
                prm[6].Value = piAteic_iIdAreaGestion_TipoExpediente_Instancia;

                prm[7] = new SqlParameter("@atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal", SqlDbType.Text, 2000);
                prm[7].Value = piAtapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;

                prm[8] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[8].Value = piTablc_iIdCodigoEstadoExpediente;

                prm[9] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int);
                prm[9].Value = piAgvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;

                prm[10] = new SqlParameter("@tablc_iIdCodigoResultadoReal", SqlDbType.Int);
                prm[10].Value = piTablc_iIdCodigoResultadoReal;

                prm[11] = new SqlParameter("@localidad", SqlDbType.Text, 2000);
                prm[11].Value = psLocalidad;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_Ingreso(int piAgtec_iIdAreaGestion_TipoExpediente, string psExpec_vNumeroExpediente, int piTablc_iIdCodigoLitigante, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, string psPeemc_iIdPersonaEmpresa, string psAagtc_iIdAsesor_AreaGestion_TipoExpediente, string piAttic_iIdAreaGestion_TipoExpediente_TipoIngreso, int? piTablc_iIdCodigoDocumentoPago, string psEttic_vNumeroDocumento, DateTime? pdEttic_dFechaRegistra_Inicio, DateTime? pdEttic_dFechaRegistra_Fin, int piTablc_iIdCodigoMoneda)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_INGRESOS";

                SqlParameter[] prm = new SqlParameter[12];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[1].Value = psExpec_vNumeroExpediente;

                prm[2] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int);
                prm[2].Value = piTablc_iIdCodigoLitigante;

                prm[3] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[3].Value = piAatec_iIdAsunto_AreaGestion_TipoExpediente;

                prm[4] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Text, 2000);
                prm[4].Value = psPeemc_iIdPersonaEmpresa;

                prm[5] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[5].Value = psAagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[6] = new SqlParameter("@attic_iIdAreaGestion_TipoExpediente_TipoIngreso", SqlDbType.Text, 2000);
                prm[6].Value = piAttic_iIdAreaGestion_TipoExpediente_TipoIngreso;

                prm[7] = new SqlParameter("@tablc_iIdCodigoDocumentoPago", SqlDbType.Int);
                prm[7].Value = piTablc_iIdCodigoDocumentoPago;

                prm[8] = new SqlParameter("@ettic_vNumeroDocumento", SqlDbType.Text, 20);
                prm[8].Value = psEttic_vNumeroDocumento;

                prm[9] = new SqlParameter("@ettic_dFechaRegistra_Inicio", SqlDbType.DateTime);
                prm[9].Value = pdEttic_dFechaRegistra_Inicio;

                prm[10] = new SqlParameter("@ettic_dFechaRegistra_Fin", SqlDbType.DateTime);
                prm[10].Value = pdEttic_dFechaRegistra_Fin;

                prm[11] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[11].Value = piTablc_iIdCodigoMoneda;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_Consulta_Expedientes(int piAgtec_iIdAreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, string psPeemc_iIdPersonaEmpresa, string psExpec_vNumeroExpediente, string psLocalidad)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {

                string NombreProcedimiento = "SILSS_REPORTE_CONSULTA_EXPEDIENTES";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int);
                prm[1].Value = piTablc_iIdCodigoLitigante;

                prm[2] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[2].Value = piAatec_iIdAsunto_AreaGestion_TipoExpediente;

                prm[3] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Text, 2000);
                prm[3].Value = psPeemc_iIdPersonaEmpresa; 
                
                prm[4] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[4].Value = psExpec_vNumeroExpediente;

                prm[5] = new SqlParameter("@localidad", SqlDbType.Text, 2000);
                prm[5].Value = psLocalidad;   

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

        public DataTable Reporte_Ficha_Expediente(int piExpec_iIdExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	11/03/2009
             */

            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_FICHA_EXPEDIENTE_DATOS_COMUNES_PRINCIPAL_UBICACION";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = piExpec_iIdExpediente;


                DataSet ds;
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                if (ds != null)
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

        public DataTable Reporte_Ficha_Expediente_Asesor(int iIdExpediente_Asesor_AreaGestion_TipoExpediente, int iIdAsesor_AreaGestion_TipoExpediente, int iIdExpediente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_DATOSCOMUNES";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = iIdAsesor_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[2].Value = iIdExpediente;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_Ficha_Expediente_Litigante(int expec_iIdExpediente, int agtec_iIdAreaGestion_TipoExpediente, int tablc_iIdTablaCodigoLitigante, int tablc_iIdCodigoLitigante)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_LITIGANTE";

                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = expec_iIdExpediente;
                prm[1] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[1].Value = agtec_iIdAreaGestion_TipoExpediente;
                prm[2] = new SqlParameter("@tablc_iIdTablaCodigoLitigante", SqlDbType.Int);
                prm[2].Value = tablc_iIdTablaCodigoLitigante;
                prm[3] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int);
                prm[3].Value = tablc_iIdCodigoLitigante;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_Ficha_Expediente_Situacion(int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal, int iIdExpediente_Asesor_AreaGestion_TipoExpediente, int iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal, int iIdEntidadDependencia_AreaGestion_TipoExpediente, int iIdExpediente_AreaGestion_TipoExpediente_Instancia, int iIdExpediente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal", SqlDbType.Int, 4);
                prm[0].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;

                prm[1] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal", SqlDbType.Int, 4);
                prm[2].Value = iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;

                prm[3] = new SqlParameter("@eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[3].Value = iIdEntidadDependencia_AreaGestion_TipoExpediente;

                prm[4] = new SqlParameter("@eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia", SqlDbType.Int, 4);
                prm[4].Value = iIdExpediente_AreaGestion_TipoExpediente_Instancia;

                prm[5] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[5].Value = iIdExpediente;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_Ficha_Expediente_Resultados(int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion, int iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_ACTOPROCESAL_RESOLUCION";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion", SqlDbType.Int, 4);
                prm[0].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion;

                prm[1] = new SqlParameter("@eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal", SqlDbType.Int, 4);
                prm[1].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public ExpedienteBE Reporte_Ficha_Expediente_Acumulativo(int idExpediente)
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_EXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@exsec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = idExpediente;

                ExpedienteBE oExpedienteBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {

                    oExpedienteBE = new ExpedienteBE();
                    oExpedienteBE.Expec_iIdExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.expec_iIdExpediente.ToString()]);
                    oExpedienteBE.Aatec_iIdAsunto_AreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente.aatec_iIdAsunto_AreaGestion_TipoExpediente.ToString()]);
                    oExpedienteBE.Agtec_iIdAreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente.agtec_iIdAreaGestion_TipoExpediente.ToString()]);
                    oExpedienteBE.Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental.ToString()]);
                    oExpedienteBE.Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente.ToString()]);
                    oExpedienteBE.Expec_iIdExpedienteAcumula = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.expec_iIdExpedienteAcumula.ToString()]);
                    oExpedienteBE.Expec_iIdExpedienteCoactivo = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.expec_iIdExpedienteCoactivo.ToString()]);
                    oExpedienteBE.Expec_iIdExpedienteOrigen = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.expec_iIdExpedienteOrigen.ToString()]);
                    oExpedienteBE.Expec_vIdCodigoSilmax = Convert.ToString(dr[Enumeradores.colExpediente.expec_vIdCodigoSilmax.ToString()]);
                    oExpedienteBE.Expec_vNumeroExpediente = Convert.ToString(dr[Enumeradores.colExpediente.expec_vNumeroExpediente.ToString()]);
                    oExpedienteBE.Expec_vNumeroExpediente_Anterior = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vNumeroExpediente_Anterior.ToString()]);
                    oExpedienteBE.Expec_dFechaIngreso = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente.expec_dFechaIngreso.ToString()]);
                    oExpedienteBE.Expec_dFechaNotificacion = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente.expec_dFechaNotificacion.ToString()]);
                    oExpedienteBE.Tablc_iIdTablaCodigoRelevancia = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoRelevancia.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoRelevancia = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoRelevancia.ToString()]);
                    oExpedienteBE.Regic_vIdRegion = Convert.ToString(dr[Enumeradores.colExpediente.regic_vIdRegion.ToString()]);
                    oExpedienteBE.Ubigc_vIdDepartamento = Convert.ToString(dr[Enumeradores.colExpediente.ubigc_vIdDepartamento.ToString()]);
                    oExpedienteBE.Ubigc_vIdProvincia = Convert.ToString(dr[Enumeradores.colExpediente.ubigc_vIdProvincia.ToString()]);
                    oExpedienteBE.Ubigc_vIdDistrito = Convert.ToString(dr[Enumeradores.colExpediente.ubigc_vIdDistrito.ToString()]);
                    oExpedienteBE.Expec_vNumeroSiniestro = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vNumeroSiniestro.ToString()]);
                    oExpedienteBE.Expec_dFechaSiniestro = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente.expec_dFechaSiniestro.ToString()]);
                    oExpedienteBE.Expec_vLugarSiniestro = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vLugarSiniestro.ToString()]);
                    oExpedienteBE.Tablc_iIdTablaCodigoAreaTraslado = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoAreaTraslado.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoAreaTraslado = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoAreaTraslado.ToString()]);
                    oExpedienteBE.Expec_vObservacionExpediente = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vObservacionExpediente.ToString()]);
                    oExpedienteBE.Tablc_iIdTablaCodigoEstadoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoEstadoExpediente.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoEstadoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoEstadoExpediente.ToString()]);
                    oExpedienteBE.Expec_vEjecutorCoactivo = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vEjecutorCoactivo.ToString()]);
                    oExpedienteBE.Expec_vTitularCobranza = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vTitularCobranza.ToString()]);
                    oExpedienteBE.Expec_vAuxiliarCoactivo = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vAuxiliarCoactivo.ToString()]);
                    oExpedienteBE.Expec_vEntidadDelegada = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vEntidadDelegada.ToString()]);
                    oExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoEstadoRegistro.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoEstadoRegistro.ToString()]);
                    oExpedienteBE.Eatpc_nMontoPretensionMoneda = Types.ConvertNullString(dr[Enumeradores.colExpediente.eatpc_nMontoPretensionMoneda.ToString()]);

                    oExpedienteBE.Tablc_iIdTablaCodigoTipoMarca = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoTipoMarca.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoTipoMarca = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoTipoMarca.ToString()]);
                    oExpedienteBE.Expec_vDescripcionMarca = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vDescripcionMarca.ToString()]);
                    oExpedienteBE.Tablc_iIdTablaCodigoClaseMarca = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoClaseMarca.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoClaseMarca = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoClaseMarca.ToString()]);
                    oExpedienteBE.Expec_vTitularMarca = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vTitularMarca.ToString()]);
                    oExpedienteBE.Expec_vUsuarioMarca = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vUsuarioMarca.ToString()]);
                    oExpedienteBE.Expec_vNumeroCertificado = Types.ConvertNullString(dr[Enumeradores.colExpediente.expec_vNumeroCertificado.ToString()]);
                    oExpedienteBE.Expec_dFechaVigenciaRegistro = Types.ConvertNullDateTime(dr[Enumeradores.colExpediente.expec_dFechaVigenciaRegistro.ToString()]);

                    oExpedienteBE.Tablc_iIdTablaCodigoAmbito = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdTablaCodigoAmbito.ToString()]);
                    oExpedienteBE.Tablc_iIdCodigoAmbito = Types.ConvertNullInt32(dr[Enumeradores.colExpediente.tablc_iIdCodigoAmbito.ToString()]);

                    return oExpedienteBE;
                }

                dr.Close();

                return oExpedienteBE;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable Reporte_Ficha_Expediente_Seguimiento(int piIdExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_SEGUIMIENTO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int);
                prm[0].Value = piIdExpediente;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_ExpedientesPorUltimoActo(int piAgtec_iIdAreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, string psPeemc_iIdPersonaEmpresa, string psLocalidad, string psAagtc_iIdAsesor_AreaGestion_TipoExpediente, int? piAatec_iIdAsunto_AreaGestion_TipoExpediente, int? piAgvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental, int? piTablc_iIdCodigoResultadoReal, int? piAtrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal, DateTime? fecha_inicio, DateTime? fecha_fin, int? piTablc_iIdCodigoEstadoExpediente, decimal? eatpc_nMontoPretension, int tablc_iIdCodigoMoneda, string agrupado)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_EXPEDIENTES_POR_ULTIMO_ACTO";

                SqlParameter[] prm = new SqlParameter[15];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int);
                prm[1].Value = piTablc_iIdCodigoLitigante;

                prm[2] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Text, 2000);
                prm[2].Value = psPeemc_iIdPersonaEmpresa;

                prm[3] = new SqlParameter("@localidad", SqlDbType.Text, 2000);
                prm[3].Value = psLocalidad;

                prm[4] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Text,2000);
                prm[4].Value = psAagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[5] = new SqlParameter("@aatec_iIdAsunto_AreaGestion_TipoExpediente", SqlDbType.Int);
                prm[5].Value = piAatec_iIdAsunto_AreaGestion_TipoExpediente;

                prm[6] = new SqlParameter("@agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental", SqlDbType.Int);
                prm[6].Value = piAgvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;

                prm[7] = new SqlParameter("@tablc_iIdCodigoResultadoReal", SqlDbType.Int);
                prm[7].Value = piTablc_iIdCodigoResultadoReal;

                prm[8] = new SqlParameter("@atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal", SqlDbType.Int);
                prm[8].Value = piAtrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal;

                prm[9] = new SqlParameter("@fecha_inicio", SqlDbType.DateTime);
                prm[9].Value = fecha_inicio;

                prm[10] = new SqlParameter("@fecha_fin", SqlDbType.DateTime);
                prm[10].Value = fecha_fin;

                prm[11] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[11].Value = piTablc_iIdCodigoEstadoExpediente;

                prm[12] = new SqlParameter("@eatpc_nMontoPretension", SqlDbType.Decimal);
                prm[12].Value = eatpc_nMontoPretension;

                prm[13] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[13].Value = tablc_iIdCodigoMoneda;

                prm[14] = new SqlParameter("@agrupado", SqlDbType.Text, 2000);
                prm[14].Value = agrupado;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_Tasa(int piAgtec_iIdAreaGestion_TipoExpediente, int piTablc_iIdCodigoLitigante, string psPeemc_iIdPersonaEmpresa, string psLocalidad, string psExpec_vNumeroExpediente, decimal? monto, DateTime? fecha_inicio_registro, DateTime? fecha_fin_registro, DateTime? fecha_inicio_liquidacion, DateTime? fecha_fin_liquidacion, string agrupado, string ordenado)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_TASA";

                SqlParameter[] prm = new SqlParameter[12];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@tablc_iIdCodigoLitigante", SqlDbType.Int);
                prm[1].Value = piTablc_iIdCodigoLitigante;

                prm[2] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Text, 2000);
                prm[2].Value = psPeemc_iIdPersonaEmpresa;

                prm[3] = new SqlParameter("@localidad", SqlDbType.Text, 2000);
                prm[3].Value = psLocalidad;

                prm[4] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.Text, 20);
                prm[4].Value = psExpec_vNumeroExpediente;

                prm[5] = new SqlParameter("@monto", SqlDbType.Decimal);
                prm[5].Value = monto;

                prm[6] = new SqlParameter("@fecha_inicio_registro", SqlDbType.DateTime);
                prm[6].Value = fecha_inicio_registro;

                prm[7] = new SqlParameter("@fecha_fin_registro", SqlDbType.DateTime);
                prm[7].Value = fecha_fin_registro;

                prm[8] = new SqlParameter("@fecha_inicio_liquidacion", SqlDbType.DateTime);
                prm[8].Value = fecha_inicio_liquidacion;

                prm[9] = new SqlParameter("@fecha_fin_liquidacion", SqlDbType.DateTime);
                prm[9].Value = fecha_fin_liquidacion;

                prm[10] = new SqlParameter("@agrupado", SqlDbType.Text, 2000);
                prm[10].Value = agrupado;

                prm[11] = new SqlParameter("@ordenado", SqlDbType.Text, 2000);
                prm[11].Value = ordenado;

                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

        public DataTable Reporte_Provision_Tipo_Generada_Opcion_Detalle(int agtec_iIdAreaGestion_TipoExpediente, int? periodo_anio, int? periodo_mes, int? tablc_iIdCodigoMoneda, int? empresa, int iTipoProvision)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_PROVISION_TIPO_GENERADO_OPCION_DETALLE";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = agtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@periodo_anio", SqlDbType.Int);
                prm[1].Value = periodo_anio;

                prm[2] = new SqlParameter("@periodo_mes", SqlDbType.Int);
                prm[2].Value = periodo_mes;

                prm[3] = new SqlParameter("@tablc_iIdCodigoMoneda", SqlDbType.Int);
                prm[3].Value = tablc_iIdCodigoMoneda;

                prm[4] = new SqlParameter("@empresa", SqlDbType.Int);
                prm[4].Value = empresa;

                prm[5] = new SqlParameter("@iTipoProvision", SqlDbType.Int);
                prm[5].Value = iTipoProvision;
                
                DataSet ds;

                //Ejecutar Comando.
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                if (ds != null)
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

       public DataTable Reporte_Embargos
       (
       int piTablc_iIdCodigoTipoEmbargo,
       string psExpec_vNumeroExpediente,
       string psPeemc_vNombrePersonaEmpresa,
       int? piTablc_iIdCodigoCentroRecaudacion,
       string psPeemc_vDemandante,
       int? piTablc_iIdCodigoPersonaEmpresa,
       string psEatmc_vNumeroDocumento,
       int? piEntic_iIdEntidadDependencia,
       string psEatec_vJuzgado,
       int piAgtec_iIdAreaGestion_TipoExpediente,
       string psRegic_vIdRegion,
       string psUbigc_vIdProvincia,
       int? piTablc_iIdCodigoEstadoExpediente,
       int? piTablc_iIdCodigoTipoNota,
       DateTime? pdEatmc_dFechaMedidaCautelarInicio,
       DateTime? pdEatmc_dFechaMedidaCautelarFin,
       int? piPeemc_iIdPersonaEmpresa,
       string psEatmc_vDescripcion,
       int? piEntcc_iIdEntidadDependencia_CuentaCorriente,
       int? piAagtc_iIdAsesor_AreaGestion_TipoExpediente,
       string psUbigc_vIdDepartamento,
       string psUbigc_vIdDistrito,
       int? piTablc_iIdCodigoEstadoNota
       )
            {
                /* 
                 * Objetivo	:	
                 * Author	:	Comsa/CC
                 * Fecha	:	17/03/2009
                 */
                try
                {
                    string NombreProcedimiento = "SILSS_REPORTE_EMBARGOS";

                    SqlParameter[] prm = new SqlParameter[23];

                    prm[0] = new SqlParameter("@tablc_iIdCodigoTipoEmbargo", SqlDbType.Int);
                    prm[0].Value = piTablc_iIdCodigoTipoEmbargo;

                    prm[1] = new SqlParameter("@expec_vNumeroExpediente", SqlDbType.VarChar, 20);
                    prm[1].Value = psExpec_vNumeroExpediente;

                    prm[2] = new SqlParameter("@peemc_vNombrePersonaEmpresa", SqlDbType.VarChar, 100);
                    prm[2].Value = psPeemc_vNombrePersonaEmpresa;

                    prm[3] = new SqlParameter("@tablc_iIdCodigoCentroRecaudacion", SqlDbType.Int);
                    prm[3].Value = piTablc_iIdCodigoCentroRecaudacion;

                    prm[4] = new SqlParameter("@peemc_vDemandante", SqlDbType.VarChar, 100);
                    prm[4].Value = psPeemc_vDemandante;

                    prm[5] = new SqlParameter("@tablc_iIdCodigoPersonaEmpresa", SqlDbType.Int);
                    prm[5].Value = piTablc_iIdCodigoPersonaEmpresa;

                    prm[6] = new SqlParameter("@eatmc_vNumeroDocumento", SqlDbType.VarChar, 20);
                    prm[6].Value = psEatmc_vNumeroDocumento;

                    prm[7] = new SqlParameter("@entic_iIdEntidadDependencia", SqlDbType.Int);
                    prm[7].Value = piEntic_iIdEntidadDependencia;

                    prm[8] = new SqlParameter("@eatec_vJuzgado", SqlDbType.VarChar, 150);
                    prm[8].Value = psEatec_vJuzgado;

                    prm[9] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                    prm[9].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                    prm[10] = new SqlParameter("@regic_vIdRegion", SqlDbType.VarChar, 2);
                    prm[10].Value = psRegic_vIdRegion;

                    prm[11] = new SqlParameter("@ubigc_vIdProvincia", SqlDbType.VarChar, 6);
                    prm[11].Value = psUbigc_vIdProvincia;

                    prm[12] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                    prm[12].Value = piTablc_iIdCodigoEstadoExpediente;

                    prm[13] = new SqlParameter("@tablc_iIdCodigoTipoNota", SqlDbType.Int);
                    prm[13].Value = piTablc_iIdCodigoTipoNota;

                    prm[14] = new SqlParameter("@eatmc_dFechaMedidaCautelarInicio", SqlDbType.DateTime);
                    prm[14].Value = pdEatmc_dFechaMedidaCautelarInicio;

                    prm[15] = new SqlParameter("@eatmc_dFechaMedidaCautelarFin", SqlDbType.DateTime);
                    prm[15].Value = pdEatmc_dFechaMedidaCautelarFin;

                    prm[16] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                    prm[16].Value = piPeemc_iIdPersonaEmpresa;

                    prm[17] = new SqlParameter("@eatmc_vDescripcion", SqlDbType.VarChar, 250);
                    prm[17].Value = psEatmc_vDescripcion;

                    prm[18] = new SqlParameter("@entcc_iIdEntidadDependencia_CuentaCorriente", SqlDbType.Int);
                    prm[18].Value = piEntcc_iIdEntidadDependencia_CuentaCorriente;

                    prm[19] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int);
                    prm[19].Value = piAagtc_iIdAsesor_AreaGestion_TipoExpediente;

                    prm[20] = new SqlParameter("@ubigc_vIdDepartamento", SqlDbType.VarChar, 6);
                    prm[20].Value = psUbigc_vIdDepartamento;

                    prm[21] = new SqlParameter("@ubigc_vIdDistrito", SqlDbType.VarChar, 6);
                    prm[21].Value = psUbigc_vIdDistrito;

                    prm[22] = new SqlParameter("tablc_iIdCodigoEstadoNota", SqlDbType.Int);
                    prm[22].Value = piTablc_iIdCodigoEstadoNota;

                    DataSet ds;
                    ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                    if (ds != null)
                    {
                        DataTable dt = ds.Tables[0];
                        dt.TableName = "DtEmbargos";
                        return dt;
                    }

                    return null;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        public DataTable Reporte_Pretensiones_Laborales_Pagadas(int piAgtec_iIdAreaGestion_TipoExpediente, int? piAgtpc_iIdAreaGestion_TipoExpediente_Pretension, int? piEappc_iIndPrescripcion, string psExpec_vLocalidad, DateTime? pdAtarc_dFechaResolucionInicio, DateTime? pdAtarc_dFechaResolucionFin) 
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */

            try 
            {
                string NombreProcedimiento = "SILSS_REPORTE_PRETENSIONES_LABORALES_PAGADAS";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piAgtec_iIdAreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@agtpc_iIdAreaGestion_TipoExpediente_Pretension", SqlDbType.Int);
                prm[1].Value = piAgtpc_iIdAreaGestion_TipoExpediente_Pretension;

                prm[2] = new SqlParameter("@eappc_iIndPrescripcion", SqlDbType.Int);
                prm[2].Value = piEappc_iIndPrescripcion;

                prm[3] = new SqlParameter("@expec_vLocalidad", SqlDbType.VarChar, 8000);
                prm[3].Value = psExpec_vLocalidad;

                prm[4] = new SqlParameter("@atarc_dFechaResolucionInicio", SqlDbType.DateTime);
                prm[4].Value = pdAtarc_dFechaResolucionInicio;

                prm[5] = new SqlParameter("@atarc_dFechaResolucionFin", SqlDbType.DateTime);
                prm[5].Value = pdAtarc_dFechaResolucionFin;

                DataSet ds;
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    dt.TableName = "DtDetalle";
                    return dt;
                }

                return null;
            }
            catch (Exception ex) 
            {
                throw ex;
            }
        }

        #endregion "No transaccionales"
    }
}
