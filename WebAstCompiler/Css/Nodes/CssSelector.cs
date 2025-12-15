using WebAstCompiler.Core;

namespace WebAstCompiler.Css.Nodes;

/// <summary>
/// Represents a CSS selector
/// </summary>
public class CssSelector : IAstNode
{
    public string NodeType => "Selector";
    
    public string Value { get; }

    public CssSelector(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Selector value cannot be null or empty", nameof(value));
            
        Value = value;
    }
}