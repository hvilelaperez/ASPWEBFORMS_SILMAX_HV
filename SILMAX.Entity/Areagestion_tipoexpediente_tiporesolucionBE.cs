using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Areagestion_Tipoexpediente_TiporesolucionBE
    {

        public Areagestion_Tipoexpediente_TiporesolucionBE()
        {
        }

        #region "Atributos"

        private int attrc_iIdAreaGestion_TipoExpediente_TipoResolucion;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int tablc_iIdTablaCodigoTipoResolucion;
        private int tablc_iIdCodigoTipoResolucion;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int attrc_iIdUsuarioRegistra;
        private DateTime attrc_dFechaRegistra;
        private int? attrc_iIdUsuarioModifica;
        private DateTime? attrc_dFechaModifica;
        private int? attrc_iIdUsuarioElimina;
        private DateTime? attrc_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Attrc_iIdAreaGestion_TipoExpediente_TipoResolucion
        {
            get
            {
                return this.attrc_iIdAreaGestion_TipoExpediente_TipoResolucion;
            }
            set
            {
                this.attrc_iIdAreaGestion_TipoExpediente_TipoResolucion = value;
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

        public int Tablc_iIdTablaCodigoTipoResolucion
        {
            get
            {
                return this.tablc_iIdTablaCodigoTipoResolucion;
            }
            set
            {
                this.tablc_iIdTablaCodigoTipoResolucion = value;
            }
        }

        public int Tablc_iIdCodigoTipoResolucion
        {
            get
            {
                return this.tablc_iIdCodigoTipoResolucion;
            }
            set
            {
                this.tablc_iIdCodigoTipoResolucion = value;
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

        public int Attrc_iIdUsuarioRegistra
        {
            get
            {
                return this.attrc_iIdUsuarioRegistra;
            }
            set
            {
                this.attrc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Attrc_dFechaRegistra
        {
            get
            {
                return this.attrc_dFechaRegistra;
            }
            set
            {
                this.attrc_dFechaRegistra = value;
            }
        }

        public int? Attrc_iIdUsuarioModifica
        {
            get
            {
                return this.attrc_iIdUsuarioModifica;
            }
            set
            {
                this.attrc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Attrc_dFechaModifica
        {
            get
            {
                return this.attrc_dFechaModifica;
            }
            set
            {
                this.attrc_dFechaModifica = value;
            }
        }

        public int? Attrc_iIdUsuarioElimina
        {
            get
            {
                return this.attrc_iIdUsuarioElimina;
            }
            set
            {
                this.attrc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Attrc_dFechaElimina
        {
            get
            {
                return this.attrc_dFechaElimina;
            }
            set
            {
                this.attrc_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
