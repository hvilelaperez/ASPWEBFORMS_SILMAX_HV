using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Expediente_Asesor_AreaGestion_TipoExpedienteBE
    {

        public Expediente_Asesor_AreaGestion_TipoExpedienteBE()
        {
        }

        #region "Atributos"

        private int eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;
        private int? expec_iIdExpediente;
        private int aagtc_iIdAsesor_AreaGestion_TipoExpediente;
        private string eaatc_vNombreAbogado;
        private int tablc_iIdTablaCodigoTipoAsesor;
        private int tablc_iIdCodigoTipoAsesor;
        private int tablc_iIdTablaCodigoEstadoExpedienteAsesor;
        private int tablc_iIdCodigoEstadoExpedienteAsesor;
        private DateTime eaatc_dFechaEncargoAsesor;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int eaatc_iIdUsuarioRegistra;
        private DateTime eaatc_dFechaRegistra;
        private int? eaatc_iIdUsuarioModifica;
        private DateTime? eaatc_dFechaModifica;
        private int? eaatc_iIdUsuarioElimina;
        private DateTime? eaatc_dFechaElimina;
        private string eaatc_dFechaEncargoAsesorNumerico;
        private int? tablc_iIdTablaCodigoTipoPagoAsesor;
        private int? tablc_iIdCodigoTipoPagoAsesor;

        #endregion"Atributos"

        #region "Propiedades"

        public int Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente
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

        public int? Expec_iIdExpediente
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

        public string Eaatc_vNombreAbogado
        {
            get
            {
                return this.eaatc_vNombreAbogado;
            }
            set
            {
                this.eaatc_vNombreAbogado = value;
            }
        }

        public int Tablc_iIdTablaCodigoTipoAsesor
        {
            get
            {
                return this.tablc_iIdTablaCodigoTipoAsesor;
            }
            set
            {
                this.tablc_iIdTablaCodigoTipoAsesor = value;
            }
        }

        public int Tablc_iIdCodigoTipoAsesor
        {
            get
            {
                return this.tablc_iIdCodigoTipoAsesor;
            }
            set
            {
                this.tablc_iIdCodigoTipoAsesor = value;
            }
        }

        public int Tablc_iIdTablaCodigoEstadoExpedienteAsesor
        {
            get
            {
                return this.tablc_iIdTablaCodigoEstadoExpedienteAsesor;
            }
            set
            {
                this.tablc_iIdTablaCodigoEstadoExpedienteAsesor = value;
            }
        }

        public int Tablc_iIdCodigoEstadoExpedienteAsesor
        {
            get
            {
                return this.tablc_iIdCodigoEstadoExpedienteAsesor;
            }
            set
            {
                this.tablc_iIdCodigoEstadoExpedienteAsesor = value;
            }
        }

        public DateTime Eaatc_dFechaEncargoAsesor
        {
            get
            {
                return this.eaatc_dFechaEncargoAsesor;
            }
            set
            {
                this.eaatc_dFechaEncargoAsesor = value;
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

        public int Eaatc_iIdUsuarioRegistra
        {
            get
            {
                return this.eaatc_iIdUsuarioRegistra;
            }
            set
            {
                this.eaatc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Eaatc_dFechaRegistra
        {
            get
            {
                return this.eaatc_dFechaRegistra;
            }
            set
            {
                this.eaatc_dFechaRegistra = value;
            }
        }

        public int? Eaatc_iIdUsuarioModifica
        {
            get
            {
                return this.eaatc_iIdUsuarioModifica;
            }
            set
            {
                this.eaatc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Eaatc_dFechaModifica
        {
            get
            {
                return this.eaatc_dFechaModifica;
            }
            set
            {
                this.eaatc_dFechaModifica = value;
            }
        }

        public int? Eaatc_iIdUsuarioElimina
        {
            get
            {
                return this.eaatc_iIdUsuarioElimina;
            }
            set
            {
                this.eaatc_iIdUsuarioElimina = value;
            }
        }
        
        public DateTime? Eaatc_dFechaElimina
        {
            get
            {
                return this.eaatc_dFechaElimina;
            }
            set
            {
                this.eaatc_dFechaElimina = value;
            }
        }

        public string Eaatc_dFechaEncargoAsesorNumerico
        {
            get
            {
                return this.eaatc_dFechaEncargoAsesorNumerico;
            }
            set
            {
                this.eaatc_dFechaEncargoAsesorNumerico = value;
            }
        }
        public int? Tablc_iIdTablaCodigoTipoPagoAsesor
        {
            get
            {
                return this.tablc_iIdTablaCodigoTipoPagoAsesor;
            }
            set
            {
                this.tablc_iIdTablaCodigoTipoPagoAsesor = value;
            }
        }
        public int? Tablc_iIdCodigoTipoPagoAsesor
        {
            get
            {
                return this.tablc_iIdCodigoTipoPagoAsesor;
            }
            set
            {
                this.tablc_iIdCodigoTipoPagoAsesor = value;
            }
        }
        #endregion "Propiedades"

    }

}
