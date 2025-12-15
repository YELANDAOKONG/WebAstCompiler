using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 表达式语句
public class JsExpressionStatement : JsStatement
{
    public override string NodeType => "ExpressionStatement";
    public JsExpression Expression { get; set; } = new JsLiteral(null);

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}