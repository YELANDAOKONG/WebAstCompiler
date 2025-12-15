using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 赋值表达式
public class JsAssignmentExpression : JsExpression
{
    public override string NodeType => "AssignmentExpression";
    public string Operator { get; set; } = "=";
    public JsExpression Left { get; set; } = new JsIdentifier("");
    public JsExpression Right { get; set; } = new JsLiteral(null);

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}