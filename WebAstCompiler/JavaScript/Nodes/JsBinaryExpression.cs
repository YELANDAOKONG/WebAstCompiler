namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript binary expression (e.g., a + b, x > y)
/// </summary>
public class JsBinaryExpression : JsExpression
{
    public override string NodeType => "BinaryExpression";
    
    public string Operator { get; set; } = string.Empty;
    
    public JsExpression Left { get; set; } = new JsLiteral(null);
    
    public JsExpression Right { get; set; } = new JsLiteral(null);
}