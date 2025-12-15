using WebAstCompiler.Core;

namespace WebAstCompiler.Css.Nodes;

// CSS 规则
public class CssRule : IAstNode
{
    public string NodeType => "Rule";
    public List<CssSelector> Selectors { get; set; } = new();
    public List<CssDeclaration> Declarations { get; set; } = new();

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}