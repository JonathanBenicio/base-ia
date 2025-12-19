#!/bin/bash
# =============================================================================
# AgentInvest API - Exemplos de cURL
# =============================================================================
# Este arquivo contém exemplos de requisições HTTP para testar a API
# Base URL padrão: http://localhost:5000
# =============================================================================

BASE_URL="http://localhost:5000"

# =============================================================================
# 💬 CHAT CONTROLLER (/api/chat)
# Agente de investimentos com IA
# =============================================================================

# Chat simples com o agente
echo "=== Chat básico ==="
curl -X POST "$BASE_URL/api/chat" \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Olá! Qual é a composição do meu portfólio atual?",
    "userId": "user-123"
  }'

# Chat com streaming (Server-Sent Events)
echo "=== Chat com streaming ==="
curl -X POST "$BASE_URL/api/chat/stream" \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Me dê uma análise detalhada do meu portfólio",
    "userId": "user-123"
  }'

# Perguntas sobre investimentos
echo "=== Perguntas sobre investimentos ==="
curl -X POST "$BASE_URL/api/chat" \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Qual é a melhor estratégia para diversificar minha carteira de ações?",
    "userId": "user-123"
  }'

# Solicitar análise de um ativo específico
echo "=== Análise de ativo ==="
curl -X POST "$BASE_URL/api/chat" \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Analise o ativo PETR4 para mim",
    "userId": "user-123"
  }'

# Solicitar rebalanceamento
echo "=== Rebalanceamento ==="
curl -X POST "$BASE_URL/api/chat" \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Sugira um rebalanceamento para minha carteira ficar mais diversificada",
    "userId": "user-123"
  }'

# -----------------------------------------------------------------------------
# Testes de Agentes Especializados (Roteamento)
# -----------------------------------------------------------------------------

# Agente Calculadora
echo "=== Calculadora: ROI ==="
curl -X POST "$BASE_URL/api/chat" \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Calcule o retorno de um investimento de R$ 1000 que virou R$ 1200 em 12 meses",
    "userId": "user-123"
  }'

# Agente de Mercado
echo "=== Mercado: Cotação ==="
curl -X POST "$BASE_URL/api/chat" \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Qual é a cotação atual de BBAS3?",
    "userId": "user-123"
  }'

# Agente Arquivo/Importação via Texto
echo "=== Importação: Texto Natural ==="
curl -X POST "$BASE_URL/api/chat" \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Comprei 10 cotas de HGLG11 a 160 reais hoje",
    "userId": "user-123"
  }'

# =============================================================================
# 📂 DOCUMENTS CONTROLLER (/api/documents)
# Importação de documentos financeiros (PDF, CSV, TXT)
# =============================================================================

# Importar documento PDF (nota de corretagem)
echo "=== Importar PDF ==="
curl -X POST "$BASE_URL/api/documents/import?userId=user-123" \
  -F "file=@nota_corretagem.pdf"

# Importar documento CSV
echo "=== Importar CSV ==="
curl -X POST "$BASE_URL/api/documents/import?userId=user-123" \
  -F "file=@transacoes.csv"

# Importar documento TXT
echo "=== Importar TXT ==="
curl -X POST "$BASE_URL/api/documents/import?userId=user-123" \
  -F "file=@extrato.txt"

# Importar a partir de texto direto (CSV inline)
echo "=== Importar texto CSV ==="
curl -X POST "$BASE_URL/api/documents/import/text" \
  -H "Content-Type: application/json" \
  -d '{
    "text": "Data,Ticker,Tipo,Quantidade,Preço\n2024-01-15,PETR4,Compra,100,35.50\n2024-01-20,VALE3,Compra,50,68.90\n2024-02-01,ITUB4,Compra,80,32.50",
    "userId": "user-123"
  }'

# Importar transações em texto livre
echo "=== Importar texto livre ==="
curl -X POST "$BASE_URL/api/documents/import/text" \
  -H "Content-Type: application/json" \
  -d '{
    "text": "Comprei 100 ações de PETR4 por R$35,50 cada em 15/01/2024. Depois comprei mais 50 de VALE3 a R$68,90 no dia 20/01/2024.",
    "userId": "user-123"
  }'

# =============================================================================
# 💼 PORTFOLIO CONTROLLER (/api/portfolio)
# Gerenciamento de portfólio e transações
# =============================================================================

# Obter portfólio do usuário
echo "=== Obter portfólio ==="
curl -X GET "$BASE_URL/api/portfolio?userId=user-123"

