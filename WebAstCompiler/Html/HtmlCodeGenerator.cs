using System.Text;
using WebAstCompiler.Core;
using WebAstCompiler.Html.Nodes;

namespace WebAstCompiler.Html;

/// <summary>
/// Generates HTML code from AST
/// </summary>
public class HtmlCodeGenerator : ICodeGenerator
{
    private readonly StringBuilder _output = new();
    private int _indentLevel;
    private const string IndentString = "  ";
    private readonly bool _minify;

    public HtmlCodeGenerator(bool minify = false)
    {
        _minify = minify;
    }

    public string Generate(IAstNode node)
    {
        _output.Clear();
        _indentLevel = 0;

        switch (node)
        {
            case HtmlDocument doc:
                GenerateDocument(doc);
                break;
            case HtmlElement element:
                GenerateElement(element);
                break;
            case HtmlText text:
                GenerateText(text);
                break;
            case HtmlComment comment:
                GenerateComment(comment);
                break;
            default:
                throw new ArgumentException($"Unsupported node type: {node.NodeType}", nameof(node));
        }

        return _output.ToString();
    }

    private void GenerateDocument(HtmlDocument doc)
    {
        _output.Append("<!DOCTYPE ");
        _output.Append(doc.DocType);
        _output.AppendLine(">");
        
        if (doc.Html != null)
        {
            GenerateElement(doc.Html);
        }
    }

    private void GenerateElement(HtmlElement element)
    {
        WriteIndent();
        _output.Append('<');
        _output.Append(element.TagName);

        // Generate attributes
        foreach (var attr in element.Attributes)
        {
            _output.Append(' ');
            _output.Append(attr.Name);
            
            if (attr.Value != null)
            {
                _output.Append("=\"");
                _output.Append(EscapeHtml(attr.Value));
                _output.Append('"');
            }
        }

        if (element.IsSelfClosing)
        {
            _output.Append(_minify ? "/>" : " />");
            if (!_minify) _output.AppendLine();
            return;
        }

        _output.Append('>');
        if (!_minify) _output.AppendLine();

        // Generate children
        _indentLevel++;
        foreach (var child in element.Children)
        {
            switch (child)
            {
                case HtmlElement childElement:
                    GenerateElement(childElement);
                    break;
                case HtmlText text:
                    GenerateText(text);
                    break;
                case HtmlComment comment:
                    GenerateComment(comment);
                    break;
            }
        }
        _indentLevel--;

        WriteIndent();
        _output.Append("</");
        _output.Append(element.TagName);
        _output.Append('>');
        if (!_minify) _output.AppendLine();
    }

    private void GenerateText(HtmlText text)
    {
        if (!string.IsNullOrWhiteSpace(text.Content))
        {
            WriteIndent();
            _output.Append(EscapeHtml(text.Content));
            if (!_minify) _output.AppendLine();
        }
    }

    private void GenerateComment(HtmlComment comment)
    {
        WriteIndent();
        _output.Append("<!-- ");
        _output.Append(comment.Content);
        _output.Append(" -->");
        if (!_minify) _output.AppendLine();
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

    private static string EscapeHtml(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        return text
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&#39;");
    }
}
