using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.EnterpriseServices;
using SILMAX.Common;
using SILMAX.Entity;
using SILMAX.SQLDataLayer;

namespace SILMAX.BusinessLayer
{
    public class BeReporteGerenciales : ServicedComponent    
    {

        public BeReporteGerenciales()
        {
        }

        public DataTable Reporte_Procesos_Anio(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCurso, int mes_inicio, int mes_fin)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Procesos_Anio(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente, AnioCurso, mes_inicio, mes_fin);
            }
        }

        public DataTable Reporte_Procesos_Anio_AreaGestion(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCurso, int mes_inicio, int mes_fin)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Procesos_Anio_AreaGestion(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente, AnioCurso, mes_inicio, mes_fin);
            }
        }

        public DataTable Reporte_Procesos_Area_Anio(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCursoInicio, int AnioCursoFin, int Empresa)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Procesos_Area_Anio(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente, AnioCursoInicio, AnioCursoFin, Empresa);
            }
        }

        public DataTable Reporte_Procesos_Asesor_Area(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCursoInicio, int AnioCursoFin)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Procesos_Asesor_Area(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente, AnioCursoInicio, AnioCursoFin);
            }
        }

        public DataTable Reporte_Procesos_Asesor_Area_Ubicacion(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCurso, int MesCurso, int Asesor)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Procesos_Asesor_Area_Ubicacion(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente, AnioCurso, MesCurso, Asesor);
            }
        }

        public DataTable Reporte_Distribuido_Historica_Procesos_Vigentes_Asesor_Externo(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCursoInicio, int AnioCursoFin, int AnioCursoInicio_Ingreso, int AnioCursoFin_Ingreso, string Localidad, string Asunto, int TipoLitigante, string TextoAsunto, string TextoLocalidad)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Distribuido_Historica_Procesos_Vigentes_Asesor_Externo(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente, AnioCursoInicio, AnioCursoFin, AnioCursoInicio_Ingreso, AnioCursoFin_Ingreso, Localidad, Asunto, TipoLitigante, TextoAsunto, TextoLocalidad);
            }
        }

        public DataTable Reporte_Procesos_Empresa_Area_Estado(int TipoLitigante, int AnioCurso_Inicio, int AnioCurso_Fin, int Mes_inicio, int Mes_fin, int peemc_iIdPersonaEmpresa, int tablc_iIdCodigoEstadoExpediente, int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Procesos_Empresa_Area_Estado(TipoLitigante, AnioCurso_Inicio, AnioCurso_Fin, Mes_inicio, Mes_fin, peemc_iIdPersonaEmpresa, tablc_iIdCodigoEstadoExpediente, tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente);
            }
        }

        public DataTable Reporte_Procesos_Resumen_Comparativo(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioComparacion1, int AnioComparacion2, int AnioComparacionMesInicio, int AnioComparacionMesFin)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Procesos_Resumen_Comparativo(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente, AnioComparacion1, AnioComparacion2, AnioComparacionMesInicio, AnioComparacionMesFin);
            }
        }

        public DataTable Reporte_Carga_Procesal_Asesor(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCursoInicio, string Asunto, string TextoAsunto, string Asesor)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Carga_Procesal_Asesor(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente, AnioCursoInicio, Asunto, TextoAsunto, Asesor);
            }
        }

        public DataTable Reporte_Cantidad_Procesos_Trimestre_AreasGestion(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCurso)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Cantidad_Procesos_Trimestre_AreasGestion(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente, AnioCurso);
            }
        }

        public DataTable Reporte_Cantidad_Procesos_Trimestre_AreasGestion_Grafica(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCurso)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Cantidad_Procesos_Trimestre_AreasGestion_Grafica(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente, AnioCurso);
            }
        }

        public DataTable Reporte_Cantidad_Procesos_Asignados_Asesores_GastoAsociado(int tablc_iIdCodigoAreaGestion, int tablc_iIdCodigoTipoExpediente, int AnioCursoInicio, int mes_inicio, int mes_fin, string Asunto, string TextoAsunto, string Asesor, string TextoAsesor)
        {
            using (DataReporteGerenciales oDataReporteGerenciales = new DataReporteGerenciales())
            {
                return oDataReporteGerenciales.Reporte_Cantidad_Procesos_Asignados_Asesores_GastoAsociado(tablc_iIdCodigoAreaGestion, tablc_iIdCodigoTipoExpediente, AnioCursoInicio, mes_inicio, mes_fin, Asunto, TextoAsunto, Asesor, TextoAsesor);
            }
        }

    }
}
