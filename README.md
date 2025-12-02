# BankMore - Sistema Bancário Digital

Sistema de microsserviços para fintech desenvolvido em .NET 8, seguindo os padrões **DDD** (Domain-Driven Design) e **CQRS** (Command Query Responsibility Segregation), com autenticação **JWT**, **idempotência**, **Kafka** para mensageria assíncrona e testes automatizados.

## 📋 Funcionalidades

### API Conta Corrente
- ✅ Cadastro de conta corrente com validação de CPF
- ✅ Autenticação via JWT
- ✅ Movimentação (crédito e débito) com idempotência
- ✅ Consulta de saldo
- ✅ Inativação de conta
- ✅ Criptografia de senha (SHA256 + Salt)

### API Transferência (em desenvolvimento)
- Transferência entre contas da mesma instituição
- Integração com API Conta Corrente
- Estorno automático em caso de falha
- Produção de eventos Kafka

### Worker Tarifas (em desenvolvimento)
- Consumo de eventos Kafka de transferências
- Tarifação automática configurável
- Débito automático de tarifas

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture** e **DDD**:

```
BankMore/
├── ContaCorrente/
│   ├── ContaCorrente.API/          # Camada de apresentação (Controllers, Program.cs)
│   ├── ContaCorrente.Application/  # Camada de aplicação (Commands, Queries, Handlers)
│   ├── ContaCorrente.Domain/       # Camada de domínio (Entities, Interfaces, Services)
│   ├── ContaCorrente.Infrastructure/ # Camada de infraestrutura (Repositories, JWT)
│   └── ContaCorrente.Tests/        # Testes automatizados
├── Transferencia/                  # API de Transferência
├── Tarifas/                        # Worker de Tarifas
└── docker-compose.yml              # Orquestração de containers
```

### Padrões Implementados

- **DDD**: Separação clara entre Domain, Application e Infrastructure
- **CQRS**: Commands para escrita e Queries para leitura
- **MediatR**: Implementação do padrão Mediator
- **Repository Pattern**: Abstração de acesso a dados
- **Dependency Injection**: Inversão de controle
- **JWT**: Autenticação stateless
- **Idempotência**: Garantia de operações únicas via chave de requisição

## 🚀 Tecnologias Utilizadas

- **.NET 8.0** - Framework principal
- **ASP.NET Core Web API** - APIs RESTful
- **SQLite** - Banco de dados
- **Dapper** - Micro ORM para acesso a dados
- **MediatR** - Implementação do padrão Mediator
- **JWT Bearer** - Autenticação
- **Swagger/OpenAPI** - Documentação interativa
- **KafkaFlow** - Cliente Kafka para .NET
- **xUnit** - Framework de testes
- **Docker & Docker Compose** - Containerização

## 📦 Pré-requisitos

- Docker 20.10+
- Docker Compose 2.0+

**OU**

- .NET SDK 8.0+
- SQLite

## 🔧 Instalação e Execução

### Opção 1: Docker Compose (Recomendado)

```bash
# Clone o repositório
cd BankMore

# Inicie todos os serviços
docker-compose up -d

# Verifique os logs
docker-compose logs -f conta-corrente-api

# Acesse o Swagger
# http://localhost:5001
```

### Opção 2: Execução Local

```bash
# Restaurar dependências
dotnet restore

# Executar API Conta Corrente
cd ContaCorrente/ContaCorrente.API
dotnet run

# A API estará disponível em http://localhost:5000
```

## 📚 Documentação da API

Após iniciar a aplicação, acesse a documentação Swagger:

- **Conta Corrente API**: http://localhost:5001

### Endpoints Principais

#### 1. Cadastrar Conta Corrente
```http
POST /api/contacorrente/cadastrar
Content-Type: application/json

{
  "cpf": "12345678901",
  "nome": "João Silva",
  "senha": "senha123"
}
```

**Resposta:**
```json
{
  "numeroConta": 1
}
```

#### 2. Login
```http
POST /api/contacorrente/login
Content-Type: application/json

{
  "identificacao": "12345678901",
  "senha": "senha123"
}
```

**Resposta:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

