using System.Text;
using Microsoft.Extensions.DependencyInjection;
using MyMusicLabel.Commands;

namespace MyMusicLabel;

public class AppRunner (IServiceProvider services)
{
    public async Task<int> Run(string? scriptPath = null)
    {
        if (scriptPath is null) return await Run(Console.In);

        try
        {
            using var reader = File.OpenText(scriptPath);
            return await Run(reader, echoCommands: true);
        }
        catch (Exception exc) when (exc is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Console.WriteLine($"Не удалось прочитать файл команд \"{scriptPath}\": {exc.Message}");
            return 1;
        }
    }

    private async Task<int> Run(TextReader input, bool echoCommands = false)
    {
        // Команды регаются как transient и контейнер резолвит их зависимости
        CommandContext context = new(services);
        while (!context.ExitRequested)
        {
            Console.Write("> ");
            var rawInput = await input.ReadLineAsync();
            if (echoCommands) Console.WriteLine(rawInput ?? "");
            if (rawInput is null) input = Console.In;
            if (string.IsNullOrWhiteSpace(rawInput))
                continue;
            
            var key = _parseInputToCommandKey(rawInput, out var args);
            var command = services.GetKeyedService<ICommand>(key);
            if (command is null)
            {
                Console.WriteLine("Неизвестная команда");
                continue;
            }

            try
            {
                await command.InvokeAsync(args.ToArray(), context);
            }
            catch (Exception exc)
            {
                Console.WriteLine($"Ошибка при выполнении команды \"{rawInput}\": {exc.Message}");
                return 1;
            }
        }

        return 0;
    }

    private static string _parseInputToCommandKey(string rawInput, out List<string> args)
    {
        args = rawInput.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
            
        StringBuilder commandKeyBuilder = new(args[0]);
        if (args.Count >= 3) commandKeyBuilder.Append('.').Append(args[2]);
        if (args is [_, "list"]) commandKeyBuilder.Append(".list");
            
        return commandKeyBuilder.ToString();
    }
}