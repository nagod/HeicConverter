namespace HeicConverter.Models;

public class ConversionResult
{
    public bool Success { get; init; }
    public string OutputPath { get; init; } = string.Empty;
    public string ErrorMessage { get; init; } = string.Empty;
}