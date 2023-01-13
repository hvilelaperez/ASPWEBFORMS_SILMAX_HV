using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class AsesorBE
	{

		public AsesorBE()
		{
		}

		#region "Atributos"

		private int asesc_iIdAsesor;
		private string asesc_vNombreAsesor;
		private string asesc_vDireccionAsesor;
		private string asesc_vTelefonoAsesor;
		private string asesc_vRucAsesor;
		private string regic_vIdRegion;
		private string ubigc_vIdDepartamento;
		private string ubigc_vIdProvincia;
		private string ubigc_vIdDistrito;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int asesc_iIdUsuarioRegistra;
		private DateTime asesc_dFechaRegistra;
		private int? asesc_iIdUsuarioModifica;
		private DateTime? asesc_dFechaModifica;
		private int? asesc_iIdUsuarioElimina;
		private DateTime? asesc_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Asesc_iIdAsesor
		{
			get
			{
				return this.asesc_iIdAsesor;
			}
			set
			{
				this.asesc_iIdAsesor=value;
			}
		}

		public string Asesc_vNombreAsesor
		{
			get
			{
				return this.asesc_vNombreAsesor;
			}
			set
			{
				this.asesc_vNombreAsesor=value;
			}
		}

		public string Asesc_vDireccionAsesor
		{
			get
			{
				return this.asesc_vDireccionAsesor;
			}
			set
			{
				this.asesc_vDireccionAsesor=value;
			}
		}

		public string Asesc_vTelefonoAsesor
		{
			get
			{
				return this.asesc_vTelefonoAsesor;
			}
			set
			{
				this.asesc_vTelefonoAsesor=value;
			}
		}

		public string Asesc_vRucAsesor
		{
			get
			{
				return this.asesc_vRucAsesor;
			}
			set
			{
				this.asesc_vRucAsesor=value;
			}
		}

		public string Regic_vIdRegion
		{
			get
			{
				return this.regic_vIdRegion;
			}
			set
			{
				this.regic_vIdRegion=value;
			}
		}

		public string Ubigc_vIdDepartamento
		{
			get
			{
				return this.ubigc_vIdDepartamento;
			}
			set
			{
				this.ubigc_vIdDepartamento=value;
			}
		}

		public string Ubigc_vIdProvincia
		{
			get
			{
				return this.ubigc_vIdProvincia;
			}
			set
			{
				this.ubigc_vIdProvincia=value;
			}
		}

		public string Ubigc_vIdDistrito
		{
			get
			{
				return this.ubigc_vIdDistrito;
			}
			set
			{
				this.ubigc_vIdDistrito=value;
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

		public int Asesc_iIdUsuarioRegistra
		{
			get
			{
				return this.asesc_iIdUsuarioRegistra;
			}
			set
			{
				this.asesc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Asesc_dFechaRegistra
		{
			get
			{
				return this.asesc_dFechaRegistra;
			}
			set
			{
				this.asesc_dFechaRegistra=value;
			}
		}

		public int? Asesc_iIdUsuarioModifica
		{
			get
			{
				return this.asesc_iIdUsuarioModifica;
			}
			set
			{
				this.asesc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Asesc_dFechaModifica
		{
			get
			{
				return this.asesc_dFechaModifica;
			}
			set
			{
				this.asesc_dFechaModifica=value;
			}
		}

		public int? Asesc_iIdUsuarioElimina
		{
			get
			{
				return this.asesc_iIdUsuarioElimina;
			}
			set
			{
				this.asesc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Asesc_dFechaElimina
		{
			get
			{
				return this.asesc_dFechaElimina;
			}
			set
			{
				this.asesc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
