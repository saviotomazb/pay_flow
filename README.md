# PayFlow

API RESTful de pagamentos desenvolvida com C# e ASP.NET Core, com integração ao gateway Juntos Se Faz (Staging) e persistência de dados utilizando PostgreSQL.

O projeto foi desenvolvido como solução para o desafio técnico Back-end Júnior da Juntos Se Faz.

## Tecnologias

- C#
- .NET 11
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Npgsql
- Docker e Docker Compose
- OpenAPI
- Swagger UI
- xUnit

## Arquitetura

O projeto utiliza uma arquitetura em camadas, separando as responsabilidades da aplicação em um único projeto ASP.NET Core:

```text
src/PayFlow.Api/
├── Controllers/
├── Data/
├── DTOs/
├── Entities/
├── Integrations/
│   └── PaymentGateway/
│       └── DTOs/
├── Migrations/
├── Repositories/
│   └── Interfaces/
└── Services/
    └── Interfaces/
```

Responsabilidades das camadas:

- **Controllers:** recebem as requisições HTTP, acionam os serviços e retornam as respostas.
- **Services:** coordenam as operações e regras da aplicação.
- **Repositories:** abstraem o acesso aos dados persistidos.
- **Entities:** representam as entidades e os estados do domínio.
- **Integrations:** concentram a comunicação com serviços externos, como o gateway de pagamentos.
- **DTOs:** definem os contratos de entrada e saída da API.
- **Data:** contém o contexto de persistência do Entity Framework Core.

A interface `IPaymentGateway` está definida em `Services/Interfaces`, enquanto sua implementação `JuntosSeFazGateway` está em `Integrations/PaymentGateway`.

## Pré-requisitos

- .NET 11 SDK
- Docker
- Docker Compose
- EF Core CLI 11 (`dotnet-ef`)

Caso o EF Core CLI não esteja instalado:

```powershell
dotnet tool install --global dotnet-ef --version 11.0.0
```

## Configuração e execução

### 1. Clonar o repositório

```bash
git clone https://github.com/saviotomazb/pay_flow.git
cd pay_flow
```

### 2. Configurar as variáveis de ambiente

Crie seu arquivo `.env` a partir do exemplo:

```powershell
Copy-Item .env.example .env
```

Edite o `.env` e configure as variáveis:

| Variável | Descrição |
|---|---|
| `POSTGRES_DB` | Nome do banco de dados |
| `POSTGRES_USER` | Usuário do PostgreSQL |
| `POSTGRES_PASSWORD` | Senha do PostgreSQL |
| `POSTGRES_PORT` | Porta local do PostgreSQL |
| `POSTGRES_HOST` | Host do PostgreSQL utilizado pelo Docker |
| `API_PORT` | Porta local da API |
| `JUNTOS_SEFAZ_BASE_URL` | URL base do gateway |
| `JUNTOS_SEFAZ_API_TOKEN` | Token de autenticação do gateway |

O token de acesso ao gateway deve ser obtido no ambiente Staging da Juntos Se Faz.

Não compartilhe seu arquivo `.env` nem envie credenciais para o repositório.

### 3. Iniciar o PostgreSQL

```bash
docker compose up -d postgres
```

Aguarde o banco de dados ficar saudável antes de continuar.

### 4. Aplicar as migrations

Antes de iniciar a API pela primeira vez, aplique as migrations do Entity Framework Core.

No PowerShell, carregue as variáveis do `.env` e configure a connection string:

```powershell
Get-Content .env | ForEach-Object {
    if ($_ -match '^\s*([^#][^=]*)=(.*)$') {
        [Environment]::SetEnvironmentVariable(
            $matches[1].Trim(),
            $matches[2].Trim(),
            'Process'
        )
    }
}

$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=$env:POSTGRES_PORT;Database=$env:POSTGRES_DB;Username=$env:POSTGRES_USER;Password=$env:POSTGRES_PASSWORD"

dotnet ef database update --project src/PayFlow.Api

Remove-Item Env:ConnectionStrings__DefaultConnection
```

### 5. Iniciar a aplicação

Com o banco configurado e as migrations aplicadas:

```bash
docker compose up -d --build
```

O Docker Compose inicia o PostgreSQL e aguarda sua verificação de saúde antes de iniciar a API.

