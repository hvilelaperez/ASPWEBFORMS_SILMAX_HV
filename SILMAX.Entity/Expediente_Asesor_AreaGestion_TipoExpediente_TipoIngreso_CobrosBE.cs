using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE
    {

        public Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_CobrosBE()
        {
        }

		#region "Atributos"

		private int ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros;
		private int ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;
		private decimal ettcc_nMontoPago;
		private DateTime ettcc_dFechaVencimiento;
		private DateTime? ettcc_dFechaPago;
		private int tablc_iIdTablaCodigoDocumentoPago;
		private int tablc_iIdCodigoDocumentoPago;
		private string ettcc_vNumeroDocumento;
		private int ticac_iIdTipoCambio;
		private int tablc_iIdTablaCodigoMoneda;
		private int tablc_iIdCodigoMoneda;
		private string ettcc_vNumeroAbono;
		private int tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int ettcc_iIdUsuarioRegistra;
		private DateTime ettcc_dFechaRegistra;
		private int? ettcc_iIdUsuarioModifica;
		private DateTime? ettcc_dFechaModifica;
		private int? ettcc_iIdUsuarioElimina;
		private DateTime? ettcc_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

		public int Ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros
		{
			get
			{
				return this.ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros;
			}
			set
			{
				this.ettcc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso_Cobros=value;
			}
		}

		public int Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso
		{
			get
			{
				return this.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;
			}
			set
			{
				this.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso=value;
			}
		}

		public decimal Ettcc_nMontoPago
		{
			get
			{
				return this.ettcc_nMontoPago;
			}
			set
			{
				this.ettcc_nMontoPago=value;
			}
		}

		public DateTime Ettcc_dFechaVencimiento
		{
			get
			{
				return this.ettcc_dFechaVencimiento;
			}
			set
			{
				this.ettcc_dFechaVencimiento=value;
			}
		}

		public DateTime? Ettcc_dFechaPago
		{
			get
			{
				return this.ettcc_dFechaPago;
			}
			set
			{
				this.ettcc_dFechaPago=value;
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
				this.tablc_iIdTablaCodigoDocumentoPago=value;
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
				this.tablc_iIdCodigoDocumentoPago=value;
			}
		}

		public string Ettcc_vNumeroDocumento
		{
			get
			{
				return this.ettcc_vNumeroDocumento;
			}
			set
			{
				this.ettcc_vNumeroDocumento=value;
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

		public string Ettcc_vNumeroAbono
		{
			get
			{
				return this.ettcc_vNumeroAbono;
			}
			set
			{
				this.ettcc_vNumeroAbono=value;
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

		public int Ettcc_iIdUsuarioRegistra
		{
			get
			{
				return this.ettcc_iIdUsuarioRegistra;
			}
			set
			{
				this.ettcc_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Ettcc_dFechaRegistra
		{
			get
			{
				return this.ettcc_dFechaRegistra;
			}
			set
			{
				this.ettcc_dFechaRegistra=value;
			}
		}

		public int? Ettcc_iIdUsuarioModifica
		{
			get
			{
				return this.ettcc_iIdUsuarioModifica;
			}
			set
			{
				this.ettcc_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Ettcc_dFechaModifica
		{
			get
			{
				return this.ettcc_dFechaModifica;
			}
			set
			{
				this.ettcc_dFechaModifica=value;
			}
		}

		public int? Ettcc_iIdUsuarioElimina
		{
			get
			{
				return this.ettcc_iIdUsuarioElimina;
			}
			set
			{
				this.ettcc_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Ettcc_dFechaElimina
		{
			get
			{
				return this.ettcc_dFechaElimina;
			}
			set
			{
				this.ettcc_dFechaElimina=value;
			}
		}

		#endregion "Propiedades"


    }
}
