# Homely

**Plataforma de locação residencial para quem procura um imóvel e para quem administra uma carteira de aluguéis.**

![Next.js 16](https://img.shields.io/badge/Next.js-16-171717?logo=nextdotjs)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?logo=typescript&logoColor=white)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?logo=postgresql&logoColor=white)
![Redis](https://img.shields.io/badge/Redis-DC382D?logo=redis&logoColor=white)

O Homely acompanha uma locação desde a busca no mapa até o encerramento do contrato. O inquilino compara o custo de morar em diferentes imóveis, envia propostas e acompanha as decisões. O gestor publica anúncios, avalia propostas e identifica imóveis vagos, contratos próximos do vencimento e aluguéis fora da média da região.

[Explorar as funcionalidades](#funcionalidades) · [Entender a arquitetura](#arquitetura) · [Rodar o projeto](#instalacao) · [Testar com duas contas](#demonstracao)

![Página inicial do Homely com busca por cidade, bairro ou endereço](docs/screenshots/landing.webp)

## Sumário

1. [Funcionalidades e fluxo da locação](#funcionalidades)
2. [Arquitetura e organização do código](#arquitetura)
3. [Pré-requisitos e instalação em HTTP](#instalacao)
4. [Banco de dados, JWT e fotos locais](#backend)
5. [E-mail local com Mailpit e migrations](#mailpit)
6. [Frontend, Upstash, Mapbox e Nominatim](#frontend)
7. [Inicialização e endereços](#execucao)
8. [Contas de demonstração e roteiro de avaliação](#demonstracao)
9. [Envio real pelo Gmail, alertas e relatório diário](#email)
10. [Armazenamento opcional no Amazon S3](#s3)

<a id="funcionalidades"></a>

## Funcionalidades

### Visitante

- Explore o catálogo em lista ou mapa, busque uma localização e filtre por preço, tipo do imóvel, quartos, banheiros e comodidades.
- Consulte fotos, localização, condições do aluguel e avaliações de inquilinos.
- Crie uma conta de inquilino (_Tenant_) ou gestor (_Manager_).

![Busca de imóveis em Los Angeles com filtros de preço e quartos, anúncios e mapa interativo](docs/screenshots/search.webp)

<details>
<summary><strong>Ver filtros, detalhes do imóvel e cadastro</strong></summary>

**Filtros de busca**

![Filtros de tipo de imóvel, aluguel, quartos, área e comodidades](docs/screenshots/search-filters.webp)

**Detalhes do imóvel**

![Anúncio da Villa Serena com fotos, avaliação, aluguel e condições do contrato](docs/screenshots/property-details.webp)

<p align="center">
  <img src="docs/screenshots/mobile.webp" width="310" alt="Detalhes e galeria de fotos da Villa Serena em um celular">
</p>

**Cadastro**

![Formulário de cadastro com escolha entre os perfis de inquilino e gestor](docs/screenshots/authentication.webp)

</details>

### Inquilino

| Tela                       | O que é possível fazer                                                                                                                                    |
| -------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Favoritos (_Favorites_)    | Salvar e remover imóveis, comparar até quatro lado a lado e observar diferenças de preço, disponibilidade, custos e avaliações.                           |
| Despesas (_Expenses_)      | Simular aluguel, taxas, água, energia, gás e internet. Informar a renda para calcular o saldo e o peso da moradia no orçamento.                           |
| Propostas (_Applications_) | Candidatar-se a um imóvel, informar a data preferida de mudança e acompanhar a decisão do gestor.                                                         |
| Residências (_Residences_) | Consultar contratos e histórico de locação, abrir os detalhes e solicitar o encerramento de um contrato elegível.                                         |
| Avaliações (_Reviews_)     | Criar, editar ou excluir uma avaliação quando o vínculo com o imóvel permitir.                                                                            |
| Alertas (_Alerts_)         | Criar, editar e excluir buscas por cidade, valor máximo, quartos, aceitação de animais e estacionamento. Escolher frequência imediata, diária ou semanal. |

![Comparação de quatro favoritos com aluguel, custo de entrada e despesas mensais estimadas](docs/screenshots/property-comparison.webp)

<details>
<summary><strong>Ver favoritos, simulador de despesas e alertas</strong></summary>

**Imóveis salvos**

![Imóveis favoritos de Carol com preços e opções para enviar propostas](docs/screenshots/favorites.webp)

**Orçamento mensal**

![Simulador com aluguel, contas de consumo e percentual da renda destinado à moradia](docs/screenshots/expenses.webp)

**Alertas de busca**

![Buscas salvas, frequência de envio e formulário de novo alerta](docs/screenshots/alerts.webp)

</details>

<details>
<summary><strong>Ver propostas, residências e avaliações</strong></summary>

**Acompanhamento das propostas**

![Propostas de Carol com status, datas e contato do gestor](docs/screenshots/tenant-applications.webp)

**Contratos de locação**

![Residências da inquilina com período de locação, aluguel e detalhes do contrato](docs/screenshots/residences.webp)

**Histórico de avaliações**

![Avaliações de imóveis com notas, comentários e opções de edição](docs/screenshots/reviews.webp)

</details>

### Gestor

| Tela                                      | O que é possível fazer                                                                                                                                                                               |
| ----------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Imóveis (_Properties_)                    | Consultar os próprios imóveis e seus detalhes, incluindo informações de locação.                                                                                                                     |
| Novo imóvel (_New property_)              | Cadastrar endereço, fotos, características, comodidades, destaques, aluguel, caução e taxa de candidatura. Oferecer valores mensais específicos para 6 e 12 meses.                                   |
| Propostas (_Applications_)                | Aprovar ou recusar candidaturas. Na aprovação, definir o início e a duração do contrato. Analisar pedidos de encerramento.                                                                           |
| Carteira (_Portfolio_)                    | Conferir ocupação, receita recorrente e potencial, avaliações, taxa de aprovação e vencimentos. Comparar aluguéis com os de imóveis cadastrados na mesma cidade e com a mesma quantidade de quartos. |
| Qualidade dos anúncios (_Listing health_) | Ver pontuação, recomendações, interesse dos inquilinos e posição do preço em relação ao mercado. Ajustar o aluguel base.                                                                             |

![Carteira do gestor com ocupação, receita, propostas, vencimentos e comparação de aluguéis](docs/screenshots/portfolio.webp)

<details>
<summary><strong>Ver imóveis, cadastro e qualidade dos anúncios</strong></summary>

**Imóveis do gestor**

![Resumo dos imóveis de John e dos anúncios recentes](docs/screenshots/manager-properties.webp)

**Cadastro de imóvel**

![Cadastro com prévia do anúncio e valores de aluguel para 6 e 12 meses](docs/screenshots/create-property.webp)

![Seleção e pré-visualização das fotos do imóvel](docs/screenshots/property-photos.webp)

**Qualidade dos anúncios**

![Diagnóstico dos anúncios com pontuação, comparação de preço e recomendações](docs/screenshots/listing-health.webp)

</details>

<details>
<summary><strong>Ver análise e aprovação de propostas</strong></summary>

![Painel de propostas recebidas com filtros por status e dados dos candidatos](docs/screenshots/manager-applications.webp)

![Aprovação da proposta com início, duração e data de término do contrato](docs/screenshots/approval.webp)

</details>

### Comunicação e perfil

Ambos os perfis podem atualizar dados pessoais em _Settings_ e acompanhar notificações em tempo real pelo sino. O SignalR notifica sobre novas propostas, decisões, pedidos de encerramento e quedas de preço de favoritos, enquanto serviços em segundo plano processam os alertas por e-mail e o relatório diário do gestor. As estimativas de despesas e o histórico local de notificações são armazenados por sessão no navegador, isolados por conta.

<details>
<summary><strong>Ver notificação de aprovação e configurações do perfil</strong></summary>

![Notificação em tempo real de que a proposta para Garden Residence foi aprovada](docs/screenshots/notifications.webp)

![Configurações do perfil de demonstração da inquilina](docs/screenshots/settings.webp)

</details>

```mermaid
flowchart LR
    A[Busca e comparação] --> B[Proposta do inquilino]
    B --> C{Decisão do gestor}
    C -->|Recusa| D[Inquilino notificado]
    C -->|Aprovação| E[Contrato com início e duração]
    E --> F[Residência e histórico]
    F --> G[Avaliação quando elegível]
    F --> H[Pedido de encerramento]
    H --> I[Análise do gestor]
```

<a id="arquitetura"></a>

## Arquitetura

```mermaid
flowchart TB
    Browser[Navegador] --> Web[Next.js e React]
    Browser --> Maps[Mapbox]
    Web -->|Sessões| Redis[Upstash Redis]
    Web -->|Endereço do cadastro| Geo[Nominatim]
    Web -->|HTTP e proxy SignalR| API[ASP.NET Core]
    Browser -. SignalR direto opcional .-> API
    API --> DB[(PostgreSQL)]
    API --> Storage[Disco local ou Amazon S3]
    API --> SMTP[Mailpit ou servidor SMTP]
```

**Backend.** A API em .NET 10 expõe recursos versionados em `/api/v1`. A aplicação separa comandos de consultas com MediatR, valida entradas com FluentValidation e representa falhas de negócio com `Result`. O Entity Framework Core usa Npgsql para persistir dados. Serviços em segundo plano processam alertas e o relatório diário enquanto a API está ativa.

**Frontend.** O Next.js 16 usa App Router, React 19, TypeScript e Tailwind CSS. Server Components carregam dados iniciais. Server Actions e Route Handlers intermediam operações com a API. TanStack Query sincroniza o cache, Redux Toolkit mantém estado da interface e React Hook Form com Zod valida formulários.

<details>
<summary><strong>Como a sessão é criada, renovada e encerrada</strong></summary>

```mermaid
sequenceDiagram
    participant B as Navegador
    participant N as Next.js
    participant R as Upstash Redis
    participant A as API
    B->>N: Login
    N->>A: Credenciais
    A-->>N: JWT e cookie de renovação
    N->>R: Salvar sessão
    N-->>B: Cookie HttpOnly com identificador
    B->>N: Requisição autenticada
    N->>R: Consultar sessão
    opt Renovação necessária
        N->>A: Renovar usando o refresh token
        A-->>N: Novos tokens
        N->>R: Atualizar sessão
    end
    N->>A: Requisição com Bearer JWT
    A-->>N: Resultado
    N-->>B: Dados da tela
    B->>N: Logout
    N->>A: Revogar sessão
    N->>R: Remover sessão encerrada
```

Por padrão, o JWT vale 15 minutos e o token de renovação vale 7 dias. A API rotaciona o token de renovação e guarda seu hash no PostgreSQL. A sessão do Next.js usa Redis, e o logout revoga a sessão correspondente. A API aplica políticas de autorização específicas para cada perfil.

Com `NEXT_PUBLIC_API_URL` vazio, as notificações passam pelo proxy do Next.js via _long polling_. Na conexão direta, o navegador solicita um token ao Next.js e se conecta ao hub `/hubs/notifications` da API.

</details>

### Estrutura do repositório

```text
homely/
├── backend/
│   ├── Homely.sln
│   ├── src/
│   │   ├── Homely.Domain/          Entidades, regras de negócio e interfaces
│   │   ├── Homely.Application/     Casos de uso, comandos, consultas e validação
│   │   ├── Homely.Infrastructure/  EF Core, migrations, JWT, SMTP e armazenamento
│   │   └── Homely.Api/             Controllers, SignalR, políticas e OpenAPI
│   └── tests/                      Testes de domínio, aplicação e infraestrutura
├── frontend/
│   ├── public/                     Imagens, ícones e sons
│   ├── src/
│   │   ├── app/                    Rotas, layouts e endpoints do Next.js
│   │   ├── features/               Funcionalidades organizadas por área
│   │   └── lib/                    Sessões, autenticação e utilitários
│   └── .env.example                Modelo de configuração local
└── docs/screenshots/               Material visual da plataforma
```

<a id="instalacao"></a>

## Instalação em desenvolvimento

A configuração padrão de desenvolvimento utiliza PostgreSQL local, armazenamento de fotos em disco, Mailpit para captura de e-mails, Upstash Redis para sessões, Mapbox para mapas e Nominatim para geocodificação de endereços.

| Ferramenta                                                                                   | Versão de referência               | Verificação                   |
| -------------------------------------------------------------------------------------------- | ---------------------------------- | ----------------------------- |
| [Git](https://git-scm.com/downloads)                                                         | Versão atual                       | `git --version`               |
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0)                                | 10.x                               | `dotnet --version`            |
| [PostgreSQL](https://www.postgresql.org/download/)                                           | 18 (com `psql`)                    | `psql --version`              |
| [Node.js](https://nodejs.org/en/download)                                                    | 24 LTS ou 26                       | `node --version`              |
| [pnpm](https://pnpm.io/installation)                                                         | 12.26.0 (fixado em `package.json`) | `pnpm --version`              |
| [PowerShell](https://learn.microsoft.com/powershell/scripting/install/installing-powershell) | 7.2 ou superior                    | `$PSVersionTable.PSVersion`   |
| [Mailpit](https://mailpit.axllent.org/docs/install/)                                         | Executável ou Docker               | Interface em `localhost:8025` |

Os comandos abaixo utilizam **PowerShell 7** (no Linux/macOS, execute via `pwsh`). Caso ainda não possua o `pnpm` ou a CLI de migrations do EF Core instalados globalmente:

```powershell
npm install --global pnpm@12.26.0
dotnet tool install --global dotnet-ef --version 10.0.11
```

### 1. Clone o repositório e instale as dependências

```powershell
$repo = Read-Host "URL HTTPS do repositório"
git clone $repo homely
Set-Location homely

dotnet restore backend/Homely.sln
pnpm --dir frontend install --frozen-lockfile
```

Execute os próximos passos a partir da raiz do repositório no mesmo terminal para manter as variáveis de sessão (`$`) ativas durante a configuração.

<a id="backend"></a>

### 2. Crie o banco PostgreSQL

Com o serviço do PostgreSQL em execução, conecte-se via `psql` com um usuário administrativo:

```powershell
psql -h localhost -p 5432 -U postgres -d postgres
```

Crie o usuário e o banco de dados da aplicação:

```sql
CREATE ROLE homely_app LOGIN;
\password homely_app
CREATE DATABASE homely OWNER homely_app;
\q
```

### 3. Configure a API, o JWT e o armazenamento local

O projeto da API utiliza `UserSecretsId` para carregar configurações sensíveis em ambiente `Development`. O bloco abaixo grava a string de conexão, gera a chave JWT de 256 bits e configura o armazenamento local de imagens:

```powershell
$api = "backend/src/Homely.Api"
$env:ASPNETCORE_ENVIRONMENT = "Development"
$senhaBanco = Read-Host "Senha de homely_app" -MaskInput
$conexao = "Host=localhost;Port=5432;Database=homely;Username=homely_app;Password=$senhaBanco"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" $conexao --project $api

$jwt = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
dotnet user-secrets set "Jwt:SecretKey" $jwt --project $api
dotnet user-secrets set "PhotoStorage:Provider" "Local" --project $api
dotnet user-secrets set "PhotoStorage:Local:PublicBaseUrl" "http://localhost:5149" --project $api
```

Gere o arquivo `frontend/.env.local` sincronizando automaticamente a mesma chave JWT:

```powershell
$arquivo = "frontend/.env.local"
if (Test-Path $arquivo) {
    Write-Warning "Arquivo existente. Sincronize SECRET_KEY com Jwt:SecretKey antes de iniciar."
} else {
    $modelo = Get-Content frontend/.env.example -Raw
    ($modelo -replace '(?m)^SECRET_KEY=(?=\r?$)', "SECRET_KEY=$jwt") |
        Set-Content $arquivo -Encoding utf8NoBOM -NoNewline
}
```

- A chave `Jwt:SecretKey` / `SECRET_KEY` deve decodificar para pelo menos 32 bytes e ser idêntica na API e no frontend.
- Os valores padrão de `Jwt:Issuer` (`Homely.Api`) e `Jwt:Audience` (`HomelyClient`) já estão alinhados entre backend e frontend.
- Em desenvolvimento, `PhotoStorage:Local:Directory` aponta para `uploads/property-photos` (criado automaticamente em `backend/src/Homely.Api/uploads/property-photos` no primeiro upload), e `PublicBaseUrl` usa `http://localhost:5149` (sem `/api/v1`) para servir imagens pelo perfil HTTP.

<a id="mailpit"></a>

### 4. Configure o e-mail local antes de iniciar a API

A API valida a configuração SMTP na inicialização. Inicie o [Mailpit](https://mailpit.axllent.org/docs/install/) para capturar os e-mails localmente:

**Com Docker:**

```powershell
docker run --rm --name homely-mailpit -p 127.0.0.1:1025:1025 -p 127.0.0.1:8025:8025 axllent/mailpit
```

**Com binário local:**

```powershell
./mailpit --smtp 127.0.0.1:1025 --listen 127.0.0.1:8025
```

Em seguida, configure os parâmetros SMTP na API:

```powershell
$api = "backend/src/Homely.Api"
dotnet user-secrets set "Email:Smtp:Host" "127.0.0.1" --project $api
dotnet user-secrets set "Email:Smtp:Port" "1025" --project $api
dotnet user-secrets set "Email:Smtp:Security" "None" --project $api
dotnet user-secrets set "Email:Smtp:FromAddress" "homely@example.com" --project $api
dotnet user-secrets set "Email:Smtp:FromName" "Homely" --project $api
dotnet user-secrets set "Email:FrontendBaseUrl" "http://localhost:3000" --project $api
```

_(Caso tenha configurado Gmail anteriormente e queira retornar ao Mailpit, remova também `Email:Smtp:Username` e `Email:Smtp:Password` via `dotnet user-secrets remove`.)_

### 5. Aplique as migrations e valide o envio local

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project backend/src/Homely.Infrastructure --startup-project backend/src/Homely.Api
psql -h localhost -U homely_app -d homely -c 'SELECT count(*) FROM properties;'
```

A migration `InitialSchema` cria as tabelas e `SeedingMigration` insere os dados de demonstração automaticamente (a consulta retorna **50** imóveis em uma base nova).

Para validar o disparo SMTP no Mailpit (`http://127.0.0.1:8025`):

```powershell
dotnet run --project backend/src/Homely.Api --launch-profile http -- --Email:SmokeTest=true
```

O processo envia um e-mail de teste com imagens incorporadas para `tenant@example.com` e encerra em seguida. Para manter a API em execução, utilize o comando da [etapa 7](#execucao).

<a id="frontend"></a>

### 6. Complete o arquivo de ambiente do frontend

Preencha as variáveis restantes em `frontend/.env.local`:

| Variável                          | Valor local ou instrução                                             | Uso                                     |
| --------------------------------- | -------------------------------------------------------------------- | --------------------------------------- |
| `API_URL`                         | `http://localhost:5149/api/v1` (sem barra final)                     | Chamadas do servidor Next.js à API      |
| `SECRET_KEY`                      | Mesmo Base64 de `Jwt:SecretKey`                                      | Validação de assinatura JWT             |
| `JWT_ISSUER`                      | `Homely.Api`                                                         | Emissor do token                        |
| `JWT_AUDIENCE`                    | `HomelyClient`                                                       | Público dos tokens                      |
| `UPSTASH_REDIS_REST_URL`          | URL HTTPS do banco Upstash                                           | Sessões no servidor                     |
| `UPSTASH_REDIS_REST_TOKEN`        | Token REST com leitura e escrita                                     | Acesso ao Redis                         |
| `NEXT_PUBLIC_MAPBOX_ACCESS_TOKEN` | Token público (`pk.`) da sua conta                                   | Pesquisa e mapa                         |
| `NEXT_PUBLIC_MAPBOX_MAP_STYLE`    | `mapbox://styles/mapbox/streets-v12`                                 | Estilo do mapa                          |
| `PROPERTY_GEOCODING_URL`          | `https://nominatim.openstreetmap.org/search`                         | Geocodificação de novos imóveis         |
| `PROPERTY_GEOCODING_USER_AGENT`   | `Homely/1.0 (contact: seu-email@exemplo.com)`                        | Identificação do cliente HTTP           |
| `NEXT_PUBLIC_API_URL`             | Vazio para usar o proxy; `http://localhost:5149` para conexão direta | Endereço do hub SignalR (sem `/api/v1`) |

#### Upstash Redis para sessões

1. Crie um banco Redis no [console da Upstash](https://console.upstash.com/).
2. Copie a **URL REST HTTPS** e o **Token REST padrão (com escrita)** — o cliente utiliza Redis via HTTP, não a string `redis://`.
3. Preencha `UPSTASH_REDIS_REST_URL` e `UPSTASH_REDIS_REST_TOKEN`.

#### Mapbox para busca e visualização

1. Acesse o [console do Mapbox](https://console.mapbox.com/) e copie um token público (`pk.`).
2. Preencha `NEXT_PUBLIC_MAPBOX_ACCESS_TOKEN` e mantenha `NEXT_PUBLIC_MAPBOX_MAP_STYLE`. Caso restrinja origens no token, inclua `http://localhost:3000`.

#### Nominatim para geocodificação

Ao cadastrar um imóvel, o Next.js consulta o serviço configurado para converter o endereço em latitude e longitude. Mantenha a URL padrão (ou outro provedor compatível com `jsonv2`) e informe um e-mail de contato válido em `PROPERTY_GEOCODING_USER_AGENT` conforme a [política de uso do Nominatim](https://operations.osmfoundation.org/policies/nominatim/).

<a id="execucao"></a>

### 7. Inicie a aplicação

Com PostgreSQL e Mailpit ativos, inicie o backend e o frontend em dois terminais a partir da raiz:

**Terminal 1 — API**

```powershell
dotnet run --project backend/src/Homely.Api --launch-profile http
```

**Terminal 2 — Frontend**

```powershell
pnpm --dir frontend dev
```

| Endereço                                           | Resultado esperado                                |
| -------------------------------------------------- | ------------------------------------------------- |
| [Página inicial](http://localhost:3000)            | Redirecionamento para `/landing`                  |
| [Entrar](http://localhost:3000/login)              | Formulário de login                               |
| [Scalar](http://localhost:5149/scalar/v1)          | Documentação interativa da API em desenvolvimento |
| [Imóveis](http://localhost:5149/api/v1/properties) | Resposta JSON pública                             |
| [Mailpit](http://127.0.0.1:8025)                   | Caixa de entrada local                            |

Para testar endpoints protegidos no Scalar, execute `POST /api/v1/auth/login` com uma conta de demonstração e informe o `accessToken` retornado na autenticação Bearer.

Se alterar a porta do frontend, atualize `Frontend:Origin` e `Email:FrontendBaseUrl` na API. Se alterar a porta da API, atualize `API_URL`, `PhotoStorage:Local:PublicBaseUrl` e, quando utilizado, `NEXT_PUBLIC_API_URL`.

<a id="demonstracao"></a>

## Contas de demonstração

| Perfil    | Nome        | E-mail                    | Senha       |
| --------- | ----------- | ------------------------- | ----------- |
| Gestor    | John Smith  | `john.smith@example.com`  | `change123` |
| Inquilina | Carol White | `carol.white@example.com` | `change123` |

A carga inicial contém **10 gestores, 15 inquilinos, 50 imóveis, 250 contratos históricos, 260 propostas e 250 avaliações**. Os imóveis iniciais não possuem fotos e os contratos históricos já estão encerrados; para visualizar uma locação ativa, aprove uma proposta com data de início hoje.

### Roteiro para testar as duas perspectivas

Utilize duas sessões independentes (por exemplo, janela normal e janela anônima) para acompanhar as notificações em tempo real entre gestor e inquilina:

1. **John** — acesse [Novo imóvel](http://localhost:3000/managers/newproperty), preencha os dados abaixo, selecione ao menos uma comodidade e um destaque, anexe uma foto e salve o anúncio.
2. **Carol** — busque pela cidade do anúncio, abra os detalhes e adicione o imóvel aos favoritos. Selecione outro imóvel para comparar lado a lado e simule os custos mensais em _Expenses_.
3. **Carol** — envie uma proposta para o imóvel e acompanhe o status pendente em _Applications_.
4. **John** — verifique a notificação no sino, aprove a proposta em _Applications_ com início hoje e duração de 12 meses, e confira os indicadores atualizados em _Portfolio_.
5. **Carol** — verifique a decisão, consulte o contrato ativo em _Residences_ e teste o envio de outra proposta para ser recusada por John.
6. **Carol e John** — solicite o encerramento de um contrato elegível em _Residences_, analise o pedido no painel do gestor e avalie o imóvel em _Reviews_.
7. **Carol** — crie um alerta imediato em _Alerts_ para `Pasadena`, limite de US$ 3.000 e mínimo de 1 quarto, aguarde a verificação da API e confira o e-mail no Mailpit (detalhes em [como funciona o envio](#email)).

<details>
<summary><strong>Exemplo de cadastro com fotos locais</strong></summary>

| Campo                               | Exemplo                                                                       |
| ----------------------------------- | ----------------------------------------------------------------------------- |
| Nome e tipo                         | Pasadena Garden Apartment · Apartment                                         |
| Descrição                           | Bright two-bedroom apartment with a private courtyard near downtown Pasadena. |
| Endereço                            | 100 North Garfield Avenue                                                     |
| Cidade, estado, país, código postal | Pasadena · California · United States · 91101                                 |
| Aluguel, caução e taxa              | 2200 · 2200 · 50                                                              |
| Aluguel mensal para 6 e 12 meses    | 2300 · 2150                                                                   |
| Quartos, banheiros e área           | 2 · 1 · 950 ft²                                                               |
| Comodidade e destaque               | Air conditioning · Close to transit                                           |
| Imagens                             | Até 7 arquivos JPEG ou PNG (máx. 5 MiB cada)                                  |

</details>

<a id="email"></a>

## E-mails reais e agendamento

### Como os alertas chegam ao inquilino

A API verifica os alertas ativos ao iniciar e, por padrão, a cada minuto (`PropertyAlerts:ScanInterval`). A frequência imediata dispara na próxima verificação, enquanto as opções diária e semanal respeitam intervalos de 1 e 7 dias desde o último envio.

Cada e-mail reúne até 10 imóveis disponíveis compatíveis com os critérios do filtro, excluindo imóveis já enviados anteriormente para aquele alerta e incorporando a primeira foto do anúncio quando disponível.

### Como funciona o relatório do gestor

O serviço diário consulta o ID da conta configurada, obtém o e-mail atual do gestor e envia um resumo com disponibilidade, aluguel mensal e propostas pendentes dos seus imóveis monitorados.

| Chave em `PropertyMonitoring:DailyReport` | Valor padrão        | Efeito                                                             |
| ----------------------------------------- | ------------------- | ------------------------------------------------------------------ |
| `ManagerUserId`                           | `1`                 | ID do gestor na tabela `users` (`1` = John Smith na carga inicial) |
| `SendTime`                                | `12:00:00`          | Horário local a partir do qual o envio é permitido                 |
| `TimeZone`                                | `America/Sao_Paulo` | Fuso horário de referência                                         |
| `ScanInterval`                            | `00:01:00`          | Intervalo entre verificações                                       |

Cada gestor recebe no máximo um relatório por dia local. Para testar o disparo em um horário específico:

```powershell
$api = "backend/src/Homely.Api"
dotnet user-secrets set "PropertyMonitoring:DailyReport:SendTime" "09:00:00" --project $api
```

Para restaurar o horário padrão:

```powershell
$api = "backend/src/Homely.Api"
dotnet user-secrets remove "PropertyMonitoring:DailyReport:SendTime" --project $api
```

### Usar Gmail como remetente

> [!WARNING]
> Antes de ativar entregas SMTP reais, atualize os e-mails dos perfis de demonstração em _Settings_ para caixas sob seu controle, pois os serviços em segundo plano processam alertas ativos assim que a API inicia.

1. Ative a verificação em duas etapas na conta Google e gere uma [Senha de app](https://myaccount.google.com/apppasswords).
2. Configure os parâmetros SMTP com `StartTls` na porta `587` (informando a senha de app sem espaços):

```powershell
$api = "backend/src/Homely.Api"
$remetente = Read-Host "E-mail completo do Gmail"
$senhaApp = Read-Host "Senha de aplicativo" -MaskInput
dotnet user-secrets set "Email:Smtp:Host" "smtp.gmail.com" --project $api
dotnet user-secrets set "Email:Smtp:Port" "587" --project $api
dotnet user-secrets set "Email:Smtp:Security" "StartTls" --project $api
dotnet user-secrets set "Email:Smtp:FromAddress" $remetente --project $api
dotnet user-secrets set "Email:Smtp:FromName" "Homely" --project $api
dotnet user-secrets set "Email:Smtp:Username" $remetente --project $api
dotnet user-secrets set "Email:Smtp:Password" $senhaApp --project $api
Remove-Variable senhaApp
```

3. Inicie a API normalmente (sem `Email:SmokeTest`) e crie um novo alerta imediato ou aguarde o horário do relatório diário. Para outros provedores SMTP, o cliente aceita `StartTls` ou `SslOnConnect`. Para voltar ao ambiente local, [restaure o Mailpit](#mailpit).

<details>
<summary><strong>Ver os e-mails de alerta e de acompanhamento da carteira</strong></summary>

| Alerta de imóveis para a inquilina                                                                 | Relatório diário do gestor                                                                                |
| -------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------- |
| ![Três anúncios de Pasadena que atendem aos critérios de busca](docs/screenshots/email-alert.webp) | ![Disponibilidade, valor do aluguel e propostas pendentes por imóvel](docs/screenshots/email-report.webp) |

</details>

<a id="s3"></a>

## Fotos no Amazon S3

Etapa opcional para substituir o armazenamento em disco local pelo Amazon S3 (arquivos locais existentes não são migrados automaticamente).

1. No [console do S3](https://console.aws.amazon.com/s3/), crie um bucket privado e anote o nome e a região (ex.: `sa-east-1`).
2. No [IAM](https://console.aws.amazon.com/iam/), crie uma política com permissão de leitura, escrita e exclusão restrita ao prefixo `properties/*` e associe-a a um usuário programático com _Access Key_:

<details>
<summary><strong>Política IAM para as fotos</strong></summary>

```json
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Effect": "Allow",
      "Action": ["s3:GetObject", "s3:PutObject", "s3:DeleteObject"],
      "Resource": "arn:aws:s3:::NOME_DO_BUCKET/properties/*"
    }
  ]
}
```

</details>

3. Configure as credenciais e altere o provedor de armazenamento na API:

```powershell
$api = "backend/src/Homely.Api"
dotnet user-secrets set "AWSBucket:Bucket" (Read-Host "Nome do bucket") --project $api
dotnet user-secrets set "AWSBucket:Region" (Read-Host "Código da região") --project $api
dotnet user-secrets set "AWSBucket:AccessKey" (Read-Host "ID da chave" -MaskInput) --project $api
dotnet user-secrets set "AWSBucket:SecretKey" (Read-Host "Chave secreta" -MaskInput) --project $api
dotnet user-secrets set "PhotoStorage:Provider" "S3" --project $api
```

4. Reinicie a API. As fotos passam a ser gravadas em `properties/` e servidas por meio de URLs pré-assinadas com validade de 15 minutos. Para retornar ao armazenamento em disco, execute `dotnet user-secrets set "PhotoStorage:Provider" "Local" --project $api` e reinicie a API.

<a id="testes"></a>

## Testes e validação

```powershell
dotnet build backend/Homely.sln
dotnet test backend/Homely.sln --no-build
pnpm --dir frontend lint
pnpm --dir frontend exec next typegen
pnpm --dir frontend exec tsc --noEmit
pnpm --dir frontend build
```

Execute `next typegen` antes do `tsc` em um clone novo para gerar os tipos das rotas do Next.js. Caso a API esteja em execução no Windows e bloqueie DLLs durante os testes, utilize `dotnet test backend/Homely.sln -c Release`.

[Voltar ao início](#homely)
