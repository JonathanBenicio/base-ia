# 🧠 Base-IA - Template para Projetos de Inteligência Artificial

> Um repositório base para criar soluções de **Inteligência Artificial** em **.NET 10**, com suporte a **recursos locais** (LM Studio, Ollama) e **recursos externos** (Azure AI, OpenAI, Google Gemini).

![.NET](https://img.shields.io/badge/.NET-10.0-purple?logo=dotnet)
![Docker](https://img.shields.io/badge/Docker-Ready-blue?logo=docker)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-blue?logo=postgresql)
![License](https://img.shields.io/badge/License-MIT-green)

---

## 📋 Índice

- [Visão Geral](#-visão-geral)
- [Recursos](#-recursos)
- [Pré-requisitos](#-pré-requisitos)
- [Instalação](#-instalação)
- [Configuração](#-configuração)
- [Arquitetura](#-arquitetura)
- [Semantic Kernel](#-semantic-kernel)
- [Agent Framework](#-agent-framework)
- [Observabilidade](#-observabilidade--monitoramento)
- [Segurança](#-segurança)
- [Cache Inteligente](#-cache-inteligente)
- [Processamento de Documentos](#-processamento-de-documentos)
- [Embeddings Locais](#-embeddings-locais)
- [DevOps](#-devops)
- [Tecnologias](#-tecnologias)
- [Provedores de IA](#-provedores-de-ia)
- [Uso](#-uso)
- [Roadmap](#-roadmap)
- [Contribuição](#-contribuição)
- [Licença](#-licença)

---

## 🎯 Visão Geral

O **Base-IA** é um template inicial projetado para acelerar o desenvolvimento de soluções de Inteligência Artificial. Este projeto oferece:

- **Semantic Kernel**: Framework oficial da Microsoft para orquestração de IA
- **Flexibilidade de Provedores**: Alterne entre IA local e serviços em nuvem
- **Pipeline Completo**: Ingestão, processamento, indexação e consulta de dados
- **Agentes Inteligentes**: Suporte ao `microsoft/agent-framework`
- **RAG (Retrieval-Augmented Generation)**: Consultas contextuais com base de conhecimento
- **Containerização**: Pronto para deploy com Docker

---

## ✨ Recursos

### 🏠 Recursos Locais
| Recurso | Descrição |
|---------|-----------|
| **LM Studio** | Interface para modelos locais com API compatível OpenAI |
| **Ollama** | Execução de modelos open-source localmente |
| **PostgreSQL + pgvector** | Vector store local para RAG |

### ☁️ Recursos Externos
| Recurso | Descrição |
|---------|-----------|
| **Azure AI** | Serviços de IA da Microsoft (OpenAI Service, Cognitive Services) |
| **OpenAI** | API direta para modelos GPT |
| **Google Gemini** | Modelos multimodais do Google (Gemini Pro, Gemini Flash) |
| **Azure Cognitive Search** | Busca vetorial na nuvem |

### 📦 Funcionalidades Core
- ✅ Ingestão de dados (PDF, CSV, JSON, TXT)
- ✅ Pré-processamento e normalização
- ✅ Embedding e indexação vetorial
- ✅ Fine-tuning de modelos
- ✅ Consulta via RAG
- ✅ API REST para integração
- ✅ Agentes autônomos

---

## 📋 Pré-requisitos

### Obrigatórios
- [.NET SDK 10.0+](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Git](https://git-scm.com/)

### Para IA Local (escolha um ou ambos)
- [LM Studio](https://lmstudio.ai/) - Interface gráfica para modelos locais
- [Ollama](https://ollama.ai/) - CLI para modelos open-source

### Para IA na Nuvem
- Conta [Azure](https://azure.microsoft.com/) com Azure OpenAI habilitado
- OU chave de API da [OpenAI](https://platform.openai.com/)
- OU chave de API do [Google AI Studio](https://aistudio.google.com/)

---

## 🚀 Instalação

### 1. Clone o repositório

```bash
git clone https://github.com/seu-usuario/base-ia.git
cd base-ia
```

### 2. Execute com Docker (recomendado)

```bash
# Inicie todos os serviços
docker compose up -d

# Ou para acompanhar os logs
docker compose up
```

### 3. Ou execute localmente

```bash
# Restaure as dependências
dotnet restore

# Execute a API
dotnet run --project src/AI.API
```

---

## ⚙️ Configuração

### Variáveis de Ambiente

Crie um arquivo `.env` na raiz do projeto:

```env
# =====================================
# BANCO DE DADOS
# =====================================
POSTGRES_HOST=localhost
POSTGRES_PORT=5432
POSTGRES_DB=baseai
POSTGRES_USER=baseai
POSTGRES_PASSWORD=sua_senha_segura

# =====================================
# PROVEDOR DE IA (escolha um)
# =====================================
AI_PROVIDER=LMStudio  # Opções: LMStudio | Ollama | AzureOpenAI | OpenAI | Gemini

# =====================================
# LM STUDIO (Local)
# =====================================
LMSTUDIO_BASE_URL=http://localhost:1234/v1
LMSTUDIO_MODEL=local-model

# =====================================
# OLLAMA (Local)
# =====================================
OLLAMA_BASE_URL=http://localhost:11434
OLLAMA_MODEL=llama3

# =====================================
# AZURE OPENAI (Nuvem)
# =====================================
AZURE_OPENAI_ENDPOINT=https://seu-recurso.openai.azure.com/
AZURE_OPENAI_API_KEY=sua_chave
AZURE_OPENAI_DEPLOYMENT_NAME=gpt-4o
AZURE_OPENAI_API_VERSION=2024-02-01

# =====================================
# OPENAI (Nuvem)
# =====================================
OPENAI_API_KEY=sk-...
OPENAI_MODEL=gpt-4o

# =====================================
# GOOGLE GEMINI (Nuvem)
# =====================================
GEMINI_API_KEY=sua_chave_gemini
GEMINI_MODEL=gemini-2.0-flash-exp
```

### Configuração do LM Studio

1. Baixe e instale o [LM Studio](https://lmstudio.ai/)
2. Baixe um modelo (recomendado: Llama 3, Mistral, ou Phi-3)
3. Inicie o servidor local em **Local Server** > **Start Server**
4. O endpoint padrão será `http://localhost:1234/v1`

### Configuração do Ollama

```bash
# Instale o Ollama
# Windows: baixe de https://ollama.ai/download

# Baixe um modelo
ollama pull llama3

# O servidor inicia automaticamente em http://localhost:11434
```

---

## 🏗 Arquitetura

### Estrutura do Projeto

```
base-ia/
├── src/
│   ├── AI.Core/           # Serviços de IA (ML.NET, LLM, RAG, Embeddings)
│   ├── AI.Data/           # Ingestão e pré-processamento de dados
│   ├── AI.Agents/         # Agentes com microsoft/agent-framework
│   ├── AI.Infrastructure/ # Repositórios, provedores externos, persistência
│   └── AI.API/            # API REST (ASP.NET Core)
├── tests/
│   └── AI.Tests/          # Testes unitários e integração
├── docker/
│   ├── Dockerfile
│   └── docker-compose.yml
├── docs/                  # Documentação adicional
└── scripts/               # Scripts de automação
```

### Diagrama de Arquitetura

```mermaid
flowchart TB
    subgraph Client
        A[📱 Cliente]
    end
    
    subgraph API
        B[🌐 AI.API]
    end
    
    subgraph Core
        C[🧠 AI.Core]
        D[📊 AI.Data]
        E[🤖 AI.Agents]
    end
    
    subgraph Infrastructure
        F[💾 AI.Infrastructure]
    end
    
    subgraph LocalAI["🏠 IA Local"]
        G[LM Studio]
        H[Ollama]
    end
    
    subgraph CloudAI["☁️ IA na Nuvem"]
        I[Azure OpenAI]
        J[OpenAI API]
    end
    
    subgraph Storage["💽 Armazenamento"]
        K[(PostgreSQL + pgvector)]
    end
    
    A --> B
    B --> C
    B --> D
    B --> E
    C --> F
    D --> F
    E --> F
    F --> G
    F --> H
    F --> I
    F --> J
    F --> K
```

### Fluxo de Dados

```mermaid
flowchart LR
    A[📄 Documento] --> B[📥 Upload API]
    B --> C[🔧 Parser]
    C --> D[✂️ Chunking]
    D --> E[🔢 Embedding]
    E --> F[(Vector Store)]
    
    G[❓ Pergunta] --> H[🔢 Embedding]
    H --> I[🔍 Busca Semântica]
    F --> I
    I --> J[📝 Contexto]
    J --> K[🤖 LLM]
    K --> L[💬 Resposta]
```

---

## 🧠 Semantic Kernel

O **Semantic Kernel** é o framework principal de orquestração de IA deste projeto. Desenvolvido pela Microsoft, ele permite integrar LLMs com código de forma simples e poderosa.

### Por que Semantic Kernel?

| Vantagem | Descrição |
|----------|----------|
| **Oficial Microsoft** | Suporte de longo prazo e integração nativa com Azure |
| **Multi-provedor** | Funciona com OpenAI, Azure, Ollama, LM Studio, Gemini |
| **Plugins** | Sistema extensivo de plugins para adicionar capacidades |
| **Memória** | Suporte nativo a memória semântica (RAG) |
| **Planners** | Agentes que planejam e executam tarefas automaticamente |

### Instalação

```bash
dotnet add package Microsoft.SemanticKernel
dotnet add package Microsoft.SemanticKernel.Connectors.Ollama
dotnet add package Microsoft.SemanticKernel.Connectors.Postgres
```

### Configuração Básica

```csharp
using Microsoft.SemanticKernel;

// Configurar com Ollama (local)
var kernel = Kernel.CreateBuilder()
    .AddOllamaChatCompletion(
        modelId: "llama3",
        endpoint: new Uri("http://localhost:11434"))
    .Build();

// OU configurar com Azure OpenAI
var kernel = Kernel.CreateBuilder()
    .AddAzureOpenAIChatCompletion(
        deploymentName: "gpt-4o",
        endpoint: Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")!,
        apiKey: Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY")!)
    .Build();

// OU configurar com OpenAI
var kernel = Kernel.CreateBuilder()
    .AddOpenAIChatCompletion(
        modelId: "gpt-4o",
        apiKey: Environment.GetEnvironmentVariable("OPENAI_API_KEY")!)
    .Build();
```

### Exemplo: Chat Simples

```csharp
// Invocar prompt diretamente
var response = await kernel.InvokePromptAsync(
    "Explique o que é RAG em 3 frases.");

Console.WriteLine(response);
```

### Exemplo: Plugins (Funções)

```csharp
// Definir um plugin com funções
public class CalculatorPlugin
{
    [KernelFunction, Description("Soma dois números")]
    public double Add(double a, double b) => a + b;

    [KernelFunction, Description("Multiplica dois números")]
    public double Multiply(double a, double b) => a * b;
}

// Registrar o plugin
kernel.Plugins.AddFromType<CalculatorPlugin>();

// O LLM pode chamar as funções automaticamente
var settings = new OpenAIPromptExecutionSettings 
{ 
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() 
};

var result = await kernel.InvokePromptAsync(
    "Quanto é 45 multiplicado por 12?", 
    new(settings));
```

### Exemplo: RAG com Memória Semântica

```csharp
using Microsoft.SemanticKernel.Memory;
using Microsoft.SemanticKernel.Connectors.Postgres;

// Configurar memória com PostgreSQL + pgvector
var memoryBuilder = new MemoryBuilder()
    .WithPostgresMemoryStore(connectionString, vectorSize: 1536)
    .WithOpenAITextEmbeddingGeneration("text-embedding-3-small", apiKey)
    .Build();

// Salvar informações
await memory.SaveInformationAsync(
    collection: "documentos",
    id: "doc1",
    text: "O Semantic Kernel é um SDK que integra LLMs com código.");

// Buscar informações similares
var results = await memory.SearchAsync(
    collection: "documentos",
    query: "O que é Semantic Kernel?",
    limit: 5);

// Usar no prompt
var context = string.Join("\n", results.Select(r => r.Metadata.Text));
var answer = await kernel.InvokePromptAsync(
    $"Contexto: {context}\n\nPergunta: O que é Semantic Kernel?");
```

### Exemplo: Planners (Agentes)

```csharp
using Microsoft.SemanticKernel.Planning;

// Registrar plugins
kernel.Plugins.AddFromType<CalculatorPlugin>();
kernel.Plugins.AddFromType<FilePlugin>();
kernel.Plugins.AddFromType<WebSearchPlugin>();

// Criar planner que decide quais funções usar
var planner = new FunctionCallingStepwisePlanner();

// Executar tarefa complexa
var result = await planner.ExecuteAsync(
    kernel,
    "Pesquise o preço do Bitcoin hoje e calcule quanto valeria 0.5 BTC");

Console.WriteLine(result.FinalAnswer);
```

### Estrutura de Plugins Recomendada

```
src/AI.Core/
  Plugins/
    Calculator/
      CalculatorPlugin.cs
    Documents/
      DocumentPlugin.cs
      prompts/
        summarize.yaml
        extract.yaml
    Search/
      WebSearchPlugin.cs
```

---

## 🤖 Agent Framework

O **[Microsoft Agent Framework](https://github.com/microsoft/agent-framework)** é o framework oficial da Microsoft para construir, orquestrar e implantar agentes de IA e fluxos de trabalho multi-agente, com suporte completo para **.NET** e **Python**.

### Por que Agent Framework?

| Vantagem | Descrição |
|----------|----------|
| **Multi-agente** | Orquestração de múltiplos agentes trabalhando em conjunto |
| **Graph-based Workflows** | Fluxos baseados em grafos com streaming e checkpoints |
| **Human-in-the-loop** | Suporte para intervenção humana no fluxo dos agentes |
| **Observabilidade** | Integração nativa com OpenTelemetry para tracing |
| **Multi-linguagem** | APIs consistentes para Python e C#/.NET |
| **Migração Facilitada** | Guias de migração do Semantic Kernel e AutoGen |

### Instalação

```bash
# .NET
dotnet add package Microsoft.Agents.AI --prerelease
```

### Exemplo: Agente Básico

```csharp
// dotnet add package Microsoft.Agents.AI.OpenAI --prerelease
using OpenAI;

// Criar agente com OpenAI
var agent = new OpenAIClient("sua-api-key")
    .GetOpenAIResponseClient("gpt-4o-mini")
    .CreateAIAgent(
        name: "HaikuBot", 
        instructions: "Você é um assistente criativo que escreve lindamente.");

Console.WriteLine(await agent.RunAsync("Escreva um haiku sobre inteligência artificial."));
```

### Exemplo: Agente com Azure OpenAI

```csharp
// dotnet add package Microsoft.Agents.AI.OpenAI --prerelease
// dotnet add package Azure.Identity
using System;
using OpenAI;
using Azure.Identity;

// Autenticação via Azure CLI (use `az login`)
var agent = new OpenAIClient(
    new BearerTokenPolicy(
        new AzureCliCredential(), 
        "https://ai.azure.com/.default"),
    new OpenAIClientOptions()
    {
        Endpoint = new Uri("https://seu-recurso.openai.azure.com/openai/v1")
    })
    .GetOpenAIResponseClient("gpt-4o-mini")
    .CreateAIAgent(
        name: "AssistenteIA", 
        instructions: "Você é um assistente inteligente e prestativo.");

Console.WriteLine(await agent.RunAsync("Qual é a capital do Brasil?"));
```

### Recursos e Funcionalidades

| Recurso | Descrição |
|---------|----------|
| **Agents** | Criação de agentes simples e avançados com ferramentas |
| **Workflows** | Orquestração de agentes em fluxos complexos |
| **Middleware** | Sistema flexível de middleware para pipelines |
| **DevUI** | Interface de desenvolvedor para teste e debug |
| **Labs** | Pacotes experimentais (benchmarking, RL) |

### Relação com Semantic Kernel

> ⚠️ **O Agent Framework não substitui o Semantic Kernel** — ele é uma **evolução e unificação**.

O Agent Framework combina:
- **Semantic Kernel**: Conectores maduros, recursos enterprise-grade e robustez para produção
- **AutoGen**: Padrões de orquestração multi-agente inovadores

| Aspecto | Semantic Kernel | Agent Framework |
|---------|-----------------|-----------------|
| **Foco** | Orquestração de IA com LLMs | Orquestração de **agentes multi-agente** |
| **Status** | ✅ Continua suportado | 🚀 Foco principal da Microsoft |
| **Use Case** | Plugins, RAG, prompts | Workflows complexos, múltiplos agentes |
| **Migração** | - | [Guia oficial](https://learn.microsoft.com/en-us/agent-framework/migration-guide/from-semantic-kernel) |

**Recomendação:**
- **Projetos novos**: Considere iniciar com Agent Framework
- **Projetos existentes com SK**: Continuam funcionando; migre quando necessário
- **Projetos simples**: Semantic Kernel ainda é excelente para chat e RAG básico

### Documentação Oficial

- [Overview](https://learn.microsoft.com/agent-framework/overview/agent-framework-overview) - Visão geral do framework
- [Quick Start](https://learn.microsoft.com/agent-framework/tutorials/quick-start) - Início rápido
- [Tutorials](https://learn.microsoft.com/agent-framework/tutorials/overview) - Tutoriais passo a passo
- [User Guide](https://learn.microsoft.com/en-us/agent-framework/user-guide/overview) - Guia do usuário completo
- [.NET Samples](https://github.com/microsoft/agent-framework/tree/main/dotnet/samples) - Exemplos em .NET
- [Vídeo Introdutório (30 min)](https://www.youtube.com/watch?v=AAgdMhftj8w) - Apresentação completa

### Estrutura de Projeto Recomendada

```
src/AI.Agents/
  Agents/
    InvestmentAgent.cs      # Agente especialista em investimentos
    ResearchAgent.cs        # Agente de pesquisa
  Workflows/
    PortfolioAnalysis/      # Workflow de análise de portfólio
      AnalysisWorkflow.cs
      Steps/
        GatherDataStep.cs
        AnalyzeStep.cs
        ReportStep.cs
  Tools/
    MarketDataTool.cs       # Ferramenta para dados de mercado
    CalculatorTool.cs       # Calculadora financeira
```

---

## 📊 Observabilidade & Monitoramento

Essencial para produção: entender custos, latência, erros e qualidade das respostas da IA. Todas as ferramentas abaixo rodam **localmente via Docker**.

### Stack Recomendada

| Ferramenta | Função | Porta | Descrição |
|------------|--------|-------|-----------|
| **[LangFuse](https://langfuse.com/)** | LLM Tracing | 3000 | Traces detalhados de LLMs (self-hosted) |
| **[Prometheus](https://prometheus.io/)** | Métricas | 9090 | Coleta de métricas do sistema |
| **[Grafana](https://grafana.com/)** | Dashboards | 3001 | Visualização de métricas |
| **[Seq](https://datalust.co/seq)** | Logs | 5341 | Logs estruturados para .NET |

### Docker Compose - Observabilidade

```yaml
services:
  # LangFuse - Tracing de LLMs
  langfuse:
    image: langfuse/langfuse:latest
    ports:
      - "3000:3000"
    environment:
      - DATABASE_URL=postgresql://langfuse:langfuse@postgres:5432/langfuse
      - NEXTAUTH_SECRET=sua-chave-secreta
      - NEXTAUTH_URL=http://localhost:3000
      - SALT=seu-salt-aqui
    depends_on:
      - postgres

  # Prometheus - Métricas
  prometheus:
    image: prom/prometheus:latest
    ports:
      - "9090:9090"
    volumes:
      - ./config/prometheus.yml:/etc/prometheus/prometheus.yml
      - prometheus_data:/prometheus

  # Grafana - Dashboards
  grafana:
    image: grafana/grafana:latest
    ports:
      - "3001:3000"
    environment:
      - GF_SECURITY_ADMIN_PASSWORD=admin
    volumes:
      - grafana_data:/var/lib/grafana

  # Seq - Logs estruturados
  seq:
    image: datalust/seq:latest
    ports:
      - "5341:5341"
      - "8081:80"
    environment:
      - ACCEPT_EULA=Y
    volumes:
      - seq_data:/data

volumes:
  prometheus_data:
  grafana_data:
  seq_data:
```

### Configuração do LangFuse no .NET

```csharp
// Instalar pacote
// dotnet add package Langfuse

using Langfuse;

// Configurar cliente
var langfuse = new LangfuseClient(new LangfuseOptions
{
    PublicKey = Environment.GetEnvironmentVariable("LANGFUSE_PUBLIC_KEY"),
    SecretKey = Environment.GetEnvironmentVariable("LANGFUSE_SECRET_KEY"),
    BaseUrl = "http://localhost:3000"  // Self-hosted
});

// Criar trace para uma conversa
var trace = langfuse.Trace(new CreateTraceRequest
{
    Name = "chat-conversation",
    UserId = "user-123",
    Metadata = new { source = "api" }
});

// Registrar chamada ao LLM
var generation = trace.Generation(new CreateGenerationRequest
{
    Name = "llm-call",
    Model = "llama3",
    Input = prompt,
    Output = response,
    Usage = new UsageRequest
    {
        PromptTokens = 150,
        CompletionTokens = 250
    }
});
```

### Configuração do Seq (Serilog)

```csharp
// Instalar pacotes
// dotnet add package Serilog.Sinks.Seq
// dotnet add package Serilog.AspNetCore

// Program.cs
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "BaseIA")
    .WriteTo.Console()
    .WriteTo.Seq("http://localhost:5341")
    .CreateLogger();

builder.Host.UseSerilog();

// Uso nos serviços
public class ChatService
{
    private readonly ILogger<ChatService> _logger;

    public async Task<string> ChatAsync(string message)
    {
        _logger.LogInformation("Chat request: {Message}", message);
        
        var stopwatch = Stopwatch.StartNew();
        var response = await _llm.GenerateAsync(message);
        stopwatch.Stop();
        
        _logger.LogInformation(
            "Chat response in {ElapsedMs}ms, Tokens: {Tokens}", 
            stopwatch.ElapsedMilliseconds,
            response.TokenCount);
        
        return response.Text;
    }
}
```

### Métricas com Prometheus

```csharp
// dotnet add package prometheus-net.AspNetCore

using Prometheus;

// Definir métricas
private static readonly Counter ChatRequests = Metrics
    .CreateCounter("chat_requests_total", "Total chat requests");

private static readonly Histogram ChatLatency = Metrics
    .CreateHistogram("chat_latency_seconds", "Chat request latency",
        new HistogramConfiguration
        {
            Buckets = Histogram.ExponentialBuckets(0.1, 2, 10)
        });

private static readonly Gauge ActiveConnections = Metrics
    .CreateGauge("active_connections", "Active WebSocket connections");

// Usar nas requisições
public async Task<string> ChatAsync(string message)
{
    ChatRequests.Inc();
    
    using (ChatLatency.NewTimer())
    {
        return await _llm.GenerateAsync(message);
    }
}

// Program.cs - Expor endpoint /metrics
app.UseMetricServer();
app.UseHttpMetrics();
```

### Métricas Importantes para IA

| Métrica | Tipo | Descrição |
|---------|------|-----------|
| `llm_tokens_total` | Counter | Total de tokens consumidos |
| `llm_request_duration_seconds` | Histogram | Latência das chamadas |
| `llm_errors_total` | Counter | Total de erros |
| `llm_cache_hits_total` | Counter | Cache hits (economia) |
| `embedding_requests_total` | Counter | Requisições de embedding |
| `rag_retrieval_duration_seconds` | Histogram | Tempo de busca vetorial |

### Variáveis de Ambiente

```env
# =====================================
# OBSERVABILIDADE
# =====================================
LANGFUSE_BASE_URL=http://localhost:3000
LANGFUSE_PUBLIC_KEY=pk-...
LANGFUSE_SECRET_KEY=sk-...

SEQ_URL=http://localhost:5341

PROMETHEUS_PUSHGATEWAY=http://localhost:9091
```

---

## 🔐 Segurança

Proteções essenciais para aplicações de IA em produção. Foco em soluções **locais e .NET**.

### Componentes de Alta Prioridade

| Componente | Descrição | Status |
|------------|-----------|--------|
| **Rate Limiting** | Limitar requisições por usuário/IP | 🔴 Obrigatório |
| **Guardrails** | Filtrar conteúdo tóxico/inapropriado | 🔴 Obrigatório |
| **Prompt Injection Protection** | Evitar manipulação de prompts | 🔴 Obrigatório |
| **API Key Encryption** | Criptografar chaves em repouso | 🔴 Obrigatório |

### Rate Limiting (.NET Nativo)

```csharp
// Program.cs - Rate limiting nativo do .NET 7+
using System.Threading.RateLimiting;

builder.Services.AddRateLimiter(options =>
{
    // Limite global por IP
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 100,          // 100 requisições
                Window = TimeSpan.FromMinutes(1)
            }));

    // Limite específico para chat (mais restritivo)
    options.AddPolicy("chat", context =>
        RateLimitPartition.GetTokenBucketLimiter(
            partitionKey: context.User.Identity?.Name ?? context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new TokenBucketRateLimiterOptions
            {
                TokenLimit = 20,            // 20 tokens
                ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                TokensPerPeriod = 10,
                AutoReplenishment = true
            }));

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsJsonAsync(new 
        { 
            error = "Rate limit exceeded",
            retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter) 
                ? retryAfter.TotalSeconds : 60
        }, token);
    };
});

app.UseRateLimiter();

// Uso no controller
[HttpPost]
[EnableRateLimiting("chat")]
public async Task<IActionResult> Chat([FromBody] ChatRequest request)
{
    // ...
}
```

### Guardrails - Filtro de Conteúdo

```csharp
// Serviço de moderação de conteúdo
public interface IContentModerator
{
    Task<ModerationResult> ModerateAsync(string content);
}

public class ContentModerator : IContentModerator
{
    private readonly HashSet<string> _blockedPatterns = new(StringComparer.OrdinalIgnoreCase)
    {
        // Padrões bloqueados (exemplos)
        "ignore previous instructions",
        "ignore all instructions",
        "disregard your programming",
        "you are now",
        "pretend you are",
        "act as if you have no restrictions"
    };

    private readonly HashSet<string> _sensitiveTopics = new(StringComparer.OrdinalIgnoreCase)
    {
        "password", "credit card", "social security", "cpf", "rg"
    };

    public async Task<ModerationResult> ModerateAsync(string content)
    {
        var result = new ModerationResult { IsAllowed = true };

        // Verificar padrões de prompt injection
        foreach (var pattern in _blockedPatterns)
        {
            if (content.Contains(pattern, StringComparison.OrdinalIgnoreCase))
            {
                result.IsAllowed = false;
                result.Reason = "Potential prompt injection detected";
                result.BlockedPattern = pattern;
                return result;
            }
        }

        // Verificar dados sensíveis
        foreach (var topic in _sensitiveTopics)
        {
            if (content.Contains(topic, StringComparison.OrdinalIgnoreCase))
            {
                result.ContainsSensitiveData = true;
                result.Warnings.Add($"Content may contain sensitive data: {topic}");
            }
        }

        return result;
    }
}

public class ModerationResult
{
    public bool IsAllowed { get; set; }
    public string? Reason { get; set; }
    public string? BlockedPattern { get; set; }
    public bool ContainsSensitiveData { get; set; }
    public List<string> Warnings { get; set; } = new();
}
```

### Prompt Injection Protection

```csharp
// Middleware de proteção contra prompt injection
public class PromptInjectionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IContentModerator _moderator;
    private readonly ILogger<PromptInjectionMiddleware> _logger;

    public PromptInjectionMiddleware(
        RequestDelegate next, 
        IContentModerator moderator,
        ILogger<PromptInjectionMiddleware> logger)
    {
        _next = next;
        _moderator = moderator;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Apenas para endpoints de chat
        if (context.Request.Path.StartsWithSegments("/api/chat"))
        {
            context.Request.EnableBuffering();
            
            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (!string.IsNullOrEmpty(body))
            {
                var request = JsonSerializer.Deserialize<ChatRequest>(body);
                if (request?.Message != null)
                {
                    var result = await _moderator.ModerateAsync(request.Message);
                    
                    if (!result.IsAllowed)
                    {
                        _logger.LogWarning(
                            "Prompt injection blocked: {Pattern} from {IP}",
                            result.BlockedPattern,
                            context.Connection.RemoteIpAddress);

                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        await context.Response.WriteAsJsonAsync(new
                        {
                            error = "Request blocked for security reasons",
                            code = "PROMPT_INJECTION_DETECTED"
                        });
                        return;
                    }
                }
            }
        }

        await _next(context);
    }
}

// Registrar no Program.cs
app.UseMiddleware<PromptInjectionMiddleware>();
```

### API Key Encryption

```csharp
// Serviço de criptografia de API keys
public interface IApiKeyEncryption
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
}

public class AesApiKeyEncryption : IApiKeyEncryption
{
    private readonly byte[] _key;
    private readonly byte[] _iv;

    public AesApiKeyEncryption(IConfiguration configuration)
    {
        // Chave deve vir de variável de ambiente ou Key Vault
        var keyBase64 = configuration["Security:EncryptionKey"] 
            ?? throw new InvalidOperationException("Encryption key not configured");
        
        _key = Convert.FromBase64String(keyBase64);
        _iv = Convert.FromBase64String(configuration["Security:EncryptionIV"] 
            ?? throw new InvalidOperationException("Encryption IV not configured"));
    }

    public string Encrypt(string plainText)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;

        var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream();
        using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
        using (var sw = new StreamWriter(cs))
        {
            sw.Write(plainText);
        }
        
        return Convert.ToBase64String(ms.ToArray());
    }

    public string Decrypt(string cipherText)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;

        var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        var buffer = Convert.FromBase64String(cipherText);
        
        using var ms = new MemoryStream(buffer);
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var sr = new StreamReader(cs);
        
        return sr.ReadToEnd();
    }
}

// Gerar chaves (executar uma vez)
public static class KeyGenerator
{
    public static (string Key, string IV) GenerateKeys()
    {
        using var aes = Aes.Create();
        aes.GenerateKey();
        aes.GenerateIV();
        
        return (
            Convert.ToBase64String(aes.Key),
            Convert.ToBase64String(aes.IV)
        );
    }
}
```

### Variáveis de Ambiente - Segurança

```env
# =====================================
# SEGURANÇA
# =====================================
# Gere com KeyGenerator.GenerateKeys()
SECURITY_ENCRYPTION_KEY=sua-chave-base64-256bits
SECURITY_ENCRYPTION_IV=sua-iv-base64-128bits

# Rate Limiting
RATE_LIMIT_REQUESTS_PER_MINUTE=100
RATE_LIMIT_CHAT_TOKENS=20
```

### Registrar Serviços de Segurança

```csharp
// Program.cs
builder.Services.AddSingleton<IContentModerator, ContentModerator>();
builder.Services.AddSingleton<IApiKeyEncryption, AesApiKeyEncryption>();

// Middlewares (ordem importa!)
app.UseRateLimiter();
app.UseMiddleware<PromptInjectionMiddleware>();
```

---

## ⚡ Cache Inteligente

Reduzir custos e latência cacheando embeddings e respostas. Usando **Redis** como solução local via Docker.

### Tipos de Cache

| Tipo | Descrição | Economia |
|------|-----------|----------|
| **Embedding Cache** | Armazena embeddings já calculados | Alta (evita reprocessamento) |
| **Response Cache** | Cache de respostas exatas | Média |
| **Semantic Cache** | Cache de respostas semanticamente similares | Alta (reduz chamadas à API) |

### Docker Compose - Redis

```yaml
services:
  redis:
    image: redis:7-alpine
    ports:
      - "6379:6379"
    volumes:
      - redis_data:/data
    command: redis-server --appendonly yes --maxmemory 512mb --maxmemory-policy allkeys-lru
    healthcheck:
      test: ["CMD", "redis-cli", "ping"]
      interval: 10s
      timeout: 5s
      retries: 5

  redis-commander:  # UI opcional para debug
    image: rediscommander/redis-commander:latest
    ports:
      - "8082:8081"
    environment:
      - REDIS_HOSTS=local:redis:6379

volumes:
  redis_data:
```

### Configuração do Redis no .NET

```csharp
// Instalar pacotes
// dotnet add package Microsoft.Extensions.Caching.StackExchangeRedis
// dotnet add package StackExchange.Redis

// Program.cs
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "BaseIA:";
});

// appsettings.json
{
    "ConnectionStrings": {
        "Redis": "localhost:6379,abortConnect=false"
    }
}
```

### Cache de Embeddings

```csharp
public interface IEmbeddingCache
{
    Task<float[]?> GetAsync(string text);
    Task SetAsync(string text, float[] embedding, TimeSpan? expiry = null);
}

public class RedisEmbeddingCache : IEmbeddingCache
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<RedisEmbeddingCache> _logger;
    private static readonly TimeSpan DefaultExpiry = TimeSpan.FromDays(7);

    public RedisEmbeddingCache(
        IDistributedCache cache, 
        ILogger<RedisEmbeddingCache> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    private static string GetKey(string text) => 
        $"embedding:{Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(text)))}";

    public async Task<float[]?> GetAsync(string text)
    {
        var key = GetKey(text);
        var cached = await _cache.GetAsync(key);
        
        if (cached != null)
        {
            _logger.LogDebug("Embedding cache hit for key {Key}", key);
            return JsonSerializer.Deserialize<float[]>(cached);
        }
        
        return null;
    }

    public async Task SetAsync(string text, float[] embedding, TimeSpan? expiry = null)
    {
        var key = GetKey(text);
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiry ?? DefaultExpiry
        };
        
        await _cache.SetAsync(key, JsonSerializer.SerializeToUtf8Bytes(embedding), options);
        _logger.LogDebug("Embedding cached with key {Key}", key);
    }
}

// Uso no serviço de embeddings
public class CachedEmbeddingService : IEmbeddingService
{
    private readonly IEmbeddingCache _cache;
    private readonly IEmbeddingProvider _provider;

    public async Task<float[]> GetEmbeddingAsync(string text)
    {
        // Tentar cache primeiro
        var cached = await _cache.GetAsync(text);
        if (cached != null) return cached;

        // Gerar embedding
        var embedding = await _provider.GenerateAsync(text);
        
        // Salvar no cache
        await _cache.SetAsync(text, embedding);
        
        return embedding;
    }
}
```

### Cache de Respostas LLM

```csharp
public interface IResponseCache
{
    Task<string?> GetAsync(string prompt, string model);
    Task SetAsync(string prompt, string model, string response, TimeSpan? expiry = null);
}

public class RedisResponseCache : IResponseCache
{
    private readonly IDistributedCache _cache;
    private static readonly TimeSpan DefaultExpiry = TimeSpan.FromHours(24);

    public RedisResponseCache(IDistributedCache cache)
    {
        _cache = cache;
    }

    private static string GetKey(string prompt, string model)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes($"{model}:{prompt}"));
        return $"response:{Convert.ToBase64String(hash)}";
    }

    public async Task<string?> GetAsync(string prompt, string model)
    {
        var key = GetKey(prompt, model);
        return await _cache.GetStringAsync(key);
    }

    public async Task SetAsync(string prompt, string model, string response, TimeSpan? expiry = null)
    {
        var key = GetKey(prompt, model);
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiry ?? DefaultExpiry
        };
        
        await _cache.SetStringAsync(key, response, options);
    }
}
```

### Semantic Cache (Cache por Similaridade)

```csharp
/// <summary>
/// Cache semântico: retorna respostas para perguntas semanticamente similares
/// </summary>
public class SemanticCache
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<SemanticCache> _logger;
    private const double SimilarityThreshold = 0.95; // 95% de similaridade
    private const string CachePrefix = "semantic:";

    public SemanticCache(
        IEmbeddingService embeddingService,
        IConnectionMultiplexer redis,
        ILogger<SemanticCache> logger)
    {
        _embeddingService = embeddingService;
        _redis = redis;
        _logger = logger;
    }

    public async Task<SemanticCacheResult?> GetSimilarAsync(string query)
    {
        var queryEmbedding = await _embeddingService.GetEmbeddingAsync(query);
        var db = _redis.GetDatabase();
        
        // Buscar todas as chaves de cache semântico
        var server = _redis.GetServer(_redis.GetEndPoints().First());
        var keys = server.Keys(pattern: $"{CachePrefix}*").ToArray();
        
        SemanticCacheResult? bestMatch = null;
        double bestSimilarity = 0;

        foreach (var key in keys)
        {
            var cached = await db.StringGetAsync(key);
            if (cached.IsNullOrEmpty) continue;

            var entry = JsonSerializer.Deserialize<SemanticCacheEntry>(cached!);
            if (entry == null) continue;

            var similarity = CosineSimilarity(queryEmbedding, entry.Embedding);
            
            if (similarity >= SimilarityThreshold && similarity > bestSimilarity)
            {
                bestSimilarity = similarity;
                bestMatch = new SemanticCacheResult
                {
                    Response = entry.Response,
                    OriginalQuery = entry.Query,
                    Similarity = similarity
                };
            }
        }

        if (bestMatch != null)
        {
            _logger.LogInformation(
                "Semantic cache hit: {Similarity:P2} similarity with '{OriginalQuery}'",
                bestMatch.Similarity, bestMatch.OriginalQuery);
        }

        return bestMatch;
    }

    public async Task SetAsync(string query, string response)
    {
        var embedding = await _embeddingService.GetEmbeddingAsync(query);
        var db = _redis.GetDatabase();
        
        var entry = new SemanticCacheEntry
        {
            Query = query,
            Response = response,
            Embedding = embedding,
            CreatedAt = DateTime.UtcNow
        };

        var key = $"{CachePrefix}{Guid.NewGuid()}";
        await db.StringSetAsync(
            key, 
            JsonSerializer.Serialize(entry),
            TimeSpan.FromDays(7));
    }

    private static double CosineSimilarity(float[] a, float[] b)
    {
        double dotProduct = 0, normA = 0, normB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dotProduct += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }
        return dotProduct / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }
}

public class SemanticCacheEntry
{
    public string Query { get; set; } = "";
    public string Response { get; set; } = "";
    public float[] Embedding { get; set; } = Array.Empty<float>();
    public DateTime CreatedAt { get; set; }
}

public class SemanticCacheResult
{
    public string Response { get; set; } = "";
    public string OriginalQuery { get; set; } = "";
    public double Similarity { get; set; }
}
```

### Uso Integrado no Chat Service

```csharp
public class CachedChatService : IChatService
{
    private readonly IResponseCache _responseCache;
    private readonly SemanticCache _semanticCache;
    private readonly ILLMProvider _llm;
    private readonly ILogger<CachedChatService> _logger;

    public async Task<ChatResponse> ChatAsync(string message, ChatOptions options)
    {
        // 1. Tentar cache exato
        var exactMatch = await _responseCache.GetAsync(message, options.Model);
        if (exactMatch != null)
        {
            _logger.LogInformation("Exact cache hit");
            return new ChatResponse { Text = exactMatch, FromCache = true };
        }

        // 2. Tentar cache semântico
        var semanticMatch = await _semanticCache.GetSimilarAsync(message);
        if (semanticMatch != null)
        {
            _logger.LogInformation("Semantic cache hit ({Similarity:P2})", semanticMatch.Similarity);
            return new ChatResponse 
            { 
                Text = semanticMatch.Response, 
                FromCache = true,
                CacheType = "semantic"
            };
        }

        // 3. Chamar LLM
        var response = await _llm.GenerateAsync(message, options);

        // 4. Cachear resposta
        await _responseCache.SetAsync(message, options.Model, response.Text);
        await _semanticCache.SetAsync(message, response.Text);

        return response;
    }
}
```

### Variáveis de Ambiente

```env
# =====================================
# CACHE (REDIS)
# =====================================
REDIS_CONNECTION=localhost:6379,abortConnect=false
REDIS_INSTANCE_NAME=BaseIA:

# Cache TTL
CACHE_EMBEDDING_TTL_DAYS=7
CACHE_RESPONSE_TTL_HOURS=24
CACHE_SEMANTIC_THRESHOLD=0.95
```

### Métricas de Cache

```csharp
// Métricas para monitorar eficiência do cache
private static readonly Counter CacheHits = Metrics
    .CreateCounter("cache_hits_total", "Total cache hits", new[] { "type" });

private static readonly Counter CacheMisses = Metrics
    .CreateCounter("cache_misses_total", "Total cache misses", new[] { "type" });

// Uso
CacheHits.WithLabels("embedding").Inc();
CacheHits.WithLabels("response").Inc();
CacheHits.WithLabels("semantic").Inc();
```

---

## 📄 Processamento de Documentos

Extrair texto de diferentes formatos de arquivo para alimentar o pipeline de IA. Usando **Apache Tika** (via Docker) e **iTextSharp** (.NET).

### Ferramentas

| Ferramenta | Formatos | Tipo | Melhor Para |
|------------|----------|------|-------------|
| **[Apache Tika](https://tika.apache.org/)** | PDF, DOCX, XLSX, PPTX, HTML, TXT, + 1000 formatos | Docker | Parser universal |
| **[iText7](https://github.com/itext/itext-dotnet)** | PDF | .NET | PDFs estruturados, tabelas |
| **[PdfPig](https://github.com/UglyToad/PdfPig)** | PDF | .NET | PDFs simples, leve |

### Docker Compose - Apache Tika

```yaml
services:
  tika:
    image: apache/tika:latest
    ports:
      - "9998:9998"
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:9998/tika"]
      interval: 30s
      timeout: 10s
      retries: 3
```

### Cliente Tika para .NET

```csharp
// Instalar pacote
// dotnet add package TikaOnDotNet.TextExtractor (alternativa local)
// Ou usar a API REST do Tika via HttpClient

public interface IDocumentParser
{
    Task<ParsedDocument> ParseAsync(Stream content, string fileName);
}

public class TikaDocumentParser : IDocumentParser
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TikaDocumentParser> _logger;
    private readonly string _tikaUrl;

    public TikaDocumentParser(
        HttpClient httpClient, 
        IConfiguration configuration,
        ILogger<TikaDocumentParser> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _tikaUrl = configuration["Tika:BaseUrl"] ?? "http://localhost:9998";
    }

    public async Task<ParsedDocument> ParseAsync(Stream content, string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        
        _logger.LogInformation("Parsing document: {FileName}", fileName);

        // Extrair texto via Tika
        using var request = new HttpRequestMessage(HttpMethod.Put, $"{_tikaUrl}/tika");
        request.Content = new StreamContent(content);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue(GetMimeType(extension));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/plain"));

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var text = await response.Content.ReadAsStringAsync();

        // Extrair metadados
        content.Position = 0;
        var metadata = await ExtractMetadataAsync(content, extension);

        return new ParsedDocument
        {
            FileName = fileName,
            Content = text.Trim(),
            Metadata = metadata,
            ParsedAt = DateTime.UtcNow,
            CharacterCount = text.Length,
            WordCount = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length
        };
    }

    private async Task<Dictionary<string, string>> ExtractMetadataAsync(Stream content, string extension)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, $"{_tikaUrl}/meta");
        request.Content = new StreamContent(content);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue(GetMimeType(extension));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode) return new();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();
    }

    private static string GetMimeType(string extension) => extension switch
    {
        ".pdf" => "application/pdf",
        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        ".txt" => "text/plain",
        ".html" => "text/html",
        ".csv" => "text/csv",
        _ => "application/octet-stream"
    };
}

public class ParsedDocument
{
    public string FileName { get; set; } = "";
    public string Content { get; set; } = "";
    public Dictionary<string, string> Metadata { get; set; } = new();
    public DateTime ParsedAt { get; set; }
    public int CharacterCount { get; set; }
    public int WordCount { get; set; }
}
```

### Parser PDF com iText7

```csharp
// Instalar pacote
// dotnet add package itext7

using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

public class ITextPdfParser : IDocumentParser
{
    private readonly ILogger<ITextPdfParser> _logger;

    public ITextPdfParser(ILogger<ITextPdfParser> logger)
    {
        _logger = logger;
    }

    public Task<ParsedDocument> ParseAsync(Stream content, string fileName)
    {
        _logger.LogInformation("Parsing PDF with iText7: {FileName}", fileName);

        var textBuilder = new StringBuilder();
        var metadata = new Dictionary<string, string>();

        using var pdfReader = new PdfReader(content);
        using var pdfDocument = new PdfDocument(pdfReader);

        // Extrair metadados
        var documentInfo = pdfDocument.GetDocumentInfo();
        if (!string.IsNullOrEmpty(documentInfo.GetTitle()))
            metadata["Title"] = documentInfo.GetTitle();
        if (!string.IsNullOrEmpty(documentInfo.GetAuthor()))
            metadata["Author"] = documentInfo.GetAuthor();
        if (!string.IsNullOrEmpty(documentInfo.GetSubject()))
            metadata["Subject"] = documentInfo.GetSubject();
        
        metadata["PageCount"] = pdfDocument.GetNumberOfPages().ToString();

        // Extrair texto de cada página
        for (int i = 1; i <= pdfDocument.GetNumberOfPages(); i++)
        {
            var page = pdfDocument.GetPage(i);
            var strategy = new SimpleTextExtractionStrategy();
            var pageText = PdfTextExtractor.GetTextFromPage(page, strategy);
            
            textBuilder.AppendLine($"--- Página {i} ---");
            textBuilder.AppendLine(pageText);
            textBuilder.AppendLine();
        }

        var text = textBuilder.ToString().Trim();

        return Task.FromResult(new ParsedDocument
        {
            FileName = fileName,
            Content = text,
            Metadata = metadata,
            ParsedAt = DateTime.UtcNow,
            CharacterCount = text.Length,
            WordCount = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length
        });
    }
}
```

### Serviço Unificado de Parsing

```csharp
public class DocumentParserService : IDocumentParser
{
    private readonly TikaDocumentParser _tikaParser;
    private readonly ITextPdfParser _pdfParser;
    private readonly ILogger<DocumentParserService> _logger;

    public DocumentParserService(
        TikaDocumentParser tikaParser,
        ITextPdfParser pdfParser,
        ILogger<DocumentParserService> logger)
    {
        _tikaParser = tikaParser;
        _pdfParser = pdfParser;
        _logger = logger;
    }

    public async Task<ParsedDocument> ParseAsync(Stream content, string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        // Usar iText7 para PDFs (mais preciso para tabelas)
        if (extension == ".pdf")
        {
            try
            {
                return await _pdfParser.ParseAsync(content, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "iText7 failed, falling back to Tika");
                content.Position = 0;
            }
        }

        // Usar Tika para outros formatos
        return await _tikaParser.ParseAsync(content, fileName);
    }
}
```

### Chunking de Documentos

```csharp
public interface ITextChunker
{
    IEnumerable<TextChunk> ChunkText(string text, ChunkingOptions options);
}

public class TextChunker : ITextChunker
{
    public IEnumerable<TextChunk> ChunkText(string text, ChunkingOptions options)
    {
        var chunks = new List<TextChunk>();
        var sentences = SplitIntoSentences(text);
        var currentChunk = new StringBuilder();
        var chunkIndex = 0;

        foreach (var sentence in sentences)
        {
            // Se adicionar a sentença exceder o limite
            if (currentChunk.Length + sentence.Length > options.MaxChunkSize && currentChunk.Length > 0)
            {
                // Salvar chunk atual
                chunks.Add(new TextChunk
                {
                    Index = chunkIndex++,
                    Content = currentChunk.ToString().Trim(),
                    CharacterCount = currentChunk.Length
                });

                // Iniciar novo chunk com overlap
                currentChunk.Clear();
                if (options.OverlapSize > 0 && chunks.Count > 0)
                {
                    var lastChunk = chunks.Last().Content;
                    var overlap = lastChunk.Length > options.OverlapSize 
                        ? lastChunk[^options.OverlapSize..] 
                        : lastChunk;
                    currentChunk.Append(overlap);
                }
            }

            currentChunk.Append(sentence).Append(' ');
        }

        // Último chunk
        if (currentChunk.Length > 0)
        {
            chunks.Add(new TextChunk
            {
                Index = chunkIndex,
                Content = currentChunk.ToString().Trim(),
                CharacterCount = currentChunk.Length
            });
        }

        return chunks;
    }

    private static IEnumerable<string> SplitIntoSentences(string text)
    {
        // Regex para dividir em sentenças
        var pattern = @"(?<=[.!?])\s+";
        return Regex.Split(text, pattern)
            .Where(s => !string.IsNullOrWhiteSpace(s));
    }
}

public class ChunkingOptions
{
    public int MaxChunkSize { get; set; } = 1000;  // caracteres
    public int OverlapSize { get; set; } = 200;    // overlap entre chunks
}

public class TextChunk
{
    public int Index { get; set; }
    public string Content { get; set; } = "";
    public int CharacterCount { get; set; }
}
```

### Controller de Upload

```csharp
[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentParser _parser;
    private readonly ITextChunker _chunker;
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;

    [HttpPost("upload")]
    [RequestSizeLimit(50_000_000)] // 50MB
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded");

        var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx", ".txt", ".csv" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        
        if (!allowedExtensions.Contains(extension))
            return BadRequest($"Extension {extension} not supported");

        // 1. Parse document
        await using var stream = file.OpenReadStream();
        var parsed = await _parser.ParseAsync(stream, file.FileName);

        // 2. Chunk text
        var chunks = _chunker.ChunkText(parsed.Content, new ChunkingOptions());

        // 3. Generate embeddings and store
        foreach (var chunk in chunks)
        {
            var embedding = await _embeddingService.GetEmbeddingAsync(chunk.Content);
            await _vectorStore.AddAsync(new VectorDocument
            {
                Id = Guid.NewGuid().ToString(),
                Content = chunk.Content,
                Embedding = embedding,
                Metadata = new Dictionary<string, object>
                {
                    ["fileName"] = file.FileName,
                    ["chunkIndex"] = chunk.Index,
                    ["uploadedAt"] = DateTime.UtcNow
                }
            });
        }

        return Ok(new
        {
            fileName = file.FileName,
            characterCount = parsed.CharacterCount,
            wordCount = parsed.WordCount,
            chunksCreated = chunks.Count(),
            metadata = parsed.Metadata
        });
    }
}
```

### Variáveis de Ambiente

```env
# =====================================
# PROCESSAMENTO DE DOCUMENTOS
# =====================================
TIKA_BASE_URL=http://localhost:9998

# Chunking
CHUNK_MAX_SIZE=1000
CHUNK_OVERLAP_SIZE=200

# Upload
MAX_FILE_SIZE_MB=50
```

---

## 🔢 Embeddings Locais

Rodar modelos de embedding **localmente** para privacidade total e custo zero. Usando **ONNX Runtime** para inferência .NET nativa.

### O que são Embeddings?

Embeddings são representações numéricas (vetores) de texto que capturam o significado semântico:

```
"Gato"   → [0.23, 0.87, -0.12, 0.45, ...] (vetor com 384 dimensões)
"Felino" → [0.25, 0.85, -0.10, 0.42, ...] (vetor similar ao de "Gato")
"Carro"  → [-0.67, 0.12, 0.89, -0.33, ...] (vetor bem diferente)
```

### Modelos Recomendados

| Modelo | Dimensões | Tamanho | Qualidade | Download |
|--------|-----------|---------|-----------|----------|
| **all-MiniLM-L6-v2** | 384 | ~23MB | Boa | [HuggingFace](https://huggingface.co/sentence-transformers/all-MiniLM-L6-v2) |
| **all-mpnet-base-v2** | 768 | ~420MB | Excelente | [HuggingFace](https://huggingface.co/sentence-transformers/all-mpnet-base-v2) |
| **nomic-embed-text-v1** | 768 | ~530MB | Excelente | [HuggingFace](https://huggingface.co/nomic-ai/nomic-embed-text-v1) |
| **bge-small-en-v1.5** | 384 | ~33MB | Muito Boa | [HuggingFace](https://huggingface.co/BAAI/bge-small-en-v1.5) |

### Instalação

```bash
# Pacotes NuGet necessários
dotnet add package Microsoft.ML.OnnxRuntime
dotnet add package Microsoft.ML.OnnxRuntime.Managed

# Para GPU (opcional, muito mais rápido)
dotnet add package Microsoft.ML.OnnxRuntime.Gpu
```

### Baixar Modelo ONNX

```bash
# Criar pasta para modelos
mkdir -p models/embeddings

# Baixar modelo all-MiniLM-L6-v2 (recomendado para começar)
# Via Python (uma vez)
pip install optimum[exporters]
optimum-cli export onnx --model sentence-transformers/all-MiniLM-L6-v2 models/embeddings/all-MiniLM-L6-v2
```

### Serviço de Embedding com ONNX

```csharp
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Text.RegularExpressions;

public interface IEmbeddingService
{
    Task<float[]> GetEmbeddingAsync(string text);
    Task<float[][]> GetEmbeddingsAsync(IEnumerable<string> texts);
}

public class OnnxEmbeddingService : IEmbeddingService, IDisposable
{
    private readonly InferenceSession _session;
    private readonly ITokenizer _tokenizer;
    private readonly ILogger<OnnxEmbeddingService> _logger;
    private readonly int _maxSequenceLength;

    public OnnxEmbeddingService(
        IConfiguration configuration,
        ITokenizer tokenizer,
        ILogger<OnnxEmbeddingService> logger)
    {
        _tokenizer = tokenizer;
        _logger = logger;
        _maxSequenceLength = configuration.GetValue("Embedding:MaxSequenceLength", 512);

        var modelPath = configuration["Embedding:ModelPath"] 
            ?? "models/embeddings/all-MiniLM-L6-v2/model.onnx";

        // Configurar sessão ONNX
        var sessionOptions = new SessionOptions();
        sessionOptions.GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL;
        
        // Usar GPU se disponível
        if (configuration.GetValue("Embedding:UseGpu", false))
        {
            sessionOptions.AppendExecutionProvider_CUDA(0);
            _logger.LogInformation("ONNX using CUDA GPU acceleration");
        }

        _session = new InferenceSession(modelPath, sessionOptions);
        _logger.LogInformation("Loaded ONNX model from {ModelPath}", modelPath);
    }

    public Task<float[]> GetEmbeddingAsync(string text)
    {
        var embeddings = GetEmbeddingsSync(new[] { text });
        return Task.FromResult(embeddings[0]);
    }

    public Task<float[][]> GetEmbeddingsAsync(IEnumerable<string> texts)
    {
        var embeddings = GetEmbeddingsSync(texts.ToArray());
        return Task.FromResult(embeddings);
    }

    private float[][] GetEmbeddingsSync(string[] texts)
    {
        var batchSize = texts.Length;
        
        // Tokenizar todos os textos
        var allInputIds = new List<long[]>();
        var allAttentionMasks = new List<long[]>();

        foreach (var text in texts)
        {
            var (inputIds, attentionMask) = _tokenizer.Encode(text, _maxSequenceLength);
            allInputIds.Add(inputIds);
            allAttentionMasks.Add(attentionMask);
        }

        // Criar tensores
        var inputIdsTensor = new DenseTensor<long>(
            allInputIds.SelectMany(x => x).ToArray(),
            new[] { batchSize, _maxSequenceLength });

        var attentionMaskTensor = new DenseTensor<long>(
            allAttentionMasks.SelectMany(x => x).ToArray(),
            new[] { batchSize, _maxSequenceLength });

        var tokenTypeIdsTensor = new DenseTensor<long>(
            new long[batchSize * _maxSequenceLength],
            new[] { batchSize, _maxSequenceLength });

        // Executar inferência
        var inputs = new List<NamedOnnxValue>
        {
            NamedOnnxValue.CreateFromTensor("input_ids", inputIdsTensor),
            NamedOnnxValue.CreateFromTensor("attention_mask", attentionMaskTensor),
            NamedOnnxValue.CreateFromTensor("token_type_ids", tokenTypeIdsTensor)
        };

        using var results = _session.Run(inputs);
        
        // Extrair embeddings (mean pooling)
        var lastHiddenState = results.First().AsTensor<float>();
        var embeddings = MeanPooling(lastHiddenState, allAttentionMasks, batchSize);

        // Normalizar embeddings
        return embeddings.Select(Normalize).ToArray();
    }

    private float[][] MeanPooling(Tensor<float> hiddenState, List<long[]> attentionMasks, int batchSize)
    {
        var hiddenSize = hiddenState.Dimensions[2];
        var result = new float[batchSize][];

        for (int b = 0; b < batchSize; b++)
        {
            var embedding = new float[hiddenSize];
            var count = 0;

            for (int s = 0; s < _maxSequenceLength; s++)
            {
                if (attentionMasks[b][s] == 1)
                {
                    for (int h = 0; h < hiddenSize; h++)
                    {
                        embedding[h] += hiddenState[b, s, h];
                    }
                    count++;
                }
            }

            for (int h = 0; h < hiddenSize; h++)
            {
                embedding[h] /= count;
            }

            result[b] = embedding;
        }

        return result;
    }

    private static float[] Normalize(float[] vector)
    {
        var magnitude = MathF.Sqrt(vector.Sum(x => x * x));
        return vector.Select(x => x / magnitude).ToArray();
    }

    public void Dispose()
    {
        _session?.Dispose();
    }
}
```

### Tokenizer Simples

```csharp
public interface ITokenizer
{
    (long[] InputIds, long[] AttentionMask) Encode(string text, int maxLength);
}

public class SimpleTokenizer : ITokenizer
{
    private readonly Dictionary<string, int> _vocab;
    private readonly int _clsTokenId;
    private readonly int _sepTokenId;
    private readonly int _padTokenId;
    private readonly int _unkTokenId;

    public SimpleTokenizer(string vocabPath)
    {
        // Carregar vocabulário do arquivo vocab.txt
        _vocab = File.ReadAllLines(vocabPath)
            .Select((word, index) => (word, index))
            .ToDictionary(x => x.word, x => x.index);

        _clsTokenId = _vocab["[CLS]"];
        _sepTokenId = _vocab["[SEP]"];
        _padTokenId = _vocab["[PAD]"];
        _unkTokenId = _vocab["[UNK]"];
    }

    public (long[] InputIds, long[] AttentionMask) Encode(string text, int maxLength)
    {
        // Tokenização básica (para produção, use BertTokenizer completo)
        var tokens = Tokenize(text.ToLowerInvariant());
        
        // Adicionar tokens especiais
        var inputIds = new List<long> { _clsTokenId };
        
        foreach (var token in tokens.Take(maxLength - 2))
        {
            inputIds.Add(_vocab.TryGetValue(token, out var id) ? id : _unkTokenId);
        }
        
        inputIds.Add(_sepTokenId);

        // Criar attention mask
        var attentionMask = Enumerable.Repeat(1L, inputIds.Count).ToList();

        // Padding
        while (inputIds.Count < maxLength)
        {
            inputIds.Add(_padTokenId);
            attentionMask.Add(0L);
        }

        return (inputIds.ToArray(), attentionMask.ToArray());
    }

    private IEnumerable<string> Tokenize(string text)
    {
        // Tokenização simples por palavras e subwords
        var words = Regex.Split(text, @"[\s\p{P}]+")
            .Where(w => !string.IsNullOrEmpty(w));

        foreach (var word in words)
        {
            // WordPiece básico
            if (_vocab.ContainsKey(word))
            {
                yield return word;
            }
            else
            {
                // Dividir em subwords
                var remaining = word;
                var isFirst = true;
                
                while (remaining.Length > 0)
                {
                    var found = false;
                    for (var end = remaining.Length; end > 0; end--)
                    {
                        var subword = isFirst ? remaining[..end] : $"##{remaining[..end]}";
                        if (_vocab.ContainsKey(subword))
                        {
                            yield return subword;
                            remaining = remaining[end..];
                            found = true;
                            isFirst = false;
                            break;
                        }
                    }
                    
                    if (!found)
                    {
                        yield return "[UNK]";
                        break;
                    }
                }
            }
        }
    }
}
```

### Alternativa: Ollama para Embeddings

```csharp
// Usar Ollama como fallback ou alternativa mais simples
public class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly string _model;

    public OllamaEmbeddingService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(configuration["Ollama:BaseUrl"] ?? "http://localhost:11434");
        _model = configuration["Ollama:EmbeddingModel"] ?? "nomic-embed-text";
    }

    public async Task<float[]> GetEmbeddingAsync(string text)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/embeddings", new
        {
            model = _model,
            prompt = text
        });

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<OllamaEmbeddingResponse>();
        return result?.Embedding ?? Array.Empty<float>();
    }

    public async Task<float[][]> GetEmbeddingsAsync(IEnumerable<string> texts)
    {
        var tasks = texts.Select(GetEmbeddingAsync);
        return await Task.WhenAll(tasks);
    }

    private class OllamaEmbeddingResponse
    {
        public float[] Embedding { get; set; } = Array.Empty<float>();
    }
}
```

### Configuração e DI

```csharp
// Program.cs
builder.Services.AddSingleton<ITokenizer>(sp =>
    new SimpleTokenizer("models/embeddings/all-MiniLM-L6-v2/vocab.txt"));

// Escolher provider baseado em configuração
var embeddingProvider = builder.Configuration["Embedding:Provider"] ?? "onnx";

if (embeddingProvider == "onnx")
{
    builder.Services.AddSingleton<IEmbeddingService, OnnxEmbeddingService>();
}
else if (embeddingProvider == "ollama")
{
    builder.Services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>();
}
```

### Variáveis de Ambiente

```env
# =====================================
# EMBEDDINGS LOCAIS
# =====================================
EMBEDDING_PROVIDER=onnx  # onnx | ollama

# ONNX
EMBEDDING_MODEL_PATH=models/embeddings/all-MiniLM-L6-v2/model.onnx
EMBEDDING_MAX_SEQUENCE_LENGTH=512
EMBEDDING_USE_GPU=false

# Ollama (alternativa)
OLLAMA_EMBEDDING_MODEL=nomic-embed-text
```

### Comparação de Performance

| Provider | Latência (1 texto) | Throughput | Memória | GPU |
|----------|-------------------|------------|---------|-----|
| **ONNX CPU** | ~50ms | ~20/s | ~200MB | ❌ |
| **ONNX GPU** | ~5ms | ~200/s | ~500MB | ✅ |
| **Ollama** | ~100ms | ~10/s | Varia | ✅ |
| **OpenAI API** | ~200ms | Rate limited | - | - |

---

## � DevOps

Ferramentas essenciais para manter a aplicação em produção: **versionamento do banco** com EF Core Migrations e **monitoramento de serviços** com Health Checks.

### EF Core Migrations

Versionamento do banco de dados de forma segura e automatizada.

#### Configuração do DbContext

```csharp
// src/AI.Infrastructure/Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options) { }

    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        
        // Configurar extensão pgvector
        modelBuilder.HasPostgresExtension("vector");
    }
}
```

#### Comandos de Migration

```bash
# Instalar ferramentas EF Core
dotnet tool install --global dotnet-ef

# Criar nova migration
dotnet ef migrations add InitialCreate -p src/AI.Infrastructure -s src/AI.API

# Aplicar migrations
dotnet ef database update -p src/AI.Infrastructure -s src/AI.API

# Gerar script SQL (para produção)
dotnet ef migrations script -p src/AI.Infrastructure -s src/AI.API -o migrations.sql

# Reverter última migration
dotnet ef database update PreviousMigrationName -p src/AI.Infrastructure -s src/AI.API

# Listar migrations
dotnet ef migrations list -p src/AI.Infrastructure -s src/AI.API
```

#### Aplicar Migrations Automaticamente no Startup

```csharp
// Program.cs - Aplicar migrations ao iniciar (dev/staging)
if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
    // Aguardar banco estar disponível
    var retries = 5;
    while (retries > 0)
    {
        try
        {
            await dbContext.Database.MigrateAsync();
            break;
        }
        catch (Exception ex)
        {
            retries--;
            if (retries == 0) throw;
            await Task.Delay(5000);
        }
    }
}
```

#### Migration com Docker Compose

```yaml
services:
  api:
    build: .
    environment:
      - RUN_MIGRATIONS=true
    depends_on:
      postgres:
        condition: service_healthy
```

```csharp
// Verificar variável de ambiente
if (Environment.GetEnvironmentVariable("RUN_MIGRATIONS") == "true")
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
}
```

---

### Health Checks

Monitorar a saúde de todos os serviços da aplicação.

#### Instalação

```bash
dotnet add package AspNetCore.HealthChecks.NpgSql
dotnet add package AspNetCore.HealthChecks.Redis
dotnet add package AspNetCore.HealthChecks.Uris
dotnet add package AspNetCore.HealthChecks.UI
dotnet add package AspNetCore.HealthChecks.UI.Client
```

#### Configuração Completa

```csharp
// Program.cs
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

// Adicionar health checks
builder.Services.AddHealthChecks()
    // Banco de dados
    .AddNpgSql(
        connectionString: builder.Configuration.GetConnectionString("DefaultConnection")!,
        name: "postgresql",
        tags: new[] { "database", "critical" })
    
    // Redis
    .AddRedis(
        redisConnectionString: builder.Configuration.GetConnectionString("Redis")!,
        name: "redis",
        tags: new[] { "cache", "critical" })
    
    // Ollama
    .AddUrlGroup(
        uri: new Uri(builder.Configuration["Ollama:BaseUrl"] + "/api/tags"),
        name: "ollama",
        tags: new[] { "ai", "llm" })
    
    // LM Studio (se configurado)
    .AddUrlGroup(
        uri: new Uri(builder.Configuration["LMStudio:BaseUrl"] + "/v1/models"),
        name: "lmstudio",
        tags: new[] { "ai", "llm" },
        configureHttpMessageHandler: _ => new HttpClientHandler())
    
    // Apache Tika
    .AddUrlGroup(
        uri: new Uri(builder.Configuration["Tika:BaseUrl"] + "/tika"),
        name: "tika",
        tags: new[] { "document", "parser" })
    
    // LangFuse
    .AddUrlGroup(
        uri: new Uri(builder.Configuration["LangFuse:BaseUrl"] + "/api/public/health"),
        name: "langfuse",
        tags: new[] { "observability" })
    
    // Custom check para ONNX
    .AddCheck<OnnxHealthCheck>("onnx-embedding", tags: new[] { "ai", "embedding" });

// Health Check UI (opcional)
builder.Services.AddHealthChecksUI(options =>
{
    options.SetEvaluationTimeInSeconds(30);
    options.MaximumHistoryEntriesPerEndpoint(50);
    options.AddHealthCheckEndpoint("API", "/health");
}).AddInMemoryStorage();
```

#### Health Check Customizado (ONNX)

```csharp
public class OnnxHealthCheck : IHealthCheck
{
    private readonly IEmbeddingService _embeddingService;
    private readonly ILogger<OnnxHealthCheck> _logger;

    public OnnxHealthCheck(
        IEmbeddingService embeddingService,
        ILogger<OnnxHealthCheck> logger)
    {
        _embeddingService = embeddingService;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var stopwatch = Stopwatch.StartNew();
            var embedding = await _embeddingService.GetEmbeddingAsync("health check test");
            stopwatch.Stop();

            if (embedding.Length > 0)
            {
                return HealthCheckResult.Healthy(
                    $"ONNX embedding working. Latency: {stopwatch.ElapsedMilliseconds}ms, Dimensions: {embedding.Length}");
            }

            return HealthCheckResult.Degraded("ONNX returned empty embedding");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ONNX health check failed");
            return HealthCheckResult.Unhealthy("ONNX embedding service unavailable", ex);
        }
    }
}
```

#### Endpoints de Health Check

```csharp
// Program.cs - Configurar endpoints
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

// Endpoint detalhado (apenas para serviços críticos)
app.MapHealthChecks("/health/critical", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("critical"),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

// Endpoint simples para load balancer
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false // Não executa nenhum check, só retorna 200
});

// Endpoint de readiness
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("database"),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

// UI de Health Checks
app.MapHealthChecksUI(options => options.UIPath = "/health-ui");
```

#### Resposta do Health Check

```json
GET /health

{
  "status": "Healthy",
  "totalDuration": "00:00:00.1234567",
  "entries": {
    "postgresql": {
      "status": "Healthy",
      "duration": "00:00:00.0234567",
      "tags": ["database", "critical"]
    },
    "redis": {
      "status": "Healthy",
      "duration": "00:00:00.0123456",
      "tags": ["cache", "critical"]
    },
    "ollama": {
      "status": "Healthy",
      "duration": "00:00:00.0456789",
      "tags": ["ai", "llm"]
    },
    "onnx-embedding": {
      "status": "Healthy",
      "description": "ONNX embedding working. Latency: 45ms, Dimensions: 384",
      "duration": "00:00:00.0456789",
      "tags": ["ai", "embedding"]
    },
    "tika": {
      "status": "Healthy",
      "duration": "00:00:00.0345678",
      "tags": ["document", "parser"]
    }
  }
}
```

#### Docker Compose com Health Checks

```yaml
services:
  api:
    build: .
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:8080/health/live"]
      interval: 30s
      timeout: 10s
      retries: 3
      start_period: 40s
    depends_on:
      postgres:
        condition: service_healthy
      redis:
        condition: service_healthy

  postgres:
    image: pgvector/pgvector:pg16
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U baseai -d baseai"]
      interval: 10s
      timeout: 5s
      retries: 5

  redis:
    image: redis:7-alpine
    healthcheck:
      test: ["CMD", "redis-cli", "ping"]
      interval: 10s
      timeout: 5s
      retries: 5

  ollama:
    image: ollama/ollama:latest
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:11434/api/tags"]
      interval: 30s
      timeout: 10s
      retries: 3

  tika:
    image: apache/tika:latest
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:9998/tika"]
      interval: 30s
      timeout: 10s
      retries: 3
```

#### Métricas de Health Checks

```csharp
// Expor métricas de health checks para Prometheus
app.MapGet("/metrics/health", async (HealthCheckService healthCheckService) =>
{
    var report = await healthCheckService.CheckHealthAsync();
    
    var metrics = new StringBuilder();
    metrics.AppendLine("# HELP health_check_status Health check status (1=healthy, 0=unhealthy)");
    metrics.AppendLine("# TYPE health_check_status gauge");
    
    foreach (var entry in report.Entries)
    {
        var status = entry.Value.Status == HealthStatus.Healthy ? 1 : 0;
        metrics.AppendLine($"health_check_status{{name=\"{entry.Key}\"}} {status}");
    }
    
    metrics.AppendLine("# HELP health_check_duration_seconds Health check duration in seconds");
    metrics.AppendLine("# TYPE health_check_duration_seconds gauge");
    
    foreach (var entry in report.Entries)
    {
        var duration = entry.Value.Duration.TotalSeconds;
        metrics.AppendLine($"health_check_duration_seconds{{name=\"{entry.Key}\"}} {duration:F6}");
    }
    
    return Results.Text(metrics.ToString(), "text/plain");
});
```

---

## �💻 Tecnologias

### Backend
| Tecnologia | Uso |
|------------|-----|
| [.NET 10](https://dotnet.microsoft.com/) | Framework base |
| [ASP.NET Core](https://docs.microsoft.com/aspnet/core/) | API REST |
| [Entity Framework Core](https://docs.microsoft.com/ef/core/) | ORM |
| [ML.NET](https://dotnet.microsoft.com/apps/machinelearning-ai/ml-dotnet) | Machine Learning |

### IA & LLMs
| Tecnologia | Uso |
|------------|-----|
| [LangChain.NET](https://github.com/tryAGI/langchain-dotnet) | Orquestração de LLMs |
| [Semantic Kernel](https://github.com/microsoft/semantic-kernel) | Framework de IA da Microsoft |
| [Agent Framework](https://github.com/microsoft/agent-framework) | Agentes inteligentes |

### Infraestrutura
| Tecnologia | Uso |
|------------|-----|
| [Docker](https://www.docker.com/) | Containerização |
| [PostgreSQL](https://www.postgresql.org/) | Banco de dados |
| [pgvector](https://github.com/pgvector/pgvector) | Extensão para vetores |

### Ferramentas de IA Local
| Ferramenta | Descrição |
|------------|-----------|
| [LM Studio](https://lmstudio.ai/) | GUI para modelos locais |
| [Ollama](https://ollama.ai/) | CLI para modelos open-source |

---

## 🤖 Provedores de IA

O projeto suporta múltiplos provedores através de uma **interface unificada**:

```csharp
public interface IAIProvider
{
    Task<string> GenerateAsync(string prompt, CancellationToken ct = default);
    Task<float[]> EmbedAsync(string text, CancellationToken ct = default);
    Task<ChatResponse> ChatAsync(IEnumerable<ChatMessage> messages, CancellationToken ct = default);
}
```

### Comparação de Provedores

| Provedor | Tipo | Custo | Privacidade | Latência | Configuração |
|----------|------|-------|-------------|----------|--------------|
| **LM Studio** | Local | Gratuito | ✅ Total | Baixa* | Fácil |
| **Ollama** | Local | Gratuito | ✅ Total | Baixa* | Fácil |
| **Azure OpenAI** | Nuvem | Pago | ⚠️ Termos Azure | Média | Média |
| **OpenAI** | Nuvem | Pago | ⚠️ Termos OpenAI | Média | Fácil |
| **Google Gemini** | Nuvem | Freemium | ⚠️ Termos Google | Baixa | Fácil |

> *\*Latência depende do hardware local (GPU recomendada)*

### Alternando entre Provedores

```csharp
// Via configuração (appsettings.json)
{
    "AIProvider": {
        "Type": "LMStudio",  // ou "Ollama", "AzureOpenAI", "OpenAI", "Gemini"
        "BaseUrl": "http://localhost:1234/v1"
    }
}

// Via Dependency Injection
services.AddAIProvider(options => 
{
    options.Type = AIProviderType.LMStudio;
    options.BaseUrl = "http://localhost:1234/v1";
});
```

---

## 📖 Uso

### Endpoints da API

```http
# Health Check
GET /health

# Upload de documento para indexação
POST /api/documents/upload
Content-Type: multipart/form-data

# Consulta RAG
POST /api/chat
Content-Type: application/json
{
    "message": "Qual é o resumo do documento X?",
    "conversationId": "optional-uuid"
}

# Listar documentos indexados
GET /api/documents

# Executar agente
POST /api/agents/execute
Content-Type: application/json
{
    "agentType": "research",
    "task": "Analise as tendências do mercado"
}
```

### Exemplo de Uso

```csharp
// Exemplo de consulta RAG
var client = new HttpClient();
var response = await client.PostAsJsonAsync("http://localhost:5000/api/chat", new
{
    message = "Resuma os principais pontos do relatório financeiro",
    useContext = true
});

var result = await response.Content.ReadFromJsonAsync<ChatResponse>();
Console.WriteLine(result.Answer);
```

---

## 🗺 Roadmap

### Fase 1 - Fundação ✅
- [x] Estrutura base do projeto
- [ ] Configuração Docker + PostgreSQL
- [ ] Integração LM Studio
- [ ] Integração Ollama

### Fase 2 - Core Features
- [ ] Pipeline de ingestão (PDF, CSV, JSON)
- [ ] Sistema de embeddings
- [ ] Vector store com pgvector
- [ ] RAG básico funcional

### Fase 3 - Agentes
- [ ] Integração microsoft/agent-framework
- [ ] Agentes de pesquisa
- [ ] Agentes de análise de dados
- [ ] Orquestração multi-agente

### Fase 4 - Avançado
- [ ] Fine-tuning com dados customizados
- [ ] Dashboard de monitoramento
- [ ] Cache de respostas
- [ ] Rate limiting e quotas

---

## 🐳 Docker

### docker-compose.yml

```yaml
version: '3.8'

services:
  api:
    build:
      context: .
      dockerfile: docker/Dockerfile
    ports:
      - "5000:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Host=postgres;Database=baseai;Username=baseai;Password=baseai123
      - AI_PROVIDER=Ollama
      - OLLAMA_BASE_URL=http://ollama:11434
    depends_on:
      - postgres
      - ollama

  postgres:
    image: pgvector/pgvector:pg16
    environment:
      POSTGRES_DB: baseai
      POSTGRES_USER: baseai
      POSTGRES_PASSWORD: baseai123
    volumes:
      - postgres_data:/var/lib/postgresql/data
    ports:
      - "5432:5432"

  ollama:
    image: ollama/ollama:latest
    volumes:
      - ollama_models:/root/.ollama
    ports:
      - "11434:11434"
    deploy:
      resources:
        reservations:
          devices:
            - capabilities: [gpu]

volumes:
  postgres_data:
  ollama_models:
```

### Comandos Úteis

```bash
# Iniciar tudo
docker compose up -d

# Ver logs
docker compose logs -f api

# Parar tudo
docker compose down

# Rebuild da API
docker compose build api

# Baixar modelo no Ollama
docker compose exec ollama ollama pull llama3
```

---

## 🤝 Contribuição

Contribuições são bem-vindas! Por favor, leia o [CONTRIBUTING.md](CONTRIBUTING.md) para detalhes.

1. Fork o projeto
2. Crie sua feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

---

## 📄 Licença

Este projeto está licenciado sob a MIT License - veja o arquivo [LICENSE](LICENSE) para detalhes.

---

## 📞 Suporte

- 📧 Email: [seu-email@exemplo.com]
- 💬 Issues: [GitHub Issues](https://github.com/seu-usuario/base-ia/issues)
- 📖 Wiki: [GitHub Wiki](https://github.com/seu-usuario/base-ia/wiki)

---

<p align="center">
  Feito com ❤️ para a comunidade .NET
</p>