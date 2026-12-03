using Microsoft.Data.SqlClient;
using Dashboard.Features.Shared;
//using ProductosApp.Models;

namespace Dashboard.Features.Gas.Services;

public class GasKpiService : IGasKpiService
{
    private readonly string _connectionString;

    public GasKpiService(IConfiguration configuration)
    {
        _connectionString = SqlDataAccess.GetRequiredConnectionString(configuration);
    }

    public async Task<object> ObtenerCumplimientoTransitoAsync(DateOnly fecha)
    {

        var cantidad_datos = 0; 
        var ejecutado_hoy = 0.0;
        var programado_hoy = 0.0;
        var cumplimiento_hoy = 0.0;


        const string sql = @"
                select sum(ejecutado) as ejecutado, sum(programado) as programado
                from gas_transito_resumen
                where 1=1
                AND (NOT cliente IS NULL AND cliente <> '')
                and fecha = @fechaFiltro";

        await using var conexion = new SqlConnection(_connectionString);
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@fechaFiltro", System.Data.SqlDbType.Date).Value =
            fecha.ToDateTime(TimeOnly.MinValue);

        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            ejecutado_hoy = lector.GetDoubleOrDefault("ejecutado", 0);
            programado_hoy = lector.GetDoubleOrDefault("programado", 0);
            cumplimiento_hoy = programado_hoy == 0 ? 0 : Math.Round((ejecutado_hoy - programado_hoy) / programado_hoy * 100, 1);
            cantidad_datos++;
        }

        var resultado = new
        {
            ejecutado_hoy,
            programado_hoy,
            cumplimiento_hoy,
            cantidad_datos
        };

        return resultado;
    }
    
    public async Task<object> ObtenerCumplimientoProgramadoTransitoAsync(DateOnly fecha)
    {

        //var cumplimiento_hoy = 0.0;
        var cantidad_datos = 0; 

        var programado_hoy = 0.0;
        var programado_ayer = 0.0;

        var cumplimiento_ayer = 0.0;


        const string sql = @"
                SELECT sum(programado) as programado
                FROM gas_transito_resumen
                where 1=1
                AND (NOT cliente IS NULL AND cliente <> '')
                AND fecha = @fechaFiltro";

        await using var conexion_hoy = new SqlConnection(_connectionString);
        await conexion_hoy.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion_hoy);
        comando.Parameters.Add("@fechaFiltro", System.Data.SqlDbType.Date).Value =
            fecha.ToDateTime(TimeOnly.MinValue);

        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            programado_hoy = lector.GetDoubleOrDefault("programado", 0);
            cantidad_datos++;
        }


        fecha = fecha.AddDays(-1);

        const string sql2 = @"
                SELECT sum(programado) as programado
                FROM gas_transito_resumen
                WHERE 1=1
                AND (NOT cliente IS NULL AND cliente <> '')
                AND fecha = @fechaFiltro";
                
        await using var conexion_ayer = new SqlConnection(_connectionString);
        await conexion_ayer.OpenAsync();

        await using var comando2 = new SqlCommand(sql2, conexion_ayer);
        comando2.Parameters.Add("@fechaFiltro", System.Data.SqlDbType.Date).Value =
            fecha.ToDateTime(TimeOnly.MinValue);

        await using var lector2 = await comando2.ExecuteReaderAsync();

        while (await lector2.ReadAsync())
        {
            programado_ayer = lector2.GetDoubleOrDefault("programado", 0);
            cumplimiento_ayer = programado_ayer == 0 ? 0 : Math.Round((programado_hoy - programado_ayer) / programado_ayer * 100, 1);
            //Console.WriteLine($"Ejecutado ayer: {ejecutado_ayer}, Ejecutado hoy: {ejecutado_hoy}, Cumplimiento ayer: {cumplimiento_ayer}");
            cantidad_datos++;
        }


        var resultado = new
        {
            programado_hoy,
            programado_ayer,
            cumplimiento_ayer,
            cantidad_datos
        };

        return resultado;
    }

    public async Task<object> ObtenerProveedoresActivosTransitoAsync(DateOnly fecha)
    {

        var cantidad_datos = 0; 

        var cant_proveedores = 0;
        var cant_proveedores_activos = 0;


        const string sql = @"
                SELECT count(proveedor) as cant_proveedores
                FROM gas_transito_resumen
                where 1=1
                AND fecha = @fechaFiltro";

        await using var conexion_hoy = new SqlConnection(_connectionString);
        await conexion_hoy.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion_hoy);
        comando.Parameters.Add("@fechaFiltro", System.Data.SqlDbType.Date).Value =
            fecha.ToDateTime(TimeOnly.MinValue);

        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            cant_proveedores = lector.GetInt32OrDefault("cant_proveedores", 0);
            cantidad_datos++;
        }

        const string sql2 = @"
                SELECT count(proveedor) as cant_proveedores_activos
                FROM gas_transito_resumen
                WHERE 1=1
                AND (NOT cliente IS NULL AND cliente <> '')
                AND fecha = @fechaFiltro";
                
        await using var conexion_ayer = new SqlConnection(_connectionString);
        await conexion_ayer.OpenAsync();

        await using var comando2 = new SqlCommand(sql2, conexion_ayer);
        comando2.Parameters.Add("@fechaFiltro", System.Data.SqlDbType.Date).Value =
            fecha.ToDateTime(TimeOnly.MinValue);

        await using var lector2 = await comando2.ExecuteReaderAsync();

        while (await lector2.ReadAsync())
        {
            cant_proveedores_activos = lector2.GetInt32OrDefault("cant_proveedores_activos", 0);
            cantidad_datos++;
        }


        var resultado = new
        {
            cant_proveedores,
            cant_proveedores_activos,
            cantidad_datos
        };

        return resultado;
    }
}
