using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// JavaScript 表达式基类
public abstract class JsExpression : IAstNode
{
    public abstract string NodeType { get; }
    public abstract void Accept(ICodeGenerator generator);
}