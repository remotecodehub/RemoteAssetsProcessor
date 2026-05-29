using Spectre.Console.Cli;
using RAP.Commands;
// Criando a aplicação CLI do Spectre
var app = new CommandApp<ProcessImageCommand>();

// Configuração fluente do aplicativo
app.Configure(config =>
{
    config.SetApplicationName("RemoteAssetsProcessor");
    config.SetApplicationVersion("1.0.0");

#if DEBUG
    config.PropagateExceptions(); // Facilita o debug mostrando a stack trace se estourar erro
#endif
    
});

return await app.RunAsync(args);
