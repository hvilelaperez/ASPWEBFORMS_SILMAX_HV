
using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE
    {

        public Expediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_ResolucionBE()
        {
        }

        #region "Atributos"

        private int etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion;
        private int eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;
        private int attrc_iIdAreaGestion_TipoExpediente_TipoResolucion;
        private DateTime atarc_dFechaResolucion;
        private DateTime? atarc_dFechaNotificacion;
        private int? atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal;
        private int? tablc_iIdTablaCodigoResultadoReal;
        private int? tablc_iIdCodigoResultadoReal;
        private decimal? etarc_nMontoSentencia;
        private int? ticac_iIdTipoCambio;
        private int? tablc_iIdTablaCodigoMoneda;
        private int? tablc_iIdCodigoMoneda;
        private decimal? etarc_nMontoSentenciaSoles;
        private decimal? etarc_nMontoSentenciaDolares;
        private int? etarc_iIndMontoCuantificable;
        private int? etarc_iIndResolucionConsentida;
        private int? etarc_iIndApelacion;
        private DateTime? etarc_dFechaApelacion;
        private int? atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion;
        private DateTime? etarc_dFechaVerificacion;
        private DateTime? etarc_dFechaArchivamiento;
        private string etarc_vObservacionResolucion;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int etarc_iIdUsuarioRegistra;
        private DateTime etarc_dFechaRegistra;
        private int? etarc_iIdUsuarioModifica;
        private DateTime? etarc_dFechaModifica;
        private int? etarc_iIdUsuarioElimina;
        private DateTime? etarc_dFechaElimina;
        private int? tablc_iIdTablaCodigoPena;
        private int? tablc_iIdCodigoPena;
        private string etarc_vNumeroResolucion;

        #endregion"Atributos"

        #region "Propiedades"

        public int Etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion
        {
            get
            {
                return this.etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion;
            }
            set
            {
                this.etarc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal_Resolucion = value;
            }
        }

        public int Eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal
        {
            get
            {
                return this.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal;
            }
            set
            {
                this.eatac_iIdExpediente_Asesor_AreaGestion_TipoExpediente_ActoProcesal = value;
            }
        }

        public int Attrc_iIdAreaGestion_TipoExpediente_TipoResolucion
        {
            get
            {
                return this.attrc_iIdAreaGestion_TipoExpediente_TipoResolucion;
            }
            set
            {
                this.attrc_iIdAreaGestion_TipoExpediente_TipoResolucion = value;
            }
        }

        public DateTime Atarc_dFechaResolucion
        {
            get
            {
                return this.atarc_dFechaResolucion;
            }
            set
            {
                this.atarc_dFechaResolucion = value;
            }
        }

        public DateTime? Atarc_dFechaNotificacion
        {
            get
            {
                return this.atarc_dFechaNotificacion;
            }
            set
            {
                this.atarc_dFechaNotificacion = value;
            }
        }

        public int? Atrpc_iIdAreaGestion_TipoExpediente_ResultadoProcesal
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

        public int? Tablc_iIdTablaCodigoResultadoReal
        {
            get
            {
                return this.tablc_iIdTablaCodigoResultadoReal;
            }
            set
            {
                this.tablc_iIdTablaCodigoResultadoReal = value;
            }
        }

        public int? Tablc_iIdCodigoResultadoReal
        {
            get
            {
                return this.tablc_iIdCodigoResultadoReal;
            }
            set
            {
                this.tablc_iIdCodigoResultadoReal = value;
            }
        }

        public decimal? Etarc_nMontoSentencia
        {
            get
            {
                return this.etarc_nMontoSentencia;
            }
            set
            {
                this.etarc_nMontoSentencia = value;
            }
        }

        public int? Ticac_iIdTipoCambio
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

        public int? Tablc_iIdTablaCodigoMoneda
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

        public int? Tablc_iIdCodigoMoneda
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

        public decimal? Etarc_nMontoSentenciaSoles
        {
            get
            {
                return this.etarc_nMontoSentenciaSoles;
            }
            set
            {
                this.etarc_nMontoSentenciaSoles = value;
            }
        }

        public decimal? Etarc_nMontoSentenciaDolares
        {
            get
            {
                return this.etarc_nMontoSentenciaDolares;
            }
            set
            {
                this.etarc_nMontoSentenciaDolares = value;
            }
        }

        public int? Etarc_iIndMontoCuantificable
        {
            get
            {
                return this.etarc_iIndMontoCuantificable;
            }
            set
            {
                this.etarc_iIndMontoCuantificable = value;
            }
        }

        public int? Etarc_iIndResolucionConsentida
        {
            get
            {
                return this.etarc_iIndResolucionConsentida;
            }
            set
            {
                this.etarc_iIndResolucionConsentida = value;
            }
        }

        public int? Etarc_iIndApelacion
        {
            get
            {
                return this.etarc_iIndApelacion;
            }
            set
            {
                this.etarc_iIndApelacion = value;
            }
        }

        public DateTime? Etarc_dFechaApelacion
        {
            get
            {
                return this.etarc_dFechaApelacion;
            }
            set
            {
                this.etarc_dFechaApelacion = value;
            }
        }

        public int? Atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion
        {
            get
            {
                return this.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion;
            }
            set
            {
                this.atffc_iIdAreaGestion_TipoExpediente_FormaFinalizacion = value;
            }
        }

        public DateTime? Etarc_dFechaVerificacion
        {
            get
            {
                return this.etarc_dFechaVerificacion;
            }
            set
            {
                this.etarc_dFechaVerificacion = value;
            }
        }

        public DateTime? Etarc_dFechaArchivamiento
        {
            get
            {
                return this.etarc_dFechaArchivamiento;
            }
            set
            {
                this.etarc_dFechaArchivamiento = value;
            }
        }

        public string Etarc_vObservacionResolucion
        {
            get
            {
                return this.etarc_vObservacionResolucion;
            }
            set
            {
                this.etarc_vObservacionResolucion = value;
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

        public int Etarc_iIdUsuarioRegistra
        {
            get
            {
                return this.etarc_iIdUsuarioRegistra;
            }
            set
            {
                this.etarc_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Etarc_dFechaRegistra
        {
            get
            {
                return this.etarc_dFechaRegistra;
            }
            set
            {
                this.etarc_dFechaRegistra = value;
            }
        }

        public int? Etarc_iIdUsuarioModifica
        {
            get
            {
                return this.etarc_iIdUsuarioModifica;
            }
            set
            {
                this.etarc_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Etarc_dFechaModifica
        {
            get
            {
                return this.etarc_dFechaModifica;
            }
            set
            {
                this.etarc_dFechaModifica = value;
            }
        }

        public int? Etarc_iIdUsuarioElimina
        {
            get
            {
                return this.etarc_iIdUsuarioElimina;
            }
            set
            {
                this.etarc_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Etarc_dFechaElimina
        {
            get
            {
                return this.etarc_dFechaElimina;
            }
            set
            {
                this.etarc_dFechaElimina = value;
            }
        }

        public int? Tablc_iIdTablaCodigoPena
        {
            get
            {
                return this.tablc_iIdTablaCodigoPena;
            }
            set
            {
                this.tablc_iIdTablaCodigoPena = value;
            }
        }

        public int? Tablc_iIdCodigoPena
        {
            get
            {
                return this.tablc_iIdCodigoPena;
            }
            set
            {
                this.tablc_iIdCodigoPena = value;
            }
        }

        public string Etarc_vNumeroResolucion
        {
            get
            {
                return this.etarc_vNumeroResolucion;
            }
            set
            {
                this.etarc_vNumeroResolucion = value;
            }
        }

        #endregion "Propiedades"

    }

}
