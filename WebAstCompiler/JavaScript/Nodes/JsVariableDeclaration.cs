using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// 变量声明
public class JsVariableDeclaration : JsStatement
{
    public override string NodeType => "VariableDeclaration";
    public string Kind { get; set; } = "let"; // let, const, var
    public List<JsVariableDeclarator> Declarations { get; set; } = new();

    public override void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}