using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 标识符
public class JsIdentifier : JsExpression
{
    public override string NodeType => "Identifier";
    public string Name { get; set; }

    public JsIdentifier(string name)
    {
        Name = name;
    }

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}