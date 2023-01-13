using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class AreaGestion_TipoExpediente_Evaluador_PeriodoBE
	{

		public AreaGestion_TipoExpediente_Evaluador_PeriodoBE()
		{
		}

		#region "Atributos"

		private int atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo;
		private int atevc_iIdAreaGestion_TipoExpediente_Evaluador;
		private int peric_iIdPeriodo;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int atepc_iIdUsuarioRegistra;
		private DateTime atepc_dFechaRegistra;
		private int? atepc_iIdUsuarioModifica;
		private DateTime? atepc_dFechaModifica;
		private int? atepc_iIdUsuarioElimina;
		private DateTime? atepc_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo
		{
			get
			{
				return this.atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo;
			}
			set
			{
				this.atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo=value;
			}
		}

		public int Atevc_iIdAreaGestion_TipoExpediente_Evaluador
		{
			get
			{
				return this.atevc_iIdAreaGestion_TipoExpediente_Evaluador;
			}
			set
			{
				this.atevc_iIdAreaGestion_TipoExpediente_Evaluador=value;
			}
		}

		public int Peric_iIdPeriodo
		{
			get
			{
				return this.peric_iIdPeriodo;
			}
			set
			{
				this.peric_iIdPeriodo=value;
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

		public int Atepc_iIdUsuarioRegistra
		{
			get
			{
				return this.atepc_iIdUsuarioRegistra;
			}
			set
			{
				this.atepc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Atepc_dFechaRegistra
		{
			get
			{
				return this.atepc_dFechaRegistra;
			}
			set
			{
				this.atepc_dFechaRegistra=value;
			}
		}

		public int? Atepc_iIdUsuarioModifica
		{
			get
			{
				return this.atepc_iIdUsuarioModifica;
			}
			set
			{
				this.atepc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Atepc_dFechaModifica
		{
			get
			{
				return this.atepc_dFechaModifica;
			}
			set
			{
				this.atepc_dFechaModifica=value;
			}
		}

		public int? Atepc_iIdUsuarioElimina
		{
			get
			{
				return this.atepc_iIdUsuarioElimina;
			}
			set
			{
				this.atepc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Atepc_dFechaElimina
		{
			get
			{
				return this.atepc_dFechaElimina;
			}
			set
			{
				this.atepc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
