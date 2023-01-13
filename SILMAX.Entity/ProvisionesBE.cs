using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class ProvisionesBE
	{

		public ProvisionesBE()
		{
		}

		#region "Atributos"

		private int prefc_iIdPrefactura;
		private int? eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;
		private int? eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento;
        private int? ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros;
        private int peatc_iIdPeriodo_AreaGestion_TipoExpediente;
        private int prefc_iPaquetePrefactura;
        private int tablc_iIdTablaCodigoPrefactura;
		private int tablc_iIdCodigoPrefactura;
        private decimal prefc_nMontoPrefatura;
        private DateTime? prefc_dFechaPrefactura;
		private int tablc_iIdTablaCodigoMoneda;
		private int tablc_iIdCodigoMoneda;
		private int ticac_iIdTipoCambio;
		private decimal? tablc_nMontoPrefacturaSoles;
		private decimal? tablc_nMontoPrefacturaDolares;
        private int tablc_iIdTablaCodigoEstadoPrefactura;
        private int tablc_iIdCodigoEstadoPrefactura;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int prefc_iIdUsuarioRegistra;
        private DateTime? prefc_dFechaRegistra;
		private int? prefc_iIdUsuarioModifica;
		private DateTime? prefc_dFechaModifica;
		private int? prefc_iIdUsuarioElimina;
		private DateTime? prefc_dFechaElimina;

        //Se agrego los campos para la consulta detalle
        private DateTime? peric_dFechaInicioPeriodo;
        private DateTime? peric_dFechaFinPeriodo;
        private string asesc_vNombreAsesor;
        private string peemc_vNombrePersonaEmpresa;
        private string abreviaturaMoneda;

        private int? tipoProceso; 
        private DateTime? peric_dFechaInicioN;
        private DateTime? peric_dFechaFinN;
        private int? asunto;
        private int? asesor;
        private string departamento;
        private string provincia;
        private string numExpediente;
        

		#endregion"Atributos"

		#region "Propiedades"

        public string NumExpediente
        {
            get
            {
                return this.numExpediente;
            }
            set
            {
                this.numExpediente = value;
            }
        }


        public string Provincia
        {
            get
            {
                return this.provincia;
            }
            set
            {
                this.provincia = value;
            }
        }


        public string Departamento
        {
            get
            {
                return this.departamento;
            }
            set
            {
                this.departamento = value;
            }
        }


        public int? Asesor
        {
            get
            {
                return this.asesor;
            }
            set
            {
                this.asesor = value;
            }
        }

        public int? Asunto
        {
            get
            {
                return this.asunto;
            }
            set
            {
                this.asunto = value;
            }
        }

        public DateTime? Peric_dFechaFinN
        {
            get
            {
                return this.peric_dFechaFinN;
            }
            set
            {
                this.peric_dFechaFinN = value;
            }
        }

        public DateTime? Peric_dFechaInicioN
        {
            get
            {
                return this.peric_dFechaInicioN;
            }
            set
            {
                this.peric_dFechaInicioN = value;
            }
        }

        public int? TipoProceso
        {
            get
            {
                return this.tipoProceso;
            }
            set
            {
                this.tipoProceso = value;
            }
        }

        public int Prefc_iIdPrefactura 
		{
			get
			{
				return this.prefc_iIdPrefactura;
			}
			set
			{
				this.prefc_iIdPrefactura=value;
			}
		}

		public int? Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
		{
			get
			{
				return this.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;
			}
			set
			{
				this.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal=value;
			}
		}

		public int? Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento
		{
			get
			{
				return this.eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento;
			}
			set
			{
				this.eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento=value;
			}
		}

        public int? Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros
        {
            get
            {
                return this.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros;
            }
            set
            {
                this.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros = value;
            }
        }

        public int Peatc_iIdPeriodo_AreaGestion_TipoExpediente
        {
            get
            {
                return this.peatc_iIdPeriodo_AreaGestion_TipoExpediente;
            }
            set
            {
                this.peatc_iIdPeriodo_AreaGestion_TipoExpediente = value;
            }
        }

        public int Prefc_iPaquetePrefactura
        {
            get
            {
                return this.prefc_iPaquetePrefactura;
            }
            set
            {
                this.prefc_iPaquetePrefactura = value;
            }
        }

		public int Tablc_iIdTablaCodigoPrefactura
		{
			get
			{
				return this.tablc_iIdTablaCodigoPrefactura;
			}
			set
			{
				this.tablc_iIdTablaCodigoPrefactura=value;
			}
		}

		public int Tablc_iIdCodigoPrefactura
		{
			get
			{
				return this.tablc_iIdCodigoPrefactura;
			}
			set
			{
				this.tablc_iIdCodigoPrefactura=value;
			}
		}

		public decimal Prefc_nMontoPrefatura
		{
			get
			{
				return this.prefc_nMontoPrefatura;
			}
			set
			{
				this.prefc_nMontoPrefatura=value;
			}
		}
        
        public DateTime? Prefc_dFechaPrefactura
        {
            get
            {
                return this.prefc_dFechaPrefactura;
            }
            set
            {
                this.prefc_dFechaPrefactura = value;
            }
        }

		public int Tablc_iIdTablaCodigoMoneda
		{
			get
			{
				return this.tablc_iIdTablaCodigoMoneda;
			}
			set
			{
				this.tablc_iIdTablaCodigoMoneda=value;
			}
		}

		public int Tablc_iIdCodigoMoneda
		{
			get
			{
				return this.tablc_iIdCodigoMoneda;
			}
			set
			{
				this.tablc_iIdCodigoMoneda=value;
			}
		}

		public int Ticac_iIdTipoCambio
		{
			get
			{
				return this.ticac_iIdTipoCambio;
			}
			set
			{
				this.ticac_iIdTipoCambio=value;
			}
		}

		public decimal? Tablc_nMontoPrefacturaSoles
		{
			get
			{
				return this.tablc_nMontoPrefacturaSoles;
			}
			set
			{
				this.tablc_nMontoPrefacturaSoles=value;
			}
		}

		public decimal? Tablc_nMontoPrefacturaDolares
		{
			get
			{
				return this.tablc_nMontoPrefacturaDolares;
			}
			set
			{
				this.tablc_nMontoPrefacturaDolares=value;
			}
		}

        public int Tablc_iIdTablaCodigoEstadoPrefactura
        {
            get
            {
                return this.tablc_iIdTablaCodigoEstadoPrefactura;
            }
            set
            {
                this.tablc_iIdTablaCodigoEstadoPrefactura = value;
            }
        }

        public int Tablc_iIdCodigoEstadoPrefactura
        {
            get
            {
                return this.tablc_iIdCodigoEstadoPrefactura;
            }
            set
            {
                this.tablc_iIdCodigoEstadoPrefactura = value;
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

		public int Prefc_iIdUsuarioRegistra
		{
			get
			{
				return this.prefc_iIdUsuarioRegistra;
			}
			set
			{
				this.prefc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime? Prefc_dFechaRegistra
		{
			get
			{
				return this.prefc_dFechaRegistra;
			}
			set
			{
				this.prefc_dFechaRegistra=value;
			}
		}

		public int? Prefc_iIdUsuarioModifica
		{
			get
			{
				return this.prefc_iIdUsuarioModifica;
			}
			set
			{
				this.prefc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Prefc_dFechaModifica
		{
			get
			{
				return this.prefc_dFechaModifica;
			}
			set
			{
				this.prefc_dFechaModifica=value;
			}
		}

		public int? Prefc_iIdUsuarioElimina
		{
			get
			{
				return this.prefc_iIdUsuarioElimina;
			}
			set
			{
				this.prefc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Prefc_dFechaElimina
		{
			get
			{
				return this.prefc_dFechaElimina;
			}
			set
			{
				this.prefc_dFechaElimina=value;
			}
		}

        public DateTime? Peric_dFechaInicioPeriodo
        {
            get
            {
                return this.peric_dFechaInicioPeriodo;
            }
            set
            {
                this.peric_dFechaInicioPeriodo = value;
            }
        }

        public DateTime? Peric_dFechaFinPeriodo
        {
            get
            {
                return this.peric_dFechaFinPeriodo;
            }
            set
            {
                this.peric_dFechaFinPeriodo = value;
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
                this.asesc_vNombreAsesor = value;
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
                this.peemc_vNombrePersonaEmpresa = value;
            }
        }

        public string AbreviaturaMoneda
        {
            get
            {
                return this.abreviaturaMoneda;
            }
            set
            {
                this.abreviaturaMoneda = value;
            }
        }

       
		#endregion "Propiedades"

	}

}
