
namespace Dashboard.Features.Gas.Services;

public interface IGasTransitoResumenService
{
    Task<object> ObtenerPorFechaAsync(DateOnly fecha);

    Task<object> ObtenerMensualPorFechaAsync(DateOnly fecha);

    Task<object> ObtenerAcumuladoMensualPorFechaAsync(DateOnly fecha);
}
