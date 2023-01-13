using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
	[Serializable]
    public class EntidadDependenciaBE
    {

        public EntidadDependenciaBE()
        {
        }

        #region "Atributos"

        private int entic_iIdEntidadDependencia;
        private string entic_vNombreEntidadDependecia;
        private int tablc_iIdTablaCodigoTipoEntidadDependencia;
        private int tablc_iIdCodigoTipoEntidadDependencia;
        private string regic_vIdRegion;
        private string ubigc_vIdDepartamento;
        private string ubigc_vIdProvincia;
        private string ubigc_vIdDistrito;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoEstadoRegistro;
        private int entic_iIdUsuarioRegistra;
        private DateTime entic_dFechaRegistra;
        private int? entic_iIdUsuarioModifica;
        private DateTime? entic_dFechaModifica;
        private int? entic_iIdUsuarioElimina;
        private DateTime? entic_dFechaElimina;

        #endregion"Atributos"

        #region "Propiedades"

        public int Entic_iIdEntidadDependencia
        {
            get
            {
                return this.entic_iIdEntidadDependencia;
            }
            set
            {
                this.entic_iIdEntidadDependencia = value;
            }
        }

        public string Entic_vNombreEntidadDependecia
        {
            get
            {
                return this.entic_vNombreEntidadDependecia;
            }
            set
            {
                this.entic_vNombreEntidadDependecia = value;
            }
        }

        public int Tablc_iIdTablaCodigoTipoEntidadDependencia
        {
            get
            {
                return this.tablc_iIdTablaCodigoTipoEntidadDependencia;
            }
            set
            {
                this.tablc_iIdTablaCodigoTipoEntidadDependencia = value;
            }
        }

        public int Tablc_iIdCodigoTipoEntidadDependencia
        {
            get
            {
                return this.tablc_iIdCodigoTipoEntidadDependencia;
            }
            set
            {
                this.tablc_iIdCodigoTipoEntidadDependencia = value;
            }
        }

        public string Regic_vIdRegion
        {
            get
            {
                return this.regic_vIdRegion;
            }
            set
            {
                this.regic_vIdRegion = value;
            }
        }

        public string Ubigc_vIdDepartamento
        {
            get
            {
                return this.ubigc_vIdDepartamento;
            }
            set
            {
                this.ubigc_vIdDepartamento = value;
            }
        }

        public string Ubigc_vIdProvincia
        {
            get
            {
                return this.ubigc_vIdProvincia;
            }
            set
            {
                this.ubigc_vIdProvincia = value;
            }
        }

        public string Ubigc_vIdDistrito
        {
            get
            {
                return this.ubigc_vIdDistrito;
            }
            set
            {
                this.ubigc_vIdDistrito = value;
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

        public int Entic_iIdUsuarioRegistra
        {
            get
            {
                return this.entic_iIdUsuarioRegistra;
            }
            set
            {
                this.entic_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Entic_dFechaRegistra
        {
            get
            {
                return this.entic_dFechaRegistra;
            }
            set
            {
                this.entic_dFechaRegistra = value;
            }
        }

        public int? Entic_iIdUsuarioModifica
        {
            get
            {
                return this.entic_iIdUsuarioModifica;
            }
            set
            {
                this.entic_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Entic_dFechaModifica
        {
            get
            {
                return this.entic_dFechaModifica;
            }
            set
            {
                this.entic_dFechaModifica = value;
            }
        }

        public int? Entic_iIdUsuarioElimina
        {
            get
            {
                return this.entic_iIdUsuarioElimina;
            }
            set
            {
                this.entic_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Entic_dFechaElimina
        {
            get
            {
                return this.entic_dFechaElimina;
            }
            set
            {
                this.entic_dFechaElimina = value;
            }
        }

        #endregion "Propiedades"

    }


}
