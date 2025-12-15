using WebAstCompiler.Core;

namespace WebAstCompiler.Html.Nodes;

// HTML 文档根节点
public class HtmlDocument : IAstNode
{
    public string NodeType => "Document";
    public string DocType { get; set; } = "html";
    public HtmlElement? Html { get; set; }

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}