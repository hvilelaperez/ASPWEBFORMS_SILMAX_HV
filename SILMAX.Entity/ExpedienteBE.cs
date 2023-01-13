

using System;
using SILMAX.Common;

namespace SILMAX.Entity
{
      [Serializable]
      public class ExpedienteBE
      {
 
            public ExpedienteBE()
            {
            }
 
           #region "Atributos"
          
            private int expec_iIdExpediente;
            private int aatec_iIdAsunto_AreaGestion_TipoExpediente;
            private int agtec_iIdAreaGestion_TipoExpediente;
            private int? agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;
            private int? eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;
            private int? expec_iIdExpedienteAcumula;
            private int? expec_iIdExpedienteCoactivo;
            private int? expec_iIdExpedienteOrigen;
            private string expec_vIdCodigoSilmax;
            private string expec_vNumeroExpediente;
            private string expec_vNumeroExpediente_Anterior;
            private DateTime? expec_dFechaIngreso;
            private DateTime? expec_dFechaNotificacion;
            private int? tablc_iIdTablaCodigoRelevancia;
            private int? tablc_iIdCodigoRelevancia;
            private string regic_vIdRegion;
            private string ubigc_vIdDepartamento;
            private string ubigc_vIdProvincia;
            private string ubigc_vIdDistrito;
            private string expec_vNumeroSiniestro;
            private DateTime? expec_dFechaSiniestro;
            private string expec_vLugarSiniestro;
            private int? tablc_iIdTablaCodigoAreaTraslado;
            private int? tablc_iIdCodigoAreaTraslado;
            private string expec_vObservacionExpediente;
            private int tablc_iIdTablaCodigoEstadoExpediente;
            private int tablc_iIdCodigoEstadoExpediente;
            private string expec_vEjecutorCoactivo;
            private string expec_vTitularCobranza;
            private string expec_vAuxiliarCoactivo;
            private string expec_vEntidadDelegada;
            private int tablc_iIdTablaCodigoEstadoRegistro;
            private int tablc_iIdCodigoEstadoRegistro;
            private int expec_iIdUsuarioRegistra;
            private DateTime expec_dFechaRegistra;
            private int? expec_iIdUsuarioModifica;
            private DateTime? expec_dFechaModifica;
            private int? expec_iIdUsuarioElimina;
            private DateTime? expec_dFechaElimina;
            private decimal? eatpc_nMontoPretension;
            private string eatpc_nMontoPretensionMoneda;
            private int? tablc_iIdTablaCodigoTipoMarca;
            private int? tablc_iIdCodigoTipoMarca;
            private string expec_vDescripcionMarca;
            private int? tablc_iIdTablaCodigoClaseMarca;
            private int? tablc_iIdCodigoClaseMarca;
            private string expec_vTitularMarca;
            private string expec_vUsuarioMarca;
            private string expec_vNumeroCertificado;
            private DateTime? expec_dFechaVigenciaRegistro;
            private int? tablc_iIdTablaCodigoAmbito;
            private int? tablc_iIdCodigoAmbito;

          private DateTime? expec_dFechaSiniestroFin;
          private DateTime? expec_dFechaNotificacionFin;

          #endregion"Atributos"

         #region "Propiedades"

         public int Expec_iIdExpediente
            {
                  get
                  {
                        return this.expec_iIdExpediente;
                  }
                  set
                  {
                        this.expec_iIdExpediente=value;
                  }

            }
        
         public int Aatec_iIdAsunto_AreaGestion_TipoExpediente
            {
                  get
                  {
                        return this.aatec_iIdAsunto_AreaGestion_TipoExpediente;
                  }
                  set
                  {
                        this.aatec_iIdAsunto_AreaGestion_TipoExpediente=value;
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
                        this.agtec_iIdAreaGestion_TipoExpediente=value;
                  }
            }   

         public int? Agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental
            {
                  get
                  {
                        return this.agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental;
                  }
                  set
                  {
                        this.agvpc_iIdAreaGestion_TipoExpediente_ViaProcedimental=value;
                  }
            }

         public int? Eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente
            {
                  get
                  {
                        return this.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente;
                  }
                  set
                  {
                        this.eatec_iIdEntidadDependencia_AreaGestion_TipoExpediente=value;
                  }
            }
 
         public int? Expec_iIdExpedienteAcumula
            {
                  get
                  {
                        return this.expec_iIdExpedienteAcumula;
                  }
                  set
                  {
                        this.expec_iIdExpedienteAcumula=value;
                  }
            }
 
         public int? Expec_iIdExpedienteCoactivo
            {
                  get
                  {
                        return this.expec_iIdExpedienteCoactivo;
                  }
                  set
                  {
                        this.expec_iIdExpedienteCoactivo=value;
                  }
            }
 
         public int? Expec_iIdExpedienteOrigen
            {
                  get
                  {
                        return this.expec_iIdExpedienteOrigen;
                  }
                  set
                  {
                        this.expec_iIdExpedienteOrigen=value;
                  }
            }
 
