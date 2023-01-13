using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class Expediente_AreaGestion_TipoExpediente_GarantiaBE
	{

		public Expediente_AreaGestion_TipoExpediente_GarantiaBE()
		{
		}

		#region "Atributos"

		private int eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia;
		private int ategc_iIdAreaGestion_TipoExpediente_Garantia;
		private int expec_iIdExpediente;
		private string eatgc_vNumeroFianza;
		private decimal? eatgc_nMontoFianza;
		private int tablc_iIdTablaCodigoMoneda;
		private int tablc_iIdCodigoMoneda;
		private DateTime eatgc_dFechaVencimientoFianza;
		private int tablc_iIdTablaCodigoEntidadFinanciera;
		private int tablc_iIdCodigoEntidadFinanciera;
		private string eatg_vCondicionFianza;
		private int ticac_iIdTipoCambio;
		private decimal eatgc_nMontoFianzaSoles;
		private decimal eatgc_nMontoFianzaDolares;
		private int tablc_iIdTablaEstadoRegistro;
		private int tablc_iIdEstadoRegistro;
		private int eatgc_iIdUsuarioRegistra;
		private DateTime eatgc_dFechaRegistra;
		private int? eatgc_iIdUsuarioModifica;
		private DateTime? eatgc_dFechaModifica;
		private int? eatgc_iIdUsuarioElimina;
		private DateTime? eatgc_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia
		{
			get
			{
				return this.eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia;
			}
			set
			{
				this.eatgc_iIdExpediente_AreaGestion_TipoExpediente_Garantia=value;
			}
		}

		public int Ategc_iIdAreaGestion_TipoExpediente_Garantia
		{
			get
			{
				return this.ategc_iIdAreaGestion_TipoExpediente_Garantia;
			}
			set
			{
				this.ategc_iIdAreaGestion_TipoExpediente_Garantia=value;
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

		public string Eatgc_vNumeroFianza
		{
			get
			{
				return this.eatgc_vNumeroFianza;
			}
			set
			{
				this.eatgc_vNumeroFianza=value;
			}
		}

		public decimal? Eatgc_nMontoFianza
		{
			get
			{
				return this.eatgc_nMontoFianza;
			}
			set
			{
				this.eatgc_nMontoFianza=value;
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

		public DateTime Eatgc_dFechaVencimientoFianza
		{
			get
			{
				return this.eatgc_dFechaVencimientoFianza;
			}
			set
			{
				this.eatgc_dFechaVencimientoFianza=value;
			}
		}

		public int Tablc_iIdTablaCodigoEntidadFinanciera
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

		public int Tablc_iIdCodigoEntidadFinanciera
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

		public string Eatg_vCondicionFianza
		{
			get
			{
				return this.eatg_vCondicionFianza;
			}
			set
			{
				this.eatg_vCondicionFianza=value;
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

		public decimal Eatgc_nMontoFianzaSoles
		{
			get
			{
				return this.eatgc_nMontoFianzaSoles;
			}
			set
			{
				this.eatgc_nMontoFianzaSoles=value;
			}
		}

		public decimal Eatgc_nMontoFianzaDolares
		{
			get
			{
				return this.eatgc_nMontoFianzaDolares;
			}
			set
			{
				this.eatgc_nMontoFianzaDolares=value;
			}
		}

		public int Tablc_iIdTablaEstadoRegistro
		{
			get
			{
				return this.tablc_iIdTablaEstadoRegistro;
			}
			set
			{
				this.tablc_iIdTablaEstadoRegistro=value;
			}
		}

		public int Tablc_iIdEstadoRegistro
		{
			get
			{
				return this.tablc_iIdEstadoRegistro;
			}
			set
			{
				this.tablc_iIdEstadoRegistro=value;
			}
		}

		public int Eatgc_iIdUsuarioRegistra
		{
			get
			{
				return this.eatgc_iIdUsuarioRegistra;
			}
			set
			{
				this.eatgc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Eatgc_dFechaRegistra
		{
			get
			{
				return this.eatgc_dFechaRegistra;
			}
			set
			{
				this.eatgc_dFechaRegistra=value;
			}
		}

		public int? Eatgc_iIdUsuarioModifica
		{
			get
			{
				return this.eatgc_iIdUsuarioModifica;
			}
			set
			{
				this.eatgc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Eatgc_dFechaModifica
		{
			get
			{
				return this.eatgc_dFechaModifica;
			}
			set
			{
				this.eatgc_dFechaModifica=value;
			}
		}

		public int? Eatgc_iIdUsuarioElimina
		{
			get
			{
				return this.eatgc_iIdUsuarioElimina;
			}
			set
			{
				this.eatgc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Eatgc_dFechaElimina
		{
			get
			{
				return this.eatgc_dFechaElimina;
			}
			set
			{
				this.eatgc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
