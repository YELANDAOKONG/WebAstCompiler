using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a JavaScript for statement
/// </summary>
public class JsForStatement : JsStatement
{
    public override string NodeType => "ForStatement";
    
    public IAstNode? Init { get; set; }
    
    public JsExpression? Test { get; set; }
    
    public JsExpression? Update { get; set; }
    
    public JsStatement Body { get; set; } = new JsBlockStatement();
}