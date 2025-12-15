using WebAstCompiler.Core;

namespace WebAstCompiler.Html.Nodes;

/// <summary>
/// Represents the root HTML document
/// </summary>
public class HtmlDocument : IAstNode
{
    public string NodeType => "Document";
    
    public string DocType { get; set; } = "html";
    
    public HtmlElement? Html { get; set; }
}