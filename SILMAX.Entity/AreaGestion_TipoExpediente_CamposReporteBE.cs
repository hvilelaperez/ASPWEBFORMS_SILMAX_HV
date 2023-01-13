using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class AreaGestion_TipoExpediente_CamposReporteBE
    {

        public AreaGestion_TipoExpediente_CamposReporteBE()
        {
        }

        #region "Atributos"

        private int atcrc_iIdAreaGestion_TipoExpediente_CamposReporte;
        private int? agtec_iIdAreaGestion_TipoExpediente;
        private int tablc_iIdTablaCodigoCampoReporte;
        private int tablc_iIdCodigoCampoReporte;
        private string atcrc_vCampoReporte;
        private int tablc_TablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int atcrc_iIdUsuarioRegistra;
        private DateTime atcrc_dFechaRegistra;
        private int? atcrc_iIdUsuarioModifica;
        private DateTime? atcrc_dFechaModifica;
        private int? atcrc_iIdUsuarioElimina;
        private DateTime? atcrc_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Atcrc_iIdAreaGestion_TipoExpediente_CamposReporte
        {
            get
            {
                return this.atcrc_iIdAreaGestion_TipoExpediente_CamposReporte;
            }
            set
            {
                this.atcrc_iIdAreaGestion_TipoExpediente_CamposReporte = value;
            }
        }

        public int? Agtec_iIdAreaGestion_TipoExpediente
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

        public int Tablc_iIdTablaCodigoCampoReporte
        {
            get
            {
                return this.tablc_iIdTablaCodigoCampoReporte;
            }
            set
            {
                this.tablc_iIdTablaCodigoCampoReporte = value;
            }
        }

        public int Tablc_iIdCodigoCampoReporte
        {
            get
            {
                return this.tablc_iIdCodigoCampoReporte;
            }
            set
            {
                this.tablc_iIdCodigoCampoReporte = value;
            }
        }

        public string Atcrc_vCampoReporte
        {
            get
            {
                return this.atcrc_vCampoReporte;
            }
            set
            {
                this.atcrc_vCampoReporte = value;
            }
        }

        public int Tablc_TablaCodigoEstadoRegistro
        {
            get
            {
                return this.tablc_TablaCodigoEstadoRegistro;
            }
            set
            {
                this.tablc_TablaCodigoEstadoRegistro = value;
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

        public int Atcrc_iIdUsuarioRegistra
        {
            get
            {
                return this.atcrc_iIdUsuarioRegistra;
            }
            set
            {
                this.atcrc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Atcrc_dFechaRegistra
        {
            get
            {
                return this.atcrc_dFechaRegistra;
            }
            set
            {
                this.atcrc_dFechaRegistra = value;
            }
        }

        public int? Atcrc_iIdUsuarioModifica
        {
            get
            {
                return this.atcrc_iIdUsuarioModifica;
            }
            set
            {
                this.atcrc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Atcrc_dFechaModifica
        {
            get
            {
                return this.atcrc_dFechaModifica;
            }
            set
            {
                this.atcrc_dFechaModifica = value;
            }
        }

        public int? Atcrc_iIdUsuarioElimina
        {
            get
            {
                return this.atcrc_iIdUsuarioElimina;
            }
            set
            {
                this.atcrc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Atcrc_dFechaElimina
        {
            get
            {
                return this.atcrc_dFechaElimina;
            }
            set
            {
                this.atcrc_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"


    }

}
