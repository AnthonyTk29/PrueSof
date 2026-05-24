-- ============================================
-- BaseDatos.sql
-- Script de seed para banking-microservices
-- Ejecutar DESPUÉS de levantar docker compose
-- (EF Core crea el esquema automáticamente)
-- ============================================

-- ============================================
-- Database: clientesdb (postgres-clientes)
-- ============================================

INSERT INTO public."Clientes"
  ("Nombre", "Genero", "Edad", "Identificacion", "Direccion", "Telefono", "Contrasena", "Estado", "CreatedAt", "UpdatedAt", "CreatedBy", "UpdatedBy")
VALUES
  ('Jose Lema',          'Masculino', 35, '0101010101', 'Otavalo sn y principal',  '098254785', '1234', TRUE, NOW(), NOW(), 'seed', 'seed'),
  ('Marianela Montalvo', 'Femenino',  32, '0202020202', 'Amazonas y NNUU',         '097548965', '5678', TRUE, NOW(), NOW(), 'seed', 'seed'),
  ('Juan Osorio',        'Masculino', 28, '0303030303', '13 junio y Equinoccial',  '098874587', '1245', TRUE, NOW(), NOW(), 'seed', 'seed');

-- ============================================
-- Database: cuentasdb (postgres-cuentas)
-- ============================================

INSERT INTO public."ClientesReadModel"
  ("ClienteId", "Nombre", "Identificacion", "Estado", "CreatedAt", "UpdatedAt", "CreatedBy", "UpdatedBy")
VALUES
  (1, 'Jose Lema',          '0101010101', TRUE, NOW(), NOW(), 'seed', 'seed'),
  (2, 'Marianela Montalvo', '0202020202', TRUE, NOW(), NOW(), 'seed', 'seed'),
  (3, 'Juan Osorio',        '0303030303', TRUE, NOW(), NOW(), 'seed', 'seed');

INSERT INTO public."Cuentas"
  ("NumeroCuenta", "TipoCuenta", "SaldoInicial", "SaldoDisponible", "ClienteId", "Estado", "CreatedAt", "UpdatedAt", "CreatedBy", "UpdatedBy")
VALUES
  ('478758', 'AHORRO',    2000, 2000, 1, TRUE, NOW(), NOW(), 'seed', 'seed'),
  ('225487', 'CORRIENTE', 100,  100,  2, TRUE, NOW(), NOW(), 'seed', 'seed'),
  ('495878', 'AHORRO',       0,    0, 3, TRUE, NOW(), NOW(), 'seed', 'seed'),
  ('496825', 'AHORRO',     540,  540, 2, TRUE, NOW(), NOW(), 'seed', 'seed'),
  ('585545', 'CORRIENTE', 1000, 1000, 1, TRUE, NOW(), NOW(), 'seed', 'seed');

INSERT INTO public."Movimientos"
  ("CuentaId", "NumeroCuenta", "TipoMovimiento", "Valor", "Saldo", "Fecha", "CreatedAt", "UpdatedAt", "CreatedBy", "UpdatedBy")
SELECT c."Id", '478758', 'RETIRO',   575, 1425, TIMESTAMPTZ '2022-02-01 10:30:00+00', NOW(), NOW(), 'seed', 'seed' FROM public."Cuentas" c WHERE c."NumeroCuenta" = '478758'
UNION ALL
SELECT c."Id", '225487', 'DEPOSITO', 600,  700, TIMESTAMPTZ '2022-02-10 11:00:00+00', NOW(), NOW(), 'seed', 'seed' FROM public."Cuentas" c WHERE c."NumeroCuenta" = '225487'
UNION ALL
SELECT c."Id", '495878', 'DEPOSITO', 150,  150, TIMESTAMPTZ '2022-02-03 09:15:00+00', NOW(), NOW(), 'seed', 'seed' FROM public."Cuentas" c WHERE c."NumeroCuenta" = '495878'
UNION ALL
SELECT c."Id", '496825', 'RETIRO',   540,    0, TIMESTAMPTZ '2022-02-08 14:45:00+00', NOW(), NOW(), 'seed', 'seed' FROM public."Cuentas" c WHERE c."NumeroCuenta" = '496825';

UPDATE public."Cuentas" SET "SaldoDisponible" = 1425, "UpdatedAt" = NOW() WHERE "NumeroCuenta" = '478758';
UPDATE public."Cuentas" SET "SaldoDisponible" =  700, "UpdatedAt" = NOW() WHERE "NumeroCuenta" = '225487';
UPDATE public."Cuentas" SET "SaldoDisponible" =  150, "UpdatedAt" = NOW() WHERE "NumeroCuenta" = '495878';
UPDATE public."Cuentas" SET "SaldoDisponible" =    0, "UpdatedAt" = NOW() WHERE "NumeroCuenta" = '496825';
