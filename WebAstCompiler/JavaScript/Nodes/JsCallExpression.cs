using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 调用表达式
public class JsCallExpression : JsExpression
{
    public override string NodeType => "CallExpression";
    public JsExpression Callee { get; set; } = new JsIdentifier("");
    public List<JsExpression> Arguments { get; set; } = new();

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}