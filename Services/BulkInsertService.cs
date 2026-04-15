using ETLProjectDW.Mappings;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ETLProjectDW.Services
{
    public class BulkInsertService
    {
        private readonly string _connectionString;

        public BulkInsertService(string connStr)
        {
            _connectionString = connStr;
        }

        public void Insertar(string tabla, DataTable data)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (SqlBulkCopy bulk = new SqlBulkCopy(conn))
                {
                    bulk.DestinationTableName = tabla;

                    ColumnMappings.Mapear(bulk, tabla);

                    bulk.WriteToServer(data);
                }
            }
        }
    }
}