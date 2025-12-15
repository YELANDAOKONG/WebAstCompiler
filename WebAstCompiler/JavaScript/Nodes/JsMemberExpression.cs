using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 成员表达式
public class JsMemberExpression : JsExpression
{
    public override string NodeType => "MemberExpression";
    public JsExpression Object { get; set; } = new JsIdentifier("");
    public JsExpression Property { get; set; } = new JsIdentifier("");
    public bool Computed { get; set; } // true for obj[prop], false for obj.prop

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}