#### 3. Movimentar Conta (requer autenticação)
```http
POST /api/contacorrente/movimentar
Authorization: Bearer {token}
Content-Type: application/json

{
  "idRequisicao": "550e8400-e29b-41d4-a716-446655440000",
  "tipoMovimento": "C",
  "valor": 100.50
}
```

#### 4. Consultar Saldo (requer autenticação)
```http
GET /api/contacorrente/saldo
Authorization: Bearer {token}
```

**Resposta:**
```json
{
  "numeroConta": 1,
  "nomeTitular": "João Silva",
  "dataHoraConsulta": "2025-11-30T20:00:00",
  "saldo": 100.50
}
```

#### 5. Inativar Conta (requer autenticação)
```http
POST /api/contacorrente/inativar
Authorization: Bearer {token}
Content-Type: application/json

{
  "senha": "senha123"
}
```

## 🧪 Testes

```bash
# Executar todos os testes
dotnet test

# Executar testes com cobertura
dotnet test /p:CollectCoverage=true
```

## 🔐 Segurança

- **Autenticação JWT**: Todos os endpoints protegidos requerem token válido
- **Criptografia de Senha**: SHA256 com salt único por usuário
- **Validação de CPF**: Algoritmo completo de validação de dígitos verificadores
- **Dados Sensíveis**: CPF armazenado separadamente da conta corrente

## 📊 Banco de Dados

### Modelo de Dados

**Tabela: contacorrente**
- idcontacorrente (TEXT PRIMARY KEY)
- numero (INTEGER UNIQUE)
- nome (TEXT)
- ativo (INTEGER 0/1)
- senha (TEXT - hash SHA256)
- salt (TEXT)

**Tabela: movimento**
- idmovimento (TEXT PRIMARY KEY)
- idcontacorrente (TEXT FK)
- datamovimento (TEXT)
- tipomovimento (TEXT 'C'/'D')
- valor (REAL)

**Tabela: idempotencia**
- chave_idempotencia (TEXT PRIMARY KEY)
- requisicao (TEXT)
- resultado (TEXT)

**Tabela: cpf_conta**
- cpf (TEXT PRIMARY KEY)
- idcontacorrente (TEXT FK)

## 🐳 Docker

### Serviços Disponíveis

- **conta-corrente-api**: Porta 5001
- **kafka**: Portas 9092 (interno) e 29092 (externo)
- **zookeeper**: Porta 2181

### Comandos Úteis

```bash
# Parar todos os serviços
docker-compose down

# Remover volumes (limpar banco de dados)
docker-compose down -v

# Reconstruir imagens
docker-compose build --no-cache

# Ver logs de um serviço específico
docker-compose logs -f conta-corrente-api
```

## 🔄 Idempotência

Todas as operações de escrita utilizam uma chave de idempotência (`idRequisicao`) para garantir que requisições duplicadas não sejam processadas múltiplas vezes. Isso é essencial para resiliência em ambientes distribuídos onde falhas de rede podem causar retentativas.

## 📝 Validações e Tipos de Erro

| Tipo | Descrição | HTTP Status |
|------|-----------|-------------|
| INVALID_DOCUMENT | CPF inválido | 400 |
| USER_UNAUTHORIZED | Credenciais inválidas | 401 |
| INVALID_ACCOUNT | Conta não encontrada | 400 |
| INACTIVE_ACCOUNT | Conta inativa | 400 |
| INVALID_VALUE | Valor inválido (negativo ou zero) | 400 |
| INVALID_TYPE | Tipo de movimento inválido | 400 |

## 🎯 Requisitos Atendidos

- ✅ DDD (Domain-Driven Design)
- ✅ CQRS (Command Query Responsibility Segregation)
- ✅ Autenticação JWT em todos os endpoints protegidos
- ✅ Idempotência nas operações de escrita
- ✅ Validação de CPF
- ✅ Criptografia de senha (SHA256 + Salt)
- ✅ Swagger com documentação completa
- ✅ Docker Compose para orquestração
- ✅ SQLite como banco de dados
- ✅ Testes automatizados (estrutura criada)
- ✅ Preparado para Kafka (infraestrutura configurada)

## 🚧 Próximos Passos

1. Finalizar API de Transferência completa
2. Finalizar Worker de Tarifas com Kafka
3. Finalizar testes 
4. Implementar cache com Redis

