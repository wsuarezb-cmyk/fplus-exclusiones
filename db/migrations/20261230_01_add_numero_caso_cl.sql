-- Preparación para revisión; no ejecutar en Cloud SQL sin aprobación.
-- La columna es nullable para mantener compatibilidad con registros existentes.
ALTER TABLE exclusiones.sx_gsc_exclusiones_cl
    ADD COLUMN IF NOT EXISTS numero_caso TEXT NULL;
