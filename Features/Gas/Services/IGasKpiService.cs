//using ProductosApp.Models;

namespace Dashboard.Features.Gas.Services;

public interface IGasKpiService
{
    Task<object> ObtenerCumplimientoTransitoAsync(DateOnly fecha);

    Task<object> ObtenerCumplimientoProgramadoTransitoAsync(DateOnly fecha);

    Task<object> ObtenerProveedoresActivosTransitoAsync(DateOnly fecha);
}
