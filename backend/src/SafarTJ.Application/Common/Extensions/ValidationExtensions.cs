using FluentValidation;

namespace SafarTJ.Application.Common.Extensions;

public static class ValidationExtensions
{
    private static readonly string[] DangerousPatterns =
    {
        "<script", "javascript:", "eval(", "onload=", "onerror=",
        "union ", "select ", "insert ", "update ", "delete ", "drop "
    };

    public static IRuleBuilderOptions<T, string> MustNotContainDangerousInput<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(val =>
        {
            if (string.IsNullOrEmpty(val)) return true;
            var lower = val.ToLowerInvariant();
            return !DangerousPatterns.Any(p => lower.Contains(p));
        }).WithMessage("Input contains potentially dangerous script tags, HTML fragments, or SQL statements.");
    }
}
