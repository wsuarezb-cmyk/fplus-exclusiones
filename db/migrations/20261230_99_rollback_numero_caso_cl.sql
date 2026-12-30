-- ADVERTENCIA: eliminar esta columna borrará los números de caso ya registrados.
-- Respaldar los datos antes de ejecutar. Preparado para revisión; no ejecutar
-- en Cloud SQL sin aprobación.
ALTER TABLE exclusiones.sx_gsc_exclusiones_cl
    DROP COLUMN IF EXISTS numero_caso;
