using WebAstCompiler.Core;

namespace WebAstCompiler.Css.Nodes;

// CSS 选择器
public class CssSelector : IAstNode
{
    public string NodeType => "Selector";
    public string Value { get; set; } = string.Empty;

    public CssSelector(string value)
    {
        Value = value;
    }

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}