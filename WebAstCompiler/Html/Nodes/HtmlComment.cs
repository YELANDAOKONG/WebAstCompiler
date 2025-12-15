using WebAstCompiler.Core;

namespace WebAstCompiler.Html.Nodes;

// 注释节点
public class HtmlComment : IAstNode
{
    public string NodeType => "Comment";
    public string Content { get; set; } = string.Empty;

    public HtmlComment(string content)
    {
        Content = content;
    }

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}