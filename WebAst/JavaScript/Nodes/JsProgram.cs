using WebAst.Core;

namespace WebAst.JavaScript.Nodes;

/// <summary>
/// Represents the root JavaScript program
/// </summary>
public class JsProgram : IAstNode
{
    public string NodeType => "Program";
    
    public List<IAstNode> Body { get; } = new();
}