/******************************************************************************
 *
 * Steganography Online Codec — runnable examples dispatcher.
 *
 * Usage (from repo root): dotnet run --project examples/SteganographyOnlineCodec.Examples [-- simple | hide | extract | demo ]
 *
 * @copyright Copyright (c) 2020-2026 PELock LLC
 * @license Apache-2.0
 *
 *****************************************************************************/

using PELock.Examples;

await RunAsync(args);

static Task RunAsync(string[] cli)
{
    string cmd = cli.Length > 0 ? cli[0].Trim().ToLowerInvariant() : "help";
    Task task = cmd switch
    {
        "simple" => SteganographySimpleExample.RunAsync(),
        "hide" => SteganographyHideSecretMessage.RunAsync(),
        "extract" => SteganographyExtractSecretMessage.RunAsync(),
        "demo" => SteganographyIsDemo.RunAsync(),
        _ => PrintHelpAsync(),
    };
    return task;
}

static Task PrintHelpAsync()
{
    Console.WriteLine("""
                      Usage: dotnet run -- simple | hide | extract | demo

                        simple    minimal encode example (SteganographySimpleExample.cs)
                        hide      encode with detailed error mapping (SteganographyHideSecretMessage.cs)
                        extract   decode PNG to message (SteganographyExtractSecretMessage.cs)
                        demo      login / limits (SteganographyIsDemo.cs)

                      Omit the argument or pass an unknown keyword to show this message.
                      """);
    return Task.CompletedTask;
}
