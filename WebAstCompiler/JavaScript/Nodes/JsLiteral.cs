namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript literal value
/// </summary>
public class JsLiteral : JsExpression
{
    public override string NodeType => "Literal";
    
    public object? Value { get; }
    
    public string? Raw { get; set; }

    public JsLiteral(object? value)
    {
        Value = value;
    }
}