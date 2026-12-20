using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace GitGear.CLI {
    class Program {
        private const string Version = "v0.1.0";

        static void GreetingsMessage() =>
            Console.WriteLine(
                $"""
                    ____ _ _    ____
                   / ___(_) |_ / ___| ___  __ _ _ __
                  | |  _| | __| |  _ / _ \/ _` | '__|
                  | |_| | | |_| |_| |  __/ (_| | |
                   \____|_|\__|\____|\___|\__,_|_|

                    Welcome to GitGear!  {Version}
                    Your Git helper.

                    Type 'gitgear --help' to get started.
                 """
            );

        private static readonly Dictionary<string, Func<Task>> Commands = new() {
            ["--help"] = ShowHelpAsync,
            ["--version"] = () => {
                Console.WriteLine(Version);
                return Task.CompletedTask;
            },
            ["status"] = () => ExecuteGitAsync("status"),
            ["--git-version"] = async () => await ExecuteGitAsync("--version")
        };

        private static Task ShowHelpAsync() {
            foreach (string command in Commands.Keys)
                Console.WriteLine(command);

            return Task.CompletedTask;
        }

        static async Task Main(string[] args) {
            if (args.Length == 0) { 
                GreetingsMessage();
                return;
            }

            if (Commands.TryGetValue(args[0], out var action))
                await action();
            else
                Console.WriteLine($"Unknown Command: '{args[0]}'");            
        }

        private static async Task ExecuteGitAsync(params string[] args) {
            var startInfo = new ProcessStartInfo {
                FileName = "git",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            foreach (string a in args)
                startInfo.ArgumentList.Add(a);

            using Process? process = Process.Start(startInfo);

            if (process is not null) {
                Task<string> outputTask = process.StandardOutput.ReadToEndAsync();
                Task<string> errorTask  = process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync();

                string output = await outputTask;
                string error = await errorTask;

                Console.WriteLine($"ExitCode: {process.ExitCode}");

                if (process.ExitCode == 0)
                    Console.WriteLine($"Sucesso: {output.Trim()}");
                else
                    Console.WriteLine($"Erro: {error.Trim()}");
            }
        }
    }
}
