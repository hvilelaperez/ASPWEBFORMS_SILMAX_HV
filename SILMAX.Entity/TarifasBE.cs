using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class TarifasBE
    {

        public TarifasBE()
        {
        }

        #region "Atributos"

        private int taric_iIdTarifas;
        private int aagtc_iIdAsesor_AreaGestion_TipoExpediente;
        private int atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;
        private int? tablc_iIdTablaCodigoDocumentoPago;
        private int? tablc_iIdCodigoDocumentoPago;
        private int taric_nMontoTarifa;
        private DateTime taric_dFechaAcuerdoTarifa;
        private int tablc_iIdTablaCodigoMoneda;
        private int tablc_iIdCodigoMoneda;
        private int ticac_iIdTipoCambio;
        private decimal? taric_nMontoTarifaSoles;
        private decimal? taric_nMontoTarifaDolares;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int taric_iIdUsuarioRegistra;
        private DateTime taric_dFechaRegistra;
        private int? taric_iIdUsuarioModifica;
        private DateTime? taric_dFechaModifica;
        private int? taric_iIdUsuarioElimina;
        private DateTime? taric_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Taric_iIdTarifas
        {
            get
            {
                return this.taric_iIdTarifas;
            }
            set
            {
                this.taric_iIdTarifas = value;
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

        public int Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal
        {
            get
            {
                return this.atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;
            }
            set
            {
                this.atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal = value;
            }
        }

        public int? Tablc_iIdTablaCodigoDocumentoPago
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

        public int? Tablc_iIdCodigoDocumentoPago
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

        public int Taric_nMontoTarifa
        {
            get
            {
                return this.taric_nMontoTarifa;
            }
            set
            {
                this.taric_nMontoTarifa = value;
            }
        }

        public DateTime Taric_dFechaAcuerdoTarifa
        {
            get
            {
                return this.taric_dFechaAcuerdoTarifa;
            }
            set
            {
                this.taric_dFechaAcuerdoTarifa = value;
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
                this.tablc_iIdTablaCodigoMoneda = value;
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
                this.tablc_iIdCodigoMoneda = value;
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
                this.ticac_iIdTipoCambio = value;
            }
        }

        public decimal? Taric_nMontoTarifaSoles
        {
            get
            {
                return this.taric_nMontoTarifaSoles;
            }
            set
            {
                this.taric_nMontoTarifaSoles = value;
            }
        }

        public decimal? Taric_nMontoTarifaDolares
        {
            get
            {
                return this.taric_nMontoTarifaDolares;
            }
            set
            {
                this.taric_nMontoTarifaDolares = value;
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
                this.tablc_iIdTablaCodigoEstadoRegistro = value;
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
                this.tablc_iIdCodigoEstadoRegistro = value;
            }
        }

        public int Taric_iIdUsuarioRegistra
        {
            get
            {
                return this.taric_iIdUsuarioRegistra;
            }
            set
            {
                this.taric_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Taric_dFechaRegistra
        {
            get
            {
                return this.taric_dFechaRegistra;
            }
            set
            {
                this.taric_dFechaRegistra = value;
            }
        }

        public int? Taric_iIdUsuarioModifica
        {
            get
            {
                return this.taric_iIdUsuarioModifica;
            }
            set
            {
                this.taric_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Taric_dFechaModifica
        {
            get
            {
                return this.taric_dFechaModifica;
            }
            set
            {
                this.taric_dFechaModifica = value;
            }
        }

        public int? Taric_iIdUsuarioElimina
        {
            get
            {
                return this.taric_iIdUsuarioElimina;
            }
            set
            {
                this.taric_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Taric_dFechaElimina
        {
            get
            {
                return this.taric_dFechaElimina;
            }
            set
            {
                this.taric_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
