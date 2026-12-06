# PayFlow

API RESTful de pagamentos desenvolvida com C# e ASP.NET Core, com integração ao gateway Juntos Se Faz (Staging) e persistência de dados utilizando PostgreSQL.

O projeto foi desenvolvido como solução para o desafio técnico Back-end Júnior da Juntos Se Faz.

## Tecnologias

- C#
- .NET 11
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Docker e Docker Compose
- OpenAPI

## Arquitetura

A abstração `IPaymentGateway` fica em `Services/Interfaces`, enquanto sua implementação concreta fica em `Integrations/PaymentGateway`. O projeto utiliza uma arquitetura em camadas, separando as responsabilidades da aplicação:

```text
src/PayFlow.Api/
├── Controllers/
├── Data/
├── DTOs/
├── Entities/
├── Integrations/
│   └── PaymentGateway/
├── Migrations/
├── Repositories/
│   └── Interfaces/
└── Services/
    └── Interfaces/
```

- **Controllers:** recebem as requisições HTTP e retornam as respostas.
- **Services:** coordenam as operações e regras da aplicação.
- **Repositories:** realizam o acesso aos dados.
- **Entities:** representam as entidades do domínio.
- **Integrations:** concentram a comunicação com o gateway externo.
- **DTOs:** definem os contratos de entrada e saída da API.
- **Data:** contém o contexto de persistência do Entity Framework Core.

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

1. Clone o repositório:

```bash
git clone https://github.com/saviotomazb/pay_flow.git
cd pay_flow
```

2. Crie seu arquivo de variáveis de ambiente:

```powershell
Copy-Item .env.example .env
```

3. Edite o `.env` e configure as variáveis necessárias, especialmente a senha do PostgreSQL e o token de acesso ao gateway Juntos Se Faz.

4. Inicie o PostgreSQL:

```bash
docker compose up -d postgres
```

5. Aplique as migrations do Entity Framework Core para criar a estrutura do banco de dados:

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

6. Inicie a aplicação:

```bash
docker compose up -d --build
```

A API estará disponível em:

```text
http://localhost:5001
```

O documento OpenAPI estará disponível em:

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

### Consultar pagamento

`GET /api/Payments/{id}`

Exemplo:

```text
GET /api/Payments/00000000-0000-0000-0000-000000000001
```

Retorna `200 OK` quando o pagamento é encontrado ou `404 Not Found` quando não existe.

## Integração com Juntos Se Faz

A aplicação utiliza o gateway Juntos Se Faz em ambiente Staging para solicitar a criação de pagamentos PIX.

A autenticação é realizada por meio de Bearer Token, configurado pela variável `JUNTOS_SEFAZ_API_TOKEN`.

O ambiente Staging utiliza transações simuladas. Portanto, os pagamentos criados não representam transações financeiras reais e não podem ser efetivamente pagos.

Os dados dos pagamentos são armazenados no PostgreSQL da própria aplicação.

## Tratamento de erros

A API realiza validação dos dados de entrada e trata falhas de comunicação com o gateway externo.

Principais respostas HTTP:

- `201 Created`: pagamento criado.
- `200 OK`: pagamento consultado.
- `400 Bad Request`: dados de entrada inválidos.
- `404 Not Found`: pagamento não encontrado.
- `502 Bad Gateway`: falha na comunicação com o gateway externo.

## Encerrando a aplicação

Para interromper os containers:

```bash
docker compose down
```

Os dados do PostgreSQL são mantidos no volume Docker após `docker compose down`. Para remover também o volume e os dados persistidos, seria necessário executar `docker compose down -v`.

## Uso de inteligência artificial

Ferramentas de inteligência artificial foram utilizadas como apoio durante o desenvolvimento, principalmente para esclarecimento de conceitos técnicos, revisão de implementações e orientação na resolução de problemas.
