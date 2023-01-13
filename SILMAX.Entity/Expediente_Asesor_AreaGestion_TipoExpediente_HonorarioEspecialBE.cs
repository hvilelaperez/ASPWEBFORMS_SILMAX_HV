using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
    [Serializable]
    public class Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE
    {

        public Expediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecialBE()
        {
        }

        #region "Atributos"

        private int eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial;
        private int eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;
        private string eahec_vConcepto;
        private int eahec_iIdTablaCodigoHonorarioEspecial;
        private int eahec_iIdCodigoHonorarioEspecial;
        private int tablc_iIdTablaCodigoFormaPago;
        private int tablc_iIdCodigoFormaPago;
        private decimal eahec_nMontoAcordado;
        private int tablc_iIdTablaCodigoMoneda;
        private int tablc_iIdCodigoMoneda;
        private DateTime eahec_dFechaAcuerdo;
        private decimal eahec_nMontoAcordadoSoles;
        private decimal eahec_nMontoAcordadoDolares;
        private string eahec_vCondicionPago;
        private int tablc_iIdTablaCodigoEstadoRegistro;
        private int tablc_iIdCodigoRegistro;
        private int eahec_iIdUsuarioRegistra;
        private DateTime eahec_dFechaRegistra;
        private int? eahec_iIdUsuarioModifica;
        private DateTime? eahec_dFechaModifica;
        private int? eahec_iIdUsuarioElimina;
        private DateTime? eahec_dFechaElimina;
        private string eahec_vBloqueHonorarioEspecial;

        private int expec_iIdExpediente;
        private int eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento;
        private int agtec_iIdAreaGestion_TipoExpediente;


        #endregion"Atributos"

        #region "Propiedades"

        public int Eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial
        {
            get
            {
                return this.eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial;
            }
            set
            {
                this.eahec_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial = value;
            }
        }

        public int Eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento
        {
            get
            {
                return this.eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento;
            }
            set
            {
                this.eahfc_iIdExpediente_Asesor_AreaGestion_TipoExpediente_HonorarioEspecial_Fraccionamiento = value;
            }
        }

        public int Eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente
        {
            get
            {
                return this.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente;
            }
            set
            {
                this.eaatc_iIdExpediente_Asesor_AreaGestion_TipoExpediente = value;
            }
        }

        public string Eahec_vConcepto
        {
            get
            {
                return this.eahec_vConcepto;
            }
            set
            {
                this.eahec_vConcepto = value;
            }
        }

        public int Eahec_iIdTablaCodigoHonorarioEspecial
        {
            get
            {
                return this.eahec_iIdTablaCodigoHonorarioEspecial;
            }
            set
            {
                this.eahec_iIdTablaCodigoHonorarioEspecial = value;
            }
        }

        public int Eahec_iIdCodigoHonorarioEspecial
        {
            get
            {
                return this.eahec_iIdCodigoHonorarioEspecial;
            }
            set
            {
                this.eahec_iIdCodigoHonorarioEspecial = value;
            }
        }

        public int Tablc_iIdTablaCodigoFormaPago
        {
            get
            {
                return this.tablc_iIdTablaCodigoFormaPago;
            }
            set
            {
                this.tablc_iIdTablaCodigoFormaPago = value;
            }
        }

        public int Tablc_iIdCodigoFormaPago
        {
            get
            {
                return this.tablc_iIdCodigoFormaPago;
            }
            set
            {
                this.tablc_iIdCodigoFormaPago = value;
            }
        }

        public decimal Eahec_nMontoAcordado
        {
            get
            {
                return this.eahec_nMontoAcordado;
            }
            set
            {
                this.eahec_nMontoAcordado = value;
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

        public DateTime Eahec_dFechaAcuerdo
        {
            get
            {
                return this.eahec_dFechaAcuerdo;
            }
            set
            {
                this.eahec_dFechaAcuerdo = value;
            }
        }

        public decimal Eahec_nMontoAcordadoSoles
        {
            get
            {
                return this.eahec_nMontoAcordadoSoles;
            }
            set
            {
                this.eahec_nMontoAcordadoSoles = value;
            }
        }

        public decimal Eahec_nMontoAcordadoDolares
        {
            get
            {
                return this.eahec_nMontoAcordadoDolares;
            }
            set
            {
                this.eahec_nMontoAcordadoDolares = value;
            }
        }

        public string Eahec_vCondicionPago
        {
            get
            {
                return this.eahec_vCondicionPago;
            }
            set
            {
                this.eahec_vCondicionPago = value;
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

        public int Tablc_iIdCodigoRegistro
        {
            get
            {
                return this.tablc_iIdCodigoRegistro;
            }
            set
            {
                this.tablc_iIdCodigoRegistro = value;
            }
        }

        public int Eahec_iIdUsuarioRegistra
        {
            get
            {
                return this.eahec_iIdUsuarioRegistra;
            }
            set
            {
                this.eahec_iIdUsuarioRegistra = value;
            }
        }

        public DateTime Eahec_dFechaRegistra
        {
            get
            {
                return this.eahec_dFechaRegistra;
            }
            set
            {
                this.eahec_dFechaRegistra = value;
            }
        }

        public int? Eahec_iIdUsuarioModifica
        {
            get
            {
                return this.eahec_iIdUsuarioModifica;
            }
            set
            {
                this.eahec_iIdUsuarioModifica = value;
            }
        }

        public DateTime? Eahec_dFechaModifica
        {
            get
            {
                return this.eahec_dFechaModifica;
            }
            set
            {
                this.eahec_dFechaModifica = value;
            }
        }

        public int? Eahec_iIdUsuarioElimina
        {
            get
            {
                return this.eahec_iIdUsuarioElimina;
            }
            set
            {
                this.eahec_iIdUsuarioElimina = value;
            }
        }

        public DateTime? Eahec_dFechaElimina
        {
            get
            {
                return this.eahec_dFechaElimina;
            }
            set
            {
                this.eahec_dFechaElimina = value;
            }
        }

        public string Eahec_vBloqueHonorarioEspecial
        {
            get
            {
                return this.eahec_vBloqueHonorarioEspecial;
            }
            set
            {
                this.eahec_vBloqueHonorarioEspecial = value;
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


        public int Agtec_iIdAreaGestion_TipoExpediente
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

        #endregion "Propiedades"

    }

}
