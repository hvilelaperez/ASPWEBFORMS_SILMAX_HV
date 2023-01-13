using System;
using System.Collections.Generic;
using System.Text;

namespace SILMAX.Entity
{
    [Serializable]
    public class Periodo_AreaGestion_TipoExpedienteBE
    {
        public Periodo_AreaGestion_TipoExpedienteBE()
        { 
        }

        #region "Atributos"

        private int peatc_iIdPeriodo_AreaGestion_TipoExpediente;
        private int peric_iIdPeriodo;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int tablc_iIdTablaCodigoEstadoPeriodoAreaGestionTipoExpediente;
        private int tablc_iIdCodigoEstadoPeriodoAreaGestionTipoExpediente;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int peatc_iIdUsuarioRegistra;
        private DateTime peatc_dFechaRegistra;
        private int? peatc_iIdUsuarioModifica;
        private DateTime? peatc_dFechaModifica;
        private int? peat_iIdUsuarioElimina;
        private DateTime? peatc_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Peatc_iIdPeriodo_AreaGestion_TipoExpediente
        {
            get
            {
                return this.peatc_iIdPeriodo_AreaGestion_TipoExpediente;
            }
            set
            {
                this.peatc_iIdPeriodo_AreaGestion_TipoExpediente = value;
            }
        }

        public int Peric_iIdPeriodo
        {
            get
            {
                return this.peric_iIdPeriodo;
            }
            set
            {
                this.peric_iIdPeriodo = value;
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

        public int Tablc_iIdTablaCodigoEstadoPeriodoAreaGestionTipoExpediente
        {
            get
            {
                return this.tablc_iIdTablaCodigoEstadoPeriodoAreaGestionTipoExpediente;
            }
            set
            {
                this.tablc_iIdTablaCodigoEstadoPeriodoAreaGestionTipoExpediente = value;
            }
        }

        public int Tablc_iIdCodigoEstadoPeriodoAreaGestionTipoExpediente
        {
            get
            {
                return this.tablc_iIdCodigoEstadoPeriodoAreaGestionTipoExpediente;
            }
            set
            {
                this.tablc_iIdCodigoEstadoPeriodoAreaGestionTipoExpediente = value;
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

        public int Peatc_iIdUsuarioRegistra
        {
            get
            {
                return this.peatc_iIdUsuarioRegistra;
            }
            set
            {
                this.peatc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Peatc_dFechaRegistra
        {
            get
            {
                return this.peatc_dFechaRegistra;
            }
            set
            {
                this.peatc_dFechaRegistra = value;
            }
        }

        public int? Peatc_iIdUsuarioModifica
        {
            get
            {
                return this.peatc_iIdUsuarioModifica;
            }
            set
            {
                this.peatc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Peatc_dFechaModifica
        {
            get
            {
                return this.peatc_dFechaModifica;
            }
            set
            {
                this.peatc_dFechaModifica = value;
            }
        }

        public int? Peat_iIdUsuarioElimina
        {
            get
            {
                return this.peat_iIdUsuarioElimina;
            }
            set
            {
                this.peat_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Peatc_dFechaElimina
        {
            get
            {
                return this.peatc_dFechaElimina;
            }
            set
            {
                this.peatc_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }
}
