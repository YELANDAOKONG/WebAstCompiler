using WebAstCompiler.JavaScript.Nodes;

namespace WebAstCompiler.JavaScript;

public class JsBuilder
{
    public static JsProgram Program(Action<JsProgramBuilder> build)
    {
        var program = new JsProgram();
        var builder = new JsProgramBuilder(program);
        build(builder);
        return program;
    }
}

public class JsProgramBuilder
{
    private readonly JsProgram _program;

    public JsProgramBuilder(JsProgram program)
    {
        _program = program;
    }

    public JsProgramBuilder Variable(string kind, string name, JsExpression? init = null)
    {
        var varDecl = new JsVariableDeclaration { Kind = kind };
        varDecl.Declarations.Add(new JsVariableDeclarator 
        { 
            Id = new JsIdentifier(name), 
            Init = init 
        });
        _program.Body.Add(varDecl);
        return this;
    }

    public JsProgramBuilder Function(string name, Action<JsFunctionBuilder> build)
    {
        var func = new JsFunctionDeclaration { Id = new JsIdentifier(name) };
        var builder = new JsFunctionBuilder(func);
        build(builder);
        _program.Body.Add(func);
        return this;
    }

    public JsProgramBuilder Statement(JsStatement statement)
    {
        _program.Body.Add(statement);
        return this;
    }
}

public class JsFunctionBuilder
{
    private readonly JsFunctionDeclaration _function;

    public JsFunctionBuilder(JsFunctionDeclaration function)
    {
        _function = function;
    }

    public JsFunctionBuilder Param(string name)
    {
        _function.Params.Add(new JsIdentifier(name));
        return this;
    }

    public JsFunctionBuilder Body(Action<JsBlockBuilder> build)
    {
        var builder = new JsBlockBuilder(_function.Body);
        build(builder);
        return this;
    }

    public JsFunctionBuilder Async()
    {
        _function.IsAsync = true;
        return this;
    }
}

public class JsBlockBuilder
{
    private readonly JsBlockStatement _block;

    public JsBlockBuilder(JsBlockStatement block)
    {
        _block = block;
    }

    public JsBlockBuilder Variable(string kind, string name, JsExpression? init = null)
    {
        var varDecl = new JsVariableDeclaration { Kind = kind };
        varDecl.Declarations.Add(new JsVariableDeclarator 
        { 
            Id = new JsIdentifier(name), 
            Init = init 
        });
        _block.Body.Add(varDecl);
        return this;
    }

    public JsBlockBuilder If(JsExpression test, Action<JsBlockBuilder> consequent, Action<JsBlockBuilder>? alternate = null)
    {
        var ifStmt = new JsIfStatement
        {
            Test = test,
            Consequent = new JsBlockStatement()
        };

        var consequentBuilder = new JsBlockBuilder((JsBlockStatement)ifStmt.Consequent);
        consequent(consequentBuilder);

        if (alternate != null)
        {
            ifStmt.Alternate = new JsBlockStatement();
            var alternateBuilder = new JsBlockBuilder((JsBlockStatement)ifStmt.Alternate);
            alternate(alternateBuilder);
        }

        _block.Body.Add(ifStmt);
        return this;
    }

    public JsBlockBuilder Return(JsExpression? argument = null)
    {
        _block.Body.Add(new JsReturnStatement { Argument = argument });
        return this;
    }

    public JsBlockBuilder Expression(JsExpression expression)
    {
        _block.Body.Add(new JsExpressionStatement { Expression = expression });
        return this;
    }
}
