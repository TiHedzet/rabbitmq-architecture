-- =========================================================
-- Producer ID sequence initialization script
-- =========================================================

-- Create sequence if it does not exist
CREATE SEQUENCE IF NOT EXISTS producer_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;

-- Reset sequence to 1 (useful for development environments)
-- This ensures deterministic IDs per fresh environment
ALTER SEQUENCE producer_id_seq RESTART WITH 1;
