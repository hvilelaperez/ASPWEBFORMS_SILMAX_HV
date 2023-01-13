using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class TipoCambioBE
	{

		public TipoCambioBE()
		{
		}

		#region "Atributos"

		private int ticac_iIdTipoCambio;
		private decimal ticac_nMontoTipoCambio;
		private int tablc_iIdTablaCodigoMoneda;
		private int tablc_iIdCodigoMoneda;
		private int tablc_TablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int ticac_iIdUsuarioRegistra;
		private DateTime ticac_dFechaRegistra;
		private int? ticac_iIdUsuarioModifica;
		private DateTime? ticac_dFechaModifica;
		private int? ticac_iIdUsuarioElimina;
		private DateTime? ticac_dFechaElimina;
        private int tablc_iIdCodigoEstadoTipoCambio;
        private int tablc_iIdTablaCodigoEstadoTipoCambio;
        private decimal ticac_nFechaRegistraISO;

		#endregion"Atributos"

		#region "Propiedades"

        public int Tablc_iIdTablaCodigoEstadoTipoCambio
        {
            get
            {
                return this.tablc_iIdTablaCodigoEstadoTipoCambio;
            }
            set
            {
                this.tablc_iIdTablaCodigoEstadoTipoCambio = value;
            }
        }

        public int Tablc_iIdCodigoEstadoTipoCambio
        {
            get
            {
                return this.tablc_iIdCodigoEstadoTipoCambio;
            }
            set
            {
                this.tablc_iIdCodigoEstadoTipoCambio = value;
            }
        }

        public decimal Ticac_nFechaRegistraISO
        {
            get
            {
                return this.ticac_nFechaRegistraISO;
            }
            set
            {
                this.ticac_nFechaRegistraISO = value;
            }
        }

		public int Ticac_iIdTipoCambio
		{
			get
			{
				return this.ticac_iIdTipoCambio;
			}
			set
			{
				this.ticac_iIdTipoCambio=value;
			}
		}

		public decimal Ticac_nMontoTipoCambio
		{
			get
			{
				return this.ticac_nMontoTipoCambio;
			}
			set
			{
				this.ticac_nMontoTipoCambio=value;
			}
		}

		public int Tablc_iIdTablaCodigoMoneda
		{
			get
			{
				return this.tablc_iIdTablaCodigoMoneda;
			}
			set
			{
				this.tablc_iIdTablaCodigoMoneda=value;
			}
		}

		public int Tablc_iIdCodigoMoneda
		{
			get
			{
				return this.tablc_iIdCodigoMoneda;
			}
			set
			{
				this.tablc_iIdCodigoMoneda=value;
			}
		}

		public int Tablc_TablaCodigoEstadoRegistro
		{
			get
			{
				return this.tablc_TablaCodigoEstadoRegistro;
			}
			set
			{
				this.tablc_TablaCodigoEstadoRegistro=value;
			}
		}

		public int Tablc_iIdCodigoEstadoRegistro
		{
			get
			{
				return this.tablc_iIdCodigoEstadoRegistro;
			}
			set
			{
				this.tablc_iIdCodigoEstadoRegistro=value;
			}
		}

		public int Ticac_iIdUsuarioRegistra
		{
			get
			{
				return this.ticac_iIdUsuarioRegistra;
			}
			set
			{
				this.ticac_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Ticac_dFechaRegistra
		{
			get
			{
				return this.ticac_dFechaRegistra;
			}
			set
			{
				this.ticac_dFechaRegistra=value;
			}
		}

		public int? Ticac_iIdUsuarioModifica
		{
			get
			{
				return this.ticac_iIdUsuarioModifica;
			}
			set
			{
				this.ticac_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Ticac_dFechaModifica
		{
			get
			{
				return this.ticac_dFechaModifica;
			}
			set
			{
				this.ticac_dFechaModifica=value;
			}
		}

		public int? Ticac_iIdUsuarioElimina
		{
			get
			{
				return this.ticac_iIdUsuarioElimina;
			}
			set
			{
				this.ticac_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Ticac_dFechaElimina
		{
			get
			{
				return this.ticac_dFechaElimina;
			}
			set
			{
				this.ticac_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
