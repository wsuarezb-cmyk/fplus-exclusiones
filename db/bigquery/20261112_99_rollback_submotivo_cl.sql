-- ADVERTENCIA: al eliminar esta columna se perderán los valores de submotivo
-- que se hayan escrito en BigQuery. Respaldar los datos antes de ejecutar.
-- Preparado para revisión; no ejecutar sin aprobación.
ALTER TABLE `bi-fcom-drmb-sell-in-sbx.sandbox_avicunac.t_log_sx_gsc_exclusiones_cl`
DROP COLUMN IF EXISTS submotivo;
