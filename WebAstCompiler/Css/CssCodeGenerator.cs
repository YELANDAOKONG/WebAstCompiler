using System.Text;
using WebAstCompiler.Core;
using WebAstCompiler.Css.Nodes;

namespace WebAstCompiler.Css;

public class CssCodeGenerator : ICodeGenerator
{
    private readonly StringBuilder _output = new();
    private int _indentLevel;
    private const string IndentString = "  ";
    private readonly bool _minify;

    public CssCodeGenerator(bool minify = false)
    {
        _minify = minify;
    }

    public string Generate(IAstNode node)
    {
        _output.Clear();
        _indentLevel = 0;

        switch (node)
        {
            case CssStylesheet stylesheet:
                GenerateStylesheet(stylesheet);
                break;
            case CssRule rule:
                GenerateRule(rule);
                break;
            case CssMediaQuery mediaQuery:
                GenerateMediaQuery(mediaQuery);
                break;
        }

        return _output.ToString();
    }

    private void GenerateStylesheet(CssStylesheet stylesheet)
    {
        for (int i = 0; i < stylesheet.Rules.Count; i++)
        {
            GenerateRule(stylesheet.Rules[i]);
            if (i < stylesheet.Rules.Count - 1 && !_minify)
            {
                _output.AppendLine();
            }
        }
    }

    private void GenerateRule(CssRule rule)
    {
        if (!_minify) WriteIndent();

        // Generate selectors
        for (int i = 0; i < rule.Selectors.Count; i++)
        {
            _output.Append(rule.Selectors[i].Value);
            if (i < rule.Selectors.Count - 1)
            {
                _output.Append(_minify ? "," : ", ");
            }
        }

        _output.Append(_minify ? "{" : " {\n");

        // Generate declarations
        _indentLevel++;
        for (int i = 0; i < rule.Declarations.Count; i++)
        {
            GenerateDeclaration(rule.Declarations[i]);
            if (i < rule.Declarations.Count - 1 || !_minify)
            {
                _output.Append(_minify ? ";" : ";\n");
            }
        }
        _indentLevel--;

        if (!_minify) WriteIndent();
        _output.AppendLine("}");
    }

    private void GenerateDeclaration(CssDeclaration declaration)
    {
        if (!_minify) WriteIndent();
        _output.Append($"{declaration.Property}:{(_minify ? "" : " ")}{declaration.Value}");
        if (declaration.Important)
        {
            _output.Append(_minify ? "!important" : " !important");
        }
    }

    private void GenerateMediaQuery(CssMediaQuery mediaQuery)
    {
        _output.Append($"@media {mediaQuery.Query}");
        _output.AppendLine(_minify ? "{" : " {");

        _indentLevel++;
        foreach (var rule in mediaQuery.Rules)
        {
            GenerateRule(rule);
        }
        _indentLevel--;

        _output.AppendLine("}");
    }

    private void WriteIndent()
    {
        _output.Append(string.Concat(Enumerable.Repeat(IndentString, _indentLevel)));
    }
}
