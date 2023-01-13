using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class Asunto_AreaGestion_TipoExpedienteBE
	{

		public Asunto_AreaGestion_TipoExpedienteBE()
		{
		}

		#region "Atributos"

		private int aatec_iIdAsunto_AreaGestion_TipoExpediente;
		private int agtec_iIdAreaGestion_TipoExpediente;
		private int tablc_iIdTablaCodigoAsunto;
		private int tablc_iIdCodigoAsunto;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int aatec_iIdUsuarioRegistra;
		private DateTime aatec_dFechaRegistra;
		private int? aatec_iIdUsuarioModifica;
		private DateTime? aatec_dFechaModifica;
		private int? aatec_iIdUsuarioElimina;
		private DateTime? aatec_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Aatec_iIdAsunto_AreaGestion_TipoExpediente
		{
			get
			{
				return this.aatec_iIdAsunto_AreaGestion_TipoExpediente;
			}
			set
			{
				this.aatec_iIdAsunto_AreaGestion_TipoExpediente=value;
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

		public int Tablc_iIdTablaCodigoAsunto
		{
			get
			{
				return this.tablc_iIdTablaCodigoAsunto;
			}
			set
			{
				this.tablc_iIdTablaCodigoAsunto=value;
			}
		}

		public int Tablc_iIdCodigoAsunto
		{
			get
			{
				return this.tablc_iIdCodigoAsunto;
			}
			set
			{
				this.tablc_iIdCodigoAsunto=value;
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

		public int Aatec_iIdUsuarioRegistra
		{
			get
			{
				return this.aatec_iIdUsuarioRegistra;
			}
			set
			{
				this.aatec_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Aatec_dFechaRegistra
		{
			get
			{
				return this.aatec_dFechaRegistra;
			}
			set
			{
				this.aatec_dFechaRegistra=value;
			}
		}

		public int? Aatec_iIdUsuarioModifica
		{
			get
			{
				return this.aatec_iIdUsuarioModifica;
			}
			set
			{
				this.aatec_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Aatec_dFechaModifica
		{
			get
			{
				return this.aatec_dFechaModifica;
			}
			set
			{
				this.aatec_dFechaModifica=value;
			}
		}

		public int? Aatec_iIdUsuarioElimina
		{
			get
			{
				return this.aatec_iIdUsuarioElimina;
			}
			set
			{
				this.aatec_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Aatec_dFechaElimina
		{
			get
			{
				return this.aatec_dFechaElimina;
			}
			set
			{
				this.aatec_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
