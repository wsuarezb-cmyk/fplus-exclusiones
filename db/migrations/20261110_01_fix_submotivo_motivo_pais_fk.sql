-- Corrige la relación de submotivos para exigir que el motivo esté habilitado
-- en el mismo país. Preparado para revisión; no ejecutar en producción sin aprobación.
BEGIN;

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM exclusiones.sx_gsc_exclusiones_submotivo s
        LEFT JOIN exclusiones.sx_gsc_exclusiones_motivo_pais mp
          ON mp.fk_motivo = s.fk_motivo
         AND mp.pais = s.pais
        WHERE mp.fk_motivo IS NULL
    ) THEN
        RAISE EXCEPTION 'Hay submotivos sin una combinación fk_motivo/pais en motivo_pais';
    END IF;

    IF EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conrelid = 'exclusiones.sx_gsc_exclusiones_submotivo'::regclass
          AND conname = 'sx_gsc_exclusiones_submotivo_fk_motivo_fkey'
    ) THEN
        ALTER TABLE exclusiones.sx_gsc_exclusiones_submotivo
            DROP CONSTRAINT sx_gsc_exclusiones_submotivo_fk_motivo_fkey;
    END IF;

    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conrelid = 'exclusiones.sx_gsc_exclusiones_submotivo'::regclass
          AND conname = 'fk_submotivo_motivo_pais'
    ) THEN
        ALTER TABLE exclusiones.sx_gsc_exclusiones_submotivo
            ADD CONSTRAINT fk_submotivo_motivo_pais
            FOREIGN KEY (fk_motivo, pais)
            REFERENCES exclusiones.sx_gsc_exclusiones_motivo_pais (fk_motivo, pais);
    END IF;
END;
$$;

COMMIT;
