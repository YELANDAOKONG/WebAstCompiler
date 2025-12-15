using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

public class JsVariableDeclarator : IAstNode
{
    public string NodeType => "VariableDeclarator";
    public JsIdentifier Id { get; set; } = new("");
    public JsExpression? Init { get; set; }

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}