         public string Expec_vIdCodigoSilmax
            {
                  get
                  {
                        return this.expec_vIdCodigoSilmax;
                  }
                  set
                  {
                        this.expec_vIdCodigoSilmax=value;
                  }
            }
 
         public string Expec_vNumeroExpediente
            {
                  get
                  {
                        return this.expec_vNumeroExpediente;
                  }
                  set
                  {
                        this.expec_vNumeroExpediente=value;
                  }
            }
 
         public string Expec_vNumeroExpediente_Anterior

            {

                  get

                  {

                        return this.expec_vNumeroExpediente_Anterior;

                  }

                  set

                  {

                        this.expec_vNumeroExpediente_Anterior=value;

                  }

            }

         public DateTime? Expec_dFechaIngreso
            {
                  get
                  {
                        return this.expec_dFechaIngreso;
                  }
                  set
                  {
                        this.expec_dFechaIngreso=value;
                  }
            }
 
         public DateTime? Expec_dFechaNotificacion
            {
                  get
                  {
                        return this.expec_dFechaNotificacion;
                  }
                  set
                  {
                       this.expec_dFechaNotificacion=value;

                  }

            }

          public DateTime? Expec_dFechaNotificacionFin
          {
              get
              {
                  return this.expec_dFechaNotificacionFin;
              }
              set
              {
                  this.expec_dFechaNotificacionFin = value;

              }

          }

         public int? Tablc_iIdTablaCodigoRelevancia
            {
                  get
                  {
                        return this.tablc_iIdTablaCodigoRelevancia;
                  }
                  set
                  {
                        this.tablc_iIdTablaCodigoRelevancia=value;
                  }
            }
 
         public int? Tablc_iIdCodigoRelevancia
            {
                 get
                  {
                        return this.tablc_iIdCodigoRelevancia;
                  }
                  set
                  {
                        this.tablc_iIdCodigoRelevancia=value;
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
                        this.regic_vIdRegion=value;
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
                        this.ubigc_vIdDepartamento=value;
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
                        this.ubigc_vIdProvincia=value;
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
                        this.ubigc_vIdDistrito=value;
                  }
            }
 
         public string Expec_vNumeroSiniestro
            {
                  get
                  {
                        return this.expec_vNumeroSiniestro;
                  }
                  set
                  {
                        this.expec_vNumeroSiniestro=value;
                  }
            }
 
         public DateTime? Expec_dFechaSiniestro
            {
                  get
                  {
                        return this.expec_dFechaSiniestro;
                  }
                  set
                  {
                        this.expec_dFechaSiniestro=value;
                  }
            }

          public DateTime? Expec_dFechaSiniestroFin
          {
              get
              {
                  return this.expec_dFechaSiniestroFin;
              }
              set
              {
                  this.expec_dFechaSiniestroFin = value;
              }
          }
 
         public string Expec_vLugarSiniestro
            {
                  get
                  {
                        return this.expec_vLugarSiniestro;
                  }
                  set
                  {
                        this.expec_vLugarSiniestro=value;
                  }
            }

         public int? Tablc_iIdTablaCodigoAreaTraslado
            {
                  get
                  {
                        return this.tablc_iIdTablaCodigoAreaTraslado;
                  }
                  set
                  {
                        this.tablc_iIdTablaCodigoAreaTraslado=value;
                  }
            }

         public int? Tablc_iIdCodigoAreaTraslado
            {
                  get
                  {
                        return this.tablc_iIdCodigoAreaTraslado;
                  }
                  set
                  {
                        this.tablc_iIdCodigoAreaTraslado=value;
                  }
            }

         public string Expec_vObservacionExpediente
            {
                  get
                  {
                        return this.expec_vObservacionExpediente;
                  }
                  set
                  {
                        this.expec_vObservacionExpediente=value;
                  }
            }

         public int Tablc_iIdTablaCodigoEstadoExpediente
            {
                  get
                  {
                        return this.tablc_iIdTablaCodigoEstadoExpediente;
                  }
                  set
                  {
                        this.tablc_iIdTablaCodigoEstadoExpediente=value;
                  }
            }
 
         public int Tablc_iIdCodigoEstadoExpediente
            {
                  get
                  {
                        return this.tablc_iIdCodigoEstadoExpediente;
                  }
                  set
                  {
                        this.tablc_iIdCodigoEstadoExpediente=value;
                  }
            }
 
         public string Expec_vEjecutorCoactivo
            {
                  get
                  {
                        return this.expec_vEjecutorCoactivo;
                  }
                  set
                  {
                        this.expec_vEjecutorCoactivo=value;
                  }
            }
 
         public string Expec_vTitularCobranza
            {
                  get
                  {
                        return this.expec_vTitularCobranza;
                  }
                  set
                  {
                        this.expec_vTitularCobranza=value;
                  }
            }
 
