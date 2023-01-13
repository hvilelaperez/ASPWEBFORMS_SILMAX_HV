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

    public class DataEntidadDependencia_CuentaCorriente : ServicedComponent
    {
        public DataEntidadDependencia_CuentaCorriente() 
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int pintentic_iIdEntidadDependencia) 
        {
            try 
            {
                string NombreProcedimiento = "SILSS_LISTA_ENTIDAD_DEPENDENCIA_CUENTA_CORRIENTE";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@entic_iIdEntidadDependencia", SqlDbType.Int);
                prm[0].Value = pintentic_iIdEntidadDependencia;

                DataSet ds;

                ds = SqlHelper.ExecuteDataset(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento,prm);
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
        #endregion
    }
}
