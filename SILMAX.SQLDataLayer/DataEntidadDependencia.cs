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

    public class DataEntidadDependencia : ServicedComponent
    {
        public DataEntidadDependencia() 
        {
        }

        #region "No Transaccionales"

        public DataTable Listar() 
        {
            try 
            {
                string NombreProcedimiento = "SILSS_LISTA_ENTIDAD_DEPENDENCIA";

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

        #endregion

        #region "Transaccionales"
        #endregion
    }
}
