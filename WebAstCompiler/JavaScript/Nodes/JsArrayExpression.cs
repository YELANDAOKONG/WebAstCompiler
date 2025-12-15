namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript array expression
/// </summary>
public class JsArrayExpression : JsExpression
{
    public override string NodeType => "ArrayExpression";
    
    public List<JsExpression?> Elements { get; } = new();
}