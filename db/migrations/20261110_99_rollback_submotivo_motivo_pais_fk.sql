-- Revierte únicamente la FK compuesta; no elimina datos ni columnas.
BEGIN;

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conrelid = 'exclusiones.sx_gsc_exclusiones_submotivo'::regclass
          AND conname = 'fk_submotivo_motivo_pais'
    ) THEN
        ALTER TABLE exclusiones.sx_gsc_exclusiones_submotivo
            DROP CONSTRAINT fk_submotivo_motivo_pais;
    END IF;

    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conrelid = 'exclusiones.sx_gsc_exclusiones_submotivo'::regclass
          AND conname = 'sx_gsc_exclusiones_submotivo_fk_motivo_fkey'
    ) THEN
        ALTER TABLE exclusiones.sx_gsc_exclusiones_submotivo
            ADD CONSTRAINT sx_gsc_exclusiones_submotivo_fk_motivo_fkey
            FOREIGN KEY (fk_motivo)
            REFERENCES exclusiones.sx_gsc_exclusiones_motivo (id);
    END IF;
END;
$$;

COMMIT;
