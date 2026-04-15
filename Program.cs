using ETLProjectDW.Services;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(" Iniciando ETL...\n");

        var config = ConfigService.Cargar();

        
        LimpiarTablas(config.ConnectionString);

        var csvService = new CsvReaderService();
        var bulkService = new BulkInsertService(config.ConnectionString);

        Ejecutar(config.RutaBase, "dim_ubicacion.csv", "DimUbicacion", csvService, bulkService);
        Ejecutar(config.RutaBase, "dim_categoria.csv", "DimCategoria", csvService, bulkService);
        Ejecutar(config.RutaBase, "dim_estado.csv", "DimEstado", csvService, bulkService);
        Ejecutar(config.RutaBase, "dim_tiempo.csv", "DimTiempo", csvService, bulkService);
        Ejecutar(config.RutaBase, "dim_producto.csv", "DimProducto", csvService, bulkService);
        Ejecutar(config.RutaBase, "dim_cliente.csv", "DimCliente", csvService, bulkService);
        Ejecutar(config.RutaBase, "fact_ventas.csv", "FactVentas", csvService, bulkService);

        Console.WriteLine("ETL COMPLETADO \n");
        Console.ReadLine();
    }

    static void Ejecutar(string rutaBase, string archivo, string tabla, CsvReaderService csv, BulkInsertService bulk)
    {
        Console.WriteLine($"Procesando {tabla}...");

        var ruta = Path.Combine(rutaBase, archivo);
        var data = csv.LeerCSV(ruta);

        bulk.Insertar(tabla, data);

        Console.WriteLine($" {tabla} cargada\n");
    }

    
    static void LimpiarTablas(string connStr)
    {
        using (var conn = new Microsoft.Data.SqlClient.SqlConnection(connStr))
        {
            conn.Open();

           
            var disable = "EXEC sp_msforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL'";
            new Microsoft.Data.SqlClient.SqlCommand(disable, conn).ExecuteNonQuery();

            var comandos = new string[]
            {
                "DELETE FROM FactVentas",
                "DELETE FROM DimCliente",
                "DELETE FROM DimProducto",
                "DELETE FROM DimCategoria",
                "DELETE FROM DimEstado",
                "DELETE FROM DimUbicacion",
                "DELETE FROM DimTiempo"
            };

            foreach (var sql in comandos)
            {
                new Microsoft.Data.SqlClient.SqlCommand(sql, conn).ExecuteNonQuery();
            }

            
            var enable = "EXEC sp_msforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL'";
            new Microsoft.Data.SqlClient.SqlCommand(enable, conn).ExecuteNonQuery();
        }

        Console.WriteLine("Tablas limpiadas correctamente\n ");
    }
}
