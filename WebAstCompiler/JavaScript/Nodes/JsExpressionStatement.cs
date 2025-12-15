namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript expression statement
/// </summary>
public class JsExpressionStatement : JsStatement
{
    public override string NodeType => "ExpressionStatement";
    
    public JsExpression Expression { get; set; } = new JsLiteral(null);
}