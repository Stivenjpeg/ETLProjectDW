using Microsoft.Data.SqlClient;

namespace ETLProjectDW.Mappings
{
    public static class ColumnMappings
    {
        public static void Mapear(SqlBulkCopy bulk, string tabla)
        {
            switch (tabla)
            {
                case "DimUbicacion":
                    bulk.ColumnMappings.Add("city", "Ciudad");
                    bulk.ColumnMappings.Add("country", "Pais");
                    bulk.ColumnMappings.Add("idubicacion", "IdUbicacion");
                    break;

                case "DimCliente":
                    bulk.ColumnMappings.Add("customerid", "IdCliente");
                    bulk.ColumnMappings.Add("firstname", "Nombre");
                    bulk.ColumnMappings.Add("lastname", "Apellido");
                    bulk.ColumnMappings.Add("email", "Email");
                    bulk.ColumnMappings.Add("idubicacion", "IdUbicacion");
                    break;

                case "DimProducto":
                    bulk.ColumnMappings.Add("productid", "IdProducto");
                    bulk.ColumnMappings.Add("productname", "NombreProducto");
                    bulk.ColumnMappings.Add("price", "PrecioBase");
                    bulk.ColumnMappings.Add("idcategoria", "IdCategoria");
                    break;

                case "DimCategoria":
                    bulk.ColumnMappings.Add("idcategoria", "IdCategoria");
                    bulk.ColumnMappings.Add("category", "NombreCategoria");
                    break;

                case "DimEstado":
                    bulk.ColumnMappings.Add("idestado", "IdEstado");
                    bulk.ColumnMappings.Add("status", "Descripcion");
                    break;

                case "DimTiempo":
                    bulk.ColumnMappings.Add("idtiempo", "IdTiempo");
                    bulk.ColumnMappings.Add("orderdate", "Fecha");
                    bulk.ColumnMappings.Add("dia", "Dia");
                    bulk.ColumnMappings.Add("mes", "Mes");
                    bulk.ColumnMappings.Add("nombremes", "NombreMes");
                    bulk.ColumnMappings.Add("trimestre", "Trimestre");
                    bulk.ColumnMappings.Add("anio", "Anio");
                    break;

                case "FactVentas":
                    bulk.ColumnMappings.Add("IdVentaFact", "IdVentaFact");
                    bulk.ColumnMappings.Add("IdCliente", "IdCliente");
                    bulk.ColumnMappings.Add("IdProducto", "IdProducto");
                    bulk.ColumnMappings.Add("IdCategoria", "IdCategoria");
                    bulk.ColumnMappings.Add("IdEstado", "IdEstado");
                    bulk.ColumnMappings.Add("Cantidad", "Cantidad");
                    bulk.ColumnMappings.Add("PrecioUnitario", "PrecioUnitario");
                    bulk.ColumnMappings.Add("TotalLinea", "TotalLinea");
                    bulk.ColumnMappings.Add("IdTiempo", "IdTiempo");
                    bulk.ColumnMappings.Add("TotalVenta", "TotalVenta");
                    break;
            }
        }
    }
}
