namespace WebAstCompiler.Core;

/// <summary>
/// Base interface for all AST nodes
/// </summary>
public interface IAstNode
{
    /// <summary>
    /// Gets the type of the node
    /// </summary>
    string NodeType { get; }
}