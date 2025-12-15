using WebAstCompiler.Css.Nodes;
using WebAstCompiler.Html.Nodes;
using WebAstCompiler.JavaScript.Nodes;

namespace WebAstCompiler.Core;

/// <summary>
/// Code generator interface using visitor pattern
/// </summary>
public interface ICodeGenerator
{
    string Generate(IAstNode node);
}

/// <summary>
/// Visitor interface for HTML nodes
/// </summary>
public interface IHtmlVisitor
{
    void Visit(HtmlDocument document);
    void Visit(HtmlElement element);
    void Visit(HtmlText text);
    void Visit(HtmlComment comment);
    void Visit(HtmlAttribute attribute);
}

/// <summary>
/// Visitor interface for CSS nodes
/// </summary>
public interface ICssVisitor
{
    void Visit(CssStylesheet stylesheet);
    void Visit(CssRule rule);
    void Visit(CssSelector selector);
    void Visit(CssDeclaration declaration);
    void Visit(CssMediaQuery mediaQuery);
}

/// <summary>
/// Visitor interface for JavaScript nodes
/// </summary>
public interface IJsVisitor
{
    void Visit(JsProgram program);
    void Visit(JsVariableDeclaration declaration);
    void Visit(JsFunctionDeclaration function);
    void Visit(JsBlockStatement block);
    void Visit(JsIfStatement ifStatement);
    void Visit(JsForStatement forStatement);
    void Visit(JsReturnStatement returnStatement);
    void Visit(JsExpressionStatement expressionStatement);
    void Visit(JsIdentifier identifier);
    void Visit(JsLiteral literal);
    void Visit(JsBinaryExpression binary);
    void Visit(JsUnaryExpression unary);
    void Visit(JsAssignmentExpression assignment);
    void Visit(JsCallExpression call);
    void Visit(JsMemberExpression member);
    void Visit(JsObjectExpression obj);
    void Visit(JsArrayExpression array);
    void Visit(JsArrowFunctionExpression arrow);
}