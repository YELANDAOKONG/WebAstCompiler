using WebAstCompiler.Core;

namespace WebAstCompiler.Css.Nodes;

/// <summary>
/// Represents a CSS media query
/// </summary>
public class CssMediaQuery : IAstNode
{
    public string NodeType => "MediaQuery";
    
    public string Query { get; }
    
    public List<CssRule> Rules { get; } = new();

    public CssMediaQuery(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Query cannot be null or empty", nameof(query));
            
        Query = query;
    }
}