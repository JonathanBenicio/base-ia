# 🔧 Infraestrutura de Observabilidade

Esta pasta contém a configuração Docker para os serviços de observabilidade do Agent-Invest.

## 📋 Serviços Incluídos

| Serviço | Porta | URL | Descrição |
|---------|-------|-----|-----------|
| **Seq** | 5341/8081 | http://localhost:8081 | Logs estruturados |
| **Prometheus** | 9090 | http://localhost:9090 | Métricas |
| **Grafana** | 3001 | http://localhost:3001 | Dashboards |
| **LangFuse** | 3000 | http://localhost:3000 | Tracing de LLM |

## 🚀 Como Usar

### 1. Subir os serviços de observabilidade

```bash
cd agent-Invest/infra
docker compose -f docker-compose-infra.yml up -d
```

### 2. Subir a aplicação principal (pasta raiz)

```bash
cd agent-Invest
docker compose up -d
```

### 3. Verificar status

```bash
docker compose -f infra/docker-compose-infra.yml ps
```

## 🔗 Endpoints

### Logs (Seq)
- **UI**: http://localhost:8081
- **Ingestion**: http://localhost:5341

### Métricas (Prometheus)
- **UI**: http://localhost:9090
- **API**: http://localhost:5000/metrics

### Dashboards (Grafana)
- **UI**: http://localhost:3001
- **Login**: admin / admin

### LLM Tracing (LangFuse)
- **UI**: http://localhost:3000
- **Primeiro acesso**: Criar conta admin

## 📊 Métricas Disponíveis

```promql
# Requests LLM
agentinvest_llm_requests_total

# Latência LLM
agentinvest_llm_request_duration_seconds

# Tokens consumidos
agentinvest_llm_tokens_total

# Cache hits/misses
agentinvest_cache_operations_total

# Requisições bloqueadas por segurança
agentinvest_security_blocks_total
```

## ⚠️ Importante

O LangFuse conecta ao PostgreSQL principal usando `host.docker.internal`. 
Certifique-se de que o database `langfuse` existe:

```sql
CREATE DATABASE langfuse;
```

## 📁 Estrutura

```
infra/
├── docker-compose-infra.yml   # Compose dos serviços
├── prometheus/
│   └── prometheus.yml         # Configuração do Prometheus
├── grafana/
│   └── provisioning/
│       └── datasources/
│           └── datasources.yml # DataSources automáticos
└── README.md                   # Este arquivo
```
