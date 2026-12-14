using Microsoft.Data.SqlClient;
using Dashboard.Features.Shared;

namespace Dashboard.Features.Gas.Services;

public class GasTransitoResumenService : IGasTransitoResumenService
{
    private readonly string _connectionString;

    public GasTransitoResumenService(IConfiguration configuration)
    {
        _connectionString = SqlDataAccess.GetRequiredConnectionString(configuration);
    }

    public async Task<object> ObtenerPorFechaAsync(DateOnly fecha)
    {
        var proveedor = new List<string>();
        var cliente = new List<string>();
        var programado = new List<double>();
        var porcentaje_participacion = new List<double>();
        var ejecutado = new List<double>();
        var hoy = new List<double>();
        var entrega_mutun = new List<double>();

        var lista_proveedores = new List<object>();
        var lista_clientes = new List<object>();

        var cantidad_datos = 0;

        const string sql = @"
                SELECT 
                    proveedor,
                    cliente,
                    ROUND(ISNULL(programado, 0), 2) AS programado,
                    ROUND(ISNULL(porcentaje_participacion * 100, 0), 2) AS porcentaje_participacion,
                    ROUND(ISNULL(ejecutado, 0), 2) AS ejecutado,
                    ROUND(ISNULL(hoy, 0), 2) AS hoy,
                    ROUND(ISNULL(entrega_mutun, 0), 2) AS entrega_mutun
                FROM gas_transito_resumen 
                WHERE 1=1
                AND (NOT cliente IS NULL AND cliente <> '')
                AND CAST(fecha AS DATE) = @fechaFiltro
                ORDER BY ejecutado ASC";

        await using var conexion = new SqlConnection(_connectionString);
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@fechaFiltro", System.Data.SqlDbType.Date).Value =
            fecha.ToDateTime(TimeOnly.MinValue);

        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            proveedor.Add(lector.GetStringOrEmpty("proveedor"));
            cliente.Add(lector.GetStringOrEmpty("cliente"));
            programado.Add(lector.GetRequiredDouble("programado"));
            porcentaje_participacion.Add(lector.GetRequiredDouble("porcentaje_participacion"));
            ejecutado.Add(lector.GetRequiredDouble("ejecutado"));
            hoy.Add(lector.GetRequiredDouble("hoy"));
            entrega_mutun.Add(lector.GetRequiredDouble("entrega_mutun"));

            lista_proveedores.Add(new {
                name = lector.GetRequiredString("proveedor").Trim(),
                value = lector.GetRequiredDouble("ejecutado")
            });

            lista_clientes.Add(new {
                name = lector.GetRequiredString("cliente").Trim(),
                value = lector.GetRequiredDouble("ejecutado")
            });
            cantidad_datos++;
        }

        var resultado = new
        {
            proveedor,
            cliente,
            programado,
            porcentaje_participacion,
            ejecutado,
            hoy,
            entrega_mutun,
            lista_proveedores,
            lista_clientes,
            cantidad_datos
        };

        return resultado;
    }

    public async Task<object> ObtenerMensualPorFechaAsync(DateOnly fecha)
    {

        DateTime fechaInicio = new DateTime(fecha.Year, fecha.Month, 1);

        var lista = new List<object>();
        var cantidad_datos = 0;

        const string sql = @"
                SELECT 
                    proveedor,
                    cliente,
                    DAY(fecha) AS dia,
                    ROUND(ISNULL(programado, 0), 2) AS programado,
                    ROUND(ISNULL(ejecutado, 0), 2) AS ejecutado
                FROM gas_transito_resumen 
                WHERE 1=1 
                AND (NOT cliente IS NULL AND cliente <> '')
                AND CAST(fecha AS DATE) >= @fechaInicio AND CAST(fecha AS DATE) <= @fechaFin
                ORDER BY proveedor, DAY(fecha)";

        await using var conexion = new SqlConnection(_connectionString);
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@fechaInicio", System.Data.SqlDbType.Date).Value =
            fechaInicio;
        
        comando.Parameters.Add("@fechaFin", System.Data.SqlDbType.Date).Value =
            fecha.ToDateTime(TimeOnly.MinValue);

        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            lista.Add(new
            {
                proveedor = lector.GetStringOrEmpty("proveedor"),
                cliente = lector.GetStringOrEmpty("cliente"),
                dia = lector.GetRequiredInt32("dia"),
                programado = lector.GetDoubleOrDefault("programado", 0),
                ejecutado = lector.GetDoubleOrDefault("ejecutado", 0)   
            });
            
            cantidad_datos = cantidad_datos + 1;

        }

        return lista;
    }

    public async Task<object> ObtenerAcumuladoMensualPorFechaAsync(DateOnly fecha)
    {

        DateTime fechaInicio = new DateTime(fecha.Year, fecha.Month, 1);

        var lista = new List<object>();
        var cantidad_datos = 0;

        const string sql = @"
                SELECT 
                    DAY(fecha) AS dia,
                    ROUND(SUM(ISNULL(programado, 0)), 2) AS programado,
                    ROUND(SUM(ISNULL(ejecutado, 0)), 2) AS ejecutado
                FROM gas_transito_resumen 
                WHERE 1=1
                AND (NOT cliente IS NULL AND cliente <> '')
                AND CAST(fecha AS DATE) >= @fechaInicio AND CAST(fecha AS DATE) <= @fechaFin
                GROUP BY DAY(fecha)
                ORDER BY DAY(fecha)";

        await using var conexion = new SqlConnection(_connectionString);
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@fechaInicio", System.Data.SqlDbType.Date).Value =
            fechaInicio;
        
        comando.Parameters.Add("@fechaFin", System.Data.SqlDbType.Date).Value =
            fecha.ToDateTime(TimeOnly.MinValue);

        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            lista.Add(new
            {
                dia = lector.GetRequiredInt32("dia"),
                programado = lector.GetDoubleOrDefault("programado", 0),
                ejecutado = lector.GetDoubleOrDefault("ejecutado", 0)   
            });
            
            cantidad_datos = cantidad_datos + 1;

        }

        return lista;
    }
}
