using BlazorS7Upload.Interfaces;
using BlazorS7Upload.Models;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.BigQuery.V2;
using System.Data;
using Dapper;
using Npgsql;

namespace BlazorS7Upload.Data
{
    public class ExclusionesService : IExclusionesService
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        public ExclusionesService(IConfiguration configuration)
        {

            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("db_contenido_");

        }
        public async Task<List<ExclusionesModel>> ConsultarOrdenesBigQ(List<string> parameterValues, string pais)
        {
            try
            {
                // Almacenar los resultados en una lista de objetos de la clase exclusiones
                List<ExclusionesModel> exclusiones = new List<ExclusionesModel>();

                if (pais == "TEST") pais = "CO";

                var total = parameterValues.Count;

                var division = 500;

                var vueltas = Math.Ceiling((decimal)total / division);

                for( var i = 0; i < vueltas; i++)
                {
                    var parameter = parameterValues.Skip(i * 500).Take(500).ToList();
                    // Establece tus credenciales de autenticación
                    GoogleCredential credential = GoogleCredential.FromFile(_configuration["BigQuery:CredentialsPath"]);

                    // Crea un cliente de BigQuery utilizando las credenciales
                    BigQueryClient client = BigQueryClient.Create(projectId: _configuration["BigQuery:ProjectId"], credential: credential);

                    // Crea el parámetro con el tipo y los valores correspondientes
                    var queryParameters = new BigQueryParameter[]
                    {
                        new BigQueryParameter("parametro", BigQueryDbType.Array, parameter),
                        new BigQueryParameter("pais", BigQueryDbType.String, pais)
                    };

                    // Define tu consulta
                    string query = @"
                        WITH t_orders AS (
                          SELECT 1 as fk_operator, seller_id, delivery_order_number FROM `txd-fal-corp-3p-acc-wbx.acc_fal_cl_tran_sellin.svw_bi_fcom_drmb_sharing_hub_sbx_svw_fcm_corp_seller_order_slor_prd_svw_vw_seller_order_cl`
                        WHERE last_modified_at >= DATE_SUB(CURRENT_DATE('America/Bogota'), INTERVAL 2 YEAR)
                        UNION ALL
                        SELECT 2 as fk_operator, seller_id, delivery_order_number FROM `txd-fal-corp-3p-acc-wbx.acc_fal_pe_tran_sellin.svw_bi_fcom_drmb_sharing_hub_sbx_svw_fcm_corp_seller_order_slor_prd_svw_vw_seller_order_pe`
                        WHERE last_modified_at >= DATE_SUB(CURRENT_DATE('America/Bogota'), INTERVAL 2 YEAR)
                        UNION ALL
                        SELECT 3 as fk_operator, seller_id, delivery_order_number FROM `txd-fal-corp-3p-acc-wbx.acc_fal_co_tran_sellin.svw_bi_fcom_drmb_sharing_hub_sbx_svw_fcm_corp_seller_order_slor_prd_svw_vw_seller_order_co`
                        WHERE last_modified_at >= DATE_SUB(CURRENT_DATE('America/Bogota'), INTERVAL 2 YEAR)
                        )

                        SELECT DISTINCT CAST(CURRENT_DATE('America/Bogota') AS STRING) as date,
                        COALESCE(c.short_code, '') as sellerId,
                        a.delivery_order_number as deliveryOrderNumber,
                        '' AS itemId,
                        '' AS sku_falabella,
                        '' AS responsable,
                        '' AS motivo,
                        '' AS kpi_name,
                        IF(a.fk_operator = 1, 'Chile',
                        IF(a.fk_operator = 2, 'Perú',
                        IF(a.fk_operator = 3, 'Colombia',
                        ''))) AS pais
                        FROM t_orders AS a
                        LEFT JOIN `tc-sc-bi-bigdata-cons-fcom-prd.svw_trf_corp_drmb_sllm.svw_gsc_production_seller` AS c ON c.short_code = a.seller_id
                        WHERE a.delivery_order_number IN UNNEST(@parametro)
                        AND c.short_code IS NOT NULL
                        AND IF(a.fk_operator = 1, 'CL',
                        IF(a.fk_operator = 2, 'PE',
                        IF(a.fk_operator = 3, 'CO',
                        ''))) = @pais
                    ";

                    // Ejecuta la consulta
                    BigQueryJob job = await client.CreateQueryJobAsync(query, queryParameters);
                    BigQueryResults results = await job.GetQueryResultsAsync();

                    

                    foreach (BigQueryRow fila in results)
                    {
                        ExclusionesModel exclusion = new ExclusionesModel
                        {
                            date = fila["date"]?.ToString() ?? string.Empty,
                            sellerId = fila["sellerId"]?.ToString() ?? string.Empty,
                            deliveryOrderNumber = fila["deliveryOrderNumber"]?.ToString() ?? string.Empty,
                            itemId = fila["itemId"]?.ToString() ?? string.Empty,
                            sku_falabella = fila["sku_falabella"]?.ToString() ?? string.Empty,
                            responsable = fila["responsable"]?.ToString() ?? string.Empty,
                            motivo = fila["motivo"]?.ToString() ?? string.Empty,
                            kpi_name = fila["kpi_name"]?.ToString() ?? string.Empty,
                            pais = fila["pais"]?.ToString() ?? string.Empty,
                            Excluido = string.Empty
                        };

                        exclusiones.Add(exclusion);
                    }
                }


                return exclusiones;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR ConsultarOrdenesBigQ (sin semaforo): {ex}");
                return null;
            }

        }

