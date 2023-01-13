using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE
	{

		public Expediente_AreaGestion_TipoExpediente_MedidaCautelarBE()
		{
		}

		#region "Atributos"

		private int eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar;
		private int expec_iIdExpediente;
		private int atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar;
		private int? tablc_iIdTablaCodigoObjetoEmbargo;
		private int? tablc_iIdCodigoObjetoEmbargo;
		private int? tablc_iIdCodigoTablaTipoEmbargo;
		private int? tablc_iIdCodigoTipoEmbargo;
		private int? tablc_iIdTablaCodigoEmbargoAplicado;
		private int? tablc_iIdCodigoEmbargoAplicado;
		private DateTime? eatmc_dFechaOdenamiento;
		private decimal? eatmc_nMontoOrdenado;
		private int tablc_iIdTablaCodigoMoneda;
		private int tablc_iIdCodigoMoneda;
		private int ticac_iIdTipoCambio;
		private decimal eatmc_nMontoOrdenadoSoles;
		private decimal eatmc_nMontoOrdenadoDolares;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int eatmc_iIdUsuarioRegistra;
		private DateTime eatmc_dFechaRegistra;
		private int? eatmc_iIdUsuarioModifica;
		private DateTime? eatmc_dFechaModifica;
		private int eatmc_iIdUsuarioElimina;
		private DateTime? eatmc_dFechaElimina;
        private String eatmc_vDescripcion;
        private DateTime? eatmc_dFechaMedidaCautelar;
        private String eatmc_vObservacion;

		#endregion"Atributos"

		#region "Propiedades"

        public String Eatmc_vObservacion
        {
            get
            {
                return this.eatmc_vObservacion;
            }
            set
            {
                this.eatmc_vObservacion = value;
            }
        }

        public DateTime? Eatmc_dFechaMedidaCautelar
        {
            get
            {
                return this.eatmc_dFechaMedidaCautelar;
            }
            set
            {
                this.eatmc_dFechaMedidaCautelar = value;
            }
        }

        public String Eatmc_vDescripcion
        {
            get
            {
                return this.eatmc_vDescripcion;
            }
            set
            {
                this.eatmc_vDescripcion = value;
            }
        }

		public int Eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar
		{
			get
			{
				return this.eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar;
			}
			set
			{
				this.eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar=value;
			}
		}

		public int Expec_iIdExpediente
		{
			get
			{
				return this.expec_iIdExpediente;
			}
			set
			{
				this.expec_iIdExpediente=value;
			}
		}

		public int Atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar
		{
			get
			{
				return this.atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar;
			}
			set
			{
				this.atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar=value;
			}
		}

		public int? Tablc_iIdTablaCodigoObjetoEmbargo
		{
			get
			{
				return this.tablc_iIdTablaCodigoObjetoEmbargo;
			}
			set
			{
				this.tablc_iIdTablaCodigoObjetoEmbargo=value;
			}
		}

		public int? Tablc_iIdCodigoObjetoEmbargo
		{
			get
			{
				return this.tablc_iIdCodigoObjetoEmbargo;
			}
			set
			{
				this.tablc_iIdCodigoObjetoEmbargo=value;
			}
		}

		public int? Tablc_iIdCodigoTablaTipoEmbargo
		{
			get
			{
				return this.tablc_iIdCodigoTablaTipoEmbargo;
			}
			set
			{
				this.tablc_iIdCodigoTablaTipoEmbargo=value;
			}
		}

		public int? Tablc_iIdCodigoTipoEmbargo
		{
			get
			{
				return this.tablc_iIdCodigoTipoEmbargo;
			}
			set
			{
				this.tablc_iIdCodigoTipoEmbargo=value;
			}
		}

		public int? Tablc_iIdTablaCodigoEmbargoAplicado
		{
			get
			{
				return this.tablc_iIdTablaCodigoEmbargoAplicado;
			}
			set
			{
				this.tablc_iIdTablaCodigoEmbargoAplicado=value;
			}
		}

		public int? Tablc_iIdCodigoEmbargoAplicado
		{
			get
			{
				return this.tablc_iIdCodigoEmbargoAplicado;
			}
			set
			{
				this.tablc_iIdCodigoEmbargoAplicado=value;
			}
		}

		public DateTime? Eatmc_dFechaOdenamiento
		{
			get
			{
				return this.eatmc_dFechaOdenamiento;
			}
			set
			{
				this.eatmc_dFechaOdenamiento=value;
			}
		}

		public decimal? Eatmc_nMontoOrdenado
		{
			get
			{
				return this.eatmc_nMontoOrdenado;
			}
			set
			{
				this.eatmc_nMontoOrdenado=value;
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

		public decimal Eatmc_nMontoOrdenadoSoles
		{
			get
			{
				return this.eatmc_nMontoOrdenadoSoles;
			}
			set
			{
				this.eatmc_nMontoOrdenadoSoles=value;
			}
		}

		public decimal Eatmc_nMontoOrdenadoDolares
		{
			get
			{
				return this.eatmc_nMontoOrdenadoDolares;
			}
			set
			{
				this.eatmc_nMontoOrdenadoDolares=value;
			}
		}

		public int Tablc_iIdTablaCodigoEstadoRegistro
		{
			get
			{
				return this.tablc_iIdTablaCodigoEstadoRegistro;
			}
			set
			{
				this.tablc_iIdTablaCodigoEstadoRegistro=value;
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

		public int Eatmc_iIdUsuarioRegistra
		{
			get
			{
				return this.eatmc_iIdUsuarioRegistra;
			}
			set
			{
				this.eatmc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Eatmc_dFechaRegistra
		{
			get
			{
				return this.eatmc_dFechaRegistra;
			}
			set
			{
				this.eatmc_dFechaRegistra=value;
			}
		}

		public int? Eatmc_iIdUsuarioModifica
		{
			get
			{
				return this.eatmc_iIdUsuarioModifica;
			}
			set
			{
				this.eatmc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Eatmc_dFechaModifica
		{
			get
			{
				return this.eatmc_dFechaModifica;
			}
			set
			{
				this.eatmc_dFechaModifica=value;
			}
		}

		public int Eatmc_iIdUsuarioElimina
		{
			get
			{
				return this.eatmc_iIdUsuarioElimina;
			}
			set
			{
				this.eatmc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Eatmc_dFechaElimina
		{
			get
			{
				return this.eatmc_dFechaElimina;
			}
			set
			{
				this.eatmc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
