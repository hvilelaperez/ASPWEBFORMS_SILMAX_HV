using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
	public class AreaGestion_TipoExpediente_EvaluadorBE
	{

		public AreaGestion_TipoExpediente_EvaluadorBE()
		{
		}

		#region "Atributos"

        private int _atevc_iIdAreaGestion_TipoExpediente_Evaluador;
        private int _peatc_iIdPeriodo_AreaGestion_TipoExpediente;
        private int? _atevc_iIndParticipaIndicadorCualitativo;
        private decimal? _atevc_nPorcentajeValoracionIndicadorCaulitativo;
        private int? _taevc_iIndParticipaIndicadorCuantitativo;
        private decimal? _atevc_nPorcentajeValoracionIndicadorCauntitativo;
        private string _atevc_vComentarios;
        private string _regic_vIdRegion;
        private string _ubigc_vIdUbigeoAsesor;
        private int _tablc_iIdTablaCodigoEstadoRegistro;
        private int _tablc_iIdCodigoEstadoRegistro;
        private int _atevc_iIdUsuarioRegistra;
        private DateTime _atevc_dFechaRegistra;
        private int? _atevc_iIdUsuarioModifica;
        private DateTime? _atevc_dFechaModifica;
        private int? _atevc_iIdUsuarioElimina;
        private DateTime? _atevc_dFechaElimina;

		#endregion"Atributos"

		#region "Propiedades"

        public int atevc_iIdAreaGestion_TipoExpediente_Evaluador
        {
            get
            {
                return this._atevc_iIdAreaGestion_TipoExpediente_Evaluador;
            }
            set
            {
                this._atevc_iIdAreaGestion_TipoExpediente_Evaluador = value;
            }
        }
        public int peatc_iIdPeriodo_AreaGestion_TipoExpediente
        {

            get
            {
                return this._peatc_iIdPeriodo_AreaGestion_TipoExpediente;
            }
            set
            {
                this._peatc_iIdPeriodo_AreaGestion_TipoExpediente = value;
            }
        }
        public int? atevc_iIndParticipaIndicadorCualitativo
        {
            get
            {
                return this._atevc_iIndParticipaIndicadorCualitativo;
            }
            set
            {
                this._atevc_iIndParticipaIndicadorCualitativo = value;
            }
        }
        public decimal? atevc_nPorcentajeValoracionIndicadorCaulitativo
        {
            get
            {
                return this._atevc_nPorcentajeValoracionIndicadorCaulitativo;
            }
            set
            {
                this._atevc_nPorcentajeValoracionIndicadorCaulitativo = value;
            }
        }
        public int? taevc_iIndParticipaIndicadorCuantitativo
        {
            get
            {
                return this._taevc_iIndParticipaIndicadorCuantitativo;
            }
            set
            {
                this._taevc_iIndParticipaIndicadorCuantitativo = value;
            }
        }
        public decimal? atevc_nPorcentajeValoracionIndicadorCauntitativo
        {
            get
            {
                return this._atevc_nPorcentajeValoracionIndicadorCauntitativo;
            }
            set
            {
                this._atevc_nPorcentajeValoracionIndicadorCauntitativo = value;
            }
        }
        public string atevc_vComentarios
        {
            get
            {
                return this._atevc_vComentarios;
            }
            set
            {
                this._atevc_vComentarios = value;
            }
        }
        public string regic_vIdRegion
        {
            get
            {
                return this._regic_vIdRegion;
            }
            set
            {
                this._regic_vIdRegion = value;
            }
        }
        public string ubigc_vIdUbigeoAsesor
        {
            get
            {
                return this._ubigc_vIdUbigeoAsesor;
            }
            set
            {
                this._ubigc_vIdUbigeoAsesor = value;
            }
        }
        public int tablc_iIdTablaCodigoEstadoRegistro
        {
            get
            {
                return this._tablc_iIdTablaCodigoEstadoRegistro;
            }
            set
            {
                this._tablc_iIdTablaCodigoEstadoRegistro = value;
            }
        }
        public int tablc_iIdCodigoEstadoRegistro
        {
            get
            {
                return this._tablc_iIdCodigoEstadoRegistro;
            }
            set
            {
                this._tablc_iIdCodigoEstadoRegistro = value;
            }
        }
        public int atevc_iIdUsuarioRegistra
        {
            get
            {
                return this._atevc_iIdUsuarioRegistra;
            }
            set
            {
                this._atevc_iIdUsuarioRegistra = value;
            }
        }
        public DateTime atevc_dFechaRegistra
        {
            get
            {
                return this._atevc_dFechaRegistra;
            }
            set
            {
                this._atevc_dFechaRegistra = value;
            }
        }
        public int? atevc_iIdUsuarioModifica
        {
            get
            {
                return this._atevc_iIdUsuarioModifica;
            }
            set
            {
                this._atevc_iIdUsuarioModifica = value;
            }
        }
        public DateTime? atevc_dFechaModifica
        {
            get
            {
                return this._atevc_dFechaModifica;
            }
            set
            {
                this._atevc_dFechaModifica = value;
            }
        }
        public int? atevc_iIdUsuarioElimina
        {
            get
            {
                return this._atevc_iIdUsuarioElimina;
            }
            set
            {
                this._atevc_iIdUsuarioElimina = value;
            }
        }
        public DateTime? atevc_dFechaElimina
        {
            get
            {
                return this._atevc_dFechaElimina;
            }
            set
            {
                this._atevc_dFechaElimina = value;
            }
        }

		#endregion "Propiedades"

	}

}
