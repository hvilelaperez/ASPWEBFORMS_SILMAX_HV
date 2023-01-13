using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class AreaGestion_TipoExpediente_GarantiaBE
	{

		public AreaGestion_TipoExpediente_GarantiaBE()
		{
		}

		#region "Atributos"

		private int ategc_iIdAreaGestion_TipoExpediente_Garantia;
		private int agtec_iIdAreaGestion_TipoExpediente;
		private int tablc_iIdTablaCodigoGarantia;
		private int tablc_iIdCodigoGarantia;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int ategc_iIdUsuarioRegistra;
		private DateTime ategc_dFechaRegistra;
		private int? ategc_iIdUsuarioModifica;
		private DateTime? ategc_dFechaModifica;
		private int? ategc_iIdUsuarioElimina;
		private DateTime? ategc_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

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

		public int Agtec_iIdAreaGestion_TipoExpediente
		{
			get
			{
				return this.agtec_iIdAreaGestion_TipoExpediente;
			}
			set
			{
				this.agtec_iIdAreaGestion_TipoExpediente=value;
			}
		}

		public int Tablc_iIdTablaCodigoGarantia
		{
			get
			{
				return this.tablc_iIdTablaCodigoGarantia;
			}
			set
			{
				this.tablc_iIdTablaCodigoGarantia=value;
			}
		}

		public int Tablc_iIdCodigoGarantia
		{
			get
			{
				return this.tablc_iIdCodigoGarantia;
			}
			set
			{
				this.tablc_iIdCodigoGarantia=value;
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

		public int Ategc_iIdUsuarioRegistra
		{
			get
			{
				return this.ategc_iIdUsuarioRegistra;
			}
			set
			{
				this.ategc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Ategc_dFechaRegistra
		{
			get
			{
				return this.ategc_dFechaRegistra;
			}
			set
			{
				this.ategc_dFechaRegistra=value;
			}
		}

		public int? Ategc_iIdUsuarioModifica
		{
			get
			{
				return this.ategc_iIdUsuarioModifica;
			}
			set
			{
				this.ategc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Ategc_dFechaModifica
		{
			get
			{
				return this.ategc_dFechaModifica;
			}
			set
			{
				this.ategc_dFechaModifica=value;
			}
		}

		public int? Ategc_iIdUsuarioElimina
		{
			get
			{
				return this.ategc_iIdUsuarioElimina;
			}
			set
			{
				this.ategc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Ategc_dFechaElimina
		{
			get
			{
				return this.ategc_dFechaElimina;
			}
			set
			{
				this.ategc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
