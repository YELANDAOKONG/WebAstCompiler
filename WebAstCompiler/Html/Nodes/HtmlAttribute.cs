using WebAstCompiler.Core;

namespace WebAstCompiler.Html.Nodes;

/// <summary>
/// Represents an HTML attribute
/// </summary>
public class HtmlAttribute : IAstNode
{
    public string NodeType => "Attribute";
    
    public string Name { get; }
    
    public string? Value { get; }

    public HtmlAttribute(string name, string? value = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Attribute name cannot be null or empty", nameof(name));
            
        Name = name;
        Value = value;
    }
}