namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript variable declaration
/// </summary>
public class JsVariableDeclaration : JsStatement
{
    public override string NodeType => "VariableDeclaration";
    
    public string Kind { get; set; } = "let";
    
    public List<JsVariableDeclarator> Declarations { get; } = new();
}