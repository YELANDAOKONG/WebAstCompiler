using WebAstCompiler.Core;

namespace WebAstCompiler.Html.Nodes;

// HTML 元素
public class HtmlElement : IAstNode
{
    public string NodeType => "Element";
    public string TagName { get; set; } = string.Empty;
    public List<HtmlAttribute> Attributes { get; set; } = new();
    public List<IAstNode> Children { get; set; } = new();
    public bool IsSelfClosing { get; set; }

    public HtmlElement(string tagName)
    {
        TagName = tagName;
    }

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}