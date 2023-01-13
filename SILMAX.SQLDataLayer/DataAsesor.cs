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
    public sealed class DataAsesor : ServicedComponent
    {
        public DataAsesor()
        {
        }

        #region "NoTransaccionales"

        public DataTable Listar()
        {
            /* 
             * Objetivo	:	
             * Author	:	Comsa/CC
             * Fecha	:	17/07/2008
             */
            try
            {
                string NombreProcedimiento = "SILSS_LISTA_ASESOR";

                DataSet ds;

                //Ejecutar Comando.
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

        public AsesorBE Detalle(int piIdAsesor)
        {
            /* 
             * Objetivo	:	Permite obtener un registro Asesor.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_DETALLE_ASESOR";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@asesc_iIdAsesor", SqlDbType.Int);
                prm[0].Value = piIdAsesor;

                AsesorBE oAsesor = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento, prm);

                while (dr.Read())
                {
                    oAsesor = new AsesorBE();
                    oAsesor.Asesc_iIdAsesor        = Convert.ToInt32(dr[Enumeradores.colAsesor.asesc_iIdAsesor.ToString()]);
                    oAsesor.Asesc_vNombreAsesor    = Convert.ToString(dr[Enumeradores.colAsesor.asesc_vNombreAsesor.ToString()]);
                    oAsesor.Asesc_vDireccionAsesor = Convert.ToString(dr[Enumeradores.colAsesor.asesc_vDireccionAsesor.ToString()]);
                    oAsesor.Asesc_vTelefonoAsesor  = Convert.ToString(dr[Enumeradores.colAsesor.asesc_vTelefonoAsesor.ToString()]);
                    oAsesor.Asesc_vRucAsesor       = Convert.ToString(dr[Enumeradores.colAsesor.asesc_vRucAsesor.ToString()]);
                    oAsesor.Regic_vIdRegion        = Convert.ToString(dr[Enumeradores.colAsesor.regic_vIdRegion.ToString()]);
                    oAsesor.Ubigc_vIdDepartamento  = Convert.ToString(dr[Enumeradores.colAsesor.ubigc_vIdDepartamento.ToString()]);
                    oAsesor.Ubigc_vIdProvincia     = Convert.ToString(dr[Enumeradores.colAsesor.ubigc_vIdProvincia.ToString()]);
                    oAsesor.Ubigc_vIdDistrito      = Convert.ToString(dr[Enumeradores.colAsesor.ubigc_vIdDistrito.ToString()]);
                    oAsesor.Tablc_iIdTablaCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colAsesor.tablc_iIdTablaCodigoEstadoRegistro.ToString()]);
                    oAsesor.Tablc_iIdCodigoEstadoRegistro = Convert.ToInt32(dr[Enumeradores.colAsesor.tablc_iIdCodigoEstadoRegistro.ToString()]);
                    oAsesor.Asesc_iIdUsuarioRegistra = Convert.ToInt32(dr[Enumeradores.colAsesor.asesc_iIdUsuarioRegistra.ToString()]);
                    oAsesor.Asesc_iIdUsuarioModifica = Convert.ToInt32(dr[Enumeradores.colAsesor.asesc_iIdUsuarioModifica.ToString()]);
                    oAsesor.Asesc_iIdUsuarioElimina  = Convert.ToInt32(dr[Enumeradores.colAsesor.asesc_iIdUsuarioElimina.ToString()]);
                    
                    return oAsesor;

                }

                dr.Close();

                return oAsesor;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        /// <summary>
        /// Autor           : Gustavo Cuentas
        /// FEcha de Creacion   : 26/03/2009
        /// </summary>
        /// <param name="agtec_iIdareaGestion_TipoExpediente"></param>
        /// <param name="ubigc_vIdDistrito"></param>
        /// <returns></returns>
        public DataTable ListarAsesorPorTipoExpediente(int agtec_iIdareaGestion_TipoExpediente, string ubigc_vIdDistrito)
        {
            try
            {
                string strProcedimiento = "SILSS_ListarAsesorPorTipoExpediente";

                SqlParameter[] prm = new SqlParameter[2];

                prm[0] = new SqlParameter("@agtec_iIdareaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = agtec_iIdareaGestion_TipoExpediente;

                prm[1] = new SqlParameter("@ubigc_vIdDistrito", SqlDbType.VarChar, 6);
                if (ubigc_vIdDistrito != null)
                    prm[1].Value = ubigc_vIdDistrito;

                DataSet dts;

                //Ejecutar Comando.
                dts = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), strProcedimiento, prm);
                if ((dts != null) && (dts.Tables.Count > 0) && (dts.Tables[0].Rows.Count > 0))
                {
                    DataTable dt = dts.Tables[0];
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

        #endregion "Transaccionales" 
    }
}
