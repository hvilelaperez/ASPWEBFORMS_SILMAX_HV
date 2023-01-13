
using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]

    public class TABLA_TABLASBE
    {

        public TABLA_TABLASBE()
        {
        }

        #region "Atributos"

        private int tablc_iIdTablaCodigo;
        private int tablc_iCodigo;
        private string tablc_vDescripcion;
        private string tablc_vDescripcion_Detalle;
        private string tablc_vAbreviatura1;
        private string tablc_vAbreviatura2;
        private decimal? tablc_nValor1;
        private decimal? tablc_nValor2;
        private int? tablc_iOrden;
        private int tablc_iEstado;
        private int tablc_iEditable;
        private int tablc_iIdUsuarioRegistra;
        private DateTime tablc_dFechaRegistra;
        private int? tablc_iIdUsuarioModifica;
        private DateTime? tablc_dFechaModifica;
        private int? tablc_iIdUsuarioElimina;
        private DateTime? tablc_dFechaElimina;
   
        #endregion"Atributos"

        #region "Propiedades"
        

        public int Tablc_iIdTablaCodigo
        {
            get
            {
                return this.tablc_iIdTablaCodigo;
            }
            set
            {
                this.tablc_iIdTablaCodigo = value;
            }
        }
        public int Tablc_iCodigo
        {
            get
            {
                return this.tablc_iCodigo;
            }
            set
            {
                this.tablc_iCodigo = value;
            }
        }
        public string Tablc_vDescripcion
        {
            get
            {
                return this.tablc_vDescripcion;
            }
            set
            {
                this.tablc_vDescripcion = value;
            }
        }
        public string Tablc_vDescripcion_Detalle
        {
            get
            {
                return this.tablc_vDescripcion_Detalle;
            }
            set
            {
                this.tablc_vDescripcion_Detalle = value;
            }
        }
        public string Tablc_vAbreviatura1
        {
            get
            {
                return this.tablc_vAbreviatura1;
            }
            set
            {
                this.tablc_vAbreviatura1 = value;
            }
        }
        public string Tablc_vAbreviatura2
        {
            get
            {
                return this.tablc_vAbreviatura2;
            }
            set
            {
                this.tablc_vAbreviatura2 = value;
            }
        }
        public decimal? Tablc_nValor1
        {
            get
            {
                return this.tablc_nValor1;
            }
            set
            {
                this.tablc_nValor1 = value;
            }
        }
        public decimal? Tablc_nValor2
        {
            get
            {
                return this.tablc_nValor2;
            }
            set
            {
                this.tablc_nValor2 = value;
            }
        }
        public int? Tablc_iOrden
        {
            get
            {
                return this.tablc_iOrden;
            }
            set
            {
                this.tablc_iOrden = value;
            }
        }
        public int Tablc_iEstado
        {
            get
            {
                return this.tablc_iEstado;
            }
            set
            {
                this.tablc_iEstado = value;
            }
        }
        public int Tablc_iEditable
        {
            get
            {
                return this.tablc_iEditable;
            }
            set
            {
                this.tablc_iEditable = value;
            }
        }
        public int Tablc_iIdUsuarioRegistra
        {
            get
            {
                return this.tablc_iIdUsuarioRegistra;
            }
            set
            {
                this.tablc_iIdUsuarioRegistra = value;
            }
        }
        public DateTime Tablc_dFechaRegistra
        {
            get
            {
                return this.tablc_dFechaRegistra;
            }
            set
            {
                this.tablc_dFechaRegistra = value;
            }
        }
        public int? Tablc_iIdUsuarioModifica
        {
            get
            {
                return this.tablc_iIdUsuarioModifica;
            }
            set
            {
                this.tablc_iIdUsuarioModifica = value;
            }
        }
        public DateTime? Tablc_dFechaModifica
        {
            get
            {
                return this.tablc_dFechaModifica;
            }
            set
            {
                this.tablc_dFechaModifica = value;
            }
        }
        public int? Tablc_iIdUsuarioElimina
        {
            get
            {
                return this.tablc_iIdUsuarioElimina;
            }
            set
            {
                this.tablc_iIdUsuarioElimina = value;
            }
        }
        public DateTime? Tablc_dFechaElimina
        {
            get
            {
                return this.tablc_dFechaElimina;
            }
            set
            {
                this.tablc_dFechaElimina = value;
            }
        }
        #endregion "Propiedades"
    }
}
