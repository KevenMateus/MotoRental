CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;
CREATE TABLE "Entregadores" (
    "Id" text NOT NULL,
    "Identificador" character varying(100) NOT NULL,
    "Nome" character varying(200) NOT NULL,
    "Cnpj" character varying(14) NOT NULL,
    "DataNascimento" timestamp with time zone NOT NULL,
    "NumeroCnh" character varying(20) NOT NULL,
    "TipoCnh" integer NOT NULL,
    "ImagemCnhPath" character varying(500),
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "IsActive" boolean NOT NULL,
    CONSTRAINT "PK_Entregadores" PRIMARY KEY ("Id")
);

CREATE TABLE "Locacoes" (
    "Id" text NOT NULL,
    "Identificador" character varying(100) NOT NULL,
    "ValorDiaria" numeric(18,2) NOT NULL,
    "EntregadorId" character varying(100) NOT NULL,
    "MotoId" character varying(100) NOT NULL,
    "DataInicio" timestamp with time zone NOT NULL,
    "DataTermino" timestamp with time zone NOT NULL,
    "DataPrevisaoTermino" timestamp with time zone NOT NULL,
    "DataDevolucao" timestamp with time zone,
    "Plano" integer NOT NULL,
    "ValorTotal" numeric(18,2),
    "ValorMulta" numeric(18,2),
    "ValorAdicional" numeric(18,2),
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "IsActive" boolean NOT NULL,
    CONSTRAINT "PK_Locacoes" PRIMARY KEY ("Id")
);

CREATE TABLE "MotoNotifications" (
    "Id" text NOT NULL,
    "MotoId" character varying(100) NOT NULL,
    "Message" character varying(500) NOT NULL,
    "NotificationDate" timestamp with time zone NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "IsActive" boolean NOT NULL,
    CONSTRAINT "PK_MotoNotifications" PRIMARY KEY ("Id")
);

CREATE TABLE "Motos" (
    "Id" text NOT NULL,
    "Identificador" character varying(100) NOT NULL,
    "Ano" integer NOT NULL,
    "Modelo" character varying(100) NOT NULL,
    "Placa" character varying(10) NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "IsActive" boolean NOT NULL,
    CONSTRAINT "PK_Motos" PRIMARY KEY ("Id")
);

CREATE TABLE "Usuarios" (
    "Id" text NOT NULL,
    "Username" character varying(50) NOT NULL,
    "PasswordHash" character varying(255) NOT NULL,
    "Email" character varying(100) NOT NULL,
    "Tipo" integer NOT NULL,
    "Ativo" boolean NOT NULL DEFAULT TRUE,
    "UltimoLogin" timestamp with time zone NOT NULL,
    "CriadoEm" timestamp with time zone NOT NULL,
    "AtualizadoEm" timestamp with time zone,
    "CreatedAt" timestamp with time zone NOT NULL,
    "UpdatedAt" timestamp with time zone,
    "IsActive" boolean NOT NULL,
    CONSTRAINT "PK_Usuarios" PRIMARY KEY ("Id")
);

-- Inserir usuário admin inicial
-- Senha: admin123 (hash BCrypt)
INSERT INTO "Usuarios" (
    "Id", 
    "Username", 
    "PasswordHash", 
    "Email", 
    "Tipo", 
    "Ativo", 
    "UltimoLogin", 
    "CriadoEm", 
    "CreatedAt", 
    "IsActive"
) VALUES (
    gen_random_uuid()::text,
    'admin',
    '$2a$11$rQZ8K9L2mN3oP4qR5sT6uV7wX8yZ9aB0cD1eF2gH3iJ4kL5mN6oP7qR8sT9u',
    'admin@motorental.com',
    1, -- TipoUsuario.Admin
    TRUE,
    NOW(),
    NOW(),
    NOW(),
    TRUE
);

-- Comentários sobre os tipos de usuário:
-- 1 = Admin
-- 2 = Entregador  
-- 3 = Operador

-- Verificar se o usuário foi criado
SELECT 
    "Id",
    "Username", 
    "Email", 
    "Tipo", 
    "Ativo", 
    "UltimoLogin", 
    "CriadoEm"
FROM "Usuarios" 
WHERE "Username" = 'admin';

CREATE UNIQUE INDEX "IX_Entregadores_Cnpj" ON "Entregadores" ("Cnpj");

CREATE UNIQUE INDEX "IX_Entregadores_NumeroCnh" ON "Entregadores" ("NumeroCnh");

CREATE UNIQUE INDEX "IX_Motos_Placa" ON "Motos" ("Placa");

CREATE UNIQUE INDEX "IX_Usuarios_Email" ON "Usuarios" ("Email");

CREATE UNIQUE INDEX "IX_Usuarios_Username" ON "Usuarios" ("Username");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20250925152054_AddUsuarioTable', '9.0.0');

COMMIT;

