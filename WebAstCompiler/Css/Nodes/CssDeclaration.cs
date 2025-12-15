using WebAstCompiler.Core;

namespace WebAstCompiler.Css.Nodes;

/// <summary>
/// Represents a CSS declaration (property: value)
/// </summary>
public class CssDeclaration : IAstNode
{
    public string NodeType => "Declaration";
    
    public string Property { get; }
    
    public string Value { get; }
    
    public bool Important { get; set; }

    public CssDeclaration(string property, string value, bool important = false)
    {
        if (string.IsNullOrWhiteSpace(property))
            throw new ArgumentException("Property cannot be null or empty", nameof(property));
            
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Value cannot be null or empty", nameof(value));
            
        Property = property;
        Value = value;
        Important = important;
    }
}