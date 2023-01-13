using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE
    {

        public Expediente_AreaGestion_TipoExpediente_Pretension_ProvisionBE()
        {
        }

        #region "Atributos"

        private int eappc_iIdExpediente_AreaGestion_TipoExpediente_Pretension_Provision;
        private int eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension;
        private int? peatc_iIdPeriodo_AreaGestion_TipoExpediente;
        private int tablc_iIdTablaCodigoTipoProvision;
        private int tablc_iIdCodigoProvision;
        private decimal eappc_nMontoProvision;
        private int tablc_iIdTablaCodigoMoneda;
        private int tablc_iIdCodigoMoneda;
        private int ticac_iIdTipoCambio;
        private decimal eappc_nMontoProvisionSoles;
        private decimal eappc_nMontoProvisionDolares;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int eappc_iIdUsuarioRegista;
        private DateTime eappc_dFechaRegistra;
        private int? eappc_iIdUsuarioModifica;
        private DateTime? eappc_dFechaModifica;
        private int? eappc_iIdUsuarioElimina;
        private DateTime? eappc_dFechaElimina;
        private int? eappc_iIndContingencia;
        private decimal? eappc_nPorcentaje;
        private int? eappc_iIndPrescripcion;
        private decimal? eappc_nPorcentajePrescripcion;
        private int? eappc_iIndOverridePretension;
        private int? eappc_iIndRelevanciaProvision;
        private int? eappc_iIdUsuarioGeneraProvision;
        private DateTime? eappc_dFechaGeneraProvision;
        private decimal? eappc_nProvisionInteres;

        #endregion"Atributos"

        #region "Propiedades"

        public int Eappc_iIdExpediente_AreaGestion_TipoExpediente_Pretension_Provision
        {
            get
            {
                return this.eappc_iIdExpediente_AreaGestion_TipoExpediente_Pretension_Provision;
            }
            set
            {
                this.eappc_iIdExpediente_AreaGestion_TipoExpediente_Pretension_Provision = value;
            }
        }

        public int Eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension
        {
            get
            {
                return this.eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension;
            }
            set
            {
                this.eatpc_iIdExpediente_AreaGestion_TipoExpediente_Pretension = value;
            }
        }

        public int? Peatc_iIdPeriodo_AreaGestion_TipoExpediente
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

        public int Tablc_iIdTablaCodigoTipoProvision
        {
            get
            {
                return this.tablc_iIdTablaCodigoTipoProvision;
            }
            set
            {
                this.tablc_iIdTablaCodigoTipoProvision = value;
            }
        }

        public int Tablc_iIdCodigoProvision
        {
            get
            {
                return this.tablc_iIdCodigoProvision;
            }
            set
            {
                this.tablc_iIdCodigoProvision = value;
            }
        }

        public decimal Eappc_nMontoProvision
        {
            get
            {
                return this.eappc_nMontoProvision;
            }
            set
            {
                this.eappc_nMontoProvision = value;
            }
        }

        public int Tablc_iIdTablaCodigoMoneda
        {
            get
            {
                return this.tablc_iIdTablaCodigoMoneda;
            }
            set
            {
                this.tablc_iIdTablaCodigoMoneda = value;
            }
        }

        public int Tablc_iIdCodigoMoneda
        {
            get
            {
                return this.tablc_iIdCodigoMoneda;
            }
            set
            {
                this.tablc_iIdCodigoMoneda = value;
            }
        }

        public int Ticac_iIdTipoCambio
        {
            get
            {
                return this.ticac_iIdTipoCambio;
            }
            set
            {
                this.ticac_iIdTipoCambio = value;
            }
        }

        public decimal Eappc_nMontoProvisionSoles
        {
            get
            {
                return this.eappc_nMontoProvisionSoles;
            }
            set
            {
                this.eappc_nMontoProvisionSoles = value;
            }
        }

        public decimal Eappc_nMontoProvisionDolares
        {
            get
            {
                return this.eappc_nMontoProvisionDolares;
            }
            set
            {
                this.eappc_nMontoProvisionDolares = value;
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

        public int Eappc_iIdUsuarioRegista
        {
            get
            {
                return this.eappc_iIdUsuarioRegista;
            }
            set
            {
                this.eappc_iIdUsuarioRegista = value;
            }
        }

        public DateTime Eappc_dFechaRegistra
        {
            get
            {
                return this.eappc_dFechaRegistra;
            }
            set
            {
                this.eappc_dFechaRegistra = value;
            }
        }

        public int? Eappc_iIdUsuarioModifica
        {
            get
            {
                return this.eappc_iIdUsuarioModifica;
            }
            set
            {
                this.eappc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Eappc_dFechaModifica
        {
            get
            {
                return this.eappc_dFechaModifica;
            }
            set
            {
                this.eappc_dFechaModifica = value;
            }
        }

        public int? Eappc_iIdUsuarioElimina
        {
            get
            {
                return this.eappc_iIdUsuarioElimina;
            }
            set
            {
                this.eappc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Eappc_dFechaElimina
        {
            get
            {
                return this.eappc_dFechaElimina;
            }
            set
            {
                this.eappc_dFechaElimina = value;
            }
        }

        public int? Eappc_iIndContingencia
        {
            get
            {
                return this.eappc_iIndContingencia;
            }
            set
            {
                this.eappc_iIndContingencia = value;
            }
        }

        public decimal? Eappc_nPorcentaje
        {
            get
            {
                return this.eappc_nPorcentaje;
            }
            set
            {
                this.eappc_nPorcentaje = value;
            }
        }

        public int? Eappc_iIndPrescripcion
        {
            get
            {
                return this.eappc_iIndPrescripcion;
            }
            set
            {
                this.eappc_iIndPrescripcion = value;
            }
        }

        public decimal? Eappc_nPorcentajePrescripcion
        {
            get
            {
                return this.eappc_nPorcentajePrescripcion;
            }
            set
            {
                this.eappc_nPorcentajePrescripcion = value;
            }
        }

        public int? Eappc_iIndOverridePretension
        {
            get
            {
                return this.eappc_iIndOverridePretension;
            }
            set
            {
                this.eappc_iIndOverridePretension = value;
            }
        }

        public int? Eappc_iIndRelevanciaProvision
        {
            get
            {
                return this.eappc_iIndRelevanciaProvision;
            }
            set
            {
                this.eappc_iIndRelevanciaProvision = value;
            }
        }

        public int? Eappc_iIdUsuarioGeneraProvision
        {
            get
            {
                return this.eappc_iIdUsuarioGeneraProvision;
            }
            set
            {
                this.eappc_iIdUsuarioGeneraProvision = value;
            }
        }

        public DateTime? Eappc_dFechaGeneraProvision
        {
            get
            {
                return this.eappc_dFechaGeneraProvision;
            }
            set
            {
                this.eappc_dFechaGeneraProvision = value;
            }
        }

        public decimal? Eappc_nProvisionInteres
        {
            get
            {
                return this.eappc_nProvisionInteres;
            }
            set
            {
                this.eappc_nProvisionInteres = value;
            }
        }

        #endregion "Propiedades"

    }

}
