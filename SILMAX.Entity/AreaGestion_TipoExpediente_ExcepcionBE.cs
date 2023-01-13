using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class AreaGestion_TipoExpediente_ExcepcionBE
	{

		public AreaGestion_TipoExpediente_ExcepcionBE()
		{
		}

		#region "Atributos"

		private int ateec_iIdAreaGestion_TipoExpediente_Excepcion;
		private int agtec_iIdAreaGestion_TipoExpediente;
		private int tablc_iIdTablaCodigoExcepcion;
		private int tablc_iIdCodigoExcepcion;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int ateec_iIdUsuarioRegistra;
		private DateTime ateec_dFechaRegistra;
		private int? ateec_iIdUsuarioModifica;
		private DateTime? ateec_dFechaModifica;
		private int? ateec_iIdUsuarioElimina;
		private DateTime? ateec_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Ateec_iIdAreaGestion_TipoExpediente_Excepcion
		{
			get
			{
				return this.ateec_iIdAreaGestion_TipoExpediente_Excepcion;
			}
			set
			{
				this.ateec_iIdAreaGestion_TipoExpediente_Excepcion=value;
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

		public int Tablc_iIdTablaCodigoExcepcion
		{
			get
			{
				return this.tablc_iIdTablaCodigoExcepcion;
			}
			set
			{
				this.tablc_iIdTablaCodigoExcepcion=value;
			}
		}

		public int Tablc_iIdCodigoExcepcion
		{
			get
			{
				return this.tablc_iIdCodigoExcepcion;
			}
			set
			{
				this.tablc_iIdCodigoExcepcion=value;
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

		public int Ateec_iIdUsuarioRegistra
		{
			get
			{
				return this.ateec_iIdUsuarioRegistra;
			}
			set
			{
				this.ateec_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Ateec_dFechaRegistra
		{
			get
			{
				return this.ateec_dFechaRegistra;
			}
			set
			{
				this.ateec_dFechaRegistra=value;
			}
		}

		public int? Ateec_iIdUsuarioModifica
		{
			get
			{
				return this.ateec_iIdUsuarioModifica;
			}
			set
			{
				this.ateec_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Ateec_dFechaModifica
		{
			get
			{
				return this.ateec_dFechaModifica;
			}
			set
			{
				this.ateec_dFechaModifica=value;
			}
		}

		public int? Ateec_iIdUsuarioElimina
		{
			get
			{
				return this.ateec_iIdUsuarioElimina;
			}
			set
			{
				this.ateec_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Ateec_dFechaElimina
		{
			get
			{
				return this.ateec_dFechaElimina;
			}
			set
			{
				this.ateec_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
