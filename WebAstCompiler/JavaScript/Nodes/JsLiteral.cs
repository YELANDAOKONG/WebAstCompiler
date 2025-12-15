using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 字面量
public class JsLiteral : JsExpression
{
    public override string NodeType => "Literal";
    public object? Value { get; set; }
    public string? Raw { get; set; }

    public JsLiteral(object? value)
    {
        Value = value;
    }

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}