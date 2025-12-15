namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript assignment expression
/// </summary>
public class JsAssignmentExpression : JsExpression
{
    public override string NodeType => "AssignmentExpression";
    
    public string Operator { get; set; } = "=";
    
    public JsExpression Left { get; set; } = new JsIdentifier("");
    
    public JsExpression Right { get; set; } = new JsLiteral(null);
}