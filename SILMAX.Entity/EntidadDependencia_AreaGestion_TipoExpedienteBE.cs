using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class EntidadDependencia_AreaGestion_TipoExpedienteBE
    {

        public EntidadDependencia_AreaGestion_TipoExpedienteBE()
        {
        }

        #region "Atributos"

        private int eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int entic_iIdEntidadDependencia;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int eatec_iIdUsuarioRegistra;
        private DateTime eatec_dFechaRegistra;
        private int? eatec_iIdUsuarioModifica;
        private DateTime? eatec_dFechaModifica;
        private int? eatec_iIdUsuarioElimina;
        private DateTime? eatec_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente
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

        public int Entic_iIdEntidadDependencia
        {
            get
            {
                return this.entic_iIdEntidadDependencia;
            }
            set
            {
                this.entic_iIdEntidadDependencia = value;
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

        public int Eatec_iIdUsuarioRegistra
        {
            get
            {
                return this.eatec_iIdUsuarioRegistra;
            }
            set
            {
                this.eatec_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Eatec_dFechaRegistra
        {
            get
            {
                return this.eatec_dFechaRegistra;
            }
            set
            {
                this.eatec_dFechaRegistra = value;
            }
        }

        public int? Eatec_iIdUsuarioModifica
        {
            get
            {
                return this.eatec_iIdUsuarioModifica;
            }
            set
            {
                this.eatec_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Eatec_dFechaModifica
        {
            get
            {
                return this.eatec_dFechaModifica;
            }
            set
            {
                this.eatec_dFechaModifica = value;
            }
        }

        public int? Eatec_iIdUsuarioElimina
        {
            get
            {
                return this.eatec_iIdUsuarioElimina;
            }
            set
            {
                this.eatec_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Eatec_dFechaElimina
        {
            get
            {
                return this.eatec_dFechaElimina;
            }
            set
            {
                this.eatec_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
