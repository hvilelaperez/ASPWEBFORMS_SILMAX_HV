using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class AreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_ConceptoBE
    {

        public AreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_ConceptoBE()
        {
        }

        #region "Atributos"

        private int agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto;
        private int atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa;
        private int tablc_iIdTablaCodigoConceptoEgreso;
        private int tablc_iIdCodigoConceptoEgreso;
        private decimal? agccc_nProcentajeURP;
        private decimal? agccc_nMonto;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int agccc_iIdUsuarioRegistra;
        private DateTime agccc_dFechaRegistra;
        private int? agccc_iIdUsuarioModifica;
        private DateTime? agccc_dFechaModifica;
        private int? agccc_iIdUsuarioElimina;
        private DateTime? agccc_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto
        {
            get
            {
                return this.agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto;
            }
            set
            {
                this.agccc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa_Concepto = value;
            }
        }

        public int Atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa
        {
            get
            {
                return this.atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa;
            }
            set
            {
                this.atgcc_iIdAreaGestion_TipoExpediente_GrupoEgreso_CuadroTasa = value;
            }
        }

        public int Tablc_iIdTablaCodigoConceptoEgreso
        {
            get
            {
                return this.tablc_iIdTablaCodigoConceptoEgreso;
            }
            set
            {
                this.tablc_iIdTablaCodigoConceptoEgreso = value;
            }
        }

        public int Tablc_iIdCodigoConceptoEgreso
        {
            get
            {
                return this.tablc_iIdCodigoConceptoEgreso;
            }
            set
            {
                this.tablc_iIdCodigoConceptoEgreso = value;
            }
        }

        public decimal? Agccc_nProcentajeURP
        {
            get
            {
                return this.agccc_nProcentajeURP;
            }
            set
            {
                this.agccc_nProcentajeURP = value;
            }
        }

        public decimal? Agccc_nMonto
        {
            get
            {
                return this.agccc_nMonto;
            }
            set
            {
                this.agccc_nMonto = value;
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

        public int Agccc_iIdUsuarioRegistra
        {
            get
            {
                return this.agccc_iIdUsuarioRegistra;
            }
            set
            {
                this.agccc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Agccc_dFechaRegistra
        {
            get
            {
                return this.agccc_dFechaRegistra;
            }
            set
            {
                this.agccc_dFechaRegistra = value;
            }
        }

        public int? Agccc_iIdUsuarioModifica
        {
            get
            {
                return this.agccc_iIdUsuarioModifica;
            }
            set
            {
                this.agccc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Agccc_dFechaModifica
        {
            get
            {
                return this.agccc_dFechaModifica;
            }
            set
            {
                this.agccc_dFechaModifica = value;
            }
        }

        public int? Agccc_iIdUsuarioElimina
        {
            get
            {
                return this.agccc_iIdUsuarioElimina;
            }
            set
            {
                this.agccc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Agccc_dFechaElimina
        {
            get
            {
                return this.agccc_dFechaElimina;
            }
            set
            {
                this.agccc_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
