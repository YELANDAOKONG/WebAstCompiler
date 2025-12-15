using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 函数声明
public class JsFunctionDeclaration : JsStatement
{
    public override string NodeType => "FunctionDeclaration";
    public JsIdentifier Id { get; set; } = new("");
    public List<JsIdentifier> Params { get; set; } = new();
    public JsBlockStatement Body { get; set; } = new();
    public bool IsAsync { get; set; }

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}