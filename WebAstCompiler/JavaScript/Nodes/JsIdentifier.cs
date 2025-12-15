namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript identifier
/// </summary>
public class JsIdentifier : JsExpression
{
    public override string NodeType => "Identifier";
    
    public string Name { get; }

    public JsIdentifier(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Identifier name cannot be null or empty", nameof(name));
            
        Name = name;
    }
}