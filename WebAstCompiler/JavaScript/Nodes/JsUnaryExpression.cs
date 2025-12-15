namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript unary expression (e.g., !x, -y, ++i)
/// </summary>
public class JsUnaryExpression : JsExpression
{
    public override string NodeType => "UnaryExpression";
    
    public string Operator { get; set; } = string.Empty;
    
    public JsExpression Argument { get; set; } = new JsLiteral(null);
    
    /// <summary>
    /// True for prefix operators (++x), false for postfix (x++)
    /// </summary>
    public bool Prefix { get; set; } = true;
}