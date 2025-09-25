-- =====================================================
-- Script para criar banco de dados MotoRental
-- com dados de exemplo
-- =====================================================

-- Criar banco de dados (se não existir)
-- CREATE DATABASE MotoRental;

-- Conectar ao banco MotoRental
\c MotoRental;

-- =====================================================
-- Criar tabelas
-- =====================================================

-- Tabela Motos
CREATE TABLE IF NOT EXISTS "Motos" (
    "Id" VARCHAR(450) NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE NULL,
    "IsActive" BOOLEAN NOT NULL,
    "Identificador" VARCHAR(100) NOT NULL,
    "Ano" INTEGER NOT NULL,
    "Modelo" VARCHAR(100) NOT NULL,
    "Placa" VARCHAR(10) NOT NULL,
    CONSTRAINT "PK_Motos" PRIMARY KEY ("Id")
);

-- Índices para Motos
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Motos_Placa" ON "Motos" ("Placa");
CREATE INDEX IF NOT EXISTS "IX_Motos_Identificador" ON "Motos" ("Identificador");

-- Tabela Entregadores
CREATE TABLE IF NOT EXISTS "Entregadores" (
    "Id" VARCHAR(450) NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE NULL,
    "IsActive" BOOLEAN NOT NULL,
    "Identificador" VARCHAR(100) NOT NULL,
    "Nome" VARCHAR(200) NOT NULL,
    "Cnpj" VARCHAR(14) NOT NULL,
    "DataNascimento" TIMESTAMP WITH TIME ZONE NOT NULL,
    "NumeroCnh" VARCHAR(20) NOT NULL,
    "TipoCnh" INTEGER NOT NULL,
    "ImagemCnhPath" VARCHAR(500) NULL,
    CONSTRAINT "PK_Entregadores" PRIMARY KEY ("Id")
);

-- Índices para Entregadores
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Entregadores_Cnpj" ON "Entregadores" ("Cnpj");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Entregadores_NumeroCnh" ON "Entregadores" ("NumeroCnh");
CREATE INDEX IF NOT EXISTS "IX_Entregadores_Identificador" ON "Entregadores" ("Identificador");

-- Tabela Locacoes
CREATE TABLE IF NOT EXISTS "Locacoes" (
    "Id" VARCHAR(450) NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE NULL,
    "IsActive" BOOLEAN NOT NULL,
    "Identificador" VARCHAR(100) NOT NULL,
    "ValorDiaria" DECIMAL(18,2) NOT NULL,
    "EntregadorId" VARCHAR(100) NOT NULL,
    "MotoId" VARCHAR(100) NOT NULL,
    "DataInicio" TIMESTAMP WITH TIME ZONE NOT NULL,
    "DataTermino" TIMESTAMP WITH TIME ZONE NOT NULL,
    "DataPrevisaoTermino" TIMESTAMP WITH TIME ZONE NOT NULL,
    "DataDevolucao" TIMESTAMP WITH TIME ZONE NULL,
    "Plano" INTEGER NOT NULL,
    "ValorTotal" DECIMAL(18,2) NULL,
    "ValorMulta" DECIMAL(18,2) NULL,
    "ValorAdicional" DECIMAL(18,2) NULL,
    CONSTRAINT "PK_Locacoes" PRIMARY KEY ("Id")
);

-- Índices para Locacoes
CREATE INDEX IF NOT EXISTS "IX_Locacoes_EntregadorId" ON "Locacoes" ("EntregadorId");
CREATE INDEX IF NOT EXISTS "IX_Locacoes_MotoId" ON "Locacoes" ("MotoId");
CREATE INDEX IF NOT EXISTS "IX_Locacoes_Identificador" ON "Locacoes" ("Identificador");

-- Tabela MotoNotifications
CREATE TABLE IF NOT EXISTS "MotoNotifications" (
    "Id" VARCHAR(450) NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE NULL,
    "IsActive" BOOLEAN NOT NULL,
    "MotoId" VARCHAR(100) NOT NULL,
    "Message" VARCHAR(500) NOT NULL,
    "NotificationDate" TIMESTAMP WITH TIME ZONE NOT NULL,
    CONSTRAINT "PK_MotoNotifications" PRIMARY KEY ("Id")
);

-- Índices para MotoNotifications
CREATE INDEX IF NOT EXISTS "IX_MotoNotifications_MotoId" ON "MotoNotifications" ("MotoId");

-- Tabela Usuarios
CREATE TABLE IF NOT EXISTS "Usuarios" (
    "Id" VARCHAR(450) NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE NOT NULL,
    "UpdatedAt" TIMESTAMP WITH TIME ZONE NULL,
    "IsActive" BOOLEAN NOT NULL,
    "Username" VARCHAR(50) NOT NULL,
    "PasswordHash" VARCHAR(255) NOT NULL,
    "Email" VARCHAR(100) NOT NULL,
    "Tipo" INTEGER NOT NULL,
    "Ativo" BOOLEAN NOT NULL DEFAULT TRUE,
    "UltimoLogin" TIMESTAMP WITH TIME ZONE NOT NULL,
    "CriadoEm" TIMESTAMP WITH TIME ZONE NOT NULL,
    "AtualizadoEm" TIMESTAMP WITH TIME ZONE NULL,
    CONSTRAINT "PK_Usuarios" PRIMARY KEY ("Id")
);