        public async Task<List<ExclusionesModel>> ConsultarOrdenesBigQ(List<string> parameterValues, string pais, SemaphoreSlim semaphore)
        {
            try
            {
                // Almacenar los resultados en una lista de objetos de la clase exclusiones
                List<ExclusionesModel> exclusiones = new List<ExclusionesModel>();

                if (pais == "TEST") pais = "CO";

                // Establece tus credenciales de autenticación
                GoogleCredential credential = GoogleCredential.FromFile(_configuration["BigQuery:CredentialsPath"]);

                // Crea un cliente de BigQuery utilizando las credenciales
                BigQueryClient client = BigQueryClient.Create(projectId: _configuration["BigQuery:ProjectId"], credential: credential);

                // Crea el parámetro con el tipo y los valores correspondientes
                var queryParameters = new BigQueryParameter[]
                {
                    new BigQueryParameter("parametro", BigQueryDbType.Array, parameterValues),
                    new BigQueryParameter("pais", BigQueryDbType.String, pais)
                };

                // Define tu consulta
                string query = @"
WITH t_orders AS (
  SELECT 1 AS fk_operator, seller_id, delivery_order_number
  FROM `txd-fal-corp-3p-acc-wbx.acc_fal_cl_tran_sellin.svw_bi_fcom_drmb_sharing_hub_sbx_svw_fcm_corp_seller_order_slor_prd_svw_vw_seller_order_cl`
  WHERE last_modified_at >= DATE_SUB(CURRENT_DATE('America/Bogota'), INTERVAL 2 YEAR)
    AND delivery_order_number IN UNNEST(@parametro)
  UNION ALL
  SELECT 2, seller_id, delivery_order_number
  FROM `txd-fal-corp-3p-acc-wbx.acc_fal_pe_tran_sellin.svw_bi_fcom_drmb_sharing_hub_sbx_svw_fcm_corp_seller_order_slor_prd_svw_vw_seller_order_pe`
  WHERE last_modified_at >= DATE_SUB(CURRENT_DATE('America/Bogota'), INTERVAL 2 YEAR)
    AND delivery_order_number IN UNNEST(@parametro)
  UNION ALL
  SELECT 3, seller_id, delivery_order_number
  FROM `txd-fal-corp-3p-acc-wbx.acc_fal_co_tran_sellin.svw_bi_fcom_drmb_sharing_hub_sbx_svw_fcm_corp_seller_order_slor_prd_svw_vw_seller_order_co`
  WHERE last_modified_at >= DATE_SUB(CURRENT_DATE('America/Bogota'), INTERVAL 2 YEAR)
    AND delivery_order_number IN UNNEST(@parametro)
),
sku_orden AS (
  SELECT order_number,
         STRING_AGG(DISTINCT sku, '|' ORDER BY sku) AS skus_disponibles
  FROM `tc-sc-bi-bigdata-cons-fcom-prd.svw_acc_fcm_cl_seller_experience_prd.svw_btd_opscore_orders_v4`
  WHERE @pais = 'CL'
    AND country = 'facl'
    AND ORDER_DATE >= '2025-01-01'
    AND order_number IN UNNEST(@parametro)
    AND sku IS NOT NULL
  GROUP BY order_number
),
caso_orden AS (
  SELECT FC_ExternalIDOrderSeller__c AS order_number,
         STRING_AGG(DISTINCT CaseNumber, '|' ORDER BY CaseNumber) AS casos_disponibles
  FROM `tc-sc-bi-bigdata-cons-fcom-prd.svw_tc_sc_bi_bigdata_cust_dp_prod_acc_salesforce_v2_cust_dp_prod.svw_vw_salesforce_case`
  WHERE @pais = 'CL'
    AND creation_date >= '2025-07-01'
    AND FC_Level_1__c IN ('Reclamo', 'Pedido Solicitud')
    AND FC_ExternalIDOrderSeller__c IN UNNEST(@parametro)
    AND STARTS_WITH(FC_SellerId__c, 'SC')
  GROUP BY order_number
)
SELECT
  CAST(CURRENT_DATE('America/Bogota') AS STRING) AS date,
  COALESCE(c.short_code, '') AS sellerId,
  a.delivery_order_number AS deliveryOrderNumber,
  '' AS itemId,
  '' AS sku_falabella,
  '' AS responsable,
  '' AS motivo,
  '' AS kpi_name,
  IF(a.fk_operator = 1, 'Chile', IF(a.fk_operator = 2, 'Peru', IF(a.fk_operator = 3, 'Colombia', ''))) AS pais,
  STRING_AGG(DISTINCT IF(d.deliveryOrderNumber IS NULL, '', CONCAT('Excluido', '=', d.kpi_name))) AS Excluido,
  COALESCE(so.skus_disponibles, '') AS skus_disponibles,
  COALESCE(co.casos_disponibles, '') AS casos_disponibles
FROM t_orders AS a
LEFT JOIN `tc-sc-bi-bigdata-cons-fcom-prd.svw_trf_corp_drmb_sllm.svw_gsc_production_seller` AS c
  ON c.short_code = a.seller_id
LEFT JOIN `bi-fcom-drmb-sell-in-sbx.sandbox_avicunac.t_log_sx_gsc_exclusiones_co` AS d
  ON d.deliveryOrderNumber = a.delivery_order_number
 AND a.fk_operator = 3
LEFT JOIN sku_orden AS so
  ON so.order_number = a.delivery_order_number
LEFT JOIN caso_orden AS co
  ON co.order_number = a.delivery_order_number
WHERE c.short_code IS NOT NULL
  AND IF(a.fk_operator = 1, 'CL', IF(a.fk_operator = 2, 'PE', IF(a.fk_operator = 3, 'CO', ''))) = @pais
GROUP BY ALL
";

                // Ejecuta la consulta
                BigQueryJob job = await client.CreateQueryJobAsync(query, queryParameters);
                BigQueryResults results = await job.GetQueryResultsAsync();



                foreach (BigQueryRow fila in results)
                {
                    ExclusionesModel exclusion = new ExclusionesModel
                    {
                        date = fila["date"]?.ToString() ?? string.Empty,
                        sellerId = fila["sellerId"]?.ToString() ?? string.Empty,
                        deliveryOrderNumber = fila["deliveryOrderNumber"]?.ToString() ?? string.Empty,
                        itemId = fila["itemId"]?.ToString() ?? string.Empty,
                        sku_falabella = fila["sku_falabella"]?.ToString() ?? string.Empty,
                        responsable = fila["responsable"]?.ToString() ?? string.Empty,
                        motivo = fila["motivo"]?.ToString() ?? string.Empty,
                        kpi_name = fila["kpi_name"]?.ToString() ?? string.Empty,
                        pais = fila["pais"]?.ToString() ?? string.Empty,
                        Excluido = fila["Excluido"]?.ToString() ?? string.Empty,
                        skus_disponibles = fila["skus_disponibles"]?.ToString() ?? string.Empty,
                        casos_disponibles = fila["casos_disponibles"]?.ToString() ?? string.Empty,
                    };

                    exclusiones.Add(exclusion);
                }
                
                return exclusiones;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR ConsultarOrdenesBigQ: {ex}");
                return null;
            }
            finally 
            {
                semaphore?.Release();
            }

        }

