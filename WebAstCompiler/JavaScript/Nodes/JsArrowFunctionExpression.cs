using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 箭头函数表达式
public class JsArrowFunctionExpression : JsExpression
{
    public override string NodeType => "ArrowFunctionExpression";
    public List<JsIdentifier> Params { get; set; } = new();
    public IAstNode Body { get; set; } = new JsBlockStatement(); // Can be Expression or BlockStatement
    public bool IsAsync { get; set; }

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}