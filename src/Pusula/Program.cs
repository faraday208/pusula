using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Pusula.Browse;
using Pusula.Files;
using Pusula.History;
using Pusula.Indexing;
using Pusula.LiveReload;
using Pusula.Overview;
using Pusula.Security;
using Pusula.Sources;
using Pusula.Startup;
using Pusula.Tree;
using Pusula.Updates;

// The folders at the start of the command line are the folders to show. They are not passed on to the host: the
// host's command-line provider would read an absolute path (which starts with '/') as an option.
CommandLine commandLine = CommandLine.Parse(args);

// A start by double click on Windows runs in a console window of its own, which closes with the program: an error that ends
// pusula (or an exception that nothing handles) waits for Enter first, so that it can be read.
ConsoleWindow.GuardUnhandledExceptions();

// `pusula --version` is answered first: one line and exit code 0, with no folder looked at and no host built.
if (commandLine.WantsVersion)
{
    Console.WriteLine(AppVersion.Line);
    return 0;
}

// A folder typed after the options would be lost without a word (the host takes it for an option, or for nothing) and the
// server would show the sources of the list instead: a usage error, one line and exit code 1.
string? misplacedFolder = commandLine.FindMisplacedFolderError();
if (misplacedFolder is not null)
{
    return ConsoleWindow.Fail(misplacedFolder);
}

// A folder typed on the command line that does not exist is a usage error: one line and exit code 1, no stack trace.
string? rootError = commandLine.FindRootError(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), Directory.Exists);
if (rootError is not null)
{
    return ConsoleWindow.Fail(rootError);
}

WebApplicationBuilder builder = WebApplication.CreateBuilder(commandLine.HostArguments);

// The default settings are built into the program and come under everything else: the single-file download has no
// appsettings.json next to it. One in the content root (dotnet run), the environment and the command line still win.
builder.Configuration.Sources.Insert(0, BuiltInContent.Settings());

commandLine.AddRootsTo(builder.Configuration);
commandLine.AddNoBrowserTo(builder.Configuration);

// Whether the page is opened in the browser: once the server listens, and when a pusula already holds the port.
bool openBrowser = Browser.ShouldOpen(
    builder.Configuration.GetValue<bool?>(PusulaOptions.OpenBrowserKey),
    builder.Environment.IsDevelopment(),
    OperatingSystem.IsWindows(),
    OperatingSystem.IsMacOS(),
    Environment.GetEnvironmentVariable);

UserDirectories directories = UserDirectories.FromEnvironment();

// The default address (http://localhost:5190) is not a choice, so it gives way; an address that was chosen never does.
bool urlsAreDefault = DefaultUrls.IsDefault(Environment.GetEnvironmentVariable, ((IConfigurationRoot)builder.Configuration).Providers);

// A second double click finds the pusula that runs by the address it recorded, even when that listens on another port than the
// default. The address counts only when the program there proves itself with the key (Browser.IsPusula).
// Only a start without folders on the command line looks (and records): one started with folders shows those, not the list.
bool foldersOnCommandLine = commandLine.Roots.Length > 0;
if (InstanceAddress.ShouldLookUp(openBrowser, urlsAreDefault, foldersOnCommandLine)
    && Browser.AlreadyRunningAt(InstanceAddress.Read(directories.State), page => Browser.IsPusula(page, directories.State), Browser.Open) is { } found)
{
    Console.WriteLine(found);
    return 0;
}

// When the port of the default is not free, any free one is used instead (set on the built app below, so that the settings keep
// the default): a port that is held (a forward that left connections behind, another program) would otherwise stop pusula from
// starting at all.
string? fallbackUrls = DefaultUrls.Fallback(urlsAreDefault, builder.Configuration[WebHostDefaults.ServerUrlsKey], DefaultUrls.CanBind);
int? busyPort = fallbackUrls is null ? null : DefaultUrls.PortOf(builder.Configuration[WebHostDefaults.ServerUrlsKey]);

