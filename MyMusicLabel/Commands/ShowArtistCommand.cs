using Microsoft.Extensions.DependencyInjection;
using MyMusicLabel.Domain.Entities;
using MyMusicLabel.Domain.Repos;
using MyMusicLabel.Infrastructure.Services.Logging;
using MyMusicLabel.Services;
using System;

namespace MyMusicLabel.Commands;

[CommandName("artist")]
internal class ShowArtistCommand(
    IArtistLookup artistLookup,
    IPlatformResolver platformResolver,
    ITrackResolver trackResolver,
    ITrackRepository trackRepo
) : ICommand
{
    public void Invoke(string[] args, CommandContext context) => InvokeAsync(args, context).Wait();

    public async Task InvokeAsync(string[] args, CommandContext context)
    {
        if (_validateInput(args, out var alias, out var artist)) return;
        if (_printArtistDescriptionHeader(context, alias, artist)) return;

        var sortTask = Task.FromResult(
            artist.Releases
                .ToList()
                .OrderBy(
                    r => r.PlatformsWherePublished
                        .Select(pair => new DateOnly?(pair.Value))
                        .Min()
                )
        );
        var logger = context.Services.GetRequiredService<ICustomLogger>();
        var thread = new Thread(() =>
        {
            logger.LogInfo("Начата сортировка коллекции");
            
            sortTask.Wait();
            
            if (sortTask.Exception is not null)
                logger.LogCritical("Сортировка коллекции завершилась ошибкой", sortTask.Exception.InnerException!);
            else logger.LogInfo($"Коллекция отсортирована. Обработано {sortTask.Result.Count()} элементов.");
        });
        thread.Start();
        
        await sortTask;
        
        thread.Join();
        
        var sortedReleases = sortTask.Result.ToList();
        foreach (var (index, release) in Enumerable.Range(0, sortedReleases.Count).Zip(sortedReleases))
            _printRelease(index, release);
    }

    private void _printRelease(int index, Release release)
    {
        Console.WriteLine($"{index + 1}. {release.Title} ({release.Style})");
        if (release.IsPublishedAnywhere)
        {
            foreach (var platform in release.PlatformsWherePublished
                         .OrderBy(pair => platformResolver.AliasesById.GetValueOrDefault(pair.Key, pair.Key.ToString())))
            {
                Console.WriteLine($"\t{platformResolver.Resolve(platform.Key)}: {FormatDate(platform.Value)}");
            }
        }
        else
        {
            Console.WriteLine("\tне опубликован");
        }

        if (!release.TrackIds.Any()) return;
        Console.WriteLine("\tTracklist:");
        foreach (var track in trackRepo.GetTrackList(release.TrackIds))
        {
            var trackAlias = trackResolver.AliasesById.GetValueOrDefault(track.Id, track.Id.ToString());
            Console.WriteLine($"\t\t{trackAlias} {track.Title}");
        }
    }

    private bool _validateInput(string[] args, out string alias, out Artist artist)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Укажите короткое имя артиста: artist <короткое имя>");
            alias = null;
            artist = null;
            return true;
        }

        alias = args[1];
        if (!artistLookup.TryGetArtist(alias, out artist))
        {
            Console.WriteLine("Артист с указанным коротким именем не найден");
            return true;
        }

        return false;
    }

    private static bool _printArtistDescriptionHeader(CommandContext context, string alias, Artist artist)
    {
        Console.WriteLine(string.Join("  ", new[]
        {
            $"Короткое имя: {alias}",
            $"Имя: {artist.Name}",
            $"Подписан на {context.Today:dd.MM.yyyy}: {(artist.IsSignedToDate(context.Today) ? "да" : "нет")}",
            $"Дата подписания: {FormatDate(artist.SignDate)}",
            $"Дата расторжения: {FormatDate(artist.DropDate)}"
        }));

        if (!artist.Releases.Any())
        {
            Console.WriteLine("У артиста нет релизов");
            return true;
        }

        return false;
    }

    private static string FormatDate(DateOnly? date) => date is null ? "-" : $"{date.Value:dd.MM.yyyy}";

    public string Help => "Вывести одного артиста: artist <короткое имя>";
}
