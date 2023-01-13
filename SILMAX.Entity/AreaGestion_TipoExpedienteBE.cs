using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class AreaGestion_TipoExpedienteBE
	{

		public AreaGestion_TipoExpedienteBE()
		{
		}

		#region "Atributos"

		private int agtec_iIdAreaGestion_TipoExpediente;
		private int tablc_iIdTablaCodigoAreaGestion;
		private int tablc_iIdCodigoAreaGestion;
		private int tablc_iIdTablaCodigoTipoExpediente;
		private int tablc_iIdCodigoTipoExpediente;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int agtec_iIdUsuarioRegistra;
		private DateTime agtec_dFechaRegistra;
		private int? agtec_iIdUsuarioModifica;
		private DateTime? agtec_dFechaModifica;
		private int? agtec_iIdUsuarioElimina;
		private DateTime? agtec_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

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

		public int Tablc_iIdTablaCodigoAreaGestion
		{
			get
			{
				return this.tablc_iIdTablaCodigoAreaGestion;
			}
			set
			{
				this.tablc_iIdTablaCodigoAreaGestion=value;
			}
		}

		public int Tablc_iIdCodigoAreaGestion
		{
			get
			{
				return this.tablc_iIdCodigoAreaGestion;
			}
			set
			{
				this.tablc_iIdCodigoAreaGestion=value;
			}
		}

		public int Tablc_iIdTablaCodigoTipoExpediente
		{
			get
			{
				return this.tablc_iIdTablaCodigoTipoExpediente;
			}
			set
			{
				this.tablc_iIdTablaCodigoTipoExpediente=value;
			}
		}

		public int Tablc_iIdCodigoTipoExpediente
		{
			get
			{
				return this.tablc_iIdCodigoTipoExpediente;
			}
			set
			{
				this.tablc_iIdCodigoTipoExpediente=value;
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

		public int Agtec_iIdUsuarioRegistra
		{
			get
			{
				return this.agtec_iIdUsuarioRegistra;
			}
			set
			{
				this.agtec_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Agtec_dFechaRegistra
		{
			get
			{
				return this.agtec_dFechaRegistra;
			}
			set
			{
				this.agtec_dFechaRegistra=value;
			}
		}

		public int? Agtec_iIdUsuarioModifica
		{
			get
			{
				return this.agtec_iIdUsuarioModifica;
			}
			set
			{
				this.agtec_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Agtec_dFechaModifica
		{
			get
			{
				return this.agtec_dFechaModifica;
			}
			set
			{
				this.agtec_dFechaModifica=value;
			}
		}

		public int? Agtec_iIdUsuarioElimina
		{
			get
			{
				return this.agtec_iIdUsuarioElimina;
			}
			set
			{
				this.agtec_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Agtec_dFechaElimina
		{
			get
			{
				return this.agtec_dFechaElimina;
			}
			set
			{
				this.agtec_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
