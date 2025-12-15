using WebAstCompiler.Core;

namespace WebAstCompiler.Html.Nodes;

/// <summary>
/// Represents an HTML comment
/// </summary>
public class HtmlComment : IAstNode
{
    public string NodeType => "Comment";
    
    public string Content { get; }

    public HtmlComment(string content)
    {
        Content = content ?? throw new ArgumentNullException(nameof(content));
    }
}