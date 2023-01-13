
using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class PersonaEmpresaBE
	{

		public PersonaEmpresaBE()
		{
		}

		#region "Atributos"

		private int peemc_iIdPersonaEmpresa;
		private int? peemc_iIdPersonaEmpresaEmpleado;
		private string peemc_vNombrePersonaEmpresa;
		private int? tablc_iIdTablaCodigoDocumentoIdentidad;
		private int? tablc_iIdCodigoDocumentoIdentidad;
		private string peemc_vNumeroDocumentoIdentidad;
		private string peemc_vNumeroCodigoCIP;
		private DateTime? peemc_dFechaIngresoEmpleado;
		private DateTime? peemc_dFechaCeseEmpleado;
		private int? peemc_iIndPersonaEmpleadoSindicato;
		private int tablc_iIdTablaCodigoPersonaEmpresa;
		private int tablc_iIdCodigoPersonaEmpresa;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int peemc_iIdUsuarioRegistra;
		private DateTime peemc_dFechaRegistra;
		private int? peemc_iIdUsuarioModifica;
		private DateTime? peemc_dFechaModifica;
		private int? peemc_iIdUsuarioElimina;
		private DateTime? peemc_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Peemc_iIdPersonaEmpresa
		{
			get
			{
				return this.peemc_iIdPersonaEmpresa;
			}
			set
			{
				this.peemc_iIdPersonaEmpresa=value;
			}
		}

		public int? Peemc_iIdPersonaEmpresaEmpleado
		{
			get
			{
				return this.peemc_iIdPersonaEmpresaEmpleado;
			}
			set
			{
				this.peemc_iIdPersonaEmpresaEmpleado=value;
			}
		}

		public string Peemc_vNombrePersonaEmpresa
		{
			get
			{
				return this.peemc_vNombrePersonaEmpresa;
			}
			set
			{
				this.peemc_vNombrePersonaEmpresa=value;
			}
		}

		public int? Tablc_iIdTablaCodigoDocumentoIdentidad
		{
			get
			{
				return this.tablc_iIdTablaCodigoDocumentoIdentidad;
			}
			set
			{
				this.tablc_iIdTablaCodigoDocumentoIdentidad=value;
			}
		}

		public int? Tablc_iIdCodigoDocumentoIdentidad
		{
			get
			{
				return this.tablc_iIdCodigoDocumentoIdentidad;
			}
			set
			{
				this.tablc_iIdCodigoDocumentoIdentidad=value;
			}
		}

		public string Peemc_vNumeroDocumentoIdentidad
		{
			get
			{
				return this.peemc_vNumeroDocumentoIdentidad;
			}
			set
			{
				this.peemc_vNumeroDocumentoIdentidad=value;
			}
		}

		public string Peemc_vNumeroCodigoCIP
		{
			get
			{
				return this.peemc_vNumeroCodigoCIP;
			}
			set
			{
				this.peemc_vNumeroCodigoCIP=value;
			}
		}

		public DateTime? Peemc_dFechaIngresoEmpleado
		{
			get
			{
				return this.peemc_dFechaIngresoEmpleado;
			}
			set
			{
				this.peemc_dFechaIngresoEmpleado=value;
			}
		}

		public DateTime? Peemc_dFechaCeseEmpleado
		{
			get
			{
				return this.peemc_dFechaCeseEmpleado;
			}
			set
			{
				this.peemc_dFechaCeseEmpleado=value;
			}
		}

		public int? Peemc_iIndPersonaEmpleadoSindicato
		{
			get
			{
				return this.peemc_iIndPersonaEmpleadoSindicato;
			}
			set
			{
				this.peemc_iIndPersonaEmpleadoSindicato=value;
			}
		}

		public int Tablc_iIdTablaCodigoPersonaEmpresa
		{
			get
			{
				return this.tablc_iIdTablaCodigoPersonaEmpresa;
			}
			set
			{
				this.tablc_iIdTablaCodigoPersonaEmpresa=value;
			}
		}

		public int Tablc_iIdCodigoPersonaEmpresa
		{
			get
			{
				return this.tablc_iIdCodigoPersonaEmpresa;
			}
			set
			{
				this.tablc_iIdCodigoPersonaEmpresa=value;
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

		public int Peemc_iIdUsuarioRegistra
		{
			get
			{
				return this.peemc_iIdUsuarioRegistra;
			}
			set
			{
				this.peemc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Peemc_dFechaRegistra
		{
			get
			{
				return this.peemc_dFechaRegistra;
			}
			set
			{
				this.peemc_dFechaRegistra=value;
			}
		}

		public int? Peemc_iIdUsuarioModifica
		{
			get
			{
				return this.peemc_iIdUsuarioModifica;
			}
			set
			{
				this.peemc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Peemc_dFechaModifica
		{
			get
			{
				return this.peemc_dFechaModifica;
			}
			set
			{
				this.peemc_dFechaModifica=value;
			}
		}

		public int? Peemc_iIdUsuarioElimina
		{
			get
			{
				return this.peemc_iIdUsuarioElimina;
			}
			set
			{
				this.peemc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Peemc_dFechaElimina
		{
			get
			{
				return this.peemc_dFechaElimina;
			}
			set
			{
				this.peemc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
