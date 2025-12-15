namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript function call expression
/// </summary>
public class JsCallExpression : JsExpression
{
    public override string NodeType => "CallExpression";
    
    public JsExpression? Callee { get; set; }
    
    public List<JsExpression> Arguments { get; } = new();
}