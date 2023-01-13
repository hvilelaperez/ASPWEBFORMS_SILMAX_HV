using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Areagestion_Tipoexpediente_ResultadoprocesalBE
    {

        public Areagestion_Tipoexpediente_ResultadoprocesalBE()
        {
        }

        #region "Atributos"

        private int atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int tablc_iIdTablaCodigoResultaProcesal;
        private int tablc_iIdCodigoResultadoProcesal;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int atrpc_iIdUsuarioRegistra;
        private DateTime atrpc_dFechaRegistra;
        private int? atrpc_iIdUsuarioModifica;
        private DateTime? atrpc_dFechaModifica;
        private int? atrpc_iIdUsuarioElimina;
        private DateTime? atrpc_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal
        {
            get
            {
                return this.atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal;
            }
            set
            {
                this.atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal = value;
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

        public int Tablc_iIdTablaCodigoResultaProcesal
        {
            get
            {
                return this.tablc_iIdTablaCodigoResultaProcesal;
            }
            set
            {
                this.tablc_iIdTablaCodigoResultaProcesal = value;
            }
        }

        public int Tablc_iIdCodigoResultadoProcesal
        {
            get
            {
                return this.tablc_iIdCodigoResultadoProcesal;
            }
            set
            {
                this.tablc_iIdCodigoResultadoProcesal = value;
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

        public int Atrpc_iIdUsuarioRegistra
        {
            get
            {
                return this.atrpc_iIdUsuarioRegistra;
            }
            set
            {
                this.atrpc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Atrpc_dFechaRegistra
        {
            get
            {
                return this.atrpc_dFechaRegistra;
            }
            set
            {
                this.atrpc_dFechaRegistra = value;
            }
        }

        public int? Atrpc_iIdUsuarioModifica
        {
            get
            {
                return this.atrpc_iIdUsuarioModifica;
            }
            set
            {
                this.atrpc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Atrpc_dFechaModifica
        {
            get
            {
                return this.atrpc_dFechaModifica;
            }
            set
            {
                this.atrpc_dFechaModifica = value;
            }
        }

        public int? Atrpc_iIdUsuarioElimina
        {
            get
            {
                return this.atrpc_iIdUsuarioElimina;
            }
            set
            {
                this.atrpc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Atrpc_dFechaElimina
        {
            get
            {
                return this.atrpc_dFechaElimina;
            }
            set
            {
                this.atrpc_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
