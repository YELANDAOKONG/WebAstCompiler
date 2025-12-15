using WebAstCompiler.Core;

namespace WebAstCompiler.Html.Nodes;

// 文本节点
public class HtmlText : IAstNode
{
    public string NodeType => "Text";
    public string Content { get; set; } = string.Empty;

    public HtmlText(string content)
    {
        Content = content;
    }

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}