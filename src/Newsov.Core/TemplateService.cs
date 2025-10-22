using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Newsov.Core;

public class TemplateService
{
    private readonly List<Template> _templates = new();

    public TemplateService()
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build();

        var templatesPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "src", "Newsov.Core", "Templates");
        if (!Directory.Exists(templatesPath))
        {
            templatesPath = Path.Combine(Directory.GetCurrentDirectory(), "src", "Newsov.Core", "Templates");
        }

        if (Directory.Exists(templatesPath))
        {
            foreach (var filePath in Directory.GetFiles(templatesPath, "*.yaml"))
            {
                var yaml = File.ReadAllText(filePath);
                var template = deserializer.Deserialize<Template>(yaml);
                _templates.Add(template);
            }
        }
    }

    public Template? GetTemplate(string name)
    {
        return _templates.FirstOrDefault(t => t.GetName().Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<Template> GetTemplates()
    {
        return _templates;
    }
}