A API estará disponível em:

```text
http://localhost:5001
```

## Documentação da API

A interface Swagger UI permite visualizar os endpoints, consultar os contratos e executar requisições HTTP.

**Swagger UI:**

```text
http://localhost:5001/swagger
```

**Documento OpenAPI:**

```text
http://localhost:5001/openapi/v1.json
```

## Endpoints

### Criar pagamento PIX

`POST /api/Payments`

Exemplo de requisição:

```json
{
  "amount": 39.90,
  "reference": "payment-001"
}
```

Retorna `201 Created` com os dados do pagamento criado.

Exemplo de resposta:

```json
{
  "id": "00000000-0000-0000-0000-000000000001",
  "gatewayPaymentId": "gateway-payment-001",
  "amount": 39.90,
  "currency": "BRL",
  "reference": "payment-001",
  "status": "Pending",
  "pixCode": "SIMULATED_PIX_CODE",
  "createdAt": "2026-12-06T12:00:00Z"
}
```

Os valores apresentados são ilustrativos.

### Consultar pagamento

`GET /api/Payments/{id}`

Exemplo:

```text
GET /api/Payments/00000000-0000-0000-0000-000000000001
```

Retorna `200 OK` quando o pagamento é encontrado ou `404 Not Found` quando não existe.

## Estados do pagamento

O estado do pagamento é controlado pela aplicação, utilizando os estados retornados pelo gateway:

| Estado | Descrição |
|---|---|
| `Pending` | Pagamento pendente |
| `Approved` | Pagamento aprovado |
| `Declined` | Pagamento recusado |
| `Failed` | Falha no processamento |

O cliente não define diretamente o estado do pagamento.

## Integração com Juntos Se Faz

A aplicação utiliza o gateway Juntos Se Faz em ambiente Staging para solicitar a criação de pagamentos PIX.

A autenticação é realizada por meio de Bearer Token, configurado pela variável `JUNTOS_SEFAZ_API_TOKEN`.

O ambiente Staging utiliza transações simuladas. Portanto, os pagamentos criados não representam transações financeiras reais e não podem ser efetivamente pagos.

O gateway não é responsável pela persistência das transações da aplicação. Os dados dos pagamentos são armazenados no PostgreSQL do próprio PayFlow, que funciona como fonte de persistência.

## Tratamento de erros

A API realiza validação dos dados de entrada e trata falhas de comunicação com o gateway externo.

Principais respostas HTTP:

| Código | Descrição |
|---|---|
| `201 Created` | Pagamento criado |
| `200 OK` | Pagamento consultado |
| `400 Bad Request` | Dados de entrada inválidos |
| `404 Not Found` | Pagamento não encontrado |
| `502 Bad Gateway` | Falha na comunicação com o gateway externo |

## Testes automatizados

O projeto possui nove testes automatizados, divididos entre testes unitários e testes de integração HTTP.

- **4 testes unitários:** validam o comportamento do `PaymentService`, incluindo criação, falha no gateway e consulta de pagamentos.
- **5 testes de integração HTTP:** validam os endpoints de criação e consulta, incluindo respostas de sucesso, validação e falha do gateway.

Os testes utilizam implementações falsas (*fakes*) para o gateway e o repositório. Dessa forma, não dependem de chamadas ao gateway real nem de uma instância do PostgreSQL.

Para executar os testes:

```powershell
dotnet test tests/PayFlow.Tests/PayFlow.Tests.csproj
```

## Encerrando a aplicação

Para interromper os containers:

```bash
docker compose down
```

Os dados do PostgreSQL são mantidos no volume Docker após `docker compose down`.

Para remover também o volume e os dados persistidos:

```bash
docker compose down -v
```

## Uso de inteligência artificial

Ferramentas de inteligência artificial foram utilizadas como apoio durante o desenvolvimento, principalmente para:

- Esclarecimento de conceitos técnicos.
- Discussão de decisões de arquitetura e organização do código.
- Revisão de implementações.
- Orientação na identificação e resolução de problemas.
- Apoio na elaboração e revisão de testes automatizados e documentação.

As decisões de implementação, validação e evolução do projeto foram realizadas de forma iterativa, com análise e revisão do código desenvolvido.
