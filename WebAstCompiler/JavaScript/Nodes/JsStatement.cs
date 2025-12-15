using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Base class for JavaScript statements
/// </summary>
public abstract class JsStatement : IAstNode
{
    public abstract string NodeType { get; }
}