         public string Expec_vAuxiliarCoactivo
            {
                  get
                  {
                        return this.expec_vAuxiliarCoactivo;
                  }
                  set
                  {
                        this.expec_vAuxiliarCoactivo=value;
                  }
            }
 
         public string Expec_vEntidadDelegada
            {
                  get
                  {
                        return this.expec_vEntidadDelegada;
                  }
                  set
                  {
                        this.expec_vEntidadDelegada=value;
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
                        this.tablc_iIdTablaCodigoEstadoRegistro=value;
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
                        this.tablc_iIdCodigoEstadoRegistro=value;
                  }
            }
 
        public int Expec_iIdUsuarioRegistra
            {
                  get
                  {
                        return this.expec_iIdUsuarioRegistra;
                  }
                  set
                  {
                        this.expec_iIdUsuarioRegistra=value;
                  }
            }

        public DateTime Expec_dFechaRegistra
            {
                  get
                  {
                        return this.expec_dFechaRegistra;
                  }
                  set
                  {
                        this.expec_dFechaRegistra=value;
                  }
            }

        public int? Expec_iIdUsuarioModifica
            {
                  get
                  {
                        return this.expec_iIdUsuarioModifica;
                  }
                  set
                  {
                        this.expec_iIdUsuarioModifica=value;
                  }
            }
 
        public DateTime? Expec_dFechaModifica
            {
                  get
                  {
                        return this.expec_dFechaModifica;
                  }
                  set
                  {
                        this.expec_dFechaModifica=value;
                  }
            }
 
        public int? Expec_iIdUsuarioElimina
            {
                  get
                  {
                        return this.expec_iIdUsuarioElimina;
                  }
                  set
                  {
                        this.expec_iIdUsuarioElimina=value;
                  }
            }
 
        public DateTime? Expec_dFechaElimina
            {
                  get
                  {
                        return this.expec_dFechaElimina;
                  }
                  set
                  {
                        this.expec_dFechaElimina=value;
                  }
            }
 
        public decimal? Eatpc_nMontoPretension
            {
                  get
                  {
                return this.eatpc_nMontoPretension;
                  }
                  set
                  {
                this.eatpc_nMontoPretension = value;
                  }
            }

        public string Eatpc_nMontoPretensionMoneda
        {
            get
            {
                return this.eatpc_nMontoPretensionMoneda;
            }
            set
            {
                this.eatpc_nMontoPretensionMoneda = value;
           }
        }

        public int? Tablc_iIdTablaCodigoTipoMarca
        {
            get
            {
                return this.tablc_iIdTablaCodigoTipoMarca;
            }
            set
            {
                this.tablc_iIdTablaCodigoTipoMarca = value;
            }
        }

        public int? Tablc_iIdCodigoTipoMarca
        {
            get
            {
                return this.tablc_iIdCodigoTipoMarca;
            }
            set
            {
                this.tablc_iIdCodigoTipoMarca = value;
            }
        }

        public string Expec_vDescripcionMarca
        {
            get
            {
                return this.expec_vDescripcionMarca;
            }
            set
            {
                this.expec_vDescripcionMarca = value;
            }
        }

        public int? Tablc_iIdTablaCodigoClaseMarca
        {
            get
            {
                return this.tablc_iIdTablaCodigoClaseMarca;
            }
            set
            {
                this.tablc_iIdTablaCodigoClaseMarca = value;
            }
        }

        public int? Tablc_iIdCodigoClaseMarca
        {
            get
            {
                return this.tablc_iIdCodigoClaseMarca;
            }
            set
            {
                this.tablc_iIdCodigoClaseMarca = value;
            }
        }

        public string Expec_vTitularMarca
        {
            get
            {
                return this.expec_vTitularMarca;
            }
            set
            {
                this.expec_vTitularMarca = value;
            }
        }

        public string Expec_vUsuarioMarca
        {
            get
            {
                return this.expec_vUsuarioMarca;
            }
            set
            {
                this.expec_vUsuarioMarca = value;
            }
        }

        public string Expec_vNumeroCertificado
        {
            get
            {
                return this.expec_vNumeroCertificado;
            }
            set
            {
                this.expec_vNumeroCertificado = value;
            }
        }

        public DateTime? Expec_dFechaVigenciaRegistro
        {
            get
            {
                return this.expec_dFechaVigenciaRegistro;
            }
            set
            {
                this.expec_dFechaVigenciaRegistro = value;
            }
        }

        public int? Tablc_iIdTablaCodigoAmbito
        {
            get
            {
                return this.tablc_iIdTablaCodigoAmbito;
            }
            set
            {
                this.tablc_iIdTablaCodigoAmbito = value;
            }
        }

        public int? Tablc_iIdCodigoAmbito
        {
            get
            {
                return this.tablc_iIdCodigoAmbito;
            }
            set
            {
                this.tablc_iIdCodigoAmbito = value;
            }
        }
          
            #endregion "Propiedades"
      }
}
