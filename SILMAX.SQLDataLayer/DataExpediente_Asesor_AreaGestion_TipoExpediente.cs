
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

    public sealed class DataExpediente_Asesor_AreaGestion_TipoExpediente : ServicedComponent
    {
        public DataExpediente_Asesor_AreaGestion_TipoExpediente()
        { 
        }

#region "No Transaccionales"

        public Expediente_Asesor_AreaGestion_TipoExpedienteBE Detalle(int iIdExpediente_Asesor_AreaGestion_TipoExpediente, int iIdAsesor_AreaGestion_TipoExpediente, int iIdExpediente)
        {          
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE";                

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = iIdAsesor_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[2].Value = iIdExpediente;

                Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE = new Expediente_Asesor_AreaGestion_TipoExpedienteBE();

                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Expec_iIdExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.expec_iIdExpediente.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.aagtc_iIdAsesor_AreaGestion_TipoExpediente.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_vNombreAbogado = Convert.ToString(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_vNombreAbogado.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoAsesor = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoTipoAsesor.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoAsesor = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoTipoAsesor.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoExpedienteAsesor = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoExpedienteAsesor.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoExpedienteAsesor = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoExpedienteAsesor.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_dFechaEncargoAsesor = Convert.ToDateTime(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_dFechaEncargoAsesor.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdTablaCodigoEstadoRegistro.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.tablc_iIdCodigoEstadoRegistro.ToString()]);
                    oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdUsuarioRegistra = Convert.ToInt32(dr[Enumeradores.colExpediente_Asesor_AreaGestion_TipoExpediente.eaatc_iIdUsuarioRegistra.ToString()]);

                    return oExpediente_Asesor_AreaGestion_TipoExpedienteBE;

                }
                dr.Close();
                return oExpediente_Asesor_AreaGestion_TipoExpedienteBE;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable Listar(int iIdExpediente_Asesor_AreaGestion_TipoExpediente,int iIdAsesor_AreaGestion_TipoExpediente,int iIdExpediente)
        {           
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_DATOSCOMUNES";

                SqlParameter[] prm = new SqlParameter[3];

                prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[0].Value = iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int,4);
                prm[1].Value = iIdAsesor_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int,4);
                prm[2].Value = iIdExpediente;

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

        public DataTable ListarAsesores(int iIdExpediente_Asesor_AreaGestion_TipoExpediente, int iIdAsesor_AreaGestion_TipoExpediente, int iIdExpediente)
        {
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE";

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

#endregion

#region "Transaccionales"

        public int InsertarDatosComunes(Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE, Transaccion oTransaction)
        {
            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE_DATOSCOMUNES";
                SqlParameter[] prm = new SqlParameter[14];

                prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Expec_iIdExpediente;

                prm[2] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[3] = new SqlParameter("@eaatc_vNombreAbogado", SqlDbType.VarChar, 100);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_vNombreAbogado;

                prm[4] = new SqlParameter("@tablc_iIdTablaCodigoTipoAsesor", SqlDbType.Int, 4);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoAsesor;

                prm[5] = new SqlParameter("@tablc_iIdCodigoTipoAsesor", SqlDbType.Int, 4);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoAsesor;

                prm[6] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpedienteAsesor", SqlDbType.Int, 4);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoExpedienteAsesor;

                prm[7] = new SqlParameter("@tablc_iIdCodigoEstadoExpedienteAsesor", SqlDbType.Int, 4);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoExpedienteAsesor;

                prm[8] = new SqlParameter("@eaatc_dFechaEncargoAsesor", SqlDbType.DateTime, 16);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_dFechaEncargoAsesor;

                prm[9] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;

                prm[10] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoRegistro;

                prm[11] = new SqlParameter("@eaatc_iIdUsuarioRegistra", SqlDbType.Int, 4);
                prm[11].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdUsuarioRegistra;

                prm[12] = new SqlParameter("@tablc_iIdTablaCodigoTipoPagoAsesor", SqlDbType.Int, 4);
                prm[12].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoPagoAsesor;

                prm[13] = new SqlParameter("@tablc_iIdCodigoTipoPagoAsesor", SqlDbType.Int, 4);
                prm[13].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoPagoAsesor;


                //Ejecutar Comando.
                int retorno = 0;
                if (oTransaction == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaction.Transaction, NombreProcedimiento, prm));
                }
                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE, Transaccion oTransaction)
        {
            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE";
                SqlParameter[] prm = new SqlParameter[13];
                //prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                //prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Expec_iIdExpediente;

                prm[1] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@eaatc_vNombreAbogado", SqlDbType.VarChar, 100);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_vNombreAbogado;

                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoTipoAsesor", SqlDbType.Int, 4);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoAsesor;

                prm[4] = new SqlParameter("@tablc_iIdCodigoTipoAsesor", SqlDbType.Int, 4);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoAsesor;

                prm[5] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpedienteAsesor", SqlDbType.Int, 4);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoExpedienteAsesor;

                prm[6] = new SqlParameter("@tablc_iIdCodigoEstadoExpedienteAsesor", SqlDbType.Int, 4);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoExpedienteAsesor;

                prm[7] = new SqlParameter("@eaatc_dFechaEncargoAsesor", SqlDbType.DateTime, 16);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_dFechaEncargoAsesor;

                prm[8] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoRegistro;

                prm[10] = new SqlParameter("@eaatc_iIdUsuarioRegistra", SqlDbType.Int, 4);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdUsuarioRegistra;

                prm[11] = new SqlParameter("@tablc_iIdTablaCodigoTipoPagoAsesor", SqlDbType.Int, 4);
                prm[11].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoPagoAsesor;

                prm[12] = new SqlParameter("@tablc_iIdCodigoTipoPagoAsesor", SqlDbType.Int, 4);
                prm[12].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoPagoAsesor;


                //Ejecutar Comando.
                int retorno = 0;
                if (oTransaction == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaction.Transaction, NombreProcedimiento, prm));
                }
                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Insertar(Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE)

        {            
            try
            {
                string NombreProcedimiento = "SILSI_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE";
                SqlParameter[] prm = new SqlParameter[13]; 
      
                //prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                //prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Expec_iIdExpediente;

                prm[1] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[2] = new SqlParameter("@eaatc_vNombreAbogado", SqlDbType.VarChar, 100);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_vNombreAbogado;

                prm[3] = new SqlParameter("@tablc_iIdTablaCodigoTipoAsesor", SqlDbType.Int, 4);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoAsesor;

                prm[4] = new SqlParameter("@tablc_iIdCodigoTipoAsesor", SqlDbType.Int, 4);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoAsesor;

                prm[5] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpedienteAsesor", SqlDbType.Int, 4);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoExpedienteAsesor;

                prm[6] = new SqlParameter("@tablc_iIdCodigoEstadoExpedienteAsesor", SqlDbType.Int, 4);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoExpedienteAsesor;

                prm[7] = new SqlParameter("@eaatc_dFechaEncargoAsesor", SqlDbType.DateTime, 16);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_dFechaEncargoAsesor;

                prm[8] = new SqlParameter("@tablc_iIdTablaCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoRegistro;

                prm[9] = new SqlParameter("@tablc_iIdCodigoEstadoRegistro", SqlDbType.Int, 4);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoRegistro;

                prm[10] = new SqlParameter("@eaatc_iIdUsuarioRegistra", SqlDbType.Int, 4);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdUsuarioRegistra;

                prm[11] = new SqlParameter("@tablc_iIdTablaCodigoTipoPagoAsesor", SqlDbType.Int, 4);
                prm[11].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoPagoAsesor;

                prm[12] = new SqlParameter("@tablc_iIdCodigoTipoPagoAsesor", SqlDbType.Int, 4);
                prm[12].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoPagoAsesor;

                //Ejecutar Comando.
                int retorno = 0;
                retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE, Transaccion oTransaction)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[12];

                prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Expec_iIdExpediente;

                prm[2] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[3] = new SqlParameter("@eaatc_vNombreAbogado", SqlDbType.VarChar, 100);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_vNombreAbogado;

                prm[4] = new SqlParameter("@tablc_iIdTablaCodigoTipoAsesor", SqlDbType.Int, 4);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoAsesor;

                prm[5] = new SqlParameter("@tablc_iIdCodigoTipoAsesor", SqlDbType.Int, 4);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoAsesor;

                prm[6] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpedienteAsesor", SqlDbType.Int, 4);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoExpedienteAsesor;

                prm[7] = new SqlParameter("@tablc_iIdCodigoEstadoExpedienteAsesor", SqlDbType.Int, 4);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoExpedienteAsesor;

                prm[8] = new SqlParameter("@eaatc_dFechaEncargoAsesor", SqlDbType.DateTime, 16);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_dFechaEncargoAsesor;

                prm[9] = new SqlParameter("@eaatc_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdUsuarioModifica;

                prm[10] = new SqlParameter("@tablc_iIdTablaCodigoTipoPagoAsesor", SqlDbType.Int, 4);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoPagoAsesor;

                prm[11] = new SqlParameter("@tablc_iIdCodigoTipoPagoAsesor", SqlDbType.Int, 4);
                prm[11].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoPagoAsesor;


                //Ejecutar Comando.
                int retorno = 0;
                if (oTransaction == null)
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm));
                }
                else
                {
                    retorno = Convert.ToInt32(SqlHelper.ExecuteScalar(oTransaction.Transaction, NombreProcedimiento, prm));
                }
                return retorno;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Modificar(Expediente_Asesor_AreaGestion_TipoExpedienteBE oExpediente_Asesor_AreaGestion_TipoExpedienteBE)
        {
            try
            {
                string NombreProcedimiento = "SILSU_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[12];

                prm[0] = new SqlParameter("@eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[0].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[1].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Expec_iIdExpediente;

                prm[2] = new SqlParameter("@aagtc_iIdAsesor_AreaGestion_TipoExpediente", SqlDbType.Int, 4);
                prm[2].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Aagtc_iIdAsesor_AreaGestion_TipoExpediente;

                prm[3] = new SqlParameter("@eaatc_vNombreAbogado", SqlDbType.VarChar, 100);
                prm[3].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_vNombreAbogado;

                prm[4] = new SqlParameter("@tablc_iIdTablaCodigoTipoAsesor", SqlDbType.Int, 4);
                prm[4].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoAsesor;

                prm[5] = new SqlParameter("@tablc_iIdCodigoTipoAsesor", SqlDbType.Int, 4);
                prm[5].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoAsesor;

                prm[6] = new SqlParameter("@tablc_iIdTablaCodigoEstadoExpedienteAsesor", SqlDbType.Int, 4);
                prm[6].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoEstadoExpedienteAsesor;

                prm[7] = new SqlParameter("@tablc_iIdCodigoEstadoExpedienteAsesor", SqlDbType.Int, 4);
                prm[7].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoEstadoExpedienteAsesor;

                prm[8] = new SqlParameter("@eaatc_dFechaEncargoAsesor", SqlDbType.DateTime, 16);
                prm[8].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_dFechaEncargoAsesor;

                prm[9] = new SqlParameter("@eaatc_iIdUsuarioModifica", SqlDbType.Int, 4);
                prm[9].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Eaatc_iIdUsuarioModifica;

                prm[10] = new SqlParameter("@tablc_iIdTablaCodigoTipoPagoAsesor", SqlDbType.Int, 4);
                prm[10].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdTablaCodigoTipoPagoAsesor;

                prm[11] = new SqlParameter("@tablc_iIdCodigoTipoPagoAsesor", SqlDbType.Int, 4);
                prm[11].Value = oExpediente_Asesor_AreaGestion_TipoExpedienteBE.Tablc_iIdCodigoTipoPagoAsesor;

                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Eliminar(int IdExpediente, int IdUsuarioElimina)
        {
            try
            {
                string NombreProcedimiento = "SILSD_EXPEDIENTE_ASESOR_AREAGESTION_TIPOEXPEDIENTE";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@expec_iIdExpediente", SqlDbType.Int, 4);
                prm[0].Value = IdExpediente;

                prm[1] = new SqlParameter("@eaatc_iIdUsuarioElimina", SqlDbType.Int, 4);
                prm[1].Value = IdUsuarioElimina;
 
                //Ejecutar Comando.

                SqlHelper.ExecuteNonQuery(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                return 1;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
        
       
#endregion

    }
}
