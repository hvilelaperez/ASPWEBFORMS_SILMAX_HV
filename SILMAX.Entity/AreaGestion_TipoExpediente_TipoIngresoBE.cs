using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class AreaGestion_TipoExpediente_TipoIngresoBE
    {

        public AreaGestion_TipoExpediente_TipoIngresoBE()
        {
        }

        #region "Atributos"

        private int attic_iIdAreaGestion_TipoExpediente_TipoIngreso;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int tablc_iIdTablaCodigoTipoIngreso;
        private int tablc_iIdCodigoTipoIngreso;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int attic_iIdUsuarioRegistra;
        private DateTime attic_dFechaRegistra;
        private int? attic_iIdUsuarioModifica;
        private DateTime? attic_dFechaModifica;
        private int? attic_iIdUsuarioElimina;
        private DateTime? attic_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Attic_iIdAreaGestion_TipoExpediente_TipoIngreso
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

        public int Tablc_iIdTablaCodigoTipoIngreso
        {
            get
            {
                return this.tablc_iIdTablaCodigoTipoIngreso;
            }
            set
            {
                this.tablc_iIdTablaCodigoTipoIngreso = value;
            }
        }

        public int Tablc_iIdCodigoTipoIngreso
        {
            get
            {
                return this.tablc_iIdCodigoTipoIngreso;
            }
            set
            {
                this.tablc_iIdCodigoTipoIngreso = value;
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

        public int Attic_iIdUsuarioRegistra
        {
            get
            {
                return this.attic_iIdUsuarioRegistra;
            }
            set
            {
                this.attic_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Attic_dFechaRegistra
        {
            get
            {
                return this.attic_dFechaRegistra;
            }
            set
            {
                this.attic_dFechaRegistra = value;
            }
        }

        public int? Attic_iIdUsuarioModifica
        {
            get
            {
                return this.attic_iIdUsuarioModifica;
            }
            set
            {
                this.attic_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Attic_dFechaModifica
        {
            get
            {
                return this.attic_dFechaModifica;
            }
            set
            {
                this.attic_dFechaModifica = value;
            }
        }

        public int? Attic_iIdUsuarioElimina
        {
            get
            {
                return this.attic_iIdUsuarioElimina;
            }
            set
            {
                this.attic_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Attic_dFechaElimina
        {
            get
            {
                return this.attic_dFechaElimina;
            }
            set
            {
                this.attic_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
