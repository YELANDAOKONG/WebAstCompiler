using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 一元表达式
public class JsUnaryExpression : JsExpression
{
    public override string NodeType => "UnaryExpression";
    public string Operator { get; set; } = string.Empty;
    public JsExpression Argument { get; set; } = new JsLiteral(null);
    public bool Prefix { get; set; } = true;

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}