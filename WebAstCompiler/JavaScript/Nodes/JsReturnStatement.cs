using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// Return 语句
public class JsReturnStatement : JsStatement
{
    public override string NodeType => "ReturnStatement";
    public JsExpression? Argument { get; set; }

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}