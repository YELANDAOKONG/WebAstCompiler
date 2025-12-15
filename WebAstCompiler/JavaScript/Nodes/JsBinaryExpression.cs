using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 二元表达式
public class JsBinaryExpression : JsExpression
{
    public override string NodeType => "BinaryExpression";
    public string Operator { get; set; } = string.Empty;
    public JsExpression Left { get; set; } = new JsLiteral(null);
    public JsExpression Right { get; set; } = new JsLiteral(null);

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}