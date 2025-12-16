# 📈 Agent-Invest - Agente Inteligente para Portfólio de Investimentos

> Um agente de IA que analisa seu portfólio, explica rendimentos, cria insights e monitora preços em tempo real.

---

## 🎯 Funcionalidades

| Funcionalidade | Descrição |
|----------------|-----------|
| **📊 Análise de Portfólio** | Explica composição, diversificação e performance |
| **💰 Cálculos de Rendimento** | Retorno, yield, valorização por período |
| **💡 Insights Automáticos** | Sugestões baseadas em análise dos dados |
| **🔔 Sistema de Alertas** | Notificações de preço, vencimentos, oportunidades |
| **📡 Preços em Tempo Real** | Consulta preços atuais via APIs de mercado |
| **💬 Chat Interativo** | Converse com o agente sobre seus investimentos |

---

## 🏗️ Arquitetura

```
agent-Invest/
├── AgentInvest.sln                         # Solução VS
├── .gitignore
├── docker-compose.yml                      # PostgreSQL + Ollama + Redis
├── README.md
│
└── src/
    ├── AgentInvest.Domain/                 # Entidades e interfaces
    │   ├── AgentInvest.Domain.csproj
    │   ├── Entities/
    │   │   ├── Portfolio.cs                # Portfólio com cálculos
    │   │   ├── Asset.cs                    # Ativo (ação, FII, etc)
    │   │   ├── Transaction.cs              # Compra/venda
    │   │   ├── Alert.cs                    # Alertas de preço
    │   │   └── FixedIncomeAsset.cs         # Renda fixa (CDB, Tesouro)
    │   └── Interfaces/
    │       ├── IPortfolioRepository.cs
    │       └── IMarketDataService.cs
    │
    ├── AgentInvest.Application/            # Casos de uso e plugins
    │   ├── AgentInvest.Application.csproj
    │   ├── Plugins/
    │   │   ├── PortfolioPlugin.cs          # Consultas de portfólio
    │   │   ├── CalculatorPlugin.cs         # Cálculos financeiros
    │   │   ├── MarketDataPlugin.cs         # Cotações em tempo real
    │   │   ├── AlertPlugin.cs              # Gerenciar alertas
    │   │   └── FixedIncomePlugin.cs        # Cálculos de renda fixa
    │   └── Services/
    │       └── InvestmentAgentService.cs   # Agente principal
    │
    ├── AgentInvest.Infrastructure/         # Implementações
    │   ├── AgentInvest.Infrastructure.csproj
    │   ├── Data/
    │   │   ├── AppDbContext.cs             # EF Core
    │   │   └── Repositories/
    │   │       └── Repositories.cs         # Implementação repos
    │   ├── ExternalServices/
    │   │   └── BrapiMarketDataService.cs   # API cotações B3
    │   └── Mcp/
    │       └── McpServer.cs                # Servidor MCP
    │
    └── AgentInvest.API/                    # API REST
        ├── AgentInvest.API.csproj
        ├── Dockerfile                      # Container da API
        ├── Program.cs                      # Configuração DI
        ├── appsettings.json
        └── Controllers/
            ├── ChatController.cs           # Chat com agente
            ├── PortfolioController.cs      # CRUD portfólio
            └── McpController.cs            # Endpoints MCP
```

---

## 🚀 Quick Start

