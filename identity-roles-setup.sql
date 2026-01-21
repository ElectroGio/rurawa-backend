-- Script para inicializar roles en Identity
-- Ejecutar después de crear las tablas de Identity

-- Insertar roles por defecto
INSERT INTO "AspNetRoles" ("Id", "Name", "NormalizedName", "ConcurrencyStamp")
VALUES 
    (gen_random_uuid(), 'Admin', 'ADMIN', gen_random_uuid()::text),
    (gen_random_uuid(), 'User', 'USER', gen_random_uuid()::text),
    (gen_random_uuid(), 'Manager', 'MANAGER', gen_random_uuid()::text),
    (gen_random_uuid(), 'Supervisor', 'SUPERVISOR', gen_random_uuid()::text)
ON CONFLICT DO NOTHING;

-- Nota: Este script solo inserta los roles de Identity
-- Los roles del dominio (tabla Roles) con permisos específicos
-- deben ser creados a través de la aplicación
