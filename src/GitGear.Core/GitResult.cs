namespace GitGear.Core;

public class GitResult {
    public int ExitCode { get; init; }
    public string Output { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;

    public bool Success => ExitCode == 0;
}
