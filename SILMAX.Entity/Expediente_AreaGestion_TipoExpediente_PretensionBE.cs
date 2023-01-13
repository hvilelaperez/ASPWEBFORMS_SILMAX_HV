using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class Expediente_AreaGestion_TipoExpediente_PretensionBE
	{

		public Expediente_AreaGestion_TipoExpediente_PretensionBE()
		{
		}

		#region "Atributos"

		private int eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension;
		private int expec_iIdExpediente;
		private int agtpc_iIdAreaGestion_TipoExpediente_Pretension;
		private decimal? eatpc_nMontoPretension;
		private int? tablc_iIdTablaCodigoMoneda;
		private int? tablc_iIdCodigoMoneda;
		private int ticac_iIdTipoCambio;
		private decimal? eatpc_nMontoPretensionSoles;
		private decimal? eatpc_nMontoPretensionDolares;
		private string eatpc_vObservacionPretension;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int eatpc_iIdUsuarioRegistra;
		private DateTime eatpc_dFechaRegistra;
		private int? eatpc_iIdUsuarioModifica;
		private DateTime? eatpc_dFechaModifica;
		private int? eatpc_iIdUsuarioElimina;
		private DateTime? eatpc_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension
		{
			get
			{
				return this.eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension;
			}
			set
			{
				this.eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension=value;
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

		public int Agtpc_iIdAreaGestion_TipoExpediente_Pretension
		{
			get
			{
				return this.agtpc_iIdAreaGestion_TipoExpediente_Pretension;
			}
			set
			{
				this.agtpc_iIdAreaGestion_TipoExpediente_Pretension=value;
			}
		}

		public decimal? Eatpc_nMontoPretension
		{
			get
			{
				return this.eatpc_nMontoPretension;
			}
			set
			{
				this.eatpc_nMontoPretension=value;
			}
		}

		public int? Tablc_iIdTablaCodigoMoneda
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

		public int? Tablc_iIdCodigoMoneda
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

		public decimal? Eatpc_nMontoPretensionSoles
		{
			get
			{
				return this.eatpc_nMontoPretensionSoles;
			}
			set
			{
				this.eatpc_nMontoPretensionSoles=value;
			}
		}

		public decimal? Eatpc_nMontoPretensionDolares
		{
			get
			{
				return this.eatpc_nMontoPretensionDolares;
			}
			set
			{
				this.eatpc_nMontoPretensionDolares=value;
			}
		}

		public string Eatpc_vObservacionPretension
		{
			get
			{
				return this.eatpc_vObservacionPretension;
			}
			set
			{
				this.eatpc_vObservacionPretension=value;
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

		public int Eatpc_iIdUsuarioRegistra
		{
			get
			{
				return this.eatpc_iIdUsuarioRegistra;
			}
			set
			{
				this.eatpc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Eatpc_dFechaRegistra
		{
			get
			{
				return this.eatpc_dFechaRegistra;
			}
			set
			{
				this.eatpc_dFechaRegistra=value;
			}
		}

		public int? Eatpc_iIdUsuarioModifica
		{
			get
			{
				return this.eatpc_iIdUsuarioModifica;
			}
			set
			{
				this.eatpc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Eatpc_dFechaModifica
		{
			get
			{
				return this.eatpc_dFechaModifica;
			}
			set
			{
				this.eatpc_dFechaModifica=value;
			}
		}

		public int? Eatpc_iIdUsuarioElimina
		{
			get
			{
				return this.eatpc_iIdUsuarioElimina;
			}
			set
			{
				this.eatpc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Eatpc_dFechaElimina
		{
			get
			{
				return this.eatpc_dFechaElimina;
			}
			set
			{
				this.eatpc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
