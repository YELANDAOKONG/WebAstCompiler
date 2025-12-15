using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 数组表达式
public class JsArrayExpression : JsExpression
{
    public override string NodeType => "ArrayExpression";
    public List<JsExpression?> Elements { get; set; } = new();

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}