using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Expediente_LitiganteBE
    {

        public Expediente_LitiganteBE()
        {
        }

        #region "Atributos"

        private int exlic_iIdExpediente_Litigante;
        private int expec_iIdExpediente;
        private int peemc_iIdPersonaEmpresa;
        private int atelc_iIdAreaGestion_TipoExpediente_Litigante;
        private int? tablc_iIdTablaCodigoContrata;
        private int? tablc_iIdCodigoContrata;
        private int? exlic_iIndTerceroResponsable;
        private string exlic_vObservaciones;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int exlic_iIdUsuarioRegistra;
        private DateTime exlic_dFechaRegistra;
        private int? exlic_iIdUsuarioModifica;
        private DateTime? exlic_dFechaModifica;
        private int? exlic_iIdUsuarioElimina;
        private DateTime? exlic_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Exlic_iIdExpediente_Litigante
        {
            get
            {
                return this.exlic_iIdExpediente_Litigante;
            }
            set
            {
                this.exlic_iIdExpediente_Litigante = value;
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

        public int Peemc_iIdPersonaEmpresa
        {
            get
            {
                return this.peemc_iIdPersonaEmpresa;
            }
            set
            {
                this.peemc_iIdPersonaEmpresa = value;
            }
        }

        public int Atelc_iIdAreaGestion_TipoExpediente_Litigante
        {
            get
            {
                return this.atelc_iIdAreaGestion_TipoExpediente_Litigante;
            }
            set
            {
                this.atelc_iIdAreaGestion_TipoExpediente_Litigante = value;
            }
        }

        public int? Tablc_iIdTablaCodigoContrata
        {
            get
            {
                return this.tablc_iIdTablaCodigoContrata;
            }
            set
            {
                this.tablc_iIdTablaCodigoContrata = value;
            }
        }

        public int? Tablc_iIdCodigoContrata
        {
            get
            {
                return this.tablc_iIdCodigoContrata;
            }
            set
            {
                this.tablc_iIdCodigoContrata = value;
            }
        }

        public int? Exlic_iIndTerceroResponsable
        {
            get
            {
                return this.exlic_iIndTerceroResponsable;
            }
            set
            {
                this.exlic_iIndTerceroResponsable = value;
            }
        }

        public string Exlic_vObservaciones
        {
            get
            {
                return this.exlic_vObservaciones;
            }
            set
            {
                this.exlic_vObservaciones = value;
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

        public int Exlic_iIdUsuarioRegistra
        {
            get
            {
                return this.exlic_iIdUsuarioRegistra;
            }
            set
            {
                this.exlic_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Exlic_dFechaRegistra
        {
            get
            {
                return this.exlic_dFechaRegistra;
            }
            set
            {
                this.exlic_dFechaRegistra = value;
            }
        }

        public int? Exlic_iIdUsuarioModifica
        {
            get
            {
                return this.exlic_iIdUsuarioModifica;
            }
            set
            {
                this.exlic_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Exlic_dFechaModifica
        {
            get
            {
                return this.exlic_dFechaModifica;
            }
            set
            {
                this.exlic_dFechaModifica = value;
            }
        }

        public int? Exlic_iIdUsuarioElimina
        {
            get
            {
                return this.exlic_iIdUsuarioElimina;
            }
            set
            {
                this.exlic_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Exlic_dFechaElimina
        {
            get
            {
                return this.exlic_dFechaElimina;
            }
            set
            {
                this.exlic_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
