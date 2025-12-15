using WebAstCompiler.Core;

namespace WebAstCompiler.Css.Nodes;

/// <summary>
/// Represents a CSS stylesheet
/// </summary>
public class CssStylesheet : IAstNode
{
    public string NodeType => "Stylesheet";
    
    public List<CssRule> Rules { get; } = new();
    
    public List<CssMediaQuery> MediaQueries { get; } = new();
}