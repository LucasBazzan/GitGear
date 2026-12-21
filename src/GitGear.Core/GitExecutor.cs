using System;
using System.Diagnostics;

namespace GitGear.Core {
    public static class GitExecutor {
        public static async Task<GitResult> ExecuteAsync(params string[] arguments) {
            var startInfo = new ProcessStartInfo {
                FileName = "git",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            foreach (string argument in arguments)
                startInfo.ArgumentList.Add(argument);

            using Process process = Process.Start(startInfo)
                 ?? throw new InvalidOperationException("Failed to start the Git process.");


            Task<string> outputTask = process.StandardOutput.ReadToEndAsync();
            Task<string> errorTask = process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            string output = await outputTask;
            string error = await errorTask;

            return new GitResult {
                ExitCode = process.ExitCode, 
                Output = output, 
                Error = error
            };
        }
        
        public static async Task RunGitCommandAsync(params string[] arguments) {
            GitResult result = await GitExecutor.ExecuteAsync(arguments);
            Console.WriteLine(result.Success ? result.Output : result.Error);
        }
    }
}
