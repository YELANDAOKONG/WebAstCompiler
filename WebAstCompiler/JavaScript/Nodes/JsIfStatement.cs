namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript if statement
/// </summary>
public class JsIfStatement : JsStatement
{
    public override string NodeType => "IfStatement";
    
    public JsExpression? Test { get; set; }
    
    public JsStatement? Consequent { get; set; }
    
    public JsStatement? Alternate { get; set; }
}