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
    public class BeTablaTablas : ServicedComponent
    {
        public BeTablaTablas()
        {
        }

        #region "NoTransaccionales"


        public DataTable ListarTablaTablasCabecera()
        {
            using (DataTablaTablas oDataTablaTablas = new DataTablaTablas())
            {
                return oDataTablaTablas.ListarTablaTablasCabecera();
            }
        }

        public DataTable ListarTablaTablas(int tablc_iIdTablaCodigo, int tablc_iCodigo, string tablc_vDescripcion)
        {
            using (DataTablaTablas oDataTablaTablas = new DataTablaTablas())
            {
                return oDataTablaTablas.ListarTablaTablas(tablc_iIdTablaCodigo, tablc_iCodigo, tablc_vDescripcion);
            }
        }

        public TABLA_TABLASBE ListarTablaTablasDetalle(int tablc_iIdTablaCodigo, int tablc_iCodigo, string tablc_vDescripcion)
        {
            using (DataTablaTablas oDataTablaTablas = new DataTablaTablas())
            {
                return oDataTablaTablas.ListarTablaTablasDetalle(tablc_iIdTablaCodigo, tablc_iCodigo, tablc_vDescripcion);
            }
        }


        /// <summary>
        /// Obtener una lista de los datos generales de la tabla Tablas
        /// Autor           : Gustavo Cuentas
        /// Fecha Creacion  : 19/03/2009
        /// </summary>
        /// <param name="tablc_iIdTablaCodigo">
        /// Codigo de la tabla 
        /// </param>
        /// <param name="tablc_iCodigo">
        /// Codigo del datos de la tabla
        /// </param>
        /// <param name="tablc_vDescripcion">
        /// Filtarr por descripcion de la tabla 
        /// </param>
        /// <returns>DataTable con los Datos ya filtrados</returns>
        public List<TABLA_TABLASBE> ListarTablaTablasColeccion(int tablc_iIdTablaCodigo, int tablc_iCodigo)
        {
            List<TABLA_TABLASBE> oListaEntidad = null;
            DataTable dt = null;
            using (DataTablaTablas oDataTablaTablas = new DataTablaTablas())
            {
                //return oDataTablaTablas.ListarTablaTablas(tablc_iIdTablaCodigo, tablc_iCodigo, tablc_vDescripcion);
                dt = oDataTablaTablas.ListarTablasTablasTotal(tablc_iIdTablaCodigo, tablc_iCodigo);
                if (dt != null && dt.Rows.Count > 0)
                {
                    oListaEntidad = new List<TABLA_TABLASBE>();
                    for (int iRow = 0; iRow < dt.Rows.Count; iRow++)
                    {
                        TABLA_TABLASBE oEntidad = new TABLA_TABLASBE();
                        DataRow dr = dt.Rows[iRow];

                        oEntidad.Tablc_iIdTablaCodigo = Convert.ToInt32(dr[Enumeradores.colTabla_Tablas.tablc_iIdTablaCodigo.ToString()]);
                        oEntidad.Tablc_iCodigo = Convert.ToInt32(dr[Enumeradores.colTabla_Tablas.tablc_iCodigo.ToString()]);
                        oEntidad.Tablc_vDescripcion = Types.ConvertNullString(dr[Enumeradores.colTabla_Tablas.tablc_vDescripcion.ToString()]);
                        oEntidad.Tablc_vDescripcion_Detalle = Convert.ToString(dr[Enumeradores.colTabla_Tablas.tablc_vDescripcion_Detalle.ToString()]);
                        oEntidad.Tablc_vAbreviatura1 = Convert.ToString(dr[Enumeradores.colTabla_Tablas.tablc_vAbreviatura1.ToString()]);
                        oEntidad.Tablc_vAbreviatura2 = Convert.ToString(dr[Enumeradores.colTabla_Tablas.tablc_vAbreviatura2.ToString()]);
                        oEntidad.Tablc_nValor1 = Types.ConvertNullDecimal(dr[Enumeradores.colTabla_Tablas.tablc_nValor1.ToString()]);
                        oEntidad.Tablc_nValor2 = Types.ConvertNullDecimal(dr[Enumeradores.colTabla_Tablas.tablc_nValor2.ToString()]);
                        oEntidad.Tablc_iOrden = Types.ConvertNullInt32(dr[Enumeradores.colTabla_Tablas.tablc_nValor1.ToString()]);
                        oEntidad.Tablc_iEstado = Convert.ToInt32(dr[Enumeradores.colTabla_Tablas.tablc_iEstado.ToString()]);
                        oEntidad.Tablc_iEditable = Convert.ToInt32(dr[Enumeradores.colTabla_Tablas.tablc_iEditable.ToString()]);

                        oListaEntidad.Add(oEntidad);

                    }
                }

            }
            return oListaEntidad;
        }

        /// <summary>
        /// Autor       : Gustavo Cuentas
        /// Fecha       : 24/03/2009
        /// </summary>
        /// <param name="tablc_iIdTablaCodigo"></param>
        /// <returns></returns>
        public DataTable ListarTablaTablasTotal(int tablc_iIdTablaCodigo)
        {

            using (DataTablaTablas oDataTablaTablas = new DataTablaTablas())
            {
                return oDataTablaTablas.ListarTablasTablasTotal(tablc_iIdTablaCodigo, null);
            }
        }

        /// <summary>
        /// Autor       : Gustavo Cuentas
        /// Fecha       : 24/03/2009
        /// </summary>
        /// <param name="tablc_iIdTablaCodigo"></param>
        /// <param name="tablc_iCodigo"></param>
        /// <returns></returns>
        public DataTable ListarTablaTablasTotal(int tablc_iIdTablaCodigo, int tablc_iCodigo)
        {
            using (DataTablaTablas oDataTablaTablas = new DataTablaTablas())
            {
                return oDataTablaTablas.ListarTablasTablasTotal(tablc_iIdTablaCodigo, tablc_iCodigo);
            }
        }
        

        #endregion "NoTransaccionales"

        #region "Transaccionales"

        public int Insertar(TABLA_TABLASBE oTABLA_TABLASBE)
        {
            using (DataTablaTablas oDataTablaTablas = new DataTablaTablas())
            {
                return oDataTablaTablas.Insertar(oTABLA_TABLASBE);
            }
        }

        public int Modificar(TABLA_TABLASBE oTABLA_TABLASBE)
        {
            using (DataTablaTablas oDataTablaTablas = new DataTablaTablas())
            {
                return oDataTablaTablas.Modificar(oTABLA_TABLASBE);
            }
        }

        public int Eliminar(int tablc_iIdTablaCodigo, int tablc_iCodigo, int tablc_iIdUsuarioElimina)
        {
            using (DataTablaTablas oDataTablaTablas = new DataTablaTablas())
            {
                return oDataTablaTablas.Eliminar( tablc_iIdTablaCodigo, tablc_iCodigo,  tablc_iIdUsuarioElimina);
            }
        }

        #endregion "Transaccionales"


    }
}
