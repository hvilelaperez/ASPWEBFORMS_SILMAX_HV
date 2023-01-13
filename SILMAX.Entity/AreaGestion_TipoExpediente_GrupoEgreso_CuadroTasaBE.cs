using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class AreaGestion_TipoExpediente_GrupoEgreso_CuadroTasaBE
    {

        public AreaGestion_TipoExpediente_GrupoEgreso_CuadroTasaBE()
        {
        }

        #region "Atributos"

        private int atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa;
        private int atgec_iIdAreaGestion_TipoExpediente_GrupoEgreso;
        private int tablc_iIdTablaCodigoCuadroTasa;
        private int tablc_iIdCodigoCuadroTasa;
        private int tablc_iIdTablaCodigoEstadoResgitro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int atgcc_iIdUsuarioRegistra;
        private DateTime atgcc_dFechaRegistra;
        private int? atgcc_iIdUsuarioModifica;
        private DateTime? atgcc_dFechaModifica;
        private int? atgcc_iIdUsuarioElimina;
        private DateTime? atgcc_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa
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

        public int Tablc_iIdTablaCodigoCuadroTasa
        {
            get
            {
                return this.tablc_iIdTablaCodigoCuadroTasa;
            }
            set
            {
                this.tablc_iIdTablaCodigoCuadroTasa = value;
            }
        }

        public int Tablc_iIdCodigoCuadroTasa
        {
            get
            {
                return this.tablc_iIdCodigoCuadroTasa;
            }
            set
            {
                this.tablc_iIdCodigoCuadroTasa = value;
            }
        }

        public int Tablc_iIdTablaCodigoEstadoResgitro
        {
            get
            {
                return this.tablc_iIdTablaCodigoEstadoResgitro;
            }
            set
            {
                this.tablc_iIdTablaCodigoEstadoResgitro = value;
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

        public int Atgcc_iIdUsuarioRegistra
        {
            get
            {
                return this.atgcc_iIdUsuarioRegistra;
            }
            set
            {
                this.atgcc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Atgcc_dFechaRegistra
        {
            get
            {
                return this.atgcc_dFechaRegistra;
            }
            set
            {
                this.atgcc_dFechaRegistra = value;
            }
        }

        public int? Atgcc_iIdUsuarioModifica
        {
            get
            {
                return this.atgcc_iIdUsuarioModifica;
            }
            set
            {
                this.atgcc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Atgcc_dFechaModifica
        {
            get
            {
                return this.atgcc_dFechaModifica;
            }
            set
            {
                this.atgcc_dFechaModifica = value;
            }
        }

        public int? Atgcc_iIdUsuarioElimina
        {
            get
            {
                return this.atgcc_iIdUsuarioElimina;
            }
            set
            {
                this.atgcc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Atgcc_dFechaElimina
        {
            get
            {
                return this.atgcc_dFechaElimina;
            }
            set
            {
                this.atgcc_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
