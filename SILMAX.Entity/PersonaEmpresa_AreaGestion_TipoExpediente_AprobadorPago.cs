using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class PersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPagoBE
    {

        public PersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPagoBE()
        {
        }

        #region "Atributos"

        private int patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int peemc_iIdPersonaEmpresa;
        private int tablc_iIdTablaCodigoEstadoAprobadorPago;
        private int tablc_iIdCodigoEstadoAprobadorPago;
        private int tablc_iITablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int patac_IIdUsuarioRegistra;
        private DateTime patac_dFechaRegistra;
        private int? patac_iIdUsuarioModifica;
        private DateTime? patac_dFechaModifica;
        private int? patac_iIdUsuarioElimina;
        private DateTime? patac_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Patac_iIdPersonaEmpresa_AreaGestion_TipoExpediente_AprobadorPago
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

        public int Agtec_iIdAreaGestion_TipoExpediente
        {
            get
            {
                return this.agtec_iIdAreaGestion_TipoExpediente;
            }
            set
            {
                this.agtec_iIdAreaGestion_TipoExpediente = value;
            }
        }

        public int Peemc_iIdPersonaEmpresa
        {
            get
            {
                return this.peemc_iIdPersonaEmpresa;
            }
            set
            {
                this.peemc_iIdPersonaEmpresa = value;
            }
        }

        public int Tablc_iIdTablaCodigoEstadoAprobadorPago
        {
            get
            {
                return this.tablc_iIdTablaCodigoEstadoAprobadorPago;
            }
            set
            {
                this.tablc_iIdTablaCodigoEstadoAprobadorPago = value;
            }
        }

        public int Tablc_iIdCodigoEstadoAprobadorPago
        {
            get
            {
                return this.tablc_iIdCodigoEstadoAprobadorPago;
            }
            set
            {
                this.tablc_iIdCodigoEstadoAprobadorPago = value;
            }
        }

        public int Tablc_iITablaCodigoEstadoRegistro
        {
            get
            {
                return this.tablc_iITablaCodigoEstadoRegistro;
            }
            set
            {
                this.tablc_iITablaCodigoEstadoRegistro = value;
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

        public int Patac_IIdUsuarioRegistra
        {
            get
            {
                return this.patac_IIdUsuarioRegistra;
            }
            set
            {
                this.patac_IIdUsuarioRegistra = value;
            }
        }

        public DateTime Patac_dFechaRegistra
        {
            get
            {
                return this.patac_dFechaRegistra;
            }
            set
            {
                this.patac_dFechaRegistra = value;
            }
        }

        public int? Patac_iIdUsuarioModifica
        {
            get
            {
                return this.patac_iIdUsuarioModifica;
            }
            set
            {
                this.patac_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Patac_dFechaModifica
        {
            get
            {
                return this.patac_dFechaModifica;
            }
            set
            {
                this.patac_dFechaModifica = value;
            }
        }

        public int? Patac_iIdUsuarioElimina
        {
            get
            {
                return this.patac_iIdUsuarioElimina;
            }
            set
            {
                this.patac_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Patac_dFechaElimina
        {
            get
            {
                return this.patac_dFechaElimina;
            }
            set
            {
                this.patac_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
