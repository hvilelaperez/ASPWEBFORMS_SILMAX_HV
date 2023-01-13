using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class AreaGestion_TipoExpediente_GrupoEgresoBE
    {

        public AreaGestion_TipoExpediente_GrupoEgresoBE()
        {
        }

        #region "Atributos"

        private int atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int tablc_iIdTablaCodigoGrupoEgreso;
        private int tablc_iIdCodigoGrupoEgreso;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int atgec_iIdUsuarioRegistra;
        private DateTime atgec_dFechaRegistra;
        private int? atgec_iIdUsuarioModifica;
        private DateTime? atgec_dFechaModifica;
        private int? atgec_iIdUsuarioElimina;
        private DateTime? atgec_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso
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

        public int Tablc_iIdTablaCodigoGrupoEgreso
        {
            get
            {
                return this.tablc_iIdTablaCodigoGrupoEgreso;
            }
            set
            {
                this.tablc_iIdTablaCodigoGrupoEgreso = value;
            }
        }

        public int Tablc_iIdCodigoGrupoEgreso
        {
            get
            {
                return this.tablc_iIdCodigoGrupoEgreso;
            }
            set
            {
                this.tablc_iIdCodigoGrupoEgreso = value;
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

        public int Atgec_iIdUsuarioRegistra
        {
            get
            {
                return this.atgec_iIdUsuarioRegistra;
            }
            set
            {
                this.atgec_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Atgec_dFechaRegistra
        {
            get
            {
                return this.atgec_dFechaRegistra;
            }
            set
            {
                this.atgec_dFechaRegistra = value;
            }
        }

        public int? Atgec_iIdUsuarioModifica
        {
            get
            {
                return this.atgec_iIdUsuarioModifica;
            }
            set
            {
                this.atgec_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Atgec_dFechaModifica
        {
            get
            {
                return this.atgec_dFechaModifica;
            }
            set
            {
                this.atgec_dFechaModifica = value;
            }
        }

        public int? Atgec_iIdUsuarioElimina
        {
            get
            {
                return this.atgec_iIdUsuarioElimina;
            }
            set
            {
                this.atgec_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Atgec_dFechaElimina
        {
            get
            {
                return this.atgec_dFechaElimina;
            }
            set
            {
                this.atgec_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
