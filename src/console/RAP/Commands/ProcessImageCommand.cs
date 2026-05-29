using ImageMagick;
using RAP.Core.Abstractions;
using RAP.Core.Enums;
using RAP.Core.Services;
using RAP.Settings;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Diagnostics.CodeAnalysis;

namespace RAP.Commands;

/// <summary>
/// Comando principal de processamento de assets.
/// </summary>
public sealed class ProcessImageCommand : Command<ProcessImageSettings>
{
    private readonly IImageProcessingService _processingService = new ImageProcessingService();
    private static readonly string[] AllowedExtensions = [".psd", ".png", ".jpg", ".jpeg", ".bmp"];
     
    protected override int Execute([NotNull] CommandContext context, ProcessImageSettings settings, CancellationToken cancellationToken)
    {
        string target = settings.TargetPath.Trim('"', '\'');
        List<string> filesToProcess = [];
        string baseDirectory = Directory.Exists(target) ? target : Path.GetDirectoryName(Path.GetFullPath(target))!;

        if (Directory.Exists(target))
        {
            filesToProcess = [.. 
                Directory.EnumerateFiles(target, "*.*", SearchOption.AllDirectories)
                .Where(file => AllowedExtensions
                    .Contains(
                        Path.GetExtension(file)
                        .ToLower()))];
        }
        else
        {
            filesToProcess.Add(Path.GetFullPath(target));
        }

        string rootOutputDir = string.IsNullOrWhiteSpace(settings.OutputPath)
            ? Path.Combine(baseDirectory, $"output-{DateTime.Now:yyMMdd_HHmmss}")
            : Path.GetFullPath(settings.OutputPath.Trim('"', '\''));

        AnsiConsole.Write(new Rule($"[green]Magick Engine Executando: {settings.Operation.ToUpper()}[/]"));

        foreach (var file in filesToProcess)
        {
            try
            {
                string relativePath = Path.GetRelativePath(baseDirectory, file);
                string destinationPath = Path.Combine(rootOutputDir, relativePath);

                if (Path.GetExtension(destinationPath).Equals(".psd", StringComparison.OrdinalIgnoreCase))
                {
                    destinationPath = Path.ChangeExtension(destinationPath, ".png");
                }

                Directory.CreateDirectory(Path.GetDirectoryName(destinationPath)!);

                // Tratamento Inteligente de PSD / Imagens Comuns com Magick.NET
                using var collection = new MagickImageCollection(file);

                // Se for PSD, o index 0 é o preview achatado (flattened) de todas as camadas. 
                // Se for PNG/JPG, a coleção terá apenas 1 elemento no index 0.
                var rawImage = (MagickImage)collection[0];

                var pipeline = _processingService.CreatePipeline(rawImage);
                string op = settings.Operation.ToLower();

                using var processedImage = pipeline
                    .ApplyUpscale(activate: op is "upscale" or "all")
                    .ApplySmoothing(activate: op is "smoothing" or "all")
                    .ApplyOutlineCleanup(activate: op is "cleanup" or "all")
                    .ApplyNormalMap(op == "normal_sobel" ? NormalMapType.SobelEdge : op == "normal_bevel" ? NormalMapType.BevelEmboss : NormalMapType.None)
                    .Build();

                // Força o salvamento como PNG (melhor compressão sem perdas para pixel art)
                processedImage.Format = MagickFormat.Png;
                processedImage.Write(destinationPath);

                AnsiConsole.MarkupLine($"[green]✔ Sucesso:[/] {Path.GetFileName(file)} -> [gray]{destinationPath}[/]");
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]✘ Erro no arquivo {Path.GetFileName(file)}:[/] {ex.Message}");
            }
        }

        AnsiConsole.Write(new Rule().RuleStyle("green"));
        return 0;
    }
}