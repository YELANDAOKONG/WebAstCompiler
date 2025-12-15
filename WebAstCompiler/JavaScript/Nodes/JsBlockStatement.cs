namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript block statement
/// </summary>
public class JsBlockStatement : JsStatement
{
    public override string NodeType => "BlockStatement";
    
    public List<JsStatement> Body { get; } = new();
}