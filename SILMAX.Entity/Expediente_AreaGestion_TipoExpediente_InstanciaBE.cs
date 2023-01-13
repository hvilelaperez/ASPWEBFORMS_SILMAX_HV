using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Expediente_AreaGestion_TipoExpediente_InstanciaBE
    {

        public Expediente_AreaGestion_TipoExpediente_InstanciaBE()
        {
        }

        #region "Atributos"

        private int eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia;
        private int expec_iIdExpediente;
        private int ateic_iIdAreaGestion_TipoExpediente_Instancia;
        private int tablc_iIdTablaCodigoEstadoInstancia;
        private int tablc_iIdCodigoEstadoInstancia;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int eatic_iIdUsuarioRegistra;
        private DateTime eatic_dFechaRegistra;
        private int? eatic_iIdUsuarioModifica;
        private DateTime? eatic_dFechaModifica;
        private int? eatic_iIdUsuarioElimina;
        private DateTime? eatic_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia
        {
            get
            {
                return this.eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia;
            }
            set
            {
                this.eatic_iIdExpediente_AreaGestion_TipoExpediente_Instancia = value;
            }
        }

        public int Expec_iIdExpediente
        {
            get
            {
                return this.expec_iIdExpediente;
            }
            set
            {
                this.expec_iIdExpediente = value;
            }
        }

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

        public int Tablc_iIdTablaCodigoEstadoInstancia
        {
            get
            {
                return this.tablc_iIdTablaCodigoEstadoInstancia;
            }
            set
            {
                this.tablc_iIdTablaCodigoEstadoInstancia = value;
            }
        }

        public int Tablc_iIdCodigoEstadoInstancia
        {
            get
            {
                return this.tablc_iIdCodigoEstadoInstancia;
            }
            set
            {
                this.tablc_iIdCodigoEstadoInstancia = value;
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

        public int Eatic_iIdUsuarioRegistra
        {
            get
            {
                return this.eatic_iIdUsuarioRegistra;
            }
            set
            {
                this.eatic_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Eatic_dFechaRegistra
        {
            get
            {
                return this.eatic_dFechaRegistra;
            }
            set
            {
                this.eatic_dFechaRegistra = value;
            }
        }

        public int? Eatic_iIdUsuarioModifica
        {
            get
            {
                return this.eatic_iIdUsuarioModifica;
            }
            set
            {
                this.eatic_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Eatic_dFechaModifica
        {
            get
            {
                return this.eatic_dFechaModifica;
            }
            set
            {
                this.eatic_dFechaModifica = value;
            }
        }

        public int? Eatic_iIdUsuarioElimina
        {
            get
            {
                return this.eatic_iIdUsuarioElimina;
            }
            set
            {
                this.eatic_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Eatic_dFechaElimina
        {
            get
            {
                return this.eatic_dFechaElimina;
            }
            set
            {
                this.eatic_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
