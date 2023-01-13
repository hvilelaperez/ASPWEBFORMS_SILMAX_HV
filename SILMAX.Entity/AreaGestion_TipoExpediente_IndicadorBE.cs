using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class AreaGestion_TipoExpediente_IndicadorBE
	{

		public AreaGestion_TipoExpediente_IndicadorBE()
		{
		}

		#region "Atributos"

		private int aatic_iIdAreaGestion_TipoExpediente_Indicador;
		private int indic_iIdIndicador;
		private int agtec_iIdAreaGestion_TipoExpediente;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iidCodigoEstadoRegistro;
		private int aatic_iIdUsuarioRegistra;
		private DateTime aatic_dFechaRegistra;
		private int? aatic_iIdUsuarioModifica;
		private DateTime? aatic_dFechaModifica;
		private int? aatic_iIdUsuarioElimina;
		private DateTime? aatic_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Aatic_iIdAreaGestion_TipoExpediente_Indicador
		{
			get
			{
				return this.aatic_iIdAreaGestion_TipoExpediente_Indicador;
			}
			set
			{
				this.aatic_iIdAreaGestion_TipoExpediente_Indicador=value;
			}
		}

		public int Indic_iIdIndicador
		{
			get
			{
				return this.indic_iIdIndicador;
			}
			set
			{
				this.indic_iIdIndicador=value;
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

		public int Tablc_iidCodigoEstadoRegistro
		{
			get
			{
				return this.tablc_iidCodigoEstadoRegistro;
			}
			set
			{
				this.tablc_iidCodigoEstadoRegistro=value;
			}
		}

		public int Aatic_iIdUsuarioRegistra
		{
			get
			{
				return this.aatic_iIdUsuarioRegistra;
			}
			set
			{
				this.aatic_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Aatic_dFechaRegistra
		{
			get
			{
				return this.aatic_dFechaRegistra;
			}
			set
			{
				this.aatic_dFechaRegistra=value;
			}
		}

		public int? Aatic_iIdUsuarioModifica
		{
			get
			{
				return this.aatic_iIdUsuarioModifica;
			}
			set
			{
				this.aatic_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Aatic_dFechaModifica
		{
			get
			{
				return this.aatic_dFechaModifica;
			}
			set
			{
				this.aatic_dFechaModifica=value;
			}
		}

		public int? Aatic_iIdUsuarioElimina
		{
			get
			{
				return this.aatic_iIdUsuarioElimina;
			}
			set
			{
				this.aatic_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Aatic_dFechaElimina
		{
			get
			{
				return this.aatic_dFechaElimina;
			}
			set
			{
				this.aatic_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
