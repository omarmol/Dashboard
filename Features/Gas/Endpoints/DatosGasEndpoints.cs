using Dashboard.Features.Gas.Services;

namespace Dashboard.Features.Gas.Endpoints;

public static class DatosGasEndpoints
{
    public static void MapDatosGasEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/gas");

        grupo.MapGet("/entregas-plantas", async (DateOnly fecha, IGasEntregasPlantasService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });
        grupo.MapGet("/entregas-ductos", async (DateOnly fecha, IGasEntregasDuctosService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });

        grupo.MapGet("/transito-resumen", async (DateOnly fecha, IGasTransitoResumenService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });

        grupo.MapGet("/consumo-termoelectricas", async (DateOnly fecha, IGasConsumoXTermoelectricaService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });

        grupo.MapGet("/capacidad", async (DateOnly fecha, IGasCapacidadService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });

        grupo.MapGet("/recepciones", async (DateOnly fecha, IGasRecepcionesService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });

        grupo.MapGet("/participacion-cargador", async (DateOnly fecha, IGasParticipacionXCargadorService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });

        grupo.MapGet("/transporte-sistema", async (DateOnly fecha, IGasTransporteXSistemaService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });
        
        grupo.MapGet("/consumo-ciudad", async (DateOnly fecha, IGasConsumoXCiudadService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });

        grupo.MapGet("/transportado-mensual", async (DateOnly fecha, IGasTransportadoMensualService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });

        grupo.MapGet("/transporte-empresa", async (DateOnly fecha, IGasTransporteXEmpresaService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });

        grupo.MapGet("/cumplimiento", async (DateOnly fecha, IGasCumplimientoService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerPorFechaAsync(fecha));
        });

        grupo.MapGet("/kpi-cumplimiento-transito", async (DateOnly fecha, IGasKpiService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerCumplimientoTransitoAsync(fecha));
        });

        grupo.MapGet("/kpi-cumplimiento-programado-transito", async (DateOnly fecha, IGasKpiService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerCumplimientoProgramadoTransitoAsync(fecha));
        });

        grupo.MapGet("/kpi-proveedores-activos-transito", async (DateOnly fecha, IGasKpiService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerProveedoresActivosTransitoAsync(fecha));
        });

        grupo.MapGet("/transito-resumen-mensual", async (DateOnly fecha, IGasTransitoResumenService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerMensualPorFechaAsync(fecha));
        });

        grupo.MapGet("/transito-resumen-acumulado-mensual", async (DateOnly fecha, IGasTransitoResumenService servicio) =>
        {
            return Results.Ok(await servicio.ObtenerAcumuladoMensualPorFechaAsync(fecha));
        });
    }
}