using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class AreaGestion_TipoExpediente_PretensionBE
	{

		public AreaGestion_TipoExpediente_PretensionBE()
		{
		}

		#region "Atributos"

		private int agtpc_iIdAreaGestion_TipoExpediente_Pretension;
		private int agtec_iIdAreaGestion_TipoExpediente;
		private int tablc_iIdTablaCodigoPretension;
		private int tablc_iIdCodigoPretension;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int agtpc_iIdUsuarioRegistra;
		private DateTime agtpc_dFechaRegistra;
		private int? agtpc_iIdUsuarioModifica;
		private DateTime? agtpc_dFechaModifica;
		private int? agtpc_iIdUsuarioElimina;
		private DateTime? agtpc_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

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

		public int Tablc_iIdTablaCodigoPretension
		{
			get
			{
				return this.tablc_iIdTablaCodigoPretension;
			}
			set
			{
				this.tablc_iIdTablaCodigoPretension=value;
			}
		}

		public int Tablc_iIdCodigoPretension
		{
			get
			{
				return this.tablc_iIdCodigoPretension;
			}
			set
			{
				this.tablc_iIdCodigoPretension=value;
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

		public int Agtpc_iIdUsuarioRegistra
		{
			get
			{
				return this.agtpc_iIdUsuarioRegistra;
			}
			set
			{
				this.agtpc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Agtpc_dFechaRegistra
		{
			get
			{
				return this.agtpc_dFechaRegistra;
			}
			set
			{
				this.agtpc_dFechaRegistra=value;
			}
		}

		public int? Agtpc_iIdUsuarioModifica
		{
			get
			{
				return this.agtpc_iIdUsuarioModifica;
			}
			set
			{
				this.agtpc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Agtpc_dFechaModifica
		{
			get
			{
				return this.agtpc_dFechaModifica;
			}
			set
			{
				this.agtpc_dFechaModifica=value;
			}
		}

		public int? Agtpc_iIdUsuarioElimina
		{
			get
			{
				return this.agtpc_iIdUsuarioElimina;
			}
			set
			{
				this.agtpc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Agtpc_dFechaElimina
		{
			get
			{
				return this.agtpc_dFechaElimina;
			}
			set
			{
				this.agtpc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