# Obter portfólio do usuário padrão
echo "=== Obter portfólio (usuário padrão) ==="
curl -X GET "$BASE_URL/api/portfolio"

# -----------------------------------------------------------------------------
# Adicionar Ativos
# -----------------------------------------------------------------------------

# Adicionar ação (Stock)
echo "=== Adicionar ação ==="
curl -X POST "$BASE_URL/api/portfolio/assets" \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "PETR4",
    "quantity": 100,
    "price": 35.50,
    "type": 0,
    "name": "Petrobras PN",
    "sector": "Petróleo e Gás",
    "userId": "user-123"
  }'

# Adicionar FII (Reit)
echo "=== Adicionar FII ==="
curl -X POST "$BASE_URL/api/portfolio/assets" \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "HGLG11",
    "quantity": 50,
    "price": 165.00,
    "type": 1,
    "name": "CSHG Logística",
    "sector": "Logística",
    "userId": "user-123"
  }'

# Adicionar Renda Fixa (FixedIncome)
echo "=== Adicionar Renda Fixa ==="
curl -X POST "$BASE_URL/api/portfolio/assets" \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "CDB-INTER-2025",
    "quantity": 1,
    "price": 10000.00,
    "type": 2,
    "name": "CDB Inter 120% CDI",
    "sector": "Renda Fixa",
    "userId": "user-123"
  }'

# Adicionar Tesouro Direto (Treasury)
echo "=== Adicionar Tesouro Direto ==="
curl -X POST "$BASE_URL/api/portfolio/assets" \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "TESOURO-SELIC-2029",
    "quantity": 2.5,
    "price": 14500.00,
    "type": 3,
    "name": "Tesouro Selic 2029",
    "sector": "Tesouro Direto",
    "userId": "user-123"
  }'

# Adicionar Criptomoeda (Crypto)
echo "=== Adicionar Criptomoeda ==="
curl -X POST "$BASE_URL/api/portfolio/assets" \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "BTC",
    "quantity": 0.05,
    "price": 350000.00,
    "type": 4,
    "name": "Bitcoin",
    "sector": "Crypto",
    "userId": "user-123"
  }'

# Adicionar ETF
echo "=== Adicionar ETF ==="
curl -X POST "$BASE_URL/api/portfolio/assets" \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "BOVA11",
    "quantity": 25,
    "price": 115.00,
    "type": 6,
    "name": "iShares Ibovespa",
    "sector": "ETF",
    "userId": "user-123"
  }'

# Adicionar BDR
echo "=== Adicionar BDR ==="
curl -X POST "$BASE_URL/api/portfolio/assets" \
  -H "Content-Type: application/json" \
  -d '{
    "ticker": "AAPL34",
    "quantity": 10,
    "price": 180.00,
    "type": 7,
    "name": "Apple BDR",
    "sector": "Tecnologia",
    "userId": "user-123"
  }'

# -----------------------------------------------------------------------------
# Remover Ativos
# -----------------------------------------------------------------------------

# Remover ativo por ID
echo "=== Remover ativo ==="
curl -X DELETE "$BASE_URL/api/portfolio/assets/12345678-1234-1234-1234-123456789abc"

# -----------------------------------------------------------------------------
# Transações
# -----------------------------------------------------------------------------

# Registrar compra (Buy)
echo "=== Registrar compra ==="
curl -X POST "$BASE_URL/api/portfolio/transactions" \
  -H "Content-Type: application/json" \
  -d '{
    "assetId": "12345678-1234-1234-1234-123456789abc",
    "type": 0,
    "quantity": 50,
    "price": 36.00,
    "fees": 5.50,
    "date": "2024-01-15T10:30:00Z",
    "notes": "Compra adicional de PETR4"
  }'

# Registrar venda (Sell)
echo "=== Registrar venda ==="
curl -X POST "$BASE_URL/api/portfolio/transactions" \
  -H "Content-Type: application/json" \
  -d '{
    "assetId": "12345678-1234-1234-1234-123456789abc",
    "type": 1,
    "quantity": 20,
    "price": 38.50,
    "fees": 5.50,
    "date": "2024-02-20T14:45:00Z",
    "notes": "Venda parcial com lucro"
  }'

# Registrar dividendo (Dividend)
echo "=== Registrar dividendo ==="
curl -X POST "$BASE_URL/api/portfolio/transactions" \
  -H "Content-Type: application/json" \
  -d '{
    "assetId": "12345678-1234-1234-1234-123456789abc",
    "type": 2,
    "quantity": 1,
    "price": 150.00,
    "date": "2024-03-15T00:00:00Z",
    "notes": "Dividendo trimestral"
  }'

