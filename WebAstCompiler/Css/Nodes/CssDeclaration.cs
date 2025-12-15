using WebAstCompiler.Core;

namespace WebAstCompiler.Css.Nodes;

// CSS 声明
public class CssDeclaration : IAstNode
{
    public string NodeType => "Declaration";
    public string Property { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public bool Important { get; set; }

    public CssDeclaration(string property, string value, bool important = false)
    {
        Property = property;
        Value = value;
        Important = important;
    }

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}