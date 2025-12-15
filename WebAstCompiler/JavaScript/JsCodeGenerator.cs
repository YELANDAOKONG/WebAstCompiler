using System.Text;
using WebAstCompiler.Core;
using WebAstCompiler.JavaScript.Nodes;

namespace WebAstCompiler.JavaScript;

/// <summary>
/// Generates JavaScript code from AST
/// </summary>
public class JsCodeGenerator : ICodeGenerator
{
    private readonly StringBuilder _output = new();
    private int _indentLevel;
    private const string IndentString = "  ";
    private readonly bool _minify;

    public JsCodeGenerator(bool minify = false)
    {
        _minify = minify;
    }

    public string Generate(IAstNode node)
    {
        _output.Clear();
        _indentLevel = 0;
        GenerateNode(node);
        return _output.ToString();
    }

    private void GenerateNode(IAstNode node)
    {
        switch (node)
        {
            case JsProgram program:
                GenerateProgram(program);
                break;
            case JsVariableDeclaration varDecl:
                GenerateVariableDeclaration(varDecl);
                break;
            case JsFunctionDeclaration funcDecl:
                GenerateFunctionDeclaration(funcDecl);
                break;
            case JsBlockStatement block:
                GenerateBlockStatement(block);
                break;
            case JsIfStatement ifStmt:
                GenerateIfStatement(ifStmt);
                break;
            case JsForStatement forStmt:
                GenerateForStatement(forStmt);
                break;
            case JsReturnStatement returnStmt:
                GenerateReturnStatement(returnStmt);
                break;
            case JsExpressionStatement exprStmt:
                GenerateExpressionStatement(exprStmt);
                break;
            case JsIdentifier identifier:
                _output.Append(identifier.Name);
                break;
            case JsLiteral literal:
                GenerateLiteral(literal);
                break;
            case JsBinaryExpression binary:
                GenerateBinaryExpression(binary);
                break;
            case JsUnaryExpression unary:
                GenerateUnaryExpression(unary);
                break;
            case JsAssignmentExpression assignment:
                GenerateAssignmentExpression(assignment);
                break;
            case JsCallExpression call:
                GenerateCallExpression(call);
                break;
            case JsMemberExpression member:
                GenerateMemberExpression(member);
                break;
            case JsObjectExpression obj:
                GenerateObjectExpression(obj);
                break;
            case JsArrayExpression array:
                GenerateArrayExpression(array);
                break;
            case JsArrowFunctionExpression arrow:
                GenerateArrowFunctionExpression(arrow);
                break;
            default:
                throw new ArgumentException($"Unsupported node type: {node.NodeType}", nameof(node));
        }
    }

    private void GenerateProgram(JsProgram program)
    {
        for (int i = 0; i < program.Body.Count; i++)
        {
            GenerateNode(program.Body[i]);
            
            if (i < program.Body.Count - 1 && !_minify)
            {
                _output.AppendLine();
            }
        }
    }

    private void GenerateVariableDeclaration(JsVariableDeclaration varDecl)
    {
        WriteIndent();
        _output.Append(varDecl.Kind);
        _output.Append(' ');

        for (int i = 0; i < varDecl.Declarations.Count; i++)
        {
            var declarator = varDecl.Declarations[i];
            
            if (declarator.Id == null)
                throw new InvalidOperationException("Variable declarator must have an identifier");
            
            GenerateNode(declarator.Id);
            
            if (declarator.Init != null)
            {
                _output.Append(_minify ? "=" : " = ");
                GenerateNode(declarator.Init);
            }
            
            if (i < varDecl.Declarations.Count - 1)
            {
                _output.Append(_minify ? "," : ", ");
            }
        }
        
        _output.Append(';');
        if (!_minify) _output.AppendLine();
    }

    private void GenerateFunctionDeclaration(JsFunctionDeclaration funcDecl)
    {
        if (funcDecl.Id == null)
            throw new InvalidOperationException("Function declaration must have an identifier");
        
        WriteIndent();
        
        if (funcDecl.IsAsync)
        {
            _output.Append("async ");
        }
        
        _output.Append("function ");
        GenerateNode(funcDecl.Id);
        _output.Append('(');

        for (int i = 0; i < funcDecl.Params.Count; i++)
        {
            GenerateNode(funcDecl.Params[i]);
            
            if (i < funcDecl.Params.Count - 1)
            {
                _output.Append(_minify ? "," : ", ");
            }
        }

        _output.Append(_minify ? "){" : ") ");
        GenerateBlockStatement(funcDecl.Body);
    }

