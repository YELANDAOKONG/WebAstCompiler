using WebAstCompiler.Core;

namespace WebAstCompiler.Html.Nodes;

// HTML 属性
public class HtmlAttribute : IAstNode
{
    public string NodeType => "Attribute";
    public string Name { get; set; } = string.Empty;
    public string? Value { get; set; }

    public HtmlAttribute(string name, string? value = null)
    {
        Name = name;
        Value = value;
    }

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}