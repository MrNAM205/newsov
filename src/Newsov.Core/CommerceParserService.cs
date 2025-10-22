namespace Newsov.Core;

public class CommerceParserService
{
    private readonly ParserService _parserService;
    private readonly TemplateService _templateService;

    public CommerceParserService(ParserService parserService, TemplateService templateService)
    {
        _parserService = parserService;
        _templateService = templateService;
    }

    public CommerceParsingResult Parse(string content)
    {
        var parsedResult = _parserService.Parse(content);
        var suggestedTemplates = new List<Template>();

        if (parsedResult.JurisdictionalTags.Contains("Lawful (Commerce)"))
        {
            var template = _templateService.GetTemplate("notice_of_conditional_acceptance");
            if (template != null)
            {
                suggestedTemplates.Add(template);
            }
        }

        if (parsedResult.JurisdictionalTags.Contains("Lawful (Contract)"))
        {
            var template = _templateService.GetTemplate("revocation_of_election");
            if (template != null)
            {
                suggestedTemplates.Add(template);
            }
        }

        return new CommerceParsingResult
        {
            ParsedResult = parsedResult,
            SuggestedTemplates = suggestedTemplates
        };
    }
}
