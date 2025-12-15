using WebAstCompiler.Core;

namespace WebAstCompiler.JavaScript.Nodes;

// JavaScript 程序根节点
public class JsProgram : IAstNode
{
    public string NodeType => "Program";
    public List<IAstNode> Body { get; set; } = new();

    public void Accept(ICodeGenerator generator)
    {
        generator.Generate(this);
    }
}