### Pré-requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/)
- [Ollama](https://ollama.ai/) (opcional, pode rodar via Docker)

### 1. Restaurar Dependências

```bash
cd agent-Invest
dotnet restore
```

### 2. Subir Infraestrutura

```bash
# Subir PostgreSQL, Ollama e Redis
docker compose up -d

# Baixar modelo LLM
ollama pull llama3
```

### 3. Executar a API

```bash
dotnet run --project src/AgentInvest.API
```

### 4. Testar

```bash
# Chat com o agente
curl -X POST http://localhost:5000/api/chat \
  -H "Content-Type: application/json" \
  -d '{"message": "Qual a composição do meu portfólio?"}'

# Simular CDB via MCP
curl -X POST http://localhost:5000/mcp/tools/calculate_cdb \
  -H "Content-Type: application/json" \
  -d '{"principal": 10000, "cdiPercent": 100, "days": 365}'

# Consultar cotação
curl -X POST http://localhost:5000/mcp/tools/market_quote \
  -H "Content-Type: application/json" \
  -d '{"ticker": "PETR4"}'
```

### 5. Acessar Swagger

Abra no navegador: http://localhost:5000/swagger

---

## 📦 Entidades do Domínio

Ver arquivos em `src/AgentInvest.Domain/Entities/`

---

## 🤖 Microsoft Agent Framework

Este projeto utiliza o **Microsoft Agent Framework**, o novo framework oficial da Microsoft para construir agentes de IA.

### Por que Agent Framework?

| Semantic Kernel (antigo) | Agent Framework (novo) |
|--------------------------|------------------------|
| Plugins individuais | Tools com workflow integrado |
| Chat simples | Multi-agente colaborativo |
| Sem streaming nativo | Streaming built-in |
| Observabilidade manual | OpenTelemetry integrado |

### Instalação

```bash
dotnet add package Microsoft.Agents.AI --prerelease
dotnet add package Microsoft.Agents.AI.Ollama --prerelease
```

### Tools Disponíveis

| Tool Class | Ferramentas | Descrição |
|------------|-------------|-----------|
| **PortfolioTools** | `get_portfolio_summary`, `analyze_diversification`, `list_assets` | Consultar e analisar portfólio |
| **CalculatorTools** | `calculate_return`, `calculate_cdb_return`, `compare_fixed_income` | Cálculos financeiros |
| **MarketDataTools** | `get_current_price`, `get_multiple_quotes`, `compare_assets` | Dados de mercado em tempo real |
| **AlertTools** | `set_price_alert`, `list_alerts`, `remove_alert` | Gerenciar alertas de preço |
| **ImportTools** | `add_transaction`, `add_asset` | Importar transações de documentos |
| **RagTools** | `search_documents` | Busca semântica em documentos |

### Multi-Agents

O projeto usa 4 agentes especializados que colaboram:

| Agente | Responsabilidade |
|--------|------------------|
| **AnalystAgent** | Coordenador principal, decide qual agente chamar |
| **CalculatorAgent** | Cálculos financeiros |
| **MarketAgent** | Dados de mercado em tempo real |
| **ImportAgent** | Processar documentos e inserir transações |

---

## 📄 Importação de Documentos

O **ImportAgent** pode processar notas de corretagem, extratos e CSVs via **Apache Tika**.

### Endpoint de Upload

```bash
# Upload de PDF/CSV
curl -X POST http://localhost:5000/api/documents/import \
  -F "file=@nota_corretagem.pdf"

# Importar via texto
curl -X POST http://localhost:5000/api/documents/import/text \
  -H "Content-Type: application/json" \
  -d '{"text": "Comprei 100 PETR4 a R$ 38,50 ontem"}'
```

### Via Chat

```
Usuário: "Comprei 100 PETR4 a R$ 38,50 e 50 VALE3 a R$ 62,30 ontem"

Agente: ✅ Transações importadas:
- PETR4: 100 ações a R$ 38,50 (14/12/2024)
- VALE3: 50 ações a R$ 62,30 (14/12/2024)

Total investido: R$ 6.965,00
```

---

## 🔍 RAG + pgvector

O projeto usa **pgvector** para busca semântica em documentos indexados.

### Docker Compose

```yaml
postgres:
  image: pgvector/pgvector:pg16  # PostgreSQL com extensão vector

tika:
  image: apache/tika:latest       # Extração de texto de PDFs
```

---

## 🖥️ LM Studio

O Agent-Invest funciona com **LM Studio** via endpoint compatível OpenAI.

### Configuração

1. Baixe e instale o [LM Studio](https://lmstudio.ai/)
2. Carregue um modelo (ex: `llama3`, `mistral`)
3. Inicie o servidor local (porta 1234)
4. Configure no `appsettings.json`:

```json
{
  "Ollama": {
    "BaseUrl": "http://localhost:1234/v1",
    "Model": "local-model"
  }
}
```

### Modelos Recomendados

| Modelo | Tamanho | Uso |
|--------|---------|-----|
| **llama3-8b** | 4.7GB | Uso geral, bom para chat |
| **mistral-7b** | 4.1GB | Rápido, bom para function calling |
| **qwen2.5-7b** | 4.4GB | Excelente para código |

### Exemplo de Uso

```csharp
// Configurar Agent Framework com Ollama
builder.Services.AddOllamaAgentProvider(options =>
{
    options.Endpoint = new Uri("http://localhost:11434");
    options.ModelId = "llama3";
});

builder.Services.AddAgentFramework();

// Criar agente com tools
var agent = agentBuilder
    .WithName("InvestBot")
    .WithInstructions("Você é um especialista em investimentos...")
    .WithTools(portfolioTools)
    .WithTools(calculatorTools)
    .Build();

// Executar
var response = await agent.RunAsync("Qual meu rendimento este mês?");
```

### Streaming

O Agent Framework suporta streaming nativo:

```csharp
// Endpoint SSE
POST /api/chat/stream
```

```javascript
// Cliente JavaScript
const eventSource = new EventSource('/api/chat/stream');
eventSource.onmessage = (event) => {
    console.log(event.data); // Chunks da resposta
};
```

---

## 💰 Renda Fixa

### Tipos Suportados

| Tipo | Descrição | IR |
|------|-----------|-----|
| **CDB** | Certificado de Depósito Bancário | Sim |
| **LCI/LCA** | Letras de Crédito | **Isento** |
| **CRI/CRA** | Certificados de Recebíveis | **Isento** |
| **Tesouro Selic** | LFT - Liquidez diária | Sim |
| **Tesouro IPCA+** | NTN-B - Proteção inflação | Sim |
| **Tesouro Prefixado** | LTN - Taxa fixa | Sim |

### Exemplos de Uso

```
👤 "Simule R$ 10.000 em CDB a 110% do CDI por 1 ano"

🤖 💰 Simulação de CDB/CDI

📥 Valor Investido: R$ 10.000,00
📊 Taxa: 110% do CDI (11,15% a.a.)
📅 Prazo: 365 dias

📈 Rendimento Bruto: R$ 1.226,50
💸 IR (17,5%): R$ 214,64

✅ Rendimento Líquido: R$ 1.011,86
✅ Valor Final: R$ 11.011,86
```

```
👤 "Compare LCI 90% CDI com CDB 100% CDI para 6 meses"

🤖 📊 Comparativo de Renda Fixa

🥇 LCI/LCA 90% CDI: R$ 498,50 (isento de IR!)
🥈 CDB 100% CDI: R$ 442,30 (após IR de 20%)

💡 Para esse prazo, LCI rende mais mesmo com taxa menor!
```

---

## 🔗 MCP (Model Context Protocol)

O Agent-Invest expõe um servidor **MCP** que permite integração com clientes compatíveis (Claude Desktop, etc).

### Endpoints MCP

| Endpoint | Método | Descrição |
|----------|--------|-----------|
| `/mcp/tools` | GET | Lista todas as ferramentas disponíveis |
| `/mcp/tools/{name}` | POST | Executa uma ferramenta específica |
| `/mcp` | POST | Endpoint JSON-RPC padrão |

### Ferramentas Disponíveis

| Tool | Descrição |
|------|-----------|
| `portfolio_get` | Obter composição do portfólio |
| `portfolio_add_asset` | Adicionar ativo ao portfólio |
| `market_quote` | Consultar cotação de um ativo |
| `market_quotes` | Consultar múltiplas cotações |
| `calculate_return` | Calcular retorno percentual |
| `calculate_cdb` | Simular rendimento de CDB/CDI |
| `compare_fixed_income` | Comparar opções de renda fixa |
| `alert_create` | Criar alerta de preço |
| `alert_list` | Listar alertas ativos |

### Uso via cURL

```bash
# Listar ferramentas
curl http://localhost:5000/mcp/tools

# Simular CDB
curl -X POST http://localhost:5000/mcp/tools/calculate_cdb \
  -H "Content-Type: application/json" \
  -d '{"principal": 10000, "cdiPercent": 100, "days": 365}'

# Consultar cotação
curl -X POST http://localhost:5000/mcp/tools/market_quote \
  -H "Content-Type: application/json" \
  -d '{"ticker": "PETR4"}'
```

### JSON-RPC (Padrão MCP)

```bash
# Listar ferramentas
curl -X POST http://localhost:5000/mcp \
  -H "Content-Type: application/json" \
  -d '{
    "jsonrpc": "2.0",
    "id": "1",
    "method": "tools/list"
  }'

# Executar ferramenta
curl -X POST http://localhost:5000/mcp \
  -H "Content-Type: application/json" \
  -d '{
    "jsonrpc": "2.0",
    "id": "2",
    "method": "tools/call",
    "params": {
      "name": "market_quote",
      "arguments": {"ticker": "VALE3"}
    }
  }'
```

### Configuração no Claude Desktop

Adicione no arquivo `claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "agent-invest": {
      "url": "http://localhost:5000/mcp"
    }
  }
}
```

Após configurar, você pode usar no Claude:
- "Consulte a cotação de PETR4"
- "Simule R$ 5.000 em CDB a 100% do CDI por 6 meses"
- "Mostre meu portfólio de investimentos"

---

## 🌐 APIs de Mercado

| API | Uso | Custo |
|-----|-----|-------|
| **[BRAPI](https://brapi.dev/)** | Ações BR (B3) | Gratuito (com limite) |
| **[Yahoo Finance](https://rapidapi.com/sparior/api/yahoo-finance15)** | Ações globais | Freemium |
| **[Alpha Vantage](https://www.alphavantage.co/)** | Ações globais | Gratuito (5 req/min) |

---

## 💬 Exemplos de Conversas

```
👤 Usuário: "Qual é a composição atual do meu portfólio?"

🤖 Agente: "Seu portfólio tem R$ 50.000 distribuídos assim:
   - 40% Ações: PETR4 (15%), VALE3 (15%), ITUB4 (10%)
   - 35% Renda Fixa: Tesouro Selic (20%), CDB (15%)
   - 25% FIIs: HGLG11 (15%), XPLG11 (10%)
   
   A diversificação está adequada, mas você tem alta exposição 
   ao setor de commodities (30%)."
```

```
👤 Usuário: "Configure um alerta se PETR4 cair abaixo de R$ 35"

🤖 Agente: "✅ Alerta configurado!
   - Ativo: PETR4
   - Condição: Preço < R$ 35,00
   - Preço atual: R$ 37,50
   
   Você será notificado quando o preço atingir o valor definido."
```

```
👤 Usuário: "Qual foi meu rendimento nos últimos 6 meses?"

🤖 Agente: "📊 Rendimento últimos 6 meses:
   - Retorno total: +8.5% (R$ 4.250,00)
   - CDI no período: +6.2%
   - Você superou o CDI em 2.3 pontos percentuais!
   
   Destaques:
   ✅ VALE3: +22% (melhor performance)
   ⚠️ MGLU3: -15% (pior performance)"
```

---

## 🔧 Configuração

### Variáveis de Ambiente

```env
# Banco de Dados
ConnectionStrings__DefaultConnection=Host=localhost;Database=agentinvest;Username=postgres;Password=postgres

# LLM (Ollama)
Ollama__BaseUrl=http://localhost:11434
Ollama__Model=llama3

# APIs de Mercado
Brapi__Token=seu_token_brapi
YahooFinance__ApiKey=sua_api_key

# Alertas
Alerts__CheckIntervalMinutes=5
```

---

## 📡 Endpoints da API

```http
# Chat com o agente
POST /api/chat
{
    "message": "Qual meu rendimento este mês?"
}

# Portfólio
GET /api/portfolio
POST /api/portfolio/assets
DELETE /api/portfolio/assets/{id}

# Transações
POST /api/portfolio/transactions
GET /api/portfolio/transactions

# Alertas
GET /api/alerts
POST /api/alerts
DELETE /api/alerts/{id}

# Preços
GET /api/market/quote/{ticker}
GET /api/market/quotes?tickers=PETR4,VALE3,ITUB4
```

---

## 🗺️ Roadmap

### Fase 1 - MVP ✅
- [ ] Entidades do domínio
- [ ] Plugins básicos (Portfolio, Calculator)
- [ ] Integração com Ollama
- [ ] Chat funcional

### Fase 2 - Mercado
- [ ] Integração BRAPI
- [ ] Cache de cotações (Redis)
- [ ] Atualização em tempo real

### Fase 3 - Alertas
- [ ] Sistema de alertas
- [ ] Background job de verificação
- [ ] Notificações (email, push)

### Fase 4 - Insights
- [ ] Análise automática de diversificação
- [ ] Sugestões de rebalanceamento
- [ ] Relatórios periódicos

---

## 📄 Licença

MIT License
