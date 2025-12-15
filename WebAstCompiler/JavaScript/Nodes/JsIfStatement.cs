namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript if statement
/// </summary>
public class JsIfStatement : JsStatement
{
    public override string NodeType => "IfStatement";
    
    public JsExpression Test { get; set; } = new JsLiteral(true);
    
    public JsStatement Consequent { get; set; } = new JsBlockStatement();
    
    public JsStatement? Alternate { get; set; }
}