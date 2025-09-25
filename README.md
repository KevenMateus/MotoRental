# MotoRental API

Aplicação para gerenciamento de aluguel de motos e entregadores desenvolvida em .NET 9 seguindo os princípios de Clean Architecture.

## 🚀 Funcionalidades

### Gestão de Motos
- ✅ Cadastrar nova moto
- ✅ Consultar motos existentes (com filtro por placa)
- ✅ Modificar placa da moto
- ✅ Remover moto (apenas se não tiver locações ativas)
- ✅ Evento de moto cadastrada via mensageria
- ✅ Notificação automática para motos do ano 2024

### Gestão de Entregadores
- ✅ Cadastrar entregador
- ✅ Upload de foto da CNH (PNG/BMP)
- ✅ Validação de CNPJ único
- ✅ Validação de número da CNH único
- ✅ Tipos de CNH válidos: A, B, A+B

### Gestão de Locações
- ✅ Alugar moto por período
- ✅ Planos disponíveis: 7, 15, 30, 45, 50 dias
- ✅ Cálculo automático de valores
- ✅ Sistema de multas por devolução antecipada
- ✅ Taxa adicional por devolução tardia
- ✅ Validação de entregadores habilitados (CNH A ou AB)

## 🏗️ Arquitetura

O projeto segue os princípios de Clean Architecture com as seguintes camadas:

- **Domain**: Entidades, interfaces e DTOs
- **Data**: Repositórios e contexto do Entity Framework
- **Service**: Lógica de negócio e serviços
- **Infrastructure**: Serviços externos (RabbitMQ, File Storage)
- **API**: Controllers e configuração da aplicação

## 🛠️ Tecnologias Utilizadas

- **.NET 9**
- **Entity Framework Core** com PostgreSQL
- **RabbitMQ** para mensageria
- **AutoMapper** para mapeamento de objetos
- **Serilog** para logging estruturado
- **xUnit** para testes
- **Docker** para containerização

## 📋 Pré-requisitos

- .NET 9 SDK
- PostgreSQL 15+
- RabbitMQ
- Docker e Docker Compose (opcional)

## 🚀 Como Executar

### Opção 1: Com Docker Compose (Recomendado)

```bash
# Clone o repositório
git clone <repository-url>
cd MotoRental

# Execute com Docker Compose
docker-compose up -d

# A API estará disponível em http://localhost:5000
# RabbitMQ Management em http://localhost:15672 (guest/guest)
# PostgreSQL em localhost:5432
```

### Opção 2: Execução Local

```bash
# Clone o repositório
git clone <repository-url>
cd MotoRental

# Restaure as dependências
dotnet restore

# Configure a string de conexão no appsettings.json
# Execute o PostgreSQL e RabbitMQ localmente

# Execute a aplicação
dotnet run --project src/MotoRental.API/MotoRental.API.csproj
```

## 📚 Documentação da API

A documentação Swagger estará disponível em:
- **Swagger UI**: http://localhost:5000/swagger

### Endpoints Principais

#### Autenticação
- `POST /api/auth/login` - Fazer login e obter token JWT

#### Motos (Requer Autenticação)
- `POST /api/motos` - Cadastrar moto
- `GET /api/motos` - Listar motos (com filtro opcional por placa)
- `GET /api/motos/{id}` - Buscar moto por ID
- `PUT /api/motos/{id}/placa` - Atualizar placa
- `DELETE /api/motos/{id}` - Remover moto

#### Entregadores (Requer Autenticação)
- `POST /api/entregadores` - Cadastrar entregador
- `GET /api/entregadores/{id}` - Buscar entregador por ID
- `POST /api/entregadores/{id}/cnh` - Upload de CNH

#### Locações (Requer Autenticação)
- `POST /api/locacao` - Criar locação
- `GET /api/locacao/{id}` - Buscar locação por ID
- `PUT /api/locacao/{id}/devolucao` - Informar devolução

## 🧪 Testes

```bash
# Execute todos os testes
dotnet test

# Execute apenas testes unitários
dotnet test tests/MotoRental.Tests.Unit/

# Execute apenas testes de integração
dotnet test tests/MotoRental.Tests.Integration/
```

## 📊 Planos de Locação

| Plano | Dias | Valor/Dia | Multa (Devolução Antecipada) |
|-------|------|-----------|------------------------------|
| 7 dias | 7 | R$ 30,00 | 20% sobre diárias não utilizadas |
| 15 dias | 15 | R$ 28,00 | 40% sobre diárias não utilizadas |
| 30 dias | 30 | R$ 22,00 | Sem multa |
| 45 dias | 45 | R$ 20,00 | Sem multa |
| 50 dias | 50 | R$ 18,00 | Sem multa |

**Taxa por atraso**: R$ 50,00 por dia adicional após a data prevista.

## 🔧 Configurações

### Variáveis de Ambiente

```bash
# Database
ConnectionStrings__DefaultConnection=Host=localhost;Database=MotoRental;Username=postgres;Password=postgres

# RabbitMQ
RABBITMQ_HOST=localhost
RABBITMQ_PORT=5672
RABBITMQ_USER=guest
RABBITMQ_PASSWORD=guest
```

## 🔐 Autenticação

A API utiliza JWT (JSON Web Token) para autenticação. Para acessar os endpoints protegidos:

### 1. Fazer Login
```json
POST /api/auth/login
{
  "username": "admin",
  "password": "admin123"
}
```

### 2. Usar o Token
Inclua o token retornado no header Authorization:
```
Authorization: Bearer {seu_token_aqui}
```

## 📝 Exemplos de Uso

### Cadastrar Moto
```json
POST /api/motos
Authorization: Bearer {token}
{
  "identificador": "moto123",
  "ano": 2024,
  "modelo": "Honda CB 600F",
  "placa": "ABC-1234"
}
```

### Cadastrar Entregador
```json
POST /api/entregadores
{
  "identificador": "entregador123",
  "nome": "João da Silva",
  "cnpj": "12345678901234",
  "data_nascimento": "1990-01-01T00:00:00Z",
  "numero_cnh": "12345678900",
  "tipo_cnh": "A",
  "imagem_cnh": "base64string"
}
```

### Criar Locação
```json
POST /api/locacao
{
  "entregador_id": "entregador123",
  "moto_id": "moto123",
  "data_inicio": "2024-01-01T00:00:00Z",
  "data_termino": "2024-01-07T23:59:59Z",
  "data_previsao_termino": "2024-01-07T23:59:59Z",
  "plano": 7
}
```

## 🏆 Diferenciais Implementados

- ✅ **Testes Unitários** e **Testes de Integração**
- ✅ **Entity Framework Core** com PostgreSQL
- ✅ **Docker** e **Docker Compose**
- ✅ **Design Patterns** (Repository, Service Layer, Dependency Injection)
- ✅ **Documentação** completa
- ✅ **Tratamento de erros** robusto
- ✅ **Arquitetura limpa** e bem modelada
- ✅ **Código em inglês** e bem organizado
- ✅ **Logs estruturados** com Serilog
- ✅ **Convenções** da comunidade .NET

## 📄 Licença

Este projeto está sob a licença MIT.
