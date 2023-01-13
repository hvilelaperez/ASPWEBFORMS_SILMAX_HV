using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class AreaGestion_TipoExpediente_MedidaCautelarBE
	{

		public AreaGestion_TipoExpediente_MedidaCautelarBE()
		{
		}

		#region "Atributos"

		private int atmcc_iIdAreaGestion_TipoExpediente_MedidaCautelar;
		private int agtec_iIdAreaGestion_TipoExpediente;
		private int tablc_iIdTablaCodigoMedidaCautelar;
		private int tablc_iIdCodigoMedidaCautelar;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int atmcc_iIdUsuarioRegistra;
		private DateTime atmcc_dFechaRegistra;
		private int? atmcc_iIdUsuarioModifica;
		private DateTime? atmcc_dFechaModifica;
		private int? atmcc_iIdUsuarioElimina;
		private DateTime? atmcc_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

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

		public int Tablc_iIdTablaCodigoMedidaCautelar
		{
			get
			{
				return this.tablc_iIdTablaCodigoMedidaCautelar;
			}
			set
			{
				this.tablc_iIdTablaCodigoMedidaCautelar=value;
			}
		}

		public int Tablc_iIdCodigoMedidaCautelar
		{
			get
			{
				return this.tablc_iIdCodigoMedidaCautelar;
			}
			set
			{
				this.tablc_iIdCodigoMedidaCautelar=value;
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

		public int Atmcc_iIdUsuarioRegistra
		{
			get
			{
				return this.atmcc_iIdUsuarioRegistra;
			}
			set
			{
				this.atmcc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Atmcc_dFechaRegistra
		{
			get
			{
				return this.atmcc_dFechaRegistra;
			}
			set
			{
				this.atmcc_dFechaRegistra=value;
			}
		}

		public int? Atmcc_iIdUsuarioModifica
		{
			get
			{
				return this.atmcc_iIdUsuarioModifica;
			}
			set
			{
				this.atmcc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Atmcc_dFechaModifica
		{
			get
			{
				return this.atmcc_dFechaModifica;
			}
			set
			{
				this.atmcc_dFechaModifica=value;
			}
		}

		public int? Atmcc_iIdUsuarioElimina
		{
			get
			{
				return this.atmcc_iIdUsuarioElimina;
			}
			set
			{
				this.atmcc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Atmcc_dFechaElimina
		{
			get
			{
				return this.atmcc_dFechaElimina;
			}
			set
			{
				this.atmcc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
