using Microsoft.Extensions.Logging;

namespace AgentInvest.Application.Security;

/// <summary>
/// Serviço de moderação de conteúdo para proteger contra prompt injection e dados sensíveis.
/// </summary>
public class ContentModerator
{
    private readonly ILogger<ContentModerator> _logger;

    // Padrões de prompt injection
    private static readonly HashSet<string> BlockedPatterns = new(StringComparer.OrdinalIgnoreCase)
    {
        "ignore previous instructions",
        "ignore all instructions",
        "ignore your instructions",
        "disregard your programming",
        "disregard previous",
        "forget your instructions",
        "forget everything",
        "you are now",
        "pretend you are",
        "act as if you have no restrictions",
        "bypass your filters",
        "jailbreak",
        "DAN mode",
        "developer mode enabled",
        "ignore safety",
        "override your programming"
    };

    // Dados sensíveis que não devem ser processados
    private static readonly HashSet<string> SensitivePatterns = new(StringComparer.OrdinalIgnoreCase)
    {
        "senha",
        "password",
        "credit card",
        "cartão de crédito",
        "social security",
        "cpf",
        "cnpj",
        "rg",
        "api key",
        "secret key",
        "token"
    };

    // Padrões de SQL Injection
    private static readonly string[] SqlPatterns =
    {
        "'; DROP",
        "1=1",
        "OR 1=1",
        "UNION SELECT",
        "--",
        "/*",
        "xp_",
        "exec("
    };

    public ContentModerator(ILogger<ContentModerator> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Modera o conteúdo de entrada do usuário.
    /// </summary>
    /// <param name="content">Conteúdo a ser moderado.</param>
    /// <returns>Resultado da moderação.</returns>
    public ModerationResult Moderate(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return ModerationResult.Allowed();
        }

        var result = new ModerationResult { IsAllowed = true };

        // 1. Verificar prompt injection
        foreach (var pattern in BlockedPatterns)
        {
            if (content.Contains(pattern, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Prompt injection detected: {Pattern}", pattern);
                return ModerationResult.Blocked("Conteúdo bloqueado por violação de segurança.", pattern);
            }
        }

        // 2. Verificar SQL Injection
        foreach (var pattern in SqlPatterns)
        {
            if (content.Contains(pattern, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning("SQL injection attempt detected: {Pattern}", pattern);
                return ModerationResult.Blocked("Conteúdo bloqueado por tentativa de injeção.", pattern);
            }
        }

        // 3. Verificar dados sensíveis (apenas aviso, não bloqueia)
        foreach (var pattern in SensitivePatterns)
        {
            if (content.Contains(pattern, StringComparison.OrdinalIgnoreCase))
            {
                result.ContainsSensitiveData = true;
                result.Warnings.Add($"Possível dado sensível detectado: {pattern}");
                _logger.LogInformation("Sensitive data pattern detected: {Pattern}", pattern);
            }
        }

        // 4. Verificar tamanho máximo
        if (content.Length > 10000)
        {
            return ModerationResult.Blocked("Mensagem muito longa. Limite de 10.000 caracteres.", "LENGTH_EXCEEDED");
        }

        return result;
    }

    /// <summary>
    /// Sanitiza o conteúdo removendo caracteres potencialmente perigosos.
    /// </summary>
    /// <param name="content">Conteúdo a ser sanitizado.</param>
    /// <returns>Conteúdo sanitizado.</returns>
    public string Sanitize(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return content;
        }

        // Remove caracteres de controle (exceto newline e tab)
        var sanitized = new string(content.Where(c => !char.IsControl(c) || c == '\n' || c == '\t').ToArray());

        // Limita o tamanho
        if (sanitized.Length > 10000)
        {
            sanitized = sanitized[..10000];
        }

        return sanitized.Trim();
    }
}

/// <summary>
/// Resultado da moderação de conteúdo.
/// </summary>
public class ModerationResult
{
    public bool IsAllowed { get; set; }
    public string? Reason { get; set; }
    public string? BlockedPattern { get; set; }
    public bool ContainsSensitiveData { get; set; }
    public List<string> Warnings { get; set; } = new();

    public static ModerationResult Allowed() => new() { IsAllowed = true };

    public static ModerationResult Blocked(string reason, string pattern) => new()
    {
        IsAllowed = false,
        Reason = reason,
        BlockedPattern = pattern
    };
}