        public async Task<List<ExclusionesModel>> GetListAsync(List<string> parameterValues)
        {
            IEnumerable<ExclusionesModel> results;
            var deliveryOrderNumber = string.Concat("'", string.Join("','", parameterValues), "'");

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                var parametros = new { deliveryOrderNumber = deliveryOrderNumber };
                string query = $"SELECT * FROM exclusiones.sx_gsc_exclusiones_co WHERE \"deliveryOrderNumber\" IN (@deliveryOrderNumber)";

                results = await conn.QueryAsync<ExclusionesModel>(query, parametros);
            }

            return results.ToList();
        }

        public async Task<string> SaveChangesAsync(IList<ExclusionesModel> _exclusionesModel, string pais)
        {
            var sql = string.Empty;
            using var conn = new NpgsqlConnection(_connectionString);
            if(pais == "CO")
            {
                sql = "INSERT INTO exclusiones.sx_gsc_exclusiones_co (date, \"sellerId\", \"deliveryOrderNumber\", \"itemId\", sku_falabella, responsable, motivo, kpi_name, pais, comentario, tipo_exclusion) VALUES (@date, @sellerId, @deliveryOrderNumber, @itemId, @sku_falabella, @responsable, @motivo, @kpi_name, @pais, @comentario, @tipo_exclusion)";
            }
            if (pais == "PE")
            {
                sql = "INSERT INTO exclusiones.sx_gsc_exclusiones_pe (date, \"sellerId\", \"deliveryOrderNumber\", \"itemId\", sku_falabella, responsable, motivo, kpi_name, pais, comentario, tipo_exclusion) VALUES (@date, @sellerId, @deliveryOrderNumber, @itemId, @sku_falabella, @responsable, @motivo, @kpi_name, @pais, @comentario, @tipo_exclusion)";
            }
            if (pais == "CL")
            {
                sql = "INSERT INTO exclusiones.sx_gsc_exclusiones_cl (date, \"sellerId\", \"deliveryOrderNumber\", \"itemId\", sku_falabella, numero_caso, responsable, motivo, submotivo, kpi_name, pais, comentario, tipo_exclusion) VALUES (@date, @sellerId, @deliveryOrderNumber, @itemId, @sku_falabella, @numero_caso, @responsable, @motivo, @submotivo, @kpi_name, @pais, @comentario, @tipo_exclusion)";
            }

            int rowsAffected;
            if (pais == "CL")
            {
                await conn.OpenAsync();
                await using var transaction = await conn.BeginTransactionAsync();
                rowsAffected = await conn.ExecuteAsync(sql, _exclusionesModel, transaction);
                await transaction.CommitAsync();
            }
            else
            {
                rowsAffected = await conn.ExecuteAsync(sql, _exclusionesModel);
            }

            return $"Exclusiones efectuadas satisfactoriamente: {rowsAffected}";
        }

        #region "Kpi de exclusiones"
        public async Task<List<ExclusionesKpiModel>> GetAllKpiAsync()
        {
            IEnumerable<ExclusionesKpiModel> results;

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                string query = $"SELECT * FROM exclusiones.sx_gsc_exclusiones_kpi WHERE status <> 'deleted'";

                results = await conn.QueryAsync<ExclusionesKpiModel>(query);
            }

            return results.ToList();
        }

        public async Task<string> InsertKpiAsync(ExclusionesKpiModel _model)
        {

            using var conn = new NpgsqlConnection(_connectionString);
            var parametros = new { name = _model.name };
            var sql = @"INSERT INTO exclusiones.sx_gsc_exclusiones_kpi (name, status) VALUES(@name, 'active')";

            var rowsAffected = await conn.ExecuteAsync(sql, parametros);

            return $"Kpi insertado satisfactoriamente: {rowsAffected}";
        }

        public async Task<string> UpdateKpiAsync(ExclusionesKpiModel _model)
        {

            using var conn = new NpgsqlConnection(_connectionString);
            var parametros = new { id = _model.id, name = _model.name, status = _model.status };
            var sql = @"UPDATE exclusiones.sx_gsc_exclusiones_kpi
                        SET name = @name,
                        status = @status
                        WHERE id = @id".Trim();

            var rowsAffected = await conn.ExecuteAsync(sql, parametros);

            return $"Kpi actualizado satisfactoriamente: {rowsAffected}";
        }

        public async Task<string> DeleteKpiAsync(long id)
        {

            using var conn = new NpgsqlConnection(_connectionString);
            var parametros = new { id = id };
            var sql = @"UPDATE exclusiones.sx_gsc_exclusiones_kpi
                        SET status = 'deleted'
                        WHERE id = @id".Trim();

            var rowsAffected = await conn.ExecuteAsync(sql, parametros);

            return $"Kpi eliminado satisfactoriamente: {rowsAffected}";
        }

        #endregion

        #region "Motivo de exclusiones"

        public async Task<List<ExclusionesMotivoModel>> GetAllMotivoAsync(string pais)
        {
            var paisCatalogo = pais == "TEST" ? "CO" : pais;

            using var conn = new NpgsqlConnection(_connectionString);
            const string query = @"
SELECT a.id, a.fk_kpi, a.name, a.status, b.name AS kpi_name
FROM exclusiones.sx_gsc_exclusiones_motivo AS a
JOIN exclusiones.sx_gsc_exclusiones_motivo_pais AS mp
  ON mp.fk_motivo = a.id
 AND mp.pais = @pais
 AND mp.status <> 'deleted'
LEFT JOIN exclusiones.sx_gsc_exclusiones_kpi AS b ON b.id = a.fk_kpi
WHERE a.status <> 'deleted'";

            var results = await conn.QueryAsync<ExclusionesMotivoModel>(query, new { pais = paisCatalogo });
            return results.ToList();
        }

        public async Task<List<ExclusionesSubmotivoModel>> GetAllSubmotivoAsync(string pais)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            const string query = @"
