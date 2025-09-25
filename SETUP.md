# Guia de Configuração - MotoRental API

Este guia fornece instruções passo a passo para configurar e executar a aplicação MotoRental API.

## 🚀 Execução Rápida com Docker (Recomendado)

### 1. Pré-requisitos
- Docker Desktop instalado
- Docker Compose v2.0+

### 2. Executar a Aplicação

```bash
# 1. Clone o repositório (se ainda não fez)
git clone <repository-url>
cd MotoRental

# 2. Execute com Docker Compose
docker-compose up -d

# 3. Aguarde os serviços subirem (aproximadamente 30-60 segundos)
docker-compose logs -f api

# 4. Acesse a aplicação
# API: http://localhost:5000
# Swagger: http://localhost:5000/swagger
# RabbitMQ Management: http://localhost:15672 (guest/guest)
```

### 3. Verificar se está funcionando

```bash
# Verificar status dos containers
docker-compose ps

# Verificar logs da API
docker-compose logs api

# Testar endpoint de saúde (se disponível)
curl http://localhost:5000/api/motos
```

## 🛠️ Execução Local (Desenvolvimento)

### 1. Pré-requisitos
- .NET 9 SDK
- PostgreSQL 15+
- RabbitMQ

### 2. Configurar PostgreSQL

```bash
# Instalar PostgreSQL (Ubuntu/Debian)
sudo apt update
sudo apt install postgresql postgresql-contrib

# Criar banco de dados
sudo -u postgres psql
CREATE DATABASE MotoRental;
CREATE USER postgres WITH ENCRYPTED PASSWORD 'postgres';
GRANT ALL PRIVILEGES ON DATABASE MotoRental TO postgres;
\q
```

### 3. Configurar RabbitMQ

```bash
# Instalar RabbitMQ (Ubuntu/Debian)
sudo apt update
sudo apt install rabbitmq-server

# Iniciar serviço
sudo systemctl start rabbitmq-server
sudo systemctl enable rabbitmq-server

# Verificar status
sudo systemctl status rabbitmq-server
```

### 4. Configurar e Executar a Aplicação

```bash
# 1. Clone o repositório
git clone <repository-url>
cd MotoRental

# 2. Restaurar dependências
dotnet restore

# 3. Configurar string de conexão (se necessário)
# Editar src/MotoRental.API/appsettings.json

# 4. Executar migrações (criação automática do banco)
dotnet run --project src/MotoRental.API/MotoRental.API.csproj

# 5. Acessar aplicação
# API: http://localhost:5000
# Swagger: http://localhost:5000/swagger
```

## 🧪 Executar Testes

```bash
# Executar todos os testes
dotnet test

# Executar testes com cobertura
dotnet test --collect:"XPlat Code Coverage"

# Executar apenas testes unitários
dotnet test tests/MotoRental.Tests.Unit/

# Executar apenas testes de integração
dotnet test tests/MotoRental.Tests.Integration/
```

## 📊 Verificar Funcionalidades

### 1. Testar Cadastro de Moto

```bash
curl -X POST "http://localhost:5000/api/motos" \
  -H "Content-Type: application/json" \
  -d '{
    "identificador": "moto123",
    "ano": 2024,
    "modelo": "Honda CB 600F",
    "placa": "ABC-1234"
  }'
```

### 2. Testar Cadastro de Entregador

```bash
curl -X POST "http://localhost:5000/api/entregadores" \
  -H "Content-Type: application/json" \
  -d '{
    "identificador": "entregador123",
    "nome": "João da Silva",
    "cnpj": "12345678901234",
    "data_nascimento": "1990-01-01T00:00:00Z",
    "numero_cnh": "12345678900",
    "tipo_cnh": "A"
  }'
```

### 3. Verificar Notificações (Moto 2024)

```bash
# Cadastrar moto de 2024
curl -X POST "http://localhost:5000/api/motos" \
  -H "Content-Type: application/json" \
  -d '{
    "identificador": "moto2024",
    "ano": 2024,
    "modelo": "Yamaha MT-09",
    "placa": "XYZ-2024"
  }'

# Verificar logs para confirmar notificação
docker-compose logs api | grep "2024"
```

## 🔧 Solução de Problemas

### Problema: Erro de conexão com PostgreSQL

```bash
# Verificar se PostgreSQL está rodando
sudo systemctl status postgresql

# Verificar logs do PostgreSQL
sudo tail -f /var/log/postgresql/postgresql-15-main.log

# Testar conexão
psql -h localhost -U postgres -d MotoRental
```

### Problema: Erro de conexão com RabbitMQ

```bash
# Verificar se RabbitMQ está rodando
sudo systemctl status rabbitmq-server

# Verificar logs do RabbitMQ
sudo tail -f /var/log/rabbitmq/rabbit@hostname.log

# Testar conexão
rabbitmqctl status
```

### Problema: Porta já em uso

```bash
# Verificar processos usando a porta
sudo netstat -tulpn | grep :5000
sudo netstat -tulpn | grep :5432
sudo netstat -tulpn | grep :5672

# Parar processos se necessário
sudo kill -9 <PID>
```

### Problema: Permissões de arquivo (Linux/Mac)

```bash
# Dar permissões para pasta uploads
chmod -R 755 uploads/

# Se usando Docker, verificar volumes
docker-compose down
docker-compose up -d
```

## 📝 Logs e Monitoramento

### Verificar Logs

```bash
# Logs da API
docker-compose logs -f api

# Logs do PostgreSQL
docker-compose logs -f postgres

# Logs do RabbitMQ
docker-compose logs -f rabbitmq
```

### Monitorar Recursos

```bash
# Uso de recursos dos containers
docker stats

# Verificar saúde dos serviços
docker-compose ps
```

## 🚀 Deploy em Produção

### 1. Configurar Variáveis de Ambiente

```bash
# Criar arquivo .env para produção
cat > .env << EOF
POSTGRES_PASSWORD=senha_forte_aqui
RABBITMQ_DEFAULT_PASS=senha_forte_aqui
ASPNETCORE_ENVIRONMENT=Production
EOF
```

### 2. Executar em Produção

```bash
# Modificar docker-compose.yml para produção
# Alterar ASPNETCORE_ENVIRONMENT para Production

# Executar
docker-compose -f docker-compose.yml -f docker-compose.prod.yml up -d
```

## 📞 Suporte

Se encontrar problemas:

1. Verifique os logs da aplicação
2. Confirme se todos os serviços estão rodando
3. Verifique as configurações de conexão
4. Consulte a documentação da API no Swagger

Para mais informações, consulte o README.md principal.
