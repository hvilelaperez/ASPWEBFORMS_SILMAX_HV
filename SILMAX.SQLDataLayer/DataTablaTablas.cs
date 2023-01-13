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
    public sealed class DataTablaTablas : ServicedComponent
    {
        public DataTablaTablas()
        {
        }

        #region "NoTransaccionales"

        /// <summary>
        /// Obtiene una lista de todos los registros de la tabla tablas
        /// Autor   : Gustavo Cuentas 
        /// </summary>
        /// <param name="tablc_iIdTablaCodigo"></param>
        /// <param name="tablc_iCodigo"></param>
        /// <returns></returns>
        public DataTable ListarTablasTablasTotal(int tablc_iIdTablaCodigo, int? tablc_iCodigo)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_TABLA_TABLAS_TOTAL";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@tablc_iIdTablaCodigo", SqlDbType.Int, 4);
                prm[0].Value = tablc_iIdTablaCodigo;
                prm[1] = new SqlParameter("@tablc_iCodigo", SqlDbType.Int, 4);
                if (tablc_iCodigo != null)
                    prm[1].Value = tablc_iCodigo;


                DataSet ds;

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


        public DataTable ListarTablaTablas(int tablc_iIdTablaCodigo, int tablc_iCodigo, string tablc_vDescripcion)
        {          
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_TABLA_TABLAS";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@tablc_iIdTablaCodigo", SqlDbType.Int, 4);
                prm[0].Value = tablc_iIdTablaCodigo;
                prm[1] = new SqlParameter("@tablc_iCodigo", SqlDbType.Int,4);
                prm[1].Value = tablc_iCodigo;
                prm[2] = new SqlParameter("@tablc_vDescripcion", SqlDbType.VarChar,100);
                prm[2].Value = tablc_vDescripcion;

                DataSet ds;
               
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

        public TABLA_TABLASBE ListarTablaTablasDetalle(int tablc_iIdTablaCodigo, int tablc_iCodigo, string tablc_vDescripcion)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_TABLA_TABLAS";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@tablc_iIdTablaCodigo", SqlDbType.Int, 4);
                prm[0].Value = tablc_iIdTablaCodigo;
                prm[1] = new SqlParameter("@tablc_iCodigo", SqlDbType.Int, 4);
                prm[1].Value = tablc_iCodigo;
                prm[2] = new SqlParameter("@tablc_vDescripcion", SqlDbType.VarChar, 100);
                prm[2].Value = tablc_vDescripcion;
                
                TABLA_TABLASBE oTABLA_TABLASBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oTABLA_TABLASBE = new TABLA_TABLASBE();

                    oTABLA_TABLASBE.Tablc_iIdTablaCodigo = Convert.ToInt32(dr[Enumeradores.colTabla_Tablas.tablc_iIdTablaCodigo.ToString()]);
                    oTABLA_TABLASBE.Tablc_iCodigo = Convert.ToInt32(dr[Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString()]);
                    oTABLA_TABLASBE.Tablc_vDescripcion= Types.ConvertNullString(dr[Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()]);
                    oTABLA_TABLASBE.Tablc_vDescripcion_Detalle = Convert.ToString(dr[Enumeradores.colTabla_Tablas.tablc_vDescripcion_Detalle.ToString()]);
                    oTABLA_TABLASBE.Tablc_vAbreviatura1 = Convert.ToString(dr[Enumeradores.colTabla_Tablas.tablc_vAbreviatura1.ToString()]);
                    oTABLA_TABLASBE.Tablc_vAbreviatura2 = Convert.ToString(dr[Enumeradores.colTabla_Tablas.tablc_vAbreviatura2.ToString()]);
                    oTABLA_TABLASBE.Tablc_nValor1 = Types.ConvertNullDecimal(dr[Enumeradores.colTabla_Tablas.tablc_nValor1.ToString()]);
                    oTABLA_TABLASBE.Tablc_nValor2= Types.ConvertNullDecimal(dr[Enumeradores.colTabla_Tablas.tablc_nValor2.ToString()]);
                    oTABLA_TABLASBE.Tablc_iOrden= Types.ConvertNullInt32(dr[Enumeradores.colTabla_Tablas.tablc_nValor1.ToString()]);
                    oTABLA_TABLASBE.Tablc_iEstado= Convert.ToInt32(dr[Enumeradores.colTabla_Tablas.tablc_iEstado.ToString()]);
                    oTABLA_TABLASBE.Tablc_iEditable= Convert.ToInt32(dr[Enumeradores.colTabla_Tablas.tablc_iEditable.ToString()]);
                    
                    return oTABLA_TABLASBE;
                }
                return oTABLA_TABLASBE;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ListarTablaTablasCabecera()
        {          
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_TABLA_TABLAS_CABECERA";
                DataSet ds;                
                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento);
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

        #region "Transaccionales"

        public int Insertar(TABLA_TABLASBE oTABLA_TABLASBE)
        {           
            try
            {
                string NombreProcedimiento = "SILSI_TABLA_TABLAS";
                SqlParameter[] prm = new SqlParameter[11];
                prm[0] = new SqlParameter("@Tablc_iIdTablaCodigo", SqlDbType.Int, 4);
                prm[0].Value = oTABLA_TABLASBE.Tablc_iIdTablaCodigo;
                prm[1] = new SqlParameter("@Tablc_vDescripcion", SqlDbType.VarChar, 100);
                prm[1].Value = oTABLA_TABLASBE.Tablc_vDescripcion;
                prm[2] = new SqlParameter("@Tablc_vDescripcion_Detalle", SqlDbType.VarChar, 500);
                prm[2].Value = oTABLA_TABLASBE.Tablc_vDescripcion_Detalle;
                prm[3] = new SqlParameter("@Tablc_vAbreviatura1", SqlDbType.VarChar, 10);
                prm[3].Value = oTABLA_TABLASBE.Tablc_vAbreviatura1;
                prm[4] = new SqlParameter("@Tablc_vAbreviatura2", SqlDbType.VarChar, 10);
                prm[4].Value = oTABLA_TABLASBE.Tablc_vAbreviatura2;
                prm[5] = new SqlParameter("@Tablc_nValor1", SqlDbType.Decimal);
                prm[5].Value = oTABLA_TABLASBE.Tablc_nValor1;
                prm[6] = new SqlParameter("@Tablc_nValor2", SqlDbType.Decimal);
                prm[6].Value = oTABLA_TABLASBE.Tablc_nValor2;
                prm[7] = new SqlParameter("@Tablc_iOrden", SqlDbType.Int,4);
                prm[7].Value = oTABLA_TABLASBE.Tablc_iOrden;
                prm[8] = new SqlParameter("@Tablc_iEstado", SqlDbType.Int,4);
                prm[8].Value = oTABLA_TABLASBE.Tablc_iEstado;
                prm[9] = new SqlParameter("@Tablc_iEditable", SqlDbType.Int,4);
                prm[9].Value = oTABLA_TABLASBE.Tablc_iEditable;
                prm[10] = new SqlParameter("@Tablc_iIdUsuarioRegistra", SqlDbType.Int,4);
                prm[10].Value = oTABLA_TABLASBE.Tablc_iIdUsuarioRegistra;

                //Ejecutar Comando.
                //int retorno = 0;
                //retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                //return retorno;

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                return 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Modificar(TABLA_TABLASBE oTABLA_TABLASBE)
        {
            try
            {
                string NombreProcedimiento = "SILSU_TABLA_TABLAS";
                SqlParameter[] prm = new SqlParameter[12];
                prm[0] = new SqlParameter("@Tablc_iIdTablaCodigo", SqlDbType.Int, 4);
                prm[0].Value = oTABLA_TABLASBE.Tablc_iIdTablaCodigo;
                prm[1] = new SqlParameter("@Tablc_iCodigo", SqlDbType.Int, 4);
                prm[1].Value = oTABLA_TABLASBE.Tablc_iCodigo;
                prm[2] = new SqlParameter("@Tablc_vDescripcion", SqlDbType.VarChar, 100);
                prm[2].Value = oTABLA_TABLASBE.Tablc_vDescripcion;
                prm[3] = new SqlParameter("@Tablc_vDescripcion_Detalle", SqlDbType.VarChar, 500);
                prm[3].Value = oTABLA_TABLASBE.Tablc_vDescripcion_Detalle;
                prm[4] = new SqlParameter("@Tablc_vAbreviatura1", SqlDbType.VarChar, 10);
                prm[4].Value = oTABLA_TABLASBE.Tablc_vAbreviatura1;
                prm[5] = new SqlParameter("@Tablc_vAbreviatura2", SqlDbType.VarChar, 10);
                prm[5].Value = oTABLA_TABLASBE.Tablc_vAbreviatura2;
                prm[6] = new SqlParameter("@Tablc_nValor1", SqlDbType.Decimal);
                prm[6].Value = oTABLA_TABLASBE.Tablc_nValor1;
                prm[7] = new SqlParameter("@Tablc_nValor2", SqlDbType.Decimal);
                prm[7].Value = oTABLA_TABLASBE.Tablc_nValor2;
                prm[8] = new SqlParameter("@Tablc_iOrden", SqlDbType.Int, 4);
                prm[8].Value = oTABLA_TABLASBE.Tablc_iOrden;
                prm[9] = new SqlParameter("@Tablc_iEstado", SqlDbType.Int, 4);
                prm[9].Value = oTABLA_TABLASBE.Tablc_iEstado;
                prm[10] = new SqlParameter("@Tablc_iEditable", SqlDbType.Int, 4);
                prm[10].Value = oTABLA_TABLASBE.Tablc_iEditable;
                prm[11] = new SqlParameter("@Tablc_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[11].Value = oTABLA_TABLASBE.Tablc_iIdUsuarioModifica;
                //Ejecutar Comando.
                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                return 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Eliminar(int tablc_iIdTablaCodigo,int tablc_iCodigo, int tablc_iIdUsuarioElimina)
        {
            try
            {
                string NombreProcedimiento = "SILSE_TABLA_TABLAS";
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@tablc_iIdTablaCodigo", SqlDbType.Int, 4);
                prm[0].Value = tablc_iIdTablaCodigo;
                prm[1] = new SqlParameter("@tablc_iCodigo", SqlDbType.Int, 4);
                prm[1].Value = tablc_iCodigo;
                prm[2] = new SqlParameter("@tablc_iIdUsuarioElimina", SqlDbType.Int, 4);
                prm[2].Value = tablc_iIdUsuarioElimina;
                //Ejecutar Comando.
                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);
                return 1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
     
        #endregion "Transaccionales"
    }
}
