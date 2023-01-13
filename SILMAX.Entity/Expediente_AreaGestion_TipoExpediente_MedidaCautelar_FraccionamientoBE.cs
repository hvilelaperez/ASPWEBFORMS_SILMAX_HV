using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE
	{

		public Expediente_AreaGestion_TipoExpediente_MedidaCautelar_FraccionamientoBE()
		{
		}

		#region "Atributos"

		private int eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento;
		private int eatmc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar;
		private int tablc_iIdTablaCodigoCondicionEmbargo;
		private int tablc_iIdCodigoCondicionEmbargo;
		private decimal eatfc_nMonto;
		private decimal eatfc_nMontoSoles;
		private decimal eatfc_nMontoDolares;
		private DateTime eatfc_dFechaEjecucion;
		private int? tablc_iIdTablaCodigoEntidadFinanciera;
		private int? tablc_iIdCodigoEntidadFinanciera;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int eatfc_iIdUsuarioRegistra;
		private DateTime eatfc_dFechaRegistra;
		private int? eatfc_iIdUsuaioModifica;
		private DateTime? eatfc_dFechaModifica;
		private int? eatfc_iIdUsuarioElimina;
		private DateTime? eatfc_dFechaElimina;
        private int ticac_iIdTipoCambio;
        private string condicionEmbargo;
        private string entidadFinanciera;

		#endregion"Atributos"

		#region "Propiedades"


        
        public int Eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento
		{
			get
			{
				return this.eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento;
			}
			set
			{
				this.eatfc_iIdExpediente_AreaGestion_TipoExpediente_MedidaCautelar_Fraccionamiento=value;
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

		public int Tablc_iIdTablaCodigoCondicionEmbargo
		{
			get
			{
				return this.tablc_iIdTablaCodigoCondicionEmbargo;
			}
			set
			{
				this.tablc_iIdTablaCodigoCondicionEmbargo=value;
			}
		}

		public int Tablc_iIdCodigoCondicionEmbargo
		{
			get
			{
				return this.tablc_iIdCodigoCondicionEmbargo;
			}
			set
			{
				this.tablc_iIdCodigoCondicionEmbargo=value;
			}
		}

		public decimal Eatfc_nMonto
		{
			get
			{
				return this.eatfc_nMonto;
			}
			set
			{
				this.eatfc_nMonto=value;
			}
		}

		public decimal Eatfc_nMontoSoles
		{
			get
			{
				return this.eatfc_nMontoSoles;
			}
			set
			{
				this.eatfc_nMontoSoles=value;
			}
		}

		public decimal Eatfc_nMontoDolares
		{
			get
			{
				return this.eatfc_nMontoDolares;
			}
			set
			{
				this.eatfc_nMontoDolares=value;
			}
		}

		public DateTime Eatfc_dFechaEjecucion
		{
			get
			{
				return this.eatfc_dFechaEjecucion;
			}
			set
			{
				this.eatfc_dFechaEjecucion=value;
			}
		}

		public int? Tablc_iIdTablaCodigoEntidadFinanciera
		{
			get
			{
				return this.tablc_iIdTablaCodigoEntidadFinanciera;
			}
			set
			{
				this.tablc_iIdTablaCodigoEntidadFinanciera=value;
			}
		}

		public int? Tablc_iIdCodigoEntidadFinanciera
		{
			get
			{
				return this.tablc_iIdCodigoEntidadFinanciera;
			}
			set
			{
				this.tablc_iIdCodigoEntidadFinanciera=value;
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

		public int Eatfc_iIdUsuarioRegistra
		{
			get
			{
				return this.eatfc_iIdUsuarioRegistra;
			}
			set
			{
				this.eatfc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Eatfc_dFechaRegistra
		{
			get
			{
				return this.eatfc_dFechaRegistra;
			}
			set
			{
				this.eatfc_dFechaRegistra=value;
			}
		}

		public int? Eatfc_iIdUsuaioModifica
		{
			get
			{
				return this.eatfc_iIdUsuaioModifica;
			}
			set
			{
				this.eatfc_iIdUsuaioModifica=value;
			}
		}

		public DateTime? Eatfc_dFechaModifica
		{
			get
			{
				return this.eatfc_dFechaModifica;
			}
			set
			{
				this.eatfc_dFechaModifica=value;
			}
		}

		public int? Eatfc_iIdUsuarioElimina
		{
			get
			{
				return this.eatfc_iIdUsuarioElimina;
			}
			set
			{
				this.eatfc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Eatfc_dFechaElimina
		{
			get
			{
				return this.eatfc_dFechaElimina;
			}
			set
			{
				this.eatfc_dFechaElimina=value;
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
                this.ticac_iIdTipoCambio = value;
			}
		}

        public string CondicionEmbargo
        {
            get
            {
                return this.condicionEmbargo;
            }
            set
            {
                this.condicionEmbargo = value;
            }
        }

        public string EntidadFinanciera
        {
            get
            {
                return this.entidadFinanciera;
            }
            set
            {
                this.entidadFinanciera = value;
            }
        }

#endregion "Propiedades"

	}

}