    private void GenerateBlockStatement(JsBlockStatement block)
    {
        _output.Append('{');
        if (!_minify) _output.AppendLine();

        _indentLevel++;
        foreach (var stmt in block.Body)
        {
            GenerateNode(stmt);
        }
        _indentLevel--;

        WriteIndent();
        _output.Append('}');
        if (!_minify) _output.AppendLine();
    }

    private void GenerateIfStatement(JsIfStatement ifStmt)
    {
        if (ifStmt.Test == null)
            throw new InvalidOperationException("If statement must have a test expression");
        
        if (ifStmt.Consequent == null)
            throw new InvalidOperationException("If statement must have a consequent");
        
        WriteIndent();
        _output.Append("if");
        _output.Append(_minify ? "(" : " (");
        GenerateNode(ifStmt.Test);
        _output.Append(_minify ? ")" : ") ");

        GenerateStatementBody(ifStmt.Consequent);

        if (ifStmt.Alternate != null)
        {
            if (!_minify)
            {
                WriteIndent();
            }
            _output.Append(_minify ? "else" : "else ");
            
            if (ifStmt.Alternate is JsIfStatement)
            {
                GenerateNode(ifStmt.Alternate);
            }
            else
            {
                GenerateStatementBody(ifStmt.Alternate);
            }
        }
    }

    private void GenerateStatementBody(JsStatement statement)
    {
        if (statement is JsBlockStatement block)
        {
            GenerateBlockStatement(block);
        }
        else
        {
            if (!_minify) _output.AppendLine();
            _indentLevel++;
            GenerateNode(statement);
            _indentLevel--;
        }
    }

    private void GenerateForStatement(JsForStatement forStmt)
    {
        if (forStmt.Body == null)
            throw new InvalidOperationException("For statement must have a body");
        
        WriteIndent();
        _output.Append("for");
        _output.Append(_minify ? "(" : " (");

        if (forStmt.Init != null)
        {
            if (forStmt.Init is JsVariableDeclaration varDecl)
            {
                _output.Append(varDecl.Kind);
                _output.Append(' ');
                
                for (int i = 0; i < varDecl.Declarations.Count; i++)
                {
                    var declarator = varDecl.Declarations[i];
                    
                    if (declarator.Id == null)
                        throw new InvalidOperationException("Variable declarator must have an identifier");
                    
                    GenerateNode(declarator.Id);
                    
                    if (declarator.Init != null)
                    {
                        _output.Append(_minify ? "=" : " = ");
                        GenerateNode(declarator.Init);
                    }
                    
                    if (i < varDecl.Declarations.Count - 1)
                    {
                        _output.Append(_minify ? "," : ", ");
                    }
                }
            }
            else
            {
                GenerateNode(forStmt.Init);
            }
        }
        
        _output.Append(';');
        if (!_minify) _output.Append(' ');

        if (forStmt.Test != null)
        {
            GenerateNode(forStmt.Test);
        }
        
        _output.Append(';');
        if (!_minify) _output.Append(' ');

        if (forStmt.Update != null)
        {
            GenerateNode(forStmt.Update);
        }

        _output.Append(_minify ? ")" : ") ");
        GenerateStatementBody(forStmt.Body);
    }

    private void GenerateReturnStatement(JsReturnStatement returnStmt)
    {
        WriteIndent();
        _output.Append("return");
        
        if (returnStmt.Argument != null)
        {
            _output.Append(' ');
            GenerateNode(returnStmt.Argument);
        }
        
        _output.Append(';');
        if (!_minify) _output.AppendLine();
    }

    private void GenerateExpressionStatement(JsExpressionStatement exprStmt)
    {
        if (exprStmt.Expression == null)
            throw new InvalidOperationException("Expression statement must have an expression");
        
        WriteIndent();
        GenerateNode(exprStmt.Expression);
        _output.Append(';');
        if (!_minify) _output.AppendLine();
    }

    private void GenerateLiteral(JsLiteral literal)
    {
        if (literal.Raw != null)
        {
            _output.Append(literal.Raw);
            return;
        }

        switch (literal.Value)
        {
            case null:
                _output.Append("null");
                break;
            case string str:
                _output.Append('"');
                _output.Append(EscapeString(str));
                _output.Append('"');
                break;
            case bool b:
                _output.Append(b ? "true" : "false");
                break;
            case int or long or float or double or decimal:
                _output.Append(literal.Value.ToString());
                break;
            default:
                _output.Append(literal.Value.ToString());
                break;
        }
    }

