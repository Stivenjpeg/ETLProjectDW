using System.Data;
using System.Text;

namespace ETLProjectDW.Services
{
    public class CsvReaderService
    {
        public DataTable LeerCSV(string ruta)
        {
            DataTable tabla = new DataTable();

            using (var reader = new StreamReader(ruta, Encoding.UTF8))
            {
                string header = reader.ReadLine().Replace("\"", "").Trim();

                char separador = header.Contains(";") ? ';' : ',';
                var columnas = header.Split(separador);

                foreach (var col in columnas)
                    tabla.Columns.Add(col.Trim());

                while (!reader.EndOfStream)
                {
                    var linea = reader.ReadLine().Replace("\"", "").Trim();
                    var valores = linea.Split(separador);

                    if (valores.Length == columnas.Length)
                        tabla.Rows.Add(valores);
                }
            }

            return tabla;
        }
    }
}