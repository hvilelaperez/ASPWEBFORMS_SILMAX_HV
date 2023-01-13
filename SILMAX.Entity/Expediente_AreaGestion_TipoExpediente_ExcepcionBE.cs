using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Expediente_AreaGestion_TipoExpediente_ExcepcionBE
    {

        public Expediente_AreaGestion_TipoExpediente_ExcepcionBE()
        {
        }

        #region "Atributos"

        private int eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion;
        private int ateec_iIdAreaGestion_TipoExpediente_Excepcion;
        private int expec_iIdExpediente;
        private DateTime eatec_dFechaExcepcion;
        private DateTime? eatec_dFechaAbsolucion;
        private int? tablc_iIdTablaCodigoResolucionExcepcion;
        private int? tablc_iIdCodigoResolucionExcepcion;
        private string eatec_vNumeroResolucion;
        private int? eatec_iIndPresentaApelacion;
        private int? eatec_iIndPresentaDefensa;
        private DateTime? eatec_dFechaPresentaDefensa;
        private string eatec_vObservacionExcepcion;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int eatec_iIdUsuarioRegistra;
        private DateTime eatec_dFechaRegistra;
        private int? eatec_iIdUsuarioModifica;
        private DateTime? eatec_dFechaModifica;
        private int? eatec_iIdUsuarioElimina;
        private DateTime? eatec_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion
        {
            get
            {
                return this.eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion;
            }
            set
            {
                this.eatec_iIdExpediente_AreaGestion_TipoExpediente_Excepcion = value;
            }
        }

        public int Ateec_iIdAreaGestion_TipoExpediente_Excepcion
        {
            get
            {
                return this.ateec_iIdAreaGestion_TipoExpediente_Excepcion;
            }
            set
            {
                this.ateec_iIdAreaGestion_TipoExpediente_Excepcion = value;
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

        public DateTime Eatec_dFechaExcepcion
        {
            get
            {
                return this.eatec_dFechaExcepcion;
            }
            set
            {
                this.eatec_dFechaExcepcion = value;
            }
        }

        public DateTime? Eatec_dFechaAbsolucion
        {
            get
            {
                return this.eatec_dFechaAbsolucion;
            }
            set
            {
                this.eatec_dFechaAbsolucion = value;
            }
        }

        public int? Tablc_iIdTablaCodigoResolucionExcepcion
        {
            get
            {
                return this.tablc_iIdTablaCodigoResolucionExcepcion;
            }
            set
            {
                this.tablc_iIdTablaCodigoResolucionExcepcion = value;
            }
        }

        public int? Tablc_iIdCodigoResolucionExcepcion
        {
            get
            {
                return this.tablc_iIdCodigoResolucionExcepcion;
            }
            set
            {
                this.tablc_iIdCodigoResolucionExcepcion = value;
            }
        }

        public string Eatec_vNumeroResolucion
        {
            get
            {
                return this.eatec_vNumeroResolucion;
            }
            set
            {
                this.eatec_vNumeroResolucion = value;
            }
        }

        public int? Eatec_iIndPresentaApelacion
        {
            get
            {
                return this.eatec_iIndPresentaApelacion;
            }
            set
            {
                this.eatec_iIndPresentaApelacion = value;
            }
        }

        public int? Eatec_iIndPresentaDefensa
        {
            get
            {
                return this.eatec_iIndPresentaDefensa;
            }
            set
            {
                this.eatec_iIndPresentaDefensa = value;
            }
        }

        public DateTime? Eatec_dFechaPresentaDefensa
        {
            get
            {
                return this.eatec_dFechaPresentaDefensa;
            }
            set
            {
                this.eatec_dFechaPresentaDefensa = value;
            }
        }

        public string Eatec_vObservacionExcepcion
        {
            get
            {
                return this.eatec_vObservacionExcepcion;
            }
            set
            {
                this.eatec_vObservacionExcepcion = value;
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

        public int Eatec_iIdUsuarioRegistra
        {
            get
            {
                return this.eatec_iIdUsuarioRegistra;
            }
            set
            {
                this.eatec_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Eatec_dFechaRegistra
        {
            get
            {
                return this.eatec_dFechaRegistra;
            }
            set
            {
                this.eatec_dFechaRegistra = value;
            }
        }

        public int? Eatec_iIdUsuarioModifica
        {
            get
            {
                return this.eatec_iIdUsuarioModifica;
            }
            set
            {
                this.eatec_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Eatec_dFechaModifica
        {
            get
            {
                return this.eatec_dFechaModifica;
            }
            set
            {
                this.eatec_dFechaModifica = value;
            }
        }

        public int? Eatec_iIdUsuarioElimina
        {
            get
            {
                return this.eatec_iIdUsuarioElimina;
            }
            set
            {
                this.eatec_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Eatec_dFechaElimina
        {
            get
            {
                return this.eatec_dFechaElimina;
            }
            set
            {
                this.eatec_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }

}