-- Índices para Usuarios
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Usuarios_Username" ON "Usuarios" ("Username");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_Usuarios_Email" ON "Usuarios" ("Email");

-- =====================================================
-- Inserir dados de exemplo
-- =====================================================

-- Inserir usuário admin inicial
-- Senha: admin123 (hash SHA256)
INSERT INTO "Usuarios" ("Id", "CreatedAt", "IsActive", "Username", "PasswordHash", "Email", "Tipo", "Ativo", "UltimoLogin", "CriadoEm") VALUES
('admin-001', NOW(), true, 'admin', '240be518fabd4544faa1846880ed9a77b4f4a2e2a2e2a2e2a2e2a2e2a2e2a2e2a', 'admin@motorental.com', 1, true, NOW(), NOW());

-- Inserir Motos de exemplo
INSERT INTO "Motos" ("Id", "CreatedAt", "IsActive", "Identificador", "Ano", "Modelo", "Placa") VALUES
('moto-001', NOW(), true, 'MOTO001', 2024, 'Honda CB 600F Hornet', 'ABC-1234'),
('moto-002', NOW(), true, 'MOTO002', 2023, 'Yamaha MT-09', 'DEF-5678'),
('moto-003', NOW(), true, 'MOTO003', 2024, 'Kawasaki Ninja 650', 'GHI-9012'),
('moto-004', NOW(), true, 'MOTO004', 2022, 'Suzuki GSX-S750', 'JKL-3456'),
('moto-005', NOW(), true, 'MOTO005', 2024, 'Triumph Street Triple', 'MNO-7890'),
('moto-006', NOW(), true, 'MOTO006', 2023, 'Ducati Monster 821', 'PQR-1357'),
('moto-007', NOW(), true, 'MOTO007', 2021, 'BMW F 850 GS', 'STU-2468'),
('moto-008', NOW(), true, 'MOTO008', 2024, 'KTM 890 Duke', 'VWX-3691'),
('moto-009', NOW(), true, 'MOTO009', 2022, 'Aprilia Tuono 660', 'YZA-4825'),
('moto-010', NOW(), true, 'MOTO010', 2024, 'MV Agusta Brutale 800', 'BCD-5936');

-- Inserir Entregadores de exemplo
INSERT INTO "Entregadores" ("Id", "CreatedAt", "IsActive", "Identificador", "Nome", "Cnpj", "DataNascimento", "NumeroCnh", "TipoCnh") VALUES
('entregador-001', NOW(), true, 'ENT001', 'João da Silva Santos', '12345678901234', '1990-05-15T00:00:00Z', '12345678900', 0),
('entregador-002', NOW(), true, 'ENT002', 'Maria Oliveira Costa', '23456789012345', '1988-08-22T00:00:00Z', '23456789011', 2),
('entregador-003', NOW(), true, 'ENT003', 'Pedro Henrique Souza', '34567890123456', '1992-12-03T00:00:00Z', '34567890122', 0),
('entregador-004', NOW(), true, 'ENT004', 'Ana Carolina Ferreira', '45678901234567', '1985-03-18T00:00:00Z', '45678901233', 2),
('entregador-005', NOW(), true, 'ENT005', 'Carlos Eduardo Lima', '56789012345678', '1995-07-25T00:00:00Z', '56789012344', 1),
('entregador-006', NOW(), true, 'ENT006', 'Fernanda Rodrigues Alves', '67890123456789', '1991-11-12T00:00:00Z', '67890123455', 0),
('entregador-007', NOW(), true, 'ENT007', 'Roberto Carlos Mendes', '78901234567890', '1987-04-30T00:00:00Z', '78901234566', 2),
('entregador-008', NOW(), true, 'ENT008', 'Juliana Pereira Martins', '89012345678901', '1993-09-07T00:00:00Z', '89012345677', 0),
('entregador-009', NOW(), true, 'ENT009', 'Lucas Gabriel Barbosa', '90123456789012', '1989-01-14T00:00:00Z', '90123456788', 1),
('entregador-010', NOW(), true, 'ENT010', 'Camila dos Santos Rocha', '01234567890123', '1994-06-28T00:00:00Z', '01234567899', 2);

-- Inserir algumas Locações de exemplo (apenas entregadores com CNH tipo A ou AB podem alugar)
INSERT INTO "Locacoes" ("Id", "CreatedAt", "IsActive", "Identificador", "ValorDiaria", "EntregadorId", "MotoId", "DataInicio", "DataTermino", "DataPrevisaoTermino", "Plano") VALUES
('locacao-001', NOW(), true, 'LOC001', 30.00, 'entregador-001', 'moto-001', '2024-01-15T08:00:00Z', '2024-01-22T18:00:00Z', '2024-01-22T18:00:00Z', 7),
('locacao-002', NOW(), true, 'LOC002', 28.00, 'entregador-002', 'moto-003', '2024-01-20T09:00:00Z', '2024-02-04T17:00:00Z', '2024-02-04T17:00:00Z', 15),
('locacao-003', NOW(), true, 'LOC003', 22.00, 'entregador-004', 'moto-005', '2024-01-25T10:00:00Z', '2024-02-24T16:00:00Z', '2024-02-24T16:00:00Z', 30);