// A start that fails comes out of app.Run below, which says what went wrong in one line (or the runtime prints the
// exception); the host's own error line about it would put the stack trace on the console first. Its critical lines stay.
builder.Logging.AddFilter("Microsoft.Extensions.Hosting.Internal.Host", LogLevel.Critical);

builder.Services.AddOptions<PusulaOptions>().BindConfiguration(PusulaOptions.SectionName);
builder.Services.ConfigureHttpJsonOptions(options => ApiJson.Configure(options.SerializerOptions));
builder.Services.AddOpenApi(options => options.AddSourceParameter().AddNullableEnumSchemas());
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

// A request body that cannot be read (not JSON, or JSON of the wrong shape) is a 400 or 415 in every environment. By
// default only outside Development does the endpoint answer it itself; in Development it throws, which comes out as a 500.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

builder.Services.AddSingleton(directories);
builder.Services.AddSingleton<IndexBuilder>();

// The folder browser: what it lists and reads, the drives it searches, and the clock that tells how old a search is.
builder.Services.TryAddSingleton(TimeProvider.System);
builder.Services.AddSingleton(BrowseLimits.Default);
builder.Services.AddSingleton(DriveFolders.ForThisMachine());
builder.Services.AddSingleton<FolderFinder>();

// What changed: the daily summaries of the sources, kept in the state folder of pusula and dated by the same clock.
builder.Services.AddSingleton<HistoryStore>();

// The notice of a newer release: the one request pusula makes to the internet. The client has no logging of its own (the factory would write
// four lines for each request) and no timeout of its own (ReleaseLookup keeps the time).
builder.Services.AddHttpClient(ReleaseLookup.ClientName, client => client.Timeout = Timeout.InfiniteTimeSpan).RemoveAllLoggers();
builder.Services.AddSingleton(services => new UpdateNotice(
    UpdateService.ShouldCheck(services.GetRequiredService<IOptions<PusulaOptions>>().Value.CheckForUpdates, services.GetRequiredService<IHostEnvironment>().IsDevelopment()),
    AppVersion.Current,
    services.GetRequiredService<TimeProvider>()));
builder.Services.AddHostedService(services => new UpdateService(
    services.GetRequiredService<UpdateNotice>(),
    services.GetRequiredService<IHttpClientFactory>(),
    services.GetRequiredService<IHostApplicationLifetime>(),
    services.GetRequiredService<TimeProvider>(),
    services.GetRequiredService<ILogger<UpdateService>>(),
    Console.WriteLine));

builder.Services.AddSingleton<SourceRegistry>();
builder.Services.AddSingleton<ISourceRegistry>(services => services.GetRequiredService<SourceRegistry>());
builder.Services.AddSingleton<ISourceEditor>(services => services.GetRequiredService<SourceRegistry>());
builder.Services.AddHostedService(services => services.GetRequiredService<SourceRegistry>());

WebApplication app = builder.Build();

if (fallbackUrls is not null)
{
    app.Urls.Clear();
    app.Urls.Add(fallbackUrls);
}

// The list of sources is read now, before the server starts: a sources file that cannot be used is a usage error
// like a folder that does not exist (one line and exit code 1), and the settings are complete once the host is built.
string? sourcesError = app.Services.GetRequiredService<SourceRegistry>().Load();
if (sourcesError is not null)
{
    return ConsoleWindow.Fail(sourcesError);
}

// The addresses to listen on, read now: after a start that failed, the settings are disposed with the services.
string? urls = app.Configuration[WebHostDefaults.ServerUrlsKey];

// The state folder, for the same reason: the proof that a pusula answers is read from the key in it.
string stateFolder = directories.State;

