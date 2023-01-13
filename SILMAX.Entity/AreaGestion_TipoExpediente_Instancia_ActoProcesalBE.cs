using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class AreaGestion_TipoExpediente_Instancia_ActoProcesalBE
    {

        public AreaGestion_TipoExpediente_Instancia_ActoProcesalBE()
        {
        }

        #region "Atributos"

        private int atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;
        private int ateic_iIdAreaGestion_TipoExpediente_Instancia;
        private int tablc_iIdTablaCodigoActoProcesal;
        private int tablc_iIdCodigoActoProcesal;
        private int tablc_iIdTablaCodigoTipoActoProcesal;
        private int tablc_iIdCodigoTipoActoProcesal;
        private int atapc_iIndRequiereResolucion;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int atapc_iIdUsuarioRegistra;
        private DateTime atapc_dFechaRegistra;
        private int? atapc_iIdusuarioModifica;
        private DateTime? atapc_dFechaModifica;
        private int? atapc_iIdUsuarioElimina;
        private DateTime? atapc_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal
        {
            get
            {
                return this.atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal;
            }
            set
            {
                this.atapc_iIdAreaGestion_TipoExpediente_Instancia_ActoProcesal = value;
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

        public int Tablc_iIdTablaCodigoActoProcesal
        {
            get
            {
                return this.tablc_iIdTablaCodigoActoProcesal;
            }
            set
            {
                this.tablc_iIdTablaCodigoActoProcesal = value;
            }
        }

        public int Tablc_iIdCodigoActoProcesal
        {
            get
            {
                return this.tablc_iIdCodigoActoProcesal;
            }
            set
            {
                this.tablc_iIdCodigoActoProcesal = value;
            }
        }

        public int Tablc_iIdTablaCodigoTipoActoProcesal
        {
            get
            {
                return this.tablc_iIdTablaCodigoTipoActoProcesal;
            }
            set
            {
                this.tablc_iIdTablaCodigoTipoActoProcesal = value;
            }
        }

        public int Tablc_iIdCodigoTipoActoProcesal
        {
            get
            {
                return this.tablc_iIdCodigoTipoActoProcesal;
            }
            set
            {
                this.tablc_iIdCodigoTipoActoProcesal = value;
            }
        }

        public int Atapc_iIndRequiereResolucion
        {
            get
            {
                return this.atapc_iIndRequiereResolucion;
            }
            set
            {
                this.atapc_iIndRequiereResolucion = value;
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

        public int Atapc_iIdUsuarioRegistra
        {
            get
            {
                return this.atapc_iIdUsuarioRegistra;
            }
            set
            {
                this.atapc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Atapc_dFechaRegistra
        {
            get
            {
                return this.atapc_dFechaRegistra;
            }
            set
            {
                this.atapc_dFechaRegistra = value;
            }
        }

        public int? Atapc_iIdusuarioModifica
        {
            get
            {
                return this.atapc_iIdusuarioModifica;
            }
            set
            {
                this.atapc_iIdusuarioModifica = value;
            }
        }

        public DateTime? Atapc_dFechaModifica
        {
            get
            {
                return this.atapc_dFechaModifica;
            }
            set
            {
                this.atapc_dFechaModifica = value;
            }
        }

        public int? Atapc_iIdUsuarioElimina
        {
            get
            {
                return this.atapc_iIdUsuarioElimina;
            }
            set
            {
                this.atapc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Atapc_dFechaElimina
        {
            get
            {
                return this.atapc_dFechaElimina;
            }
            set
            {
                this.atapc_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