SELECT s.id, s.fk_motivo, s.name, s.status, s.pais,
       m.name AS motivo_name, m.fk_kpi
FROM exclusiones.sx_gsc_exclusiones_submotivo AS s
JOIN exclusiones.sx_gsc_exclusiones_motivo AS m
  ON m.id = s.fk_motivo
 AND m.status <> 'deleted'
JOIN exclusiones.sx_gsc_exclusiones_motivo_pais AS mp
  ON mp.fk_motivo = s.fk_motivo
 AND mp.pais = s.pais
 AND mp.status <> 'deleted'
WHERE s.status <> 'deleted'
  AND s.pais = @pais
ORDER BY s.name";

            var results = await conn.QueryAsync<ExclusionesSubmotivoModel>(query, new { pais });
            return results.ToList();
        }

        public async Task<string> InsertMotivoAsync(ExclusionesMotivoModel _model)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var parametros = new { fk_kpi = _model.fk_kpi, name = _model.name };
            var sql = @"INSERT INTO exclusiones.sx_gsc_exclusiones_motivo (fk_kpi, name, status) VALUES(@fk_kpi, @name, 'active')";

            var rowsAffected = await conn.ExecuteAsync(sql, parametros);

            return $"Motivo insertado satisfactoriamente: {rowsAffected}";
        }

        public async Task<string> UpdateMotivoAsync(ExclusionesMotivoModel _model)
        {

            using var conn = new NpgsqlConnection(_connectionString);
            var parametros = new { id = _model.id, name = _model.name, status = _model.status };
            var sql = @"UPDATE exclusiones.sx_gsc_exclusiones_motivo
                        SET name = @name,
                        status = @status
                        WHERE id = @id".Trim();

            var rowsAffected = await conn.ExecuteAsync(sql, parametros);

            return $"Motivo actualizado satisfactoriamente: {rowsAffected}";
        }

        public async Task<string> DeleteMotivoAsync(long id)
        {

            using var conn = new NpgsqlConnection(_connectionString);
            var parametros = new { id = id };
            var sql = @"UPDATE exclusiones.sx_gsc_exclusiones_motivo
                        SET status = 'deleted'
                        WHERE id = @id".Trim();

            var rowsAffected = await conn.ExecuteAsync(sql, parametros);

            return $"Motivo eliminado satisfactoriamente: {rowsAffected}";
        }

        #endregion

    }
}
