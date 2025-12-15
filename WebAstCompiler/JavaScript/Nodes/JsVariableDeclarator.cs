using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

/// <summary>
/// Represents a variable declarator
/// </summary>
public class JsVariableDeclarator : IAstNode
{
    public string NodeType => "VariableDeclarator";
    
    public JsIdentifier Id { get; set; }
    
    public JsExpression? Init { get; set; }

    public JsVariableDeclarator(JsIdentifier id, JsExpression? init = null)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Init = init;
    }

    // Parameterless constructor for backward compatibility
    public JsVariableDeclarator() : this(new JsIdentifier("temp"))
    {
    }
}