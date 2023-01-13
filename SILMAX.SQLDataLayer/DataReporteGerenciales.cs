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

    public sealed class DataReporteGerenciales : ServicedComponent
    {
        public DataReporteGerenciales()
        {
        }

        #region "No transaccionales"

        public DataTable Reporte_Procesos_Anio(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCurso, int mes_inicio, int mes_fin)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                //string NombreProcedimiento = "SILS_REPORTE_GERENCIAL_PROCESOS_ANIO_AREAGESTION";
                string NombreProcedimiento = "SILS_REPORTE_GERENCIAL_PROCESOS_POR_ANIO";

                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;

                prm[2] = new SqlParameter("@AnioCurso", SqlDbType.Int);
                prm[2].Value = AnioCurso;

                prm[3] = new SqlParameter("@mes_inicio", SqlDbType.Int);
                prm[3].Value = mes_inicio;

                prm[4] = new SqlParameter("@mes_fin", SqlDbType.Int);
                prm[4].Value = mes_fin;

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

        public DataTable Reporte_Procesos_Anio_AreaGestion(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCurso, int mes_inicio, int mes_fin)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILS_REPORTE_GERENCIAL_PROCESOS_ANIO_AREAGESTION";

                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;

                prm[2] = new SqlParameter("@AnioCurso", SqlDbType.Int);
                prm[2].Value = AnioCurso;

                prm[3] = new SqlParameter("@mes_inicio", SqlDbType.Int);
                prm[3].Value = mes_inicio;

                prm[4] = new SqlParameter("@mes_fin", SqlDbType.Int);
                prm[4].Value = mes_fin;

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

        public DataTable Reporte_Procesos_Area_Anio(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCursoInicio, int AnioCursoFin, int Empresa)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILS_REPORTE_GERENCIAL_PROCESOS_POR_ANIO_AREASGESTION";

                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;

                prm[2] = new SqlParameter("@AnioCursoInicio", SqlDbType.Int);
                prm[2].Value = AnioCursoInicio;

                prm[3] = new SqlParameter("@AnioCursoFin", SqlDbType.Int);
                prm[3].Value = AnioCursoFin;

                prm[4] = new SqlParameter("@Empresa", SqlDbType.Int);
                prm[4].Value = Empresa;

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

        public DataTable Reporte_Procesos_Asesor_Area(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCursoInicio, int AnioCursoFin)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILS_REPORTE_GERENCIAL_PROCESOS_DISTRIBUIDO_ASESOR_AREA";

                SqlParameter[] prm = new SqlParameter[4];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;

                prm[2] = new SqlParameter("@AnioCursoInicio", SqlDbType.Int);
                prm[2].Value = AnioCursoInicio;

                prm[3] = new SqlParameter("@AnioCursoFin", SqlDbType.Int);
                prm[3].Value = AnioCursoFin;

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

        public DataTable Reporte_Procesos_Asesor_Area_Ubicacion(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCurso, int MesCurso, int Asesor)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILS_REPORTE_GERENCIAL_PROCESOS_DISTRIBUIDO_ASESOR_AREA_UBICACION";

                SqlParameter[] prm = new SqlParameter[5];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;

                prm[2] = new SqlParameter("@AnioCurso", SqlDbType.Int);
                prm[2].Value = AnioCurso;

                prm[3] = new SqlParameter("@MesCurso", SqlDbType.Int);
                prm[3].Value = MesCurso;

                prm[4] = new SqlParameter("@Asesor", SqlDbType.Int);
                prm[4].Value = Asesor;                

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

        public DataTable Reporte_Distribuido_Historica_Procesos_Vigentes_Asesor_Externo(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCursoInicio, int AnioCursoFin, int AnioCursoInicio_Ingreso, int AnioCursoFin_Ingreso, string Localidad, string Asunto, int TipoLitigante, string TextoAsunto, string TextoLocalidad)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_GERENCIAL_DISTRIBUCION_HISTORICA_PROCESOS_VIGENTES_ASESOR_EXTERNO";

                SqlParameter[] prm = new SqlParameter[11];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;

                prm[2] = new SqlParameter("@AnioCursoInicio", SqlDbType.Int);
                prm[2].Value = AnioCursoInicio;

                prm[3] = new SqlParameter("@AnioCursoFin", SqlDbType.Int);
                prm[3].Value = AnioCursoFin;

                prm[4] = new SqlParameter("@AnioCursoInicio_Ingreso", SqlDbType.Int);
                prm[4].Value = AnioCursoInicio_Ingreso;

                prm[5] = new SqlParameter("@AnioCursoFin_Ingreso", SqlDbType.Int);
                prm[5].Value = AnioCursoFin_Ingreso;

                prm[6] = new SqlParameter("@Localidad", SqlDbType.VarChar,1000);
                prm[6].Value = Localidad;

                prm[7] = new SqlParameter("@Asunto", SqlDbType.VarChar, 1000);
                prm[7].Value = Asunto;

                prm[8] = new SqlParameter("@TipoLitigante", SqlDbType.Int);
                prm[8].Value = TipoLitigante;                               

                prm[9] = new SqlParameter("@TextoAsunto", SqlDbType.VarChar,5000);
                prm[9].Value = TextoAsunto;

                prm[10] = new SqlParameter("@TextoLocalidad", SqlDbType.VarChar, 5000);
                prm[10].Value = TextoLocalidad;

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

        public DataTable Reporte_Procesos_Empresa_Area_Estado(int TipoLitigante, int AnioCurso_Inicio, int AnioCurso_Fin, int Mes_inicio, int Mes_fin, int peemc_iIdPersonaEmpresa, int tablc_iIdCodigoEstadoExpediente, int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILSS_REPORTE_GERENCIAL_PROCESOS_EMPRESA_AREA_ESTADO";

                SqlParameter[] prm = new SqlParameter[9];

                prm[0] = new SqlParameter("@TipoLitigante", SqlDbType.Int);
                prm[0].Value = TipoLitigante;

                prm[1] = new SqlParameter("@AnioCurso_Inicio", SqlDbType.Int);
                prm[1].Value = AnioCurso_Inicio;

                prm[2] = new SqlParameter("@AnioCurso_Fin", SqlDbType.Int);
                prm[2].Value = AnioCurso_Fin;

                prm[3] = new SqlParameter("@Mes_inicio", SqlDbType.Int);
                prm[3].Value = Mes_inicio;

                prm[4] = new SqlParameter("@Mes_fin", SqlDbType.Int);
                prm[4].Value = Mes_fin;

                prm[5] = new SqlParameter("@peemc_iIdPersonaEmpresa", SqlDbType.Int);
                prm[5].Value = peemc_iIdPersonaEmpresa;

                prm[6] = new SqlParameter("@tablc_iIdCodigoEstadoExpediente", SqlDbType.Int);
                prm[6].Value = tablc_iIdCodigoEstadoExpediente;

                prm[7] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[7].Value = tablc_iIdCodigoAreaGestion;

                prm[8] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[8].Value = tablc_iIdCodigoTipoExpediente;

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

        public DataTable Reporte_Procesos_Resumen_Comparativo(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioComparacion1, int AnioComparacion2, int AnioComparacionMesInicio, int AnioComparacionMesFin)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILS_REPORTE_GERENCIAL_PROCESOS_RESUMEN_COMPARATIVO";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;

                prm[2] = new SqlParameter("@AnioComparacion1", SqlDbType.Int);
                prm[2].Value = AnioComparacion1;

                prm[3] = new SqlParameter("@AnioComparacion2", SqlDbType.Int);
                prm[3].Value = AnioComparacion2;

                prm[4] = new SqlParameter("@AnioComparacionMesInicio", SqlDbType.Int);
                prm[4].Value = AnioComparacionMesInicio;

                prm[5] = new SqlParameter("@AnioComparacionMesFin", SqlDbType.Int);
                prm[5].Value = AnioComparacionMesFin;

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

        public DataTable Reporte_Carga_Procesal_Asesor(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCursoInicio, string Asunto, string TextoAsunto, string Asesor)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILS_REPORTE_GERENCIAL_CARGA_PROCESAL_ASESOR";

                SqlParameter[] prm = new SqlParameter[6];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;

                prm[2] = new SqlParameter("@AnioCursoInicio", SqlDbType.Int);
                prm[2].Value = AnioCursoInicio;

                prm[3] = new SqlParameter("@Asunto", SqlDbType.VarChar,2000);
                prm[3].Value = Asunto;

                prm[4] = new SqlParameter("@TextoAsunto", SqlDbType.VarChar,5000);
                prm[4].Value = TextoAsunto;

                prm[5] = new SqlParameter("@Asesor", SqlDbType.VarChar,2000);
                prm[5].Value = Asesor;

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

        public DataTable Reporte_Cantidad_Procesos_Trimestre_AreasGestion(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCurso)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILS_REPORTE_GERENCIAL_PROCESOS_INGRESADOS_TRIMESTRE_AREAGESTION";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;

                prm[2] = new SqlParameter("@AnioCurso", SqlDbType.Int);
                prm[2].Value = AnioCurso;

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

        public DataTable Reporte_Cantidad_Procesos_Trimestre_AreasGestion_Grafica(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCurso)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILS_REPORTE_GERENCIAL_PROCESOS_INGRESADOS_TRIMESTRE_AREAGESTION_GRAFICA";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;

                prm[2] = new SqlParameter("@AnioCurso", SqlDbType.Int);
                prm[2].Value = AnioCurso;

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

        public DataTable Reporte_Cantidad_Procesos_Asignados_Asesores_GastoAsociado(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCursoInicio, int mes_inicio, int mes_fin, string Asunto, string TextoAsunto, string Asesor, string TextoAsesor)
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2009
             */
            try
            {
                string NombreProcedimiento = "SILS_REPORTE_GERENCIAL_PROCESOS_ASIGNADOS_ASESORES_AREASGESTION_GASTOASOCIADA";

                SqlParameter[] prm = new SqlParameter[9];

                prm[0] = new SqlParameter("@tablc_iIdCodigoAreaGestion", SqlDbType.Int);
                prm[0].Value = tablc_iIdCodigoAreaGestion;

                prm[1] = new SqlParameter("@tablc_iIdCodigoTipoExpediente", SqlDbType.Int);
                prm[1].Value = tablc_iIdCodigoTipoExpediente;

                prm[2] = new SqlParameter("@AnioCursoInicio", SqlDbType.Int);
                prm[2].Value = AnioCursoInicio;

                prm[3] = new SqlParameter("@mes_inicio", SqlDbType.Int);
                prm[3].Value = mes_inicio;

                prm[4] = new SqlParameter("@mes_fin", SqlDbType.Int);
                prm[4].Value = mes_fin;

                prm[5] = new SqlParameter("@Asunto", SqlDbType.VarChar, 2000);
                prm[5].Value = Asunto;

                prm[6] = new SqlParameter("@TextoAsunto", SqlDbType.VarChar, 5000);
                prm[6].Value = TextoAsunto;

                prm[7] = new SqlParameter("@Asesor", SqlDbType.VarChar, 2000);
                prm[7].Value = Asesor;

                prm[8] = new SqlParameter("@TextoAsesor", SqlDbType.VarChar, 5000);
                prm[8].Value = TextoAsesor;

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


        #endregion "No transaccionales"

    }
}
