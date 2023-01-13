using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class AreaGestion_TipoExpediente_LitiganteBE
    {

        public AreaGestion_TipoExpediente_LitiganteBE()
        {
        }

        #region "Atributos"

        private int atelc_iIdAreaGestion_TipoExpediente_Litigante;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int tablc_iIdTablaCodigoLitigante;
        private int tablc_iIdCodigoLitigante;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int atelc_iIdUsuarioRegistra;
        private DateTime atelc_dFechaRegistra;
        private int? atelc_iIdIdUsuarioModifica;
        private DateTime? atelc_dFechaModifica;
        private int? atelc_iIdUsuarioElimina;
        private DateTime? atelc_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Atelc_iIdAreaGestion_TipoExpediente_Litigante
        {
            get
            {
                return this.atelc_iIdAreaGestion_TipoExpediente_Litigante;
            }
            set
            {
                this.atelc_iIdAreaGestion_TipoExpediente_Litigante = value;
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

        public int Tablc_iIdTablaCodigoLitigante
        {
            get
            {
                return this.tablc_iIdTablaCodigoLitigante;
            }
            set
            {
                this.tablc_iIdTablaCodigoLitigante = value;
            }
        }

        public int Tablc_iIdCodigoLitigante
        {
            get
            {
                return this.tablc_iIdCodigoLitigante;
            }
            set
            {
                this.tablc_iIdCodigoLitigante = value;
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

        public int Atelc_iIdUsuarioRegistra
        {
            get
            {
                return this.atelc_iIdUsuarioRegistra;
            }
            set
            {
                this.atelc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Atelc_dFechaRegistra
        {
            get
            {
                return this.atelc_dFechaRegistra;
            }
            set
            {
                this.atelc_dFechaRegistra = value;
            }
        }

        public int? Atelc_iIdIdUsuarioModifica
        {
            get
            {
                return this.atelc_iIdIdUsuarioModifica;
            }
            set
            {
                this.atelc_iIdIdUsuarioModifica = value;
            }
        }

        public DateTime? Atelc_dFechaModifica
        {
            get
            {
                return this.atelc_dFechaModifica;
            }
            set
            {
                this.atelc_dFechaModifica = value;
            }
        }

        public int? Atelc_iIdUsuarioElimina
        {
            get
            {
                return this.atelc_iIdUsuarioElimina;
            }
            set
            {
                this.atelc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Atelc_dFechaElimina
        {
            get
            {
                return this.atelc_dFechaElimina;
            }
            set
            {
                this.atelc_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
