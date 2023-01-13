using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE
    {

        public Expediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgresoBE()
        {
        }

        #region "Atributos"

        private int eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;
        private int expec_iIdExpediente;
        private int atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;
        private int? tablc_iIdTablaCodigoViaPago;
        private int? tablc_iIdCodigoViaPago;
        private int? tablc_iIdTablaCodigoDocumentoPago;
        private int? tablc_iIdCodigoDocumentoPago;
        private string eamec_vNumeroDocumento;
        private decimal? eamec_nMontoEgreso;
        private int? tablc_iIdTablaCodigoMoneda;
        private int? tablc_iIdCodigoMoneda;
        private int tablc_iIdTablaCodigoEstadoPago;
        private int tablc_iIdCodigoEstadoPago;
        private DateTime? eamec_dFechaLiquidacionPago;
        private int ticac_iIdTipoCambio;
        private decimal? eamec_nMontoEgresoSoles;
        private decimal? eamec_nMontoEgresoDolares;
        private string eamec_vChequeEmitidoA;
        private DateTime? eamec_dFechaChequeEmitido;
        private string eamec_vObservacionEgreso;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int eamec_iIdUsuarioRegistra;
        private DateTime eamec_dFechaRegistra;
        private int? eamec_iIdUsuarioModifica;
        private DateTime? eamec_dFechaModifica;
        private int? eamec_iIdUsuarioElimina;
        private DateTime? eamec_dFechaElimina;
        private int? tablc_iIdTablaCodigoUIT;
        private int? tablc_iIdCodigoUIT;
        private decimal? eamec_nPorcentajeUIT;
        private DateTime? eamec_dFechaEgreso;
        private int? tablc_iIdTablaCodigoFormaPago;
        private int? tablc_iIdCodigoFormaPago;
        private int? eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;
        private int? atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso;
        private int? atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa;
        private int? agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto;

        #endregion"Atributos"

        #region "Propiedades"

        public int Eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
        {
            get
            {
                return this.eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;
            }
            set
            {
                this.eamec_iIdExpediente_AreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = value;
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
                this.expec_iIdExpediente = value;
            }
        }

        public int Atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso
        {
            get
            {
                return this.atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso;
            }
            set
            {
                this.atmtc_iIdAreaGestion_TipoExpediente_ModalidadEgreso_TipoEgreso = value;
            }
        }

        public int? Tablc_iIdTablaCodigoViaPago
        {
            get
            {
                return this.tablc_iIdTablaCodigoViaPago;
            }
            set
            {
                this.tablc_iIdTablaCodigoViaPago = value;
            }
        }

        public int? Tablc_iIdCodigoViaPago
        {
            get
            {
                return this.tablc_iIdCodigoViaPago;
            }
            set
            {
                this.tablc_iIdCodigoViaPago = value;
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

        public string Eamec_vNumeroDocumento
        {
            get
            {
                return this.eamec_vNumeroDocumento;
            }
            set
            {
                this.eamec_vNumeroDocumento = value;
            }
        }

        public decimal? Eamec_nMontoEgreso
        {
            get
            {
                return this.eamec_nMontoEgreso;
            }
            set
            {
                this.eamec_nMontoEgreso = value;
            }
        }

        public int? Tablc_iIdTablaCodigoMoneda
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

        public int? Tablc_iIdCodigoMoneda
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

        public int Tablc_iIdTablaCodigoEstadoPago
        {
            get
            {
                return this.tablc_iIdTablaCodigoEstadoPago;
            }
            set
            {
                this.tablc_iIdTablaCodigoEstadoPago = value;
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
                this.tablc_iIdCodigoEstadoPago = value;
            }
        }

        public DateTime? Eamec_dFechaLiquidacionPago
        {
            get
            {
                return this.eamec_dFechaLiquidacionPago;
            }
            set
            {
                this.eamec_dFechaLiquidacionPago = value;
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

        public decimal? Eamec_nMontoEgresoSoles
        {
            get
            {
                return this.eamec_nMontoEgresoSoles;
            }
            set
            {
                this.eamec_nMontoEgresoSoles = value;
            }
        }

        public decimal? Eamec_nMontoEgresoDolares
        {
            get
            {
                return this.eamec_nMontoEgresoDolares;
            }
            set
            {
                this.eamec_nMontoEgresoDolares = value;
            }
        }

        public string Eamec_vChequeEmitidoA
        {
            get
            {
                return this.eamec_vChequeEmitidoA;
            }
            set
            {
                this.eamec_vChequeEmitidoA = value;
            }
        }

        public DateTime? Eamec_dFechaChequeEmitido
        {
            get
            {
                return this.eamec_dFechaChequeEmitido;
            }
            set
            {
                this.eamec_dFechaChequeEmitido = value;
            }
        }

        public string Eamec_vObservacionEgreso
        {
            get
            {
                return this.eamec_vObservacionEgreso;
            }
            set
            {
                this.eamec_vObservacionEgreso = value;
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

        public int Eamec_iIdUsuarioRegistra
        {
            get
            {
                return this.eamec_iIdUsuarioRegistra;
            }
            set
            {
                this.eamec_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Eamec_dFechaRegistra
        {
            get
            {
                return this.eamec_dFechaRegistra;
            }
            set
            {
                this.eamec_dFechaRegistra = value;
            }
        }

        public int? Eamec_iIdUsuarioModifica
        {
            get
            {
                return this.eamec_iIdUsuarioModifica;
            }
            set
            {
                this.eamec_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Eamec_dFechaModifica
        {
            get
            {
                return this.eamec_dFechaModifica;
            }
            set
            {
                this.eamec_dFechaModifica = value;
            }
        }

        public int? Eamec_iIdUsuarioElimina
        {
            get
            {
                return this.eamec_iIdUsuarioElimina;
            }
            set
            {
                this.eamec_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Eamec_dFechaElimina
        {
            get
            {
                return this.eamec_dFechaElimina;
            }
            set
            {
                this.eamec_dFechaElimina = value;
            }
        }

        public int? Tablc_iIdTablaCodigoUIT
        {
            get
            {
                return this.tablc_iIdTablaCodigoUIT;
            }
            set
            {
                this.tablc_iIdTablaCodigoUIT = value;
            }
        }

        public int? Tablc_iIdCodigoUIT
        {
            get
            {
                return this.tablc_iIdCodigoUIT;
            }
            set
            {
                this.tablc_iIdCodigoUIT = value;
            }
        }

        public decimal? Eamec_nPorcentajeUIT
        {
            get
            {
                return this.eamec_nPorcentajeUIT;
            }
            set
            {
                this.eamec_nPorcentajeUIT = value;
            }
        }

        public DateTime? Eamec_dFechaEgreso
        {
            get
            {
                return this.eamec_dFechaEgreso;
            }
            set
            {
                this.eamec_dFechaEgreso = value;
            }
        }

        public int? Tablc_iIdTablaCodigoFormaPago
        {
            get
            {
                return this.tablc_iIdTablaCodigoFormaPago;
            }
            set
            {
                this.tablc_iIdTablaCodigoFormaPago = value;
            }
        }

        public int? Tablc_iIdCodigoFormaPago
        {
            get
            {
                return this.tablc_iIdCodigoFormaPago;
            }
            set
            {
                this.tablc_iIdCodigoFormaPago = value;
            }
        }

        public int? Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente
        {
            get
            {
                return this.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;
            }
            set
            {
                this.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente = value;
            }
        }

        public int? Atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso
        {
            get
            {
                return this.atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso;
            }
            set
            {
                this.atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso = value;
            }
        }

        public int? Atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa
        {
            get
            {
                return this.atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa;
            }
            set
            {
                this.atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa = value;
            }
        }

        public int? Agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto
        {
            get
            {
                return this.agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto;
            }
            set
            {
                this.agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto = value;
            }
        }

        #endregion "Propiedades"

    }

}
