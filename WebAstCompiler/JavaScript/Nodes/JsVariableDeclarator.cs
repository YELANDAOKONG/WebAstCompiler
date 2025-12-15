using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a single variable declarator within a variable declaration
/// </summary>
public class JsVariableDeclarator : IAstNode
{
    public string NodeType => "VariableDeclarator";
    
    public JsIdentifier? Id { get; set; }
    
    public JsExpression? Init { get; set; }
}