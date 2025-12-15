using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 对象表达式
public class JsObjectExpression : JsExpression
{
    public override string NodeType => "ObjectExpression";
    public List<JsProperty> Properties { get; set; } = new();

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}