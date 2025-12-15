using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 块语句
public class JsBlockStatement : JsStatement
{
    public override string NodeType => "BlockStatement";
    public List<JsStatement> Body { get; set; } = new();

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}