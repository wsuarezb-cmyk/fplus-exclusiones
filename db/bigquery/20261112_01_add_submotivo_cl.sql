-- Preparación para revisión; no ejecutar en BigQuery sin aprobación.
-- bq show confirmó que el destino es una tabla nativa y que aún no tiene submotivo.
-- La columna es nullable; los registros históricos conservarán NULL.
-- El proceso Python está fuera de alcance y debe propagar submotivo para poblarla.
ALTER TABLE `bi-fcom-drmb-sell-in-sbx.sandbox_avicunac.t_log_sx_gsc_exclusiones_cl`
ADD COLUMN IF NOT EXISTS submotivo STRING;
