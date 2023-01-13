using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE
	{

		public Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_FraccionamientoBE()
		{
		}

		#region "Atributos"

		private int eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento;
		private int eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial;
		private string eahfc_vNumeroCT;
		private string eahfc_vNumeroFile;
        private int tablc_iIdTablaCodigoDocumentoPago;
        private int tablc_iIdCodigoDocumentoPago;
		private string eahfc_vNumeroDocumento;
		private DateTime? eahfc_dFechaDocumento;
		private decimal eahfc_nMontoPago;
		private DateTime eahfc_dFechaPago;
		private int tablc_iIdTablaCodigoMoneda;
		private int tablc_iIdCodigoMoneda;
		private int ticac_iIdTipoCambio;
		private string eahfc_vCondicionPago;
		private decimal? eahfc_nMontoPagoSoles;
		private decimal? eahfc_nMontoPagoDolares;
        private int? patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago;
		private int tablc_iIdTablaCodigoEstadoPago;
		private int tablc_iIdCodigoEstadoPago;
		private string eahfc_vNumeroCarta;
		private DateTime? eahfc_dFechaCarta;
		private decimal? eahfc_nMontoCarta;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoRegistro;
		private int eahfc_iIdUsuarioRegistra;
		private DateTime eahfc_dFechaRegistra;
		private int? eahfc_iIdUsuarioModifica;
		private DateTime? eahfc_dFechaModifica;
		private int? eahfc_iIdUsuarioElimina;
		private DateTime? eahfc_dFechaElimina;
        private string eahfc_vEstadopago;
        private string eahfc_vMoneda;

		#endregion"Atributos"

		#region "Propiedades"

        public string Eahfc_vMoneda
        {
            get
            {
                return this.eahfc_vMoneda;
            }
            set
            {
                this.eahfc_vMoneda = value;
            }
        }

        public string Eahfc_vEstadopago
        {
            get
            {
                return this.eahfc_vEstadopago;
            }
            set
            {
                this.eahfc_vEstadopago = value;
            }
        }


		public int Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento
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

		public int Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial
		{
			get
			{
				return this.eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial;
			}
			set
			{
				this.eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial=value;
			}
		}

		public string Eahfc_vNumeroCT
		{
			get
			{
				return this.eahfc_vNumeroCT;
			}
			set
			{
				this.eahfc_vNumeroCT=value;
			}
		}

		public string Eahfc_vNumeroFile
		{
			get
			{
				return this.eahfc_vNumeroFile;
			}
			set
			{
				this.eahfc_vNumeroFile=value;
			}
		}

		public string Eahfc_vNumeroDocumento
		{
			get
			{
				return this.eahfc_vNumeroDocumento;
			}
			set
			{
				this.eahfc_vNumeroDocumento=value;
			}
		}

		public DateTime? Eahfc_dFechaDocumento
		{
			get
			{
				return this.eahfc_dFechaDocumento;
			}
			set
			{
				this.eahfc_dFechaDocumento=value;
			}
		}

		public decimal Eahfc_nMontoPago
		{
			get
			{
				return this.eahfc_nMontoPago;
			}
			set
			{
				this.eahfc_nMontoPago=value;
			}
		}

		public DateTime Eahfc_dFechaPago
		{
			get
			{
				return this.eahfc_dFechaPago;
			}
			set
			{
				this.eahfc_dFechaPago=value;
			}
		}

        public int Tablc_iIdTablaCodigoDocumentoPago
        {
            get
            {
                return this.tablc_iIdTablaCodigoDocumentoPago;
            }
            set
            {
                this.tablc_iIdTablaCodigoDocumentoPago = value;
            }
        }

        public int Tablc_iIdCodigoDocumentoPago
        {
            get
            {
                return this.tablc_iIdCodigoDocumentoPago;
            }
            set
            {
                this.tablc_iIdCodigoDocumentoPago = value;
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

		public string Eahfc_vCondicionPago
		{
			get
			{
				return this.eahfc_vCondicionPago;
			}
			set
			{
				this.eahfc_vCondicionPago=value;
			}
		}

		public decimal? Eahfc_nMontoPagoSoles
		{
			get
			{
				return this.eahfc_nMontoPagoSoles;
			}
			set
			{
				this.eahfc_nMontoPagoSoles=value;
			}
		}

		public decimal? Eahfc_nMontoPagoDolares
		{
			get
			{
				return this.eahfc_nMontoPagoDolares;
			}
			set
			{
				this.eahfc_nMontoPagoDolares=value;
			}
		}

        public int? Patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago
		{
			get
			{
                return this.patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago;
			}
			set
			{
                this.patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago = value;
			}
		}

		public int Tablc_iIdTablaCodigoEstadoPago
		{
			get
			{
				return this.tablc_iIdTablaCodigoEstadoPago;
			}
			set
			{
				this.tablc_iIdTablaCodigoEstadoPago=value;
			}
		}

		public int Tablc_iIdCodigoEstadoPago
		{
			get
			{
				return this.tablc_iIdCodigoEstadoPago;
			}
			set
			{
				this.tablc_iIdCodigoEstadoPago=value;
			}
		}

		public string Eahfc_vNumeroCarta
		{
			get
			{
				return this.eahfc_vNumeroCarta;
			}
			set
			{
				this.eahfc_vNumeroCarta=value;
			}
		}

		public DateTime? Eahfc_dFechaCarta
		{
			get
			{
				return this.eahfc_dFechaCarta;
			}
			set
			{
				this.eahfc_dFechaCarta=value;
			}
		}

		public decimal? Eahfc_nMontoCarta
		{
			get
			{
				return this.eahfc_nMontoCarta;
			}
			set
			{
				this.eahfc_nMontoCarta=value;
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

		public int Tablc_iIdCodigoRegistro
		{
			get
			{
				return this.tablc_iIdCodigoRegistro;
			}
			set
			{
				this.tablc_iIdCodigoRegistro=value;
			}
		}

		public int Eahfc_iIdUsuarioRegistra
		{
			get
			{
				return this.eahfc_iIdUsuarioRegistra;
			}
			set
			{
				this.eahfc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Eahfc_dFechaRegistra
		{
			get
			{
				return this.eahfc_dFechaRegistra;
			}
			set
			{
				this.eahfc_dFechaRegistra=value;
			}
		}

		public int? Eahfc_iIdUsuarioModifica
		{
			get
			{
				return this.eahfc_iIdUsuarioModifica;
			}
			set
			{
				this.eahfc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Eahfc_dFechaModifica
		{
			get
			{
				return this.eahfc_dFechaModifica;
			}
			set
			{
				this.eahfc_dFechaModifica=value;
			}
		}

		public int? Eahfc_iIdUsuarioElimina
		{
			get
			{
				return this.eahfc_iIdUsuarioElimina;
			}
			set
			{
				this.eahfc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Eahfc_dFechaElimina
		{
			get
			{
				return this.eahfc_dFechaElimina;
			}
			set
			{
				this.eahfc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"

	}

}
