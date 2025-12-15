using WebAstCompiler.Core;

namespace WebAstCompiler.Html.Nodes;

/// <summary>
/// Represents an HTML element
/// </summary>
public class HtmlElement : IAstNode
{
    public string NodeType => "Element";
    
    public string TagName { get; }
    
    public List<HtmlAttribute> Attributes { get; } = new();
    
    public List<IAstNode> Children { get; } = new();
    
    public bool IsSelfClosing { get; set; }

    public HtmlElement(string tagName)
    {
        if (string.IsNullOrWhiteSpace(tagName))
            throw new ArgumentException("Tag name cannot be null or empty", nameof(tagName));
            
        TagName = tagName;
    }
}