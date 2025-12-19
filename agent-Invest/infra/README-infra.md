# 📊 Monitoramento e Observabilidade - Agent-Invest

Este guia explica como configurar e utilizar a infraestrutura de monitoramento do projeto.

## 🏗️ Componentes da Infra

A infraestrutura é composta por 4 pilares principais:

1.  **Seq (Logs)**: Centralização e busca de logs estruturados.
2.  **Prometheus (Métricas)**: Coleta de métricas de performance e negócio.
3.  **Grafana (Dashboards)**: Visualização dos dados do Prometheus e Seq.
4.  **LangFuse (Tracing LLM)**: Rastreamento completo de chamadas à IA, latência e custos.

---

## 🚀 Como Iniciar

### 1. Preparar o Banco de Dados para o LangFuse (CRÍTICO)
O LangFuse utiliza o mesmo PostgreSQL da aplicação, mas em um database separado chamado `langfuse`.
**Se este passo não for feito, o container do LangFuse ficará reiniciando.**

Acesse seu Postgres (via pgAdmin, DBeaver ou CLI) e execute:
```sql
CREATE DATABASE langfuse;
```

### 2. Subir a Infraestrutura
Na pasta raiz do projeto:
```bash
docker compose -f infra/docker-compose-infra.yml up -d
```

### 3. Verificar Status
```bash
docker compose -f infra/docker-compose-infra.yml ps
```

---

## 🔍 Configurando Monitorias

### 1. Prometheus - Adicionando novos alvos
Para adicionar um novo serviço para ser monitorado pelo Prometheus:
1. Edite o arquivo `infra/prometheus/prometheus.yml`.
2. Adicione um novo item em `scrape_configs`:
```yaml
  - job_name: 'novo-servico'
    static_configs:
      - targets: ['host.docker.internal:PORTA']
    metrics_path: '/metrics'
```
3. Recarregue o Prometheus: `curl -X POST http://localhost:9090/-/reload`

### 2. Grafana - Dashboards e Seq
1. Acesse: http://localhost:3001 (admin/admin).
2. **Prometheus**: Já vem configurado como DataSource padrão.
3. **Seq**: Para usar logs do Seq no Grafana:
   - Vá em `Connections` -> `Add new connection`.
   - Procure por `Seq`. Se não estiver instalado, você precisará instalar o plugin `datalust-seq-datasource` manualmente ou via CLI:
     `docker exec -it agentinvest-grafana grafana-cli plugins install datalust-seq-datasource`
     (E reiniciar o container: `docker restart agentinvest-grafana`)
4. Para criar um gráfico: `Dashboards` -> `New` -> `Add Visualization`.

### 3. Seq - Filtrando Logs
1. Acesse: http://localhost:8081.
2. Use a sintaxe de filtro do Seq. Ex: `Level == "Error"` ou `msg like "%LLM%"`.
3. Os logs da aplicação são enviados automaticamente via Serilog (configurado no `appsettings.json`).

### 4. LangFuse - Tracing de IA
1. Acesse: http://localhost:3000.
2. Crie uma conta e um novo projeto.
3. Pegue as chaves (Public Key, Secret Key) e configure no `appsettings.json` da API em `Observability:LangFuse`.

---

## 📈 Principais Métricas Disponíveis

| Métrica | Descrição |
|---------|-----------|
| `agentinvest_llm_requests_total` | Total de chamadas à IA |
| `agentinvest_llm_tokens_total` | Total de tokens consumidos |
| `agentinvest_llm_request_duration_seconds` | Latência das respostas da IA |
| `agentinvest_cache_operations_total` | Performance do Redis (hits/misses) |
| `http_requests_received_total` | Volume de tráfego na API |

---

## 🛠️ Solução de Problemas

- **LangFuse não conecta**: Verifique se o database `langfuse` foi criado no Postgres.
- **Métricas não aparecem**: Verifique se a aplicação está rodando e expondo o endpoint `/metrics`.
- **Seq sem logs**: Verifique a URL do Seq no `appsettings.json` (deve ser `http://localhost:5341`).
