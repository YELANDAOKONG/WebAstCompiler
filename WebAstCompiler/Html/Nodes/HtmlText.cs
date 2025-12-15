using WebAstCompiler.Core;

namespace WebAstCompiler.Html.Nodes;

/// <summary>
/// Represents a text node
/// </summary>
public class HtmlText : IAstNode
{
    public string NodeType => "Text";
    
    public string Content { get; }

    public HtmlText(string content)
    {
        Content = content ?? throw new ArgumentNullException(nameof(content));
    }
}