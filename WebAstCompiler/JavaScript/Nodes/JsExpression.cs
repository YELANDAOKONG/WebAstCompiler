using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Base class for JavaScript expressions
/// </summary>
public abstract class JsExpression : IAstNode
{
    public abstract string NodeType { get; }
}