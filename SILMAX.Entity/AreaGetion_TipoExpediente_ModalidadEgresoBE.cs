using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class AreaGetion_TipoExpediente_ModalidadEgresoBE
	{

		public AreaGetion_TipoExpediente_ModalidadEgresoBE()
		{
		}

		#region "Atributos"

		private int atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso;
		private int agtec_iIdAreaGestion_TipoExpediente;
		private int tablc_iIdTablaCodigoModalidadEgreso;
		private int tablc_iIdCodigoModalidadEgreso;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int atmec_iIdUsuarioRegistra;
		private DateTime atmec_dFechaRegistra;
		private int? atmec_iIdUsuarioModifica;
		private DateTime? atmec_dFechaModifica;
		private int? atmec_iIdUsarioElimina;
		private DateTime? atmec_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso
		{
			get
			{
				return this.atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso;
			}
			set
			{
				this.atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso=value;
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

		public int Tablc_iIdTablaCodigoModalidadEgreso
		{
			get
			{
				return this.tablc_iIdTablaCodigoModalidadEgreso;
			}
			set
			{
				this.tablc_iIdTablaCodigoModalidadEgreso=value;
			}
		}

		public int Tablc_iIdCodigoModalidadEgreso
		{
			get
			{
				return this.tablc_iIdCodigoModalidadEgreso;
			}
			set
			{
				this.tablc_iIdCodigoModalidadEgreso=value;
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

		public int Atmec_iIdUsuarioRegistra
		{
			get
			{
				return this.atmec_iIdUsuarioRegistra;
			}
			set
			{
				this.atmec_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Atmec_dFechaRegistra
		{
			get
			{
				return this.atmec_dFechaRegistra;
			}
			set
			{
				this.atmec_dFechaRegistra=value;
			}
		}

		public int? Atmec_iIdUsuarioModifica
		{
			get
			{
				return this.atmec_iIdUsuarioModifica;
			}
			set
			{
				this.atmec_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Atmec_dFechaModifica
		{
			get
			{
				return this.atmec_dFechaModifica;
			}
			set
			{
				this.atmec_dFechaModifica=value;
			}
		}

		public int? Atmec_iIdUsarioElimina
		{
			get
			{
				return this.atmec_iIdUsarioElimina;
			}
			set
			{
				this.atmec_iIdUsarioElimina=value;
			}
		}

		public DateTime? Atmec_dFechaElimina
		{
			get
			{
				return this.atmec_dFechaElimina;
			}
			set
			{
				this.atmec_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
