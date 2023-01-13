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
    public sealed class DataPeriodo_AreaGestion_TipoExpediente : ServicedComponent
    {

        public DataPeriodo_AreaGestion_TipoExpediente()
        {
        }

        #region "No Transaccionales"

        public Periodo_AreaGestion_TipoExpedienteBE RecuperaPeriodoActivo(int piIdAreaGestion_TipoExpediente)
        {
            /* 
             * Objetivo	:	Permite obtener un expediente de seguimiento.
             * Author	:	Comsa/CC
             * Fecha	:	03/12/2008
            */
            //Establecer la Conexion.           
            try
            {
                string NombreProcedimiento = "SILSS_PERIODO_ACTIVO";

                SqlParameter[] prm = new SqlParameter[1];

                prm[0] = new SqlParameter("@agtec_iIdAreaGestion_TipoExpediente", SqlDbType.Int);
                prm[0].Value = piIdAreaGestion_TipoExpediente;

                Periodo_AreaGestion_TipoExpedienteBE oPeriodo_AreaGestion_TipoExpediente = null;
                SqlDataReader dr = SqlHelper.ExecuteReader(dbCadenaConeccion.CadenaConeccionPrincipal(), NombreProcedimiento,prm);

                while (dr.Read())
                {
                    oPeriodo_AreaGestion_TipoExpediente = new Periodo_AreaGestion_TipoExpedienteBE();
                    oPeriodo_AreaGestion_TipoExpediente.Peatc_iIdPeriodo_AreaGestion_TipoExpediente = Convert.ToInt32(dr[Enumeradores.colPeriodo_AreaGestion_TipoExpediente.peatc_iIdPeriodo_AreaGestion_TipoExpediente.ToString()]);

                    return oPeriodo_AreaGestion_TipoExpediente;

                }

                dr.Close();

                return oPeriodo_AreaGestion_TipoExpediente;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }


        #endregion

        #region "Transaccionales"

        #endregion
    }
}
