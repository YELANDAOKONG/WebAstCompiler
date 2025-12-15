namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript return statement
/// </summary>
public class JsReturnStatement : JsStatement
{
    public override string NodeType => "ReturnStatement";
    
    public JsExpression? Argument { get; set; }
}