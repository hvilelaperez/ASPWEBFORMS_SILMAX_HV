using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE
	{

		public AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE()
		{
		}

		#region "Atributos"

		private int atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;
		private int atmec_iIdAreaGestion_TipoExpediente_ModalidadEgreso;
		private int tablc_iIdTablaCodigoTipoEgreso;
		private int tablc_iIdCodigoTipoEgreso;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int atmtc_iIdUsuarioRegistra;
		private DateTime atmtc_dFechaRegistra;
		private int? atmtc_iIdUsuarioModifica;
		private DateTime? atmtc_dFechaModifica;
		private int? atmtc_iIdUsuarioElimina;
		private DateTime? atmtc_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
		{
			get
			{
				return this.atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;
			}
			set
			{
				this.atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso=value;
			}
		}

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

		public int Tablc_iIdTablaCodigoTipoEgreso
		{
			get
			{
				return this.tablc_iIdTablaCodigoTipoEgreso;
			}
			set
			{
				this.tablc_iIdTablaCodigoTipoEgreso=value;
			}
		}

		public int Tablc_iIdCodigoTipoEgreso
		{
			get
			{
				return this.tablc_iIdCodigoTipoEgreso;
			}
			set
			{
				this.tablc_iIdCodigoTipoEgreso=value;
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

		public int Atmtc_iIdUsuarioRegistra
		{
			get
			{
				return this.atmtc_iIdUsuarioRegistra;
			}
			set
			{
				this.atmtc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Atmtc_dFechaRegistra
		{
			get
			{
				return this.atmtc_dFechaRegistra;
			}
			set
			{
				this.atmtc_dFechaRegistra=value;
			}
		}

		public int? Atmtc_iIdUsuarioModifica
		{
			get
			{
				return this.atmtc_iIdUsuarioModifica;
			}
			set
			{
				this.atmtc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Atmtc_dFechaModifica
		{
			get
			{
				return this.atmtc_dFechaModifica;
			}
			set
			{
				this.atmtc_dFechaModifica=value;
			}
		}

		public int? Atmtc_iIdUsuarioElimina
		{
			get
			{
				return this.atmtc_iIdUsuarioElimina;
			}
			set
			{
				this.atmtc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Atmtc_dFechaElimina
		{
			get
			{
				return this.atmtc_dFechaElimina;
			}
			set
			{
				this.atmtc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
