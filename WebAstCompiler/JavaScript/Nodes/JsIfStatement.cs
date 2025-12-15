using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// If 语句
public class JsIfStatement : JsStatement
{
    public override string NodeType => "IfStatement";
    public JsExpression Test { get; set; } = new JsLiteral(true);
    public JsStatement Consequent { get; set; } = new JsBlockStatement();
    public JsStatement? Alternate { get; set; }

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}