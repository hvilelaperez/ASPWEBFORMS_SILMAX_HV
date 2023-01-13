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
    public class BePeriodo
    {
        public BePeriodo()
        {
        }

        #region "No Transaccionales"

        public DataTable Listar(int? tablc_iIdCodigoPeriodo, int? tablc_iIdCodigoEstadoPeriodo)
        {
            using (DataPeriodo oDataPeriodo = new DataPeriodo())
            {
                return oDataPeriodo.Listar(tablc_iIdCodigoPeriodo, tablc_iIdCodigoEstadoPeriodo);
            }
        }
        public DataTable Listar_Todos()
        {
            using (DataPeriodo oDataPeriodo = new DataPeriodo())
            {
                return oDataPeriodo.Listar_Todos();
            }
        }

        /// <summary>
        /// Gustavo Cuentas
        /// </summary>
        /// <param name="tablc_iIdCodigoAreaGestion"></param>
        /// <returns></returns>
        public PeriodoBE ObtenerPeriodoPorArea(int tablc_iIdCodigoAreaGestion)
        {
            DataTable dt = null;
            PeriodoBE oEntidad = new PeriodoBE();
            try
            {
                using (DataPeriodo oDataPeriodo = new DataPeriodo())
                {
                    dt = oDataPeriodo.ListarPeriodoPorArea(tablc_iIdCodigoAreaGestion);
                }
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[dt.Rows.Count - 1];

                    oEntidad.Peric_iIdPeriodo = Convert.ToInt32(r["peric_iIdPeriodo"].ToString());
                    oEntidad.Peric_vNombrePeriodo = r["peric_vNombrePeriodo"].ToString();
                    try
                    {
                        oEntidad.Peric_dFechaInicioPeriodo = Convert.ToDateTime(r["peric_dFechaInicioPeriodo"].ToString());
                    }
                    catch
                    {
                        oEntidad.Peric_dFechaInicioPeriodo = DateTime.Now;
                    }
                    try
                    {
                        oEntidad.Peric_dFechaFinPeriodo = Convert.ToDateTime(r["peric_dFechaFinPeriodo"].ToString());
                    }
                    catch
                    {
                        oEntidad.Peric_dFechaFinPeriodo = DateTime.Now;
                    }
                }
                return oEntidad;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
   
        #endregion
        #region "No Transaccionales"

        public int Eliminar(PeriodoBE oPeriodoBE)
        {
            DataPeriodo oDataPeriodo = new DataPeriodo();
            return oDataPeriodo.Eliminar(oPeriodoBE);
        }


        #endregion



    }
}