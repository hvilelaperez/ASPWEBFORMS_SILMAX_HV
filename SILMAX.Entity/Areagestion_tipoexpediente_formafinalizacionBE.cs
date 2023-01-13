using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Areagestion_Tipoexpediente_FormafinalizacionBE
    {

        public Areagestion_Tipoexpediente_FormafinalizacionBE()
        {
        }

        #region "Atributos"

        private int atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int tablc_iIdTablaCodigoFormaFinalizacion;
        private int tablc_iIdCodigoFormaFinalizacion;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int atffc_iIdUsuarioRegistra;
        private DateTime atffc_dFechaRegistra;
        private int? atffc_iIdUsuarioModifica;
        private DateTime? atffc_dFechaModifica;
        private int? atffc_iIdUsuarioElimina;
        private DateTime? atffc_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion
        {
            get
            {
                return this.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion;
            }
            set
            {
                this.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion = value;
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

        public int Tablc_iIdTablaCodigoFormaFinalizacion
        {
            get
            {
                return this.tablc_iIdTablaCodigoFormaFinalizacion;
            }
            set
            {
                this.tablc_iIdTablaCodigoFormaFinalizacion = value;
            }
        }

        public int Tablc_iIdCodigoFormaFinalizacion
        {
            get
            {
                return this.tablc_iIdCodigoFormaFinalizacion;
            }
            set
            {
                this.tablc_iIdCodigoFormaFinalizacion = value;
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

        public int Atffc_iIdUsuarioRegistra
        {
            get
            {
                return this.atffc_iIdUsuarioRegistra;
            }
            set
            {
                this.atffc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Atffc_dFechaRegistra
        {
            get
            {
                return this.atffc_dFechaRegistra;
            }
            set
            {
                this.atffc_dFechaRegistra = value;
            }
        }

        public int? Atffc_iIdUsuarioModifica
        {
            get
            {
                return this.atffc_iIdUsuarioModifica;
            }
            set
            {
                this.atffc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Atffc_dFechaModifica
        {
            get
            {
                return this.atffc_dFechaModifica;
            }
            set
            {
                this.atffc_dFechaModifica = value;
            }
        }

        public int? Atffc_iIdUsuarioElimina
        {
            get
            {
                return this.atffc_iIdUsuarioElimina;
            }
            set
            {
                this.atffc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Atffc_dFechaElimina
        {
            get
            {
                return this.atffc_dFechaElimina;
            }
            set
            {
                this.atffc_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