// Once the server listens, an address that other devices can reach is said on the error stream: there is no login. Then
// the page is opened, so that the downloaded file started with a double click shows more than a console window.
app.Lifetime.ApplicationStarted.Register(() =>
{
    ICollection<string>? addresses = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()?.Addresses;
    if (addresses is not null && NetworkWarning.For(addresses) is { } warning)
    {
        Console.Error.WriteLine(warning);
    }

    if (busyPort is { } busy && addresses is not null && Browser.PageAddress(addresses) is { } listening)
    {
        Console.WriteLine($"pusula: port {busy} is in use; listening on {listening} instead");
    }

    if (openBrowser && addresses is not null && Browser.PageAddress(addresses) is { } page)
    {
        // A second pusula that finds the port taken opens this one only when it proves itself with the key of the state folder:
        // this pusula opens the browser, so it is the one that makes the key (when there is none yet).
        string[] shownRoots = [.. app.Services.GetRequiredService<ISourceRegistry>().Sources.Select(source => source.Definition.Path)];
        ILoggerFactory loggers = app.Services.GetRequiredService<ILoggerFactory>();
        bool hasKey = InstanceKey.EnsureExists(stateFolder, shownRoots, loggers.CreateLogger("Pusula.Startup.InstanceKey"));

        // The address it opens is recorded next to the key (the newest pusula wins) and taken away when this one stops, if it is still ours.
        if (hasKey && InstanceAddress.ShouldRecord(openBrowser, foldersOnCommandLine) && InstanceAddress.Write(stateFolder, page, shownRoots, loggers.CreateLogger("Pusula.Startup.InstanceAddress")))
        {
            app.Lifetime.ApplicationStopping.Register(() => InstanceAddress.DeleteIfOurs(stateFolder, page));
        }

        if (Browser.Open(page))
        {
            Console.WriteLine($"pusula: opened {page} in the browser (start with {CommandLine.NoBrowserOption} to leave it closed)");
        }
        else
        {
            Console.Error.WriteLine($"pusula: could not open a browser; open {page}");
        }
    }
});

// Outside Development the page is the one built into the program, never a wwwroot of the folder it was started in.
// Development (dotnet run) keeps the files on disk, so that a change to them shows on the next reload.
if (!app.Environment.IsDevelopment())
{
    app.Environment.WebRootFileProvider = BuiltInContent.WebRoot();
}

// The guard comes first: a request that is not meant for this server goes no further.
app.UseMiddleware<HostGuardMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = static context => context.Context.Response.Headers.CacheControl = "no-cache",
});
app.UseRouting();

app.MapOpenApi();
app.MapHealthChecks("/health");
app.MapInstance();
app.MapUpdate();

// Everything about one source lives below /api/sources/{source}; the group finds the source for its endpoints.
RouteGroupBuilder source = app.MapSources();
source.MapTree();
source.MapFiles();
source.MapOverview();
source.MapChanges();
source.MapEvents();

// The folder browser that adding a source is done with: /api/browse
app.MapBrowse();

try
{
    app.Run();
}
catch (FolderTooLargeException exception)
{
    // A folder that was named on the command line (or in Pusula:Root) is more than is shown: a usage error like one that
    // does not exist, one line and exit code 1. A folder of a sources file only makes its source not available.
    return ConsoleWindow.Fail($"pusula: {exception.Folder}: {exception.Message}");
}
catch (FolderNotReadableException exception)
{
    // The same for a folder named on the command line that cannot be listed; one of a sources file is only not readable.
    return ConsoleWindow.Fail($"pusula: {exception.Folder}: {exception.Message}");
}
catch (IOException exception) when (exception.InnerException is AddressInUseException)
{
    // The address is taken, often by a pusula that is already running. A second double click on the downloaded file means
    // "show me pusula": when the browser is to be opened and a pusula of the same user proves itself there, that one is opened, exit code 0.
    if (openBrowser && Browser.AlreadyRunning(urls, page => Browser.IsPusula(page, stateFolder), Browser.Open) is { } running)
    {
        Console.WriteLine(running);
        return 0;
    }

    // Otherwise one line and exit code 1 as well. The message of the server names the address.
    return ConsoleWindow.Fail(
        $"pusula: {exception.Message} Another program (perhaps another pusula) is using that port: stop it, or choose another port with --urls, for example --urls http://localhost:5191");
}

return 0;