# Registrar JCP (Juros sobre Capital Próprio)
echo "=== Registrar JCP ==="
curl -X POST "$BASE_URL/api/portfolio/transactions" \
  -H "Content-Type: application/json" \
  -d '{
    "assetId": "12345678-1234-1234-1234-123456789abc",
    "type": 3,
    "quantity": 1,
    "price": 75.00,
    "date": "2024-03-20T00:00:00Z",
    "notes": "JCP anual"
  }'

# Listar transações
echo "=== Listar transações ==="
curl -X GET "$BASE_URL/api/portfolio/transactions?userId=user-123"

# Listar transações com filtro de data
echo "=== Listar transações com filtro ==="
curl -X GET "$BASE_URL/api/portfolio/transactions?userId=user-123&from=2024-01-01&to=2024-12-31"

# =============================================================================
# 🔧 MCP CONTROLLER (/mcp)
# Model Context Protocol - Integração com clientes MCP (Claude, etc)
# =============================================================================

# Inicializar conexão MCP
echo "=== Inicializar MCP ==="
curl -X POST "$BASE_URL/mcp" \
  -H "Content-Type: application/json" \
  -d '{
    "jsonrpc": "2.0",
    "id": "1",
    "method": "initialize",
    "params": {}
  }'

# Listar ferramentas MCP disponíveis
echo "=== Listar ferramentas MCP ==="
curl -X GET "$BASE_URL/mcp/tools"

# Listar ferramentas via JSON-RPC
echo "=== Listar ferramentas (JSON-RPC) ==="
curl -X POST "$BASE_URL/mcp" \
  -H "Content-Type: application/json" \
  -d '{
    "jsonrpc": "2.0",
    "id": "2",
    "method": "tools/list",
    "params": {}
  }'

# Executar ferramenta: get_portfolio
echo "=== MCP: get_portfolio ==="
curl -X POST "$BASE_URL/mcp/tools/get_portfolio" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "user-123"
  }'

# Executar ferramenta: analyze_portfolio
echo "=== MCP: analyze_portfolio ==="
curl -X POST "$BASE_URL/mcp/tools/analyze_portfolio" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "user-123"
  }'

# Executar ferramenta: get_recommendations
echo "=== MCP: get_recommendations ==="
curl -X POST "$BASE_URL/mcp/tools/get_recommendations" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "user-123",
    "assetType": "Stock"
  }'

# Executar ferramenta: add_transaction
echo "=== MCP: add_transaction ==="
curl -X POST "$BASE_URL/mcp/tools/add_transaction" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "user-123",
    "ticker": "MGLU3",
    "type": "buy",
    "quantity": 100,
    "price": 12.50,
    "assetType": "stock"
  }'

# Chamar ferramenta via JSON-RPC
echo "=== MCP: tools/call (JSON-RPC) ==="
curl -X POST "$BASE_URL/mcp" \
  -H "Content-Type: application/json" \
  -d '{
    "jsonrpc": "2.0",
    "id": "3",
    "method": "tools/call",
    "params": {
      "name": "get_portfolio",
      "arguments": {
        "userId": "user-123"
      }
    }
  }'

# =============================================================================
# 📊 REFERÊNCIA DE TIPOS (ENUMS)
# =============================================================================
#
# AssetType (Tipos de Ativo):
#   0 = Stock        (Ação)
#   1 = Reit         (FII - Fundo Imobiliário)
#   2 = FixedIncome  (Renda Fixa)
#   3 = Treasury     (Tesouro Direto)
#   4 = Crypto       (Criptomoeda)
#   5 = Fund         (Fundo de Investimento)
#   6 = Etf          (ETF)
#   7 = Bdr          (BDR)
#   8 = Other        (Outros)
#
# TransactionType (Tipos de Transação):
#   0 = Buy          (Compra)
#   1 = Sell         (Venda)
#   2 = Dividend     (Dividendo)
#   3 = JCP          (Juros sobre Capital Próprio)
#   4 = Bonus        (Bonificação)
#   5 = Split        (Desdobramento)
#   6 = Grouping     (Agrupamento)
#
# =============================================================================

echo "✅ Exemplos de cURL prontos para uso!"
echo "📝 Ajuste BASE_URL conforme necessário"
echo "🔧 Substitua os IDs de exemplo pelos IDs reais do seu sistema"
