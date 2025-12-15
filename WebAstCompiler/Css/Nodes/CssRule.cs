using WebAstCompiler.Core;

namespace WebAstCompiler.Css.Nodes;

/// <summary>
/// Represents a CSS rule
/// </summary>
public class CssRule : IAstNode
{
    public string NodeType => "Rule";
    
    public List<CssSelector> Selectors { get; } = new();
    
    public List<CssDeclaration> Declarations { get; } = new();
}