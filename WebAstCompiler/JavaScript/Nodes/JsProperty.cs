using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

public class JsProperty : IAstNode
{
    public string NodeType => "Property";
    public JsExpression Key { get; set; } = new JsIdentifier("");
    public JsExpression Value { get; set; } = new JsLiteral(null);
    public string Kind { get; set; } = "init"; // init, get, set

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}