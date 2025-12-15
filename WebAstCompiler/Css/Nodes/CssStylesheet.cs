using WebAstCompiler.Core;

namespace WebAstCompiler.Css.Nodes;

// CSS 样式表
public class CssStylesheet : IAstNode
{
    public string NodeType => "Stylesheet";
    public List<CssRule> Rules { get; set; } = new();

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}