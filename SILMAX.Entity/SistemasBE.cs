using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class SistemasBE
    {

        public SistemasBE()
        {
        }

        #region "Atributos"

        private int sistc_iIdSistema;
        private string sistc_iCodigoSistema;
        private string sistc_vNombreCorto;
        private string sistc_vNombreLargo;
        private int sistc_iEstado_Registro;
        private int sistc_iIdUsuario_Registro;
        private int sistc_dFec_Registro;
        private int? sistc_iIdUsuario_Modifica;
        private DateTime? sistc_dFec_Modifica;

        #endregion"Atributos"

        #region "Propiedades"

        public int Sistc_iIdSistema
        {
            get
            {
                return this.sistc_iIdSistema;
            }
            set
            {
                this.sistc_iIdSistema = value;
            }
        }

        public string Sistc_iCodigoSistema
        {
            get
            {
                return this.sistc_iCodigoSistema;
            }
            set
            {
                this.sistc_iCodigoSistema = value;
            }
        }

        public string Sistc_vNombreCorto
        {
            get
            {
                return this.sistc_vNombreCorto;
            }
            set
            {
                this.sistc_vNombreCorto = value;
            }
        }

        public string Sistc_vNombreLargo
        {
            get
            {
                return this.sistc_vNombreLargo;
            }
            set
            {
                this.sistc_vNombreLargo = value;
            }
        }

        public int Sistc_iEstado_Registro
        {
            get
            {
                return this.sistc_iEstado_Registro;
            }
            set
            {
                this.sistc_iEstado_Registro = value;
            }
        }

        public int Sistc_iIdUsuario_Registro
        {
            get
            {
                return this.sistc_iIdUsuario_Registro;
            }
            set
            {
                this.sistc_iIdUsuario_Registro = value;
            }
        }

        public int Sistc_dFec_Registro
        {
            get
            {
                return this.sistc_dFec_Registro;
            }
            set
            {
                this.sistc_dFec_Registro = value;
            }
        }

        public int? Sistc_iIdUsuario_Modifica
        {
            get
            {
                return this.sistc_iIdUsuario_Modifica;
            }
            set
            {
                this.sistc_iIdUsuario_Modifica = value;
            }
        }

        public DateTime? Sistc_dFec_Modifica
        {
            get
            {
                return this.sistc_dFec_Modifica;
            }
            set
            {
                this.sistc_dFec_Modifica = value;
            }
        }

        #endregion "Propiedades"

    }

}
