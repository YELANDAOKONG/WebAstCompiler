namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript function declaration
/// </summary>
public class JsFunctionDeclaration : JsStatement
{
    public override string NodeType => "FunctionDeclaration";
    
    public JsIdentifier Id { get; set; } = new JsIdentifier("");
    
    public List<JsIdentifier> Params { get; } = new();
    
    public JsBlockStatement Body { get; set; } = new JsBlockStatement();
    
    public bool IsAsync { get; set; }
}