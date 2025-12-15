using WebAst.Core;

namespace WebAst.JavaScript.Nodes;

/// <summary>
/// Base class for JavaScript expressions
/// </summary>
public abstract class JsExpression : IAstNode
{
    public abstract string NodeType { get; }
}