using Spectre.Console;
using Spectre.Console.Cli;
using System.ComponentModel;

namespace RAP.Settings;

/// <summary>
/// Definição dos Argumentos (Settings) e suas respectivas validações.
/// </summary>
public sealed class ProcessImageSettings : CommandSettings
{
    private static readonly string[] AllowedExtensions = [".psd", ".png", ".jpg", ".jpeg", ".bmp"];

    [CommandArgument(0, "[TARGET_PATH]")]
    [Description("O caminho para o arquivo (.psd, .png, .jpg, .bmp) ou diretório a ser processado.")]
    public required string TargetPath { get; init; }

    [CommandArgument(1, "[OPERATION]")]
    [Description("O nome da operação a ser realizada.")]
    public required string Operation { get; init; }

    [CommandArgument(2, "[OUTPUT_PATH]")]
    [Description("O caminho para o diretório onde os arquivos processados serão salvos.")]
    public string? OutputPath { get; init; }

    /// <summary>
    /// Validação nativa do Spectre.Console.Cli interceptada antes de rodar o comando
    /// </summary>
    /// <returns></returns>
    public override ValidationResult Validate()
    { 
        var sanitizedPath = TargetPath?.Trim('"', '\'');

        if (string.IsNullOrWhiteSpace(sanitizedPath))
        {
            return ValidationResult.Error("O caminho do alvo não pode estar vazio.");
        }
         
        bool isFile = File.Exists(sanitizedPath);
        bool isDirectory = Directory.Exists(sanitizedPath);

        if (!isFile && !isDirectory)
        {
            return ValidationResult.Error($"O caminho especificado '{sanitizedPath}' não é um arquivo ou diretório válido.");
        }

        if (isFile)
        {
            var extension = Path.GetExtension(sanitizedPath).ToLower();
            if (!AllowedExtensions.Contains(extension))
            {
                return ValidationResult.Error($"O arquivo deve possuir uma das seguintes extensões: {string.Join(", ", AllowedExtensions)}");
            }
        }

        if (string.IsNullOrWhiteSpace(Operation))
        {
            return ValidationResult.Error("O nome da operação deve ser informado.");
        }
        
        string[] validOps = ["upscale", "smoothing", "cleanup", "normal_sobel", "normal_bevel", "all"];

        if (!validOps.Contains(Operation.ToLower()))
        {
            return ValidationResult.Error($"Operação inválida. Escolha entre: {string.Join(", ", validOps)}");
        }


        return ValidationResult.Success();
    }
}