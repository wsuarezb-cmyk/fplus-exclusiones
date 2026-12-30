-- Preparación para revisión; no ejecutar en BigQuery sin aprobación.
-- La tabla destino es nativa; sku_falabella ya existe y numero_caso no.
-- La columna nullable conserva compatibilidad con los registros actuales.
ALTER TABLE `bi-fcom-drmb-sell-in-sbx.sandbox_avicunac.t_log_sx_gsc_exclusiones_cl`
ADD COLUMN IF NOT EXISTS numero_caso STRING;
