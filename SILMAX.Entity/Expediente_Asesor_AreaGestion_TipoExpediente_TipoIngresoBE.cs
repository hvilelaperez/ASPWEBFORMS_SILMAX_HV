using System;
using SILMAX.Common;

namespace SILMAX.Entity
{

    [Serializable]
    public class Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE
    {

        public Expediente_Asesor_AreaGestion_TipoExpediente_TipoIngresoBE()
        {
        }

        #region "Atributos"

        private int ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;
        private int? eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;
        private int expec_iIdExpediente;
        private int? attic_iIdAreaGestion_TipoExpediente_TipoIngreso;
        private int tablc_iIdTablaCodigoDocumentoPago;
        private int tablc_iIdCodigoDocumentoPago;
        private string ettic_vNumeroDocumento;
        private decimal ettic_nMontoIngreso;
        private int ticac_iIdTipoCambio;
        private int tablc_iIdTablaCodigoMoneda;
        private int tablc_iIdCodigoMoneda;
        private decimal ettic_nMontoIngresoSoles;
        private decimal ettic_nMontoIngresoDolares;
        private DateTime ettic_dFechaIngreso;
        private DateTime? ettic_dFechaConsignacion;
        private DateTime? ettic_dFechaEndose;
        private DateTime? ettic_dFechaRecojoCertificado;
        private DateTime? ettic_dFechaDeposito;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int ettic_iIdUsuarioRegistra;
        private DateTime ettic_dFechaRegistra;
        private int? ettic_iIdUsuarioModifica;
        private DateTime? ettic_dFechaModifica;
        private int? ettic_iIdUsuarioElimina;
        private DateTime? ettic_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso
        {
            get
            {
                return this.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso;
            }
            set
            {
                this.ettic_iIdExpediente_Asesor_AreaGestion_TipoExpediente_TipoIngreso = value;
            }
        }

        public int? Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente
        {
            get
            {
                return this.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;
            }
            set
            {
                this.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = value;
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

        public int? Attic_iIdAreaGestion_TipoExpediente_TipoIngreso
        {
            get
            {
                return this.attic_iIdAreaGestion_TipoExpediente_TipoIngreso;
            }
            set
            {
                this.attic_iIdAreaGestion_TipoExpediente_TipoIngreso = value;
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

        public string Ettic_vNumeroDocumento
        {
            get
            {
                return this.ettic_vNumeroDocumento;
            }
            set
            {
                this.ettic_vNumeroDocumento = value;
            }
        }

        public decimal Ettic_nMontoIngreso
        {
            get
            {
                return this.ettic_nMontoIngreso;
            }
            set
            {
                this.ettic_nMontoIngreso = value;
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

        public decimal Ettic_nMontoIngresoSoles
        {
            get
            {
                return this.ettic_nMontoIngresoSoles;
            }
            set
            {
                this.ettic_nMontoIngresoSoles = value;
            }
        }

        public decimal Ettic_nMontoIngresoDolares
        {
            get
            {
                return this.ettic_nMontoIngresoDolares;
            }
            set
            {
                this.ettic_nMontoIngresoDolares = value;
            }
        }

        public DateTime Ettic_dFechaIngreso
        {
            get
            {
                return this.ettic_dFechaIngreso;
            }
            set
            {
                this.ettic_dFechaIngreso = value;
            }
        }

        public DateTime? Ettic_dFechaConsignacion
        {
            get
            {
                return this.ettic_dFechaConsignacion;
            }
            set
            {
                this.ettic_dFechaConsignacion = value;
            }
        }

        public DateTime? Ettic_dFechaEndose
        {
            get
            {
                return this.ettic_dFechaEndose;
            }
            set
            {
                this.ettic_dFechaEndose = value;
            }
        }

        public DateTime? Ettic_dFechaRecojoCertificado
        {
            get
            {
                return this.ettic_dFechaRecojoCertificado;
            }
            set
            {
                this.ettic_dFechaRecojoCertificado = value;
            }
        }

        public DateTime? Ettic_dFechaDeposito
        {
            get
            {
                return this.ettic_dFechaDeposito;
            }
            set
            {
                this.ettic_dFechaDeposito = value;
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

        public int Ettic_iIdUsuarioRegistra
        {
            get
            {
                return this.ettic_iIdUsuarioRegistra;
            }
            set
            {
                this.ettic_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Ettic_dFechaRegistra
        {
            get
            {
                return this.ettic_dFechaRegistra;
            }
            set
            {
                this.ettic_dFechaRegistra = value;
            }
        }

        public int? Ettic_iIdUsuarioModifica
        {
            get
            {
                return this.ettic_iIdUsuarioModifica;
            }
            set
            {
                this.ettic_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Ettic_dFechaModifica
        {
            get
            {
                return this.ettic_dFechaModifica;
            }
            set
            {
                this.ettic_dFechaModifica = value;
            }
        }

        public int? Ettic_iIdUsuarioElimina
        {
            get
            {
                return this.ettic_iIdUsuarioElimina;
            }
            set
            {
                this.ettic_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Ettic_dFechaElimina
        {
            get
            {
                return this.ettic_dFechaElimina;
            }
            set
            {
                this.ettic_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}