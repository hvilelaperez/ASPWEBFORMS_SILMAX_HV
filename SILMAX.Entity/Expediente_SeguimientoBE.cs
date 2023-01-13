using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class Expediente_SeguimientoBE
	{

		public Expediente_SeguimientoBE()
		{
		}

		#region "Atributos"

		private int exsec_iIdExpediente_Seguimiento;
		private int expec_iIdExpediente;
		private DateTime exsec_dFechaSeguimiento;
		private string exsec_vDescripcionSeguimiento;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int exsec_iIdUsuarioRegistra;
		private DateTime exsec_dFechaRegistra;
		private int? exsec_iIdUsuarioModifica;
		private DateTime? exsec_dFechaModifica;
		private int? exsec_iIdUsuarioElimina;
		private DateTime? exsec_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Exsec_iIdExpediente_Seguimiento
		{
			get
			{
				return this.exsec_iIdExpediente_Seguimiento;
			}
			set
			{
				this.exsec_iIdExpediente_Seguimiento=value;
			}
		}

		public int Expec_iIdExpediente
		{
			get
			{
				return this.expec_iIdExpediente;
			}
			set
			{
				this.expec_iIdExpediente=value;
			}
		}

		public DateTime Exsec_dFechaSeguimiento
		{
			get
			{
				return this.exsec_dFechaSeguimiento;
			}
			set
			{
				this.exsec_dFechaSeguimiento=value;
			}
		}

		public string Exsec_vDescripcionSeguimiento
		{
			get
			{
				return this.exsec_vDescripcionSeguimiento;
			}
			set
			{
				this.exsec_vDescripcionSeguimiento=value;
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

		public int Exsec_iIdUsuarioRegistra
		{
			get
			{
				return this.exsec_iIdUsuarioRegistra;
			}
			set
			{
				this.exsec_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Exsec_dFechaRegistra
		{
			get
			{
				return this.exsec_dFechaRegistra;
			}
			set
			{
				this.exsec_dFechaRegistra=value;
			}
		}

		public int? Exsec_iIdUsuarioModifica
		{
			get
			{
				return this.exsec_iIdUsuarioModifica;
			}
			set
			{
				this.exsec_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Exsec_dFechaModifica
		{
			get
			{
				return this.exsec_dFechaModifica;
			}
			set
			{
				this.exsec_dFechaModifica=value;
			}
		}

		public int? Exsec_iIdUsuarioElimina
		{
			get
			{
				return this.exsec_iIdUsuarioElimina;
			}
			set
			{
				this.exsec_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Exsec_dFechaElimina
		{
			get
			{
				return this.exsec_dFechaElimina;
			}
			set
			{
				this.exsec_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
