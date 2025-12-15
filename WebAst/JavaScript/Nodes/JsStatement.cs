using WebAst.Core;

namespace WebAst.JavaScript.Nodes;

/// <summary>
/// Base class for JavaScript statements
/// </summary>
public abstract class JsStatement : IAstNode
{
    public abstract string NodeType { get; }
}