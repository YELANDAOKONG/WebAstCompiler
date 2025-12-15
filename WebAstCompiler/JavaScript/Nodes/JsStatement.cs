using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// JavaScript 语句基类
public abstract class JsStatement : IAstNode
{
    public abstract string NodeType { get; }
    public abstract void Accept(ICodeGenerator generator);
}