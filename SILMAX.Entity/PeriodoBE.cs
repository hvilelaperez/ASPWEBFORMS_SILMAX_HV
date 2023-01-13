using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class PeriodoBE
	{

		public PeriodoBE()
		{
		}

		#region "Atributos"

		private int peric_iIdPeriodo;
		private string peric_vNombrePeriodo;
		private DateTime peric_dFechaInicioPeriodo;
		private DateTime peric_dFechaFinPeriodo;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private DateTime tablc_iIdCodigoEstadoRegistro;
		private int peric_iIdUsuarioRegistra;
		private DateTime peric_dFechaRegistra;
		private int? peric_iIdUsuarioModifica;
		private DateTime? peric_dFechaModifica;
		private int? peric_iIdUsuarioElimina;
		private DateTime? peric_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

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

		public string Peric_vNombrePeriodo
		{
			get
			{
				return this.peric_vNombrePeriodo;
			}
			set
			{
				this.peric_vNombrePeriodo=value;
			}
		}

		public DateTime Peric_dFechaInicioPeriodo
		{
			get
			{
				return this.peric_dFechaInicioPeriodo;
			}
			set
			{
				this.peric_dFechaInicioPeriodo=value;
			}
		}

		public DateTime Peric_dFechaFinPeriodo
		{
			get
			{
				return this.peric_dFechaFinPeriodo;
			}
			set
			{
				this.peric_dFechaFinPeriodo=value;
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

		public DateTime Tablc_iIdCodigoEstadoRegistro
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

		public int Peric_iIdUsuarioRegistra
		{
			get
			{
				return this.peric_iIdUsuarioRegistra;
			}
			set
			{
				this.peric_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Peric_dFechaRegistra
		{
			get
			{
				return this.peric_dFechaRegistra;
			}
			set
			{
				this.peric_dFechaRegistra=value;
			}
		}

		public int? Peric_iIdUsuarioModifica
		{
			get
			{
				return this.peric_iIdUsuarioModifica;
			}
			set
			{
				this.peric_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Peric_dFechaModifica
		{
			get
			{
				return this.peric_dFechaModifica;
			}
			set
			{
				this.peric_dFechaModifica=value;
			}
		}

		public int? Peric_iIdUsuarioElimina
		{
			get
			{
				return this.peric_iIdUsuarioElimina;
			}
			set
			{
				this.peric_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Peric_dFechaElimina
		{
			get
			{
				return this.peric_dFechaElimina;
			}
			set
			{
				this.peric_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
