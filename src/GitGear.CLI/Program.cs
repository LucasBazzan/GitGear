using GitGear.Core;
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

            ["status"] = () => RunGitCommandAsync("status"),
            ["--git-version"] = () => RunGitCommandAsync("--version")
        };

        private static Task ShowHelpAsync() {
            foreach (string command in Commands.Keys)
                Console.WriteLine(command);

            return Task.CompletedTask;
        }

        private static async Task RunGitCommandAsync(params string[] arguments) {
            GitResult result = await GitExecutor.ExecuteAsync(arguments);
            Console.WriteLine(result.Success ? result.Output : result.Error);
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
    }
}
