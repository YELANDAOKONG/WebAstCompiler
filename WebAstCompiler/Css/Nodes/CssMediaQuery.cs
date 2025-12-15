using WebAstCompiler.Core;

namespace WebAstCompiler.Css.Nodes;

// CSS 媒体查询
public class CssMediaQuery : IAstNode
{
    public string NodeType => "MediaQuery";
    public string Query { get; set; } = string.Empty;
    public List<CssRule> Rules { get; set; } = new();

    public CssMediaQuery(string query)
    {
        Query = query;
    }

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}