using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript arrow function expression
/// </summary>
public class JsArrowFunctionExpression : JsExpression
{
    public override string NodeType => "ArrowFunctionExpression";
    
    public List<JsIdentifier> Params { get; } = new();
    
    /// <summary>
    /// Function body - can be an expression or block statement
    /// </summary>
    public IAstNode Body { get; set; } = new JsBlockStatement();
    
    public bool IsAsync { get; set; }
}