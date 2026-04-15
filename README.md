# Proceso ETL y Data Warehouse

## 📌 Introducción
Este proyecto implementa un proceso **ETL (Extract, Transform, Load)** para cargar datos desde archivos CSV hacia un **Data Warehouse** en SQL Server.  
Se integraron diferentes tecnologías para cubrir cada etapa del proceso:

- **Python (Pandas):** limpieza y transformación de datos  
- **SQL Server:** base de datos analítica  
- **C# (.NET Console App):** proceso de carga automatizado  
- **CSV:** fuente de datos  

## 📌 Descripción del Proceso ETL
### Extracción
Los datos provienen de archivos CSV: `customers.csv`, `orders.csv`, `order_details.csv`, `products.csv`.  
Estos contienen información de clientes, órdenes, productos y ventas.

### Transformación
La transformación se realizó en Python con Pandas:  
- Limpieza de duplicados  
- Estandarización de nombres de columnas  
- Conversión de tipos de datos (fechas, números)  
- Creación de dimensiones  
- Generación de tabla de hechos  

### Carga
La aplicación en C# realiza:  
- Lectura de archivos CSV  
- Conversión a DataTable  
- Inserción en SQL Server con **SqlBulkCopy**  
- Manejo de errores y validaciones  
- Limpieza de tablas antes de cargar  

## 📌 Modelo de Datos
Se implementó un **modelo dimensional tipo estrella (Star Schema)**.  
La tabla de hechos **FactVentas** se relaciona con todas las dimensiones: Cliente, Producto, Categoría, Estado, Tiempo y Ubicación.

## 📌 Problemas y Soluciones
- Archivos no encontrados → corrección de rutas  
- PK duplicadas → limpieza previa de tablas  
- Conflictos de FK → eliminación en orden correcto  
- Errores de columnas → mapeo correcto en C#  
- Errores decimales → aumento de precisión en SQL  
- Configuración → ajuste de `appsettings.json`  

## 📌 Resultados
- Todas las dimensiones fueron cargadas correctamente  
- La tabla de hechos se pobló con datos válidos  
- El proceso ETL funciona de manera automatizada  
- Se obtuvo un modelo analítico funcional y confiable  

## 📌 Conclusión
Este proyecto permitió implementar un proceso ETL completo, integrando diferentes tecnologías para construir un **Data Warehouse** operativo.  
Se alcanzaron los objetivos de limpieza y transformación de datos, modelado dimensional, automatización del proceso de carga y manejo de errores reales.

---