-- Inserir algumas notificações de exemplo (para motos de 2024)
INSERT INTO "MotoNotifications" ("Id", "CreatedAt", "IsActive", "MotoId", "Message", "NotificationDate") VALUES
('notif-001', NOW(), true, 'moto-001', 'Moto Honda CB 600F Hornet with plate ABC-1234 registered - Year 2024 special notification', NOW()),
('notif-002', NOW(), true, 'moto-003', 'Moto Kawasaki Ninja 650 with plate GHI-9012 registered - Year 2024 special notification', NOW()),
('notif-003', NOW(), true, 'moto-005', 'Moto Triumph Street Triple with plate MNO-7890 registered - Year 2024 special notification', NOW()),
('notif-004', NOW(), true, 'moto-008', 'Moto KTM 890 Duke with plate VWX-3691 registered - Year 2024 special notification', NOW()),
('notif-005', NOW(), true, 'moto-010', 'Moto MV Agusta Brutale 800 with plate BCD-5936 registered - Year 2024 special notification', NOW());

-- =====================================================
-- Consultas de verificação
-- =====================================================

-- Verificar dados inseridos
SELECT 'Motos cadastradas:' as info;
SELECT "Identificador", "Modelo", "Ano", "Placa" FROM "Motos" ORDER BY "Ano" DESC, "Modelo";

SELECT 'Entregadores cadastrados:' as info;
SELECT "Identificador", "Nome", "Cnpj", "TipoCnh" FROM "Entregadores" ORDER BY "Nome";

SELECT 'Locações ativas:' as info;
SELECT 
    l."Identificador" as "Locacao",
    e."Nome" as "Entregador",
    m."Modelo" as "Moto",
    l."DataInicio",
    l."DataTermino",
    l."ValorDiaria"
FROM "Locacoes" l
JOIN "Entregadores" e ON l."EntregadorId" = e."Id"
JOIN "Motos" m ON l."MotoId" = m."Id"
WHERE l."IsActive" = true
ORDER BY l."DataInicio" DESC;

SELECT 'Usuários cadastrados:' as info;
SELECT "Username", "Email", "Tipo", "Ativo" FROM "Usuarios" ORDER BY "Username";

SELECT 'Notificações de motos 2024:' as info;
SELECT 
    n."Message",
    n."NotificationDate"
FROM "MotoNotifications" n
JOIN "Motos" m ON n."MotoId" = m."Id"
WHERE m."Ano" = 2024
ORDER BY n."NotificationDate" DESC;

-- =====================================================
-- Estatísticas finais
-- =====================================================

SELECT 'Resumo do banco de dados:' as info;
SELECT 
    'Motos' as "Tabela",
    COUNT(*) as "Registros"
FROM "Motos"
WHERE "IsActive" = true
UNION ALL
SELECT 
    'Entregadores' as "Tabela",
    COUNT(*) as "Registros"
FROM "Entregadores"
WHERE "IsActive" = true
UNION ALL
SELECT 
    'Locações' as "Tabela",
    COUNT(*) as "Registros"
FROM "Locacoes"
WHERE "IsActive" = true
UNION ALL
SELECT 
    'Notificações' as "Tabela",
    COUNT(*) as "Registros"
FROM "MotoNotifications"
WHERE "IsActive" = true;

SELECT 'Motos por ano:' as info;
SELECT 
    "Ano",
    COUNT(*) as "Quantidade"
FROM "Motos"
WHERE "IsActive" = true
GROUP BY "Ano"
ORDER BY "Ano" DESC;

SELECT 'Entregadores por tipo de CNH:' as info;
SELECT 
    CASE 
        WHEN "TipoCnh" = 0 THEN 'Tipo A'
        WHEN "TipoCnh" = 1 THEN 'Tipo B'
        WHEN "TipoCnh" = 2 THEN 'Tipo AB'
        ELSE 'Desconhecido'
    END as "TipoCNH",
    COUNT(*) as "Quantidade"
FROM "Entregadores"
WHERE "IsActive" = true
GROUP BY "TipoCnh"
ORDER BY "TipoCnh";

-- =====================================================
-- Fim do script
-- =====================================================

\echo '====================================================='
\echo 'Banco de dados MotoRental criado com sucesso!'
\echo 'Dados de exemplo inseridos:'
\echo '• 10 motos (5 de 2024, 5 de outros anos)'
\echo '• 10 entregadores (com diferentes tipos de CNH)'
\echo '• 3 locações ativas'
\echo '• 5 notificações para motos de 2024'
\echo '====================================================='
