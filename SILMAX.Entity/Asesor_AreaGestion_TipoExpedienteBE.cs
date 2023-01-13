using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Asesor_AreaGestion_TipoExpedienteBE
    {

        public Asesor_AreaGestion_TipoExpedienteBE()
        {
        }

        #region "Atributos"

        private int aagtc_iIdAsesor_AreaGestion_TipoExpediente;
        private int? asesc_iIdAsesor;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int aagtc_iIdTablaCodigoEstadoRegistro;
        private int aagtc_iIdCodigoEstadoRegistro;
        private int aagtc_iIdUsuarioRegistra;
        private DateTime aagtc_dFechaRegistra;
        private int? aagtc_iIdUsuarioModifica;
        private DateTime? aagtc_dFechaModifica;
        private int? aagtc_iIdUsuarioElimina;
        private DateTime? aagtc_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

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

        public int? Asesc_iIdAsesor
        {
            get
            {
                return this.asesc_iIdAsesor;
            }
            set
            {
                this.asesc_iIdAsesor = value;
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

        public int Aagtc_iIdTablaCodigoEstadoRegistro
        {
            get
            {
                return this.aagtc_iIdTablaCodigoEstadoRegistro;
            }
            set
            {
                this.aagtc_iIdTablaCodigoEstadoRegistro = value;
            }
        }

        public int Aagtc_iIdCodigoEstadoRegistro
        {
            get
            {
                return this.aagtc_iIdCodigoEstadoRegistro;
            }
            set
            {
                this.aagtc_iIdCodigoEstadoRegistro = value;
            }
        }

        public int Aagtc_iIdUsuarioRegistra
        {
            get
            {
                return this.aagtc_iIdUsuarioRegistra;
            }
            set
            {
                this.aagtc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Aagtc_dFechaRegistra
        {
            get
            {
                return this.aagtc_dFechaRegistra;
            }
            set
            {
                this.aagtc_dFechaRegistra = value;
            }
        }

        public int? Aagtc_iIdUsuarioModifica
        {
            get
            {
                return this.aagtc_iIdUsuarioModifica;
            }
            set
            {
                this.aagtc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Aagtc_dFechaModifica
        {
            get
            {
                return this.aagtc_dFechaModifica;
            }
            set
            {
                this.aagtc_dFechaModifica = value;
            }
        }

        public int? Aagtc_iIdUsuarioElimina
        {
            get
            {
                return this.aagtc_iIdUsuarioElimina;
            }
            set
            {
                this.aagtc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Aagtc_dFechaElimina
        {
            get
            {
                return this.aagtc_dFechaElimina;
            }
            set
            {
                this.aagtc_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
