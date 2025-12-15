using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a property in a JavaScript object expression
/// </summary>
public class JsProperty : IAstNode
{
    public string NodeType => "Property";
    
    public JsExpression? Key { get; set; }
    
    public JsExpression? Value { get; set; }
    
    /// <summary>
    /// Property kind: "init", "get", or "set"
    /// </summary>
    public string Kind { get; set; } = "init";
}