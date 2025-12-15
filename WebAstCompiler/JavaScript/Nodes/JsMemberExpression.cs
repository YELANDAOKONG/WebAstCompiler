namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript member expression (e.g., obj.prop or obj[prop])
/// </summary>
public class JsMemberExpression : JsExpression
{
    public override string NodeType => "MemberExpression";
    
    public JsExpression Object { get; set; } = new JsIdentifier("");
    
    public JsExpression Property { get; set; } = new JsIdentifier("");
    
    /// <summary>
    /// True for obj[prop], false for obj.prop
    /// </summary>
    public bool Computed { get; set; }
}