using WebAst.Core;

namespace WebAst.Css.Nodes;

/// <summary>
/// Represents a CSS rule
/// </summary>
public class CssRule : IAstNode
{
    public string NodeType => "Rule";
    
    public List<CssSelector> Selectors { get; } = new();
    
    public List<CssDeclaration> Declarations { get; } = new();
}