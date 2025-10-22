using YamlDotNet.Serialization;

namespace Newsov.Core.Conflicts;

public record ConflictResolution
{
    [YamlMember(Alias = "prompt_user")]
    public bool PromptUser { get; init; }

    [YamlMember(Alias = "suggested_tag")]
    public string SuggestedTag { get; init; } = string.Empty;
}
