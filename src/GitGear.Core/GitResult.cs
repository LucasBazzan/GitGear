namespace GitGear.Core;

public class GitResult {
    public int ExitCode { get; init; }
    public string Output { get; init; } = string.Empty;
    public string Error { get; init; } = string.Empty;

    public bool Success => ExitCode == 0;
}
