using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class IndicadorBE
	{

		public IndicadorBE()
		{
		}

		#region "Atributos"

		private int indic_iIdIndicador;
		private string indic_vNombreIndicador;
		private int? tablc_iIdTablaCodigoEstadoRegistro;
		private int tablc_iIdCodigoEstadoRegistro;
		private int indic_iIdUsuarioRegistra;
		private DateTime indic_dFechaRegistra;
		private int? indic_iIdUsuarioModifica;
		private DateTime? indic_dFechaModifica;
		private int? indic_iIdUsuarioElimina;
		private DateTime? indic_dFechaElimina;

        //Nuevos 
        private int atipc_iPesoEvaluacion;
        private int atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo;
        private int aatic_iIdAreaGestion_TipoExpediente_Indicador;
        private int peatc_iIdPeriodo_AreaGestion_TipoExpediente;
        private int aagtc_iIdAsesor_AreaGestion_TipoExpediente;
        private int atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo;
        private decimal monto1;
        private decimal monto2;
        private decimal monto3;
        private decimal monto4;
        private decimal monto5;
        private decimal monto6;

        private decimal monto;

		#endregion"Atributos"

		#region "Propiedades"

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

        public decimal Monto
        {
            get
            {
                return this.monto;
            }
            set
            {
                this.monto = value;
            }
        }


		public string Indic_vNombreIndicador
		{
			get
			{
				return this.indic_vNombreIndicador;
			}
			set
			{
				this.indic_vNombreIndicador=value;
			}
		}

		public int? Tablc_iIdTablaCodigoEstadoRegistro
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

		public int Indic_iIdUsuarioRegistra
		{
			get
			{
				return this.indic_iIdUsuarioRegistra;
			}
			set
			{
				this.indic_iIdUsuarioRegistra=value;
			}
		}

		public DateTime Indic_dFechaRegistra
		{
			get
			{
				return this.indic_dFechaRegistra;
			}
			set
			{
				this.indic_dFechaRegistra=value;
			}
		}

		public int? Indic_iIdUsuarioModifica
		{
			get
			{
				return this.indic_iIdUsuarioModifica;
			}
			set
			{
				this.indic_iIdUsuarioModifica=value;
			}
		}

		public DateTime? Indic_dFechaModifica
		{
			get
			{
				return this.indic_dFechaModifica;
			}
			set
			{
				this.indic_dFechaModifica=value;
			}
		}

		public int? Indic_iIdUsuarioElimina
		{
			get
			{
				return this.indic_iIdUsuarioElimina;
			}
			set
			{
				this.indic_iIdUsuarioElimina=value;
			}
		}

		public DateTime? Indic_dFechaElimina
		{
			get
			{
				return this.indic_dFechaElimina;
			}
			set
			{
				this.indic_dFechaElimina=value;
			}
		}

        public int Atipc_iPesoEvaluacion
        {
            get
            {
                return this.atipc_iPesoEvaluacion;
            }
            set
            {
                this.atipc_iPesoEvaluacion = value;
            }
        }

        public int Atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo
        {
            get
            {
                return this.atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo;
            }
            set
            {
                this.atipc_iIdAreaGestion_TipoExpediente_Indicador_Periodo = value;
            }
        }

        public int Aatic_iIdAreaGestion_TipoExpediente_Indicador
        {
            get
            {
                return this.aatic_iIdAreaGestion_TipoExpediente_Indicador;
            }
            set
            {
                this.aatic_iIdAreaGestion_TipoExpediente_Indicador = value;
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

        public int Aagtc_iIdAsesor_AreaGestion_TipoExpediente
        {
            get
            {
                return this.aagtc_iIdAsesor_AreaGestion_TipoExpediente;
            }
            set
            {
                this.aagtc_iIdAsesor_AreaGestion_TipoExpediente = value;
            }
        }

        public decimal Monto1
        {
            get
            {
                return this.monto1;
            }
            set
            {
                this.monto1 = value;
            }
        }

        public decimal Monto2
        {
            get
            {
                return this.monto2;
            }
            set
            {
                this.monto2 = value;
            }
        }

        public decimal Monto3
        {
            get
            {
                return this.monto3;
            }
            set
            {
                this.monto3 = value;
            }
        }

        public decimal Monto4
        {
            get
            {
                return this.monto4;
            }
            set
            {
                this.monto4 = value;
            }
        }

        public decimal Monto5
        {
            get
            {
                return this.monto5;
            }
            set
            {
                this.monto5 = value;
            }
        }

        public decimal Monto6
        {
            get
            {
                return this.monto6;
            }
            set
            {
                this.monto6 = value;
            }
        }

        public int Atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo
        {
            get
            {
                return this.atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo;
            }
            set
            {
                this.atepc_iIdAreaGestion_TipoExpediente_Evaluador_Periodo = value;
            }
        }

		#endregion "Propiedades"

	}

}
