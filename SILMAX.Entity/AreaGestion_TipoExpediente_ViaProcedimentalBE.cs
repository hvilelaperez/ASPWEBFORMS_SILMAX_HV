using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class AreaGestion_TipoExpediente_ViaProcedimentalBE
    {

        public AreaGestion_TipoExpediente_ViaProcedimentalBE()
        {
        }

        #region "Atributos"

        private int agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;
        private int agtec_iIdAreaGestion_TipoExpediente;
        private int tablc_iIdTablaCodigoViaProcedimental;
        private int tablc_iIdCodigoViaProcedimental;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int agvpc_iIdUsuarioRegistra;
        private DateTime agvpc_dFechaRegistra;
        private int? agvpc_iIdUsuarioModifica;
        private DateTime? agvpc_dFechaModifica;
        private int? agvpc_iIdUsuarioElimina;
        private DateTime? agvpc_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental
        {
            get
            {
                return this.agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;
            }
            set
            {
                this.agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental = value;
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

        public int Tablc_iIdTablaCodigoViaProcedimental
        {
            get
            {
                return this.tablc_iIdTablaCodigoViaProcedimental;
            }
            set
            {
                this.tablc_iIdTablaCodigoViaProcedimental = value;
            }
        }

        public int Tablc_iIdCodigoViaProcedimental
        {
            get
            {
                return this.tablc_iIdCodigoViaProcedimental;
            }
            set
            {
                this.tablc_iIdCodigoViaProcedimental = value;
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

        public int Agvpc_iIdUsuarioRegistra
        {
            get
            {
                return this.agvpc_iIdUsuarioRegistra;
            }
            set
            {
                this.agvpc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Agvpc_dFechaRegistra
        {
            get
            {
                return this.agvpc_dFechaRegistra;
            }
            set
            {
                this.agvpc_dFechaRegistra = value;
            }
        }

        public int? Agvpc_iIdUsuarioModifica
        {
            get
            {
                return this.agvpc_iIdUsuarioModifica;
            }
            set
            {
                this.agvpc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Agvpc_dFechaModifica
        {
            get
            {
                return this.agvpc_dFechaModifica;
            }
            set
            {
                this.agvpc_dFechaModifica = value;
            }
        }

        public int? Agvpc_iIdUsuarioElimina
        {
            get
            {
                return this.agvpc_iIdUsuarioElimina;
            }
            set
            {
                this.agvpc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Agvpc_dFechaElimina
        {
            get
            {
                return this.agvpc_dFechaElimina;
            }
            set
            {
                this.agvpc_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
