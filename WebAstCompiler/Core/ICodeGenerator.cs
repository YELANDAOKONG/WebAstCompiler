namespace WebAstCompiler.Core;

public interface ICodeGenerator
{
    string Generate(IAstNode node);
}