namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript object expression
/// </summary>
public class JsObjectExpression : JsExpression
{
    public override string NodeType => "ObjectExpression";
    
    public List<JsProperty> Properties { get; } = new();
}