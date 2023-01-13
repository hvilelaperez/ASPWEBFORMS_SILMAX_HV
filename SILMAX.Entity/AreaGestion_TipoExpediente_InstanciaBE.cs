using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class AreaGestion_TipoExpediente_InstanciaBE
    {

        public AreaGestion_TipoExpediente_InstanciaBE()
        {
        }

        #region "Atributos"

        private int ateic_iIdAreaGestion_TipoExpediente_Instancia;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int tablc_iIdTablaCodigoInstancia;
        private int tablc_iIdCodigoInstancia;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int ateic_iIdUsuarioRegistra;
        private DateTime ateic_dFechaRegistra;
        private int? ateic_iIdUsuarioModifica;
        private DateTime? ateic_dFechaModifica;
        private int? ateic_iIdUsuarioElimina;
        private DateTime? ateic_dFechaElimina;
        private int? tablc_iIdTablaCodigoNivelInstancia;
        private int? tablc_iIdCodigoNivelInstancia;

        #endregion"Atributos"

        #region "Propiedades"

        public int Ateic_iIdAreaGestion_TipoExpediente_Instancia
        {
            get
            {
                return this.ateic_iIdAreaGestion_TipoExpediente_Instancia;
            }
            set
            {
                this.ateic_iIdAreaGestion_TipoExpediente_Instancia = value;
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

        public int Tablc_iIdTablaCodigoInstancia
        {
            get
            {
                return this.tablc_iIdTablaCodigoInstancia;
            }
            set
            {
                this.tablc_iIdTablaCodigoInstancia = value;
            }
        }

        public int Tablc_iIdCodigoInstancia
        {
            get
            {
                return this.tablc_iIdCodigoInstancia;
            }
            set
            {
                this.tablc_iIdCodigoInstancia = value;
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

        public int Ateic_iIdUsuarioRegistra
        {
            get
            {
                return this.ateic_iIdUsuarioRegistra;
            }
            set
            {
                this.ateic_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Ateic_dFechaRegistra
        {
            get
            {
                return this.ateic_dFechaRegistra;
            }
            set
            {
                this.ateic_dFechaRegistra = value;
            }
        }

        public int? Ateic_iIdUsuarioModifica
        {
            get
            {
                return this.ateic_iIdUsuarioModifica;
            }
            set
            {
                this.ateic_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Ateic_dFechaModifica
        {
            get
            {
                return this.ateic_dFechaModifica;
            }
            set
            {
                this.ateic_dFechaModifica = value;
            }
        }

        public int? Ateic_iIdUsuarioElimina
        {
            get
            {
                return this.ateic_iIdUsuarioElimina;
            }
            set
            {
                this.ateic_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Ateic_dFechaElimina
        {
            get
            {
                return this.ateic_dFechaElimina;
            }
            set
            {
                this.ateic_dFechaElimina = value;
            }
        }

        public int? Tablc_iIdTablaCodigoNivelInstancia
        {
            get
            {
                return this.tablc_iIdTablaCodigoNivelInstancia;
            }
            set
            {
                this.tablc_iIdTablaCodigoNivelInstancia = value;
            }
        }

        public int? Tablc_iIdCodigoNivelInstancia
        {
            get
            {
                return this.tablc_iIdCodigoNivelInstancia;
            }
            set
            {
                this.tablc_iIdCodigoNivelInstancia = value;
            }
        }

        #endregion "Propiedades"

    }

}