    private void GenerateBinaryExpression(JsBinaryExpression binary)
    {
        if (binary.Left == null || binary.Right == null)
            throw new InvalidOperationException("Binary expression must have left and right operands");
        
        bool needsParensLeft = NeedsParentheses(binary.Left);
        bool needsParensRight = NeedsParentheses(binary.Right);

        if (needsParensLeft) _output.Append('(');
        GenerateNode(binary.Left);
        if (needsParensLeft) _output.Append(')');

        _output.Append(_minify ? binary.Operator : $" {binary.Operator} ");

        if (needsParensRight) _output.Append('(');
        GenerateNode(binary.Right);
        if (needsParensRight) _output.Append(')');
    }

    private static bool NeedsParentheses(JsExpression expr)
    {
        return expr is JsBinaryExpression or JsAssignmentExpression;
    }

    private void GenerateUnaryExpression(JsUnaryExpression unary)
    {
        if (unary.Argument == null)
            throw new InvalidOperationException("Unary expression must have an argument");
        
        if (unary.Prefix)
        {
            _output.Append(unary.Operator);
            if (unary.Operator.Length > 1) _output.Append(' ');
            GenerateNode(unary.Argument);
        }
        else
        {
            GenerateNode(unary.Argument);
            _output.Append(unary.Operator);
        }
    }

    private void GenerateAssignmentExpression(JsAssignmentExpression assignment)
    {
        if (assignment.Left == null || assignment.Right == null)
            throw new InvalidOperationException("Assignment expression must have left and right operands");
        
        GenerateNode(assignment.Left);
        _output.Append(_minify ? assignment.Operator : $" {assignment.Operator} ");
        GenerateNode(assignment.Right);
    }

    private void GenerateCallExpression(JsCallExpression call)
    {
        if (call.Callee == null)
            throw new InvalidOperationException("Call expression must have a callee");
        
        GenerateNode(call.Callee);
        _output.Append('(');
        
        for (int i = 0; i < call.Arguments.Count; i++)
        {
            GenerateNode(call.Arguments[i]);
            
            if (i < call.Arguments.Count - 1)
            {
                _output.Append(_minify ? "," : ", ");
            }
        }
        
        _output.Append(')');
    }

    private void GenerateMemberExpression(JsMemberExpression member)
    {
        if (member.Object == null || member.Property == null)
            throw new InvalidOperationException("Member expression must have object and property");
        
        GenerateNode(member.Object);
        
        if (member.Computed)
        {
            _output.Append('[');
            GenerateNode(member.Property);
            _output.Append(']');
        }
        else
        {
            _output.Append('.');
            GenerateNode(member.Property);
        }
    }

    private void GenerateObjectExpression(JsObjectExpression obj)
    {
        _output.Append(_minify ? "{" : "{ ");
        
        for (int i = 0; i < obj.Properties.Count; i++)
        {
            var prop = obj.Properties[i];
            
            if (prop.Key == null || prop.Value == null)
                throw new InvalidOperationException("Object property must have key and value");
            
            GenerateNode(prop.Key);
            _output.Append(_minify ? ":" : ": ");
            GenerateNode(prop.Value);
            
            if (i < obj.Properties.Count - 1)
            {
                _output.Append(_minify ? "," : ", ");
            }
        }
        
        _output.Append(_minify ? "}" : " }");
    }

    private void GenerateArrayExpression(JsArrayExpression array)
    {
        _output.Append('[');
        
        for (int i = 0; i < array.Elements.Count; i++)
        {
            if (array.Elements[i] != null)
            {
                GenerateNode(array.Elements[i]!);
            }
            
            if (i < array.Elements.Count - 1)
            {
                _output.Append(_minify ? "," : ", ");
            }
        }
        
        _output.Append(']');
    }

    private void GenerateArrowFunctionExpression(JsArrowFunctionExpression arrow)
    {
        if (arrow.IsAsync)
        {
            _output.Append("async ");
        }

        if (arrow.Params.Count == 1 && !arrow.IsAsync)
        {
            GenerateNode(arrow.Params[0]);
        }
        else
        {
            _output.Append('(');
            
            for (int i = 0; i < arrow.Params.Count; i++)
            {
                GenerateNode(arrow.Params[i]);
                
                if (i < arrow.Params.Count - 1)
                {
                    _output.Append(_minify ? "," : ", ");
                }
            }
            
            _output.Append(')');
        }

        _output.Append(_minify ? "=>" : " => ");

        if (arrow.Body is JsExpression expr)
        {
            GenerateNode(expr);
        }
        else
        {
            GenerateNode(arrow.Body);
        }
    }

    private void WriteIndent()
    {
        if (!_minify)
        {
            for (int i = 0; i < _indentLevel; i++)
            {
                _output.Append(IndentString);
            }
        }
    }

    private static string EscapeString(string str)
    {
        return str
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\n", "\\n")
            .Replace("\r", "\\r")
            .Replace("\t", "\\t")
            .Replace("\b", "\\b")
            .Replace("\f", "\\f");
    }
}
