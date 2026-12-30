-- ADVERTENCIA: eliminar esta columna borrará los números de caso ya registrados.
-- Respaldar los datos antes de ejecutar. Preparado para revisión; no ejecutar
-- en BigQuery sin aprobación.
ALTER TABLE `bi-fcom-drmb-sell-in-sbx.sandbox_avicunac.t_log_sx_gsc_exclusiones_cl`
DROP COLUMN IF EXISTS numero_caso;
