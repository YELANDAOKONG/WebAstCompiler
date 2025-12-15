namespace WebAstCompiler.Core;

public interface IAstNode
{
    string NodeType { get; }
    void Accept(ICodeGenerator generator);
}