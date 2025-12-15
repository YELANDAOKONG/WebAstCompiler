using System.Text;
using WebAstCompiler.Core;
using WebAstCompiler.Html.Nodes;

namespace WebAstCompiler.Html;

public class HtmlCodeGenerator : ICodeGenerator
{
    private readonly StringBuilder _output = new();
    private int _indentLevel;
    private const string IndentString = "  ";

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
        }

        return _output.ToString();
    }

    private void GenerateDocument(HtmlDocument doc)
    {
        _output.AppendLine($"<!DOCTYPE {doc.DocType}>");
        if (doc.Html != null)
        {
            GenerateElement(doc.Html);
        }
    }

    private void GenerateElement(HtmlElement element)
    {
        WriteIndent();
        _output.Append($"<{element.TagName}");

        // Generate attributes
        foreach (var attr in element.Attributes)
        {
            _output.Append(' ');
            _output.Append(attr.Name);
            if (attr.Value != null)
            {
                _output.Append($"=\"{EscapeHtml(attr.Value)}\"");
            }
        }

        if (element.IsSelfClosing)
        {
            _output.AppendLine(" />");
            return;
        }

        _output.AppendLine(">");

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
        _output.AppendLine($"</{element.TagName}>");
    }

    private void GenerateText(HtmlText text)
    {
        if (!string.IsNullOrWhiteSpace(text.Content))
        {
            WriteIndent();
            _output.AppendLine(EscapeHtml(text.Content));
        }
    }

    private void GenerateComment(HtmlComment comment)
    {
        WriteIndent();
        _output.AppendLine($"<!-- {comment.Content} -->");
    }

    private void WriteIndent()
    {
        _output.Append(string.Concat(Enumerable.Repeat(IndentString, _indentLevel)));
    }

    private static string EscapeHtml(string text)
    {
        return text
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;")
            .Replace("'", "&#39;");
    }
}
