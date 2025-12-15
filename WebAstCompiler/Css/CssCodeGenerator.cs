using System.Text;
using WebAstCompiler.Core;
using WebAstCompiler.Css.Nodes;

namespace WebAstCompiler.Css;

/// <summary>
/// Generates CSS code from AST
/// </summary>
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
            default:
                throw new ArgumentException($"Unsupported node type: {node.NodeType}", nameof(node));
        }

        return _output.ToString();
    }

    private void GenerateStylesheet(CssStylesheet stylesheet)
    {
        // Generate regular rules
        for (int i = 0; i < stylesheet.Rules.Count; i++)
        {
            GenerateRule(stylesheet.Rules[i]);
            
            if (i < stylesheet.Rules.Count - 1 && !_minify)
            {
                _output.AppendLine();
            }
        }

        // Generate media queries
        if (stylesheet.MediaQueries.Count > 0)
        {
            if (stylesheet.Rules.Count > 0 && !_minify)
            {
                _output.AppendLine();
            }

            for (int i = 0; i < stylesheet.MediaQueries.Count; i++)
            {
                GenerateMediaQuery(stylesheet.MediaQueries[i]);
                
                if (i < stylesheet.MediaQueries.Count - 1 && !_minify)
                {
                    _output.AppendLine();
                }
            }
        }
    }

    private void GenerateRule(CssRule rule)
    {
        WriteIndent();

        // Generate selectors
        for (int i = 0; i < rule.Selectors.Count; i++)
        {
            _output.Append(rule.Selectors[i].Value);
            
            if (i < rule.Selectors.Count - 1)
            {
                _output.Append(_minify ? "," : ", ");
            }
        }

        _output.Append(_minify ? "{" : " {");
        if (!_minify) _output.AppendLine();

        // Generate declarations
        _indentLevel++;
        for (int i = 0; i < rule.Declarations.Count; i++)
        {
            GenerateDeclaration(rule.Declarations[i]);
            _output.Append(';');
            
            if (!_minify) _output.AppendLine();
        }
        _indentLevel--;

        WriteIndent();
        _output.Append('}');
        if (!_minify) _output.AppendLine();
    }

    private void GenerateDeclaration(CssDeclaration declaration)
    {
        WriteIndent();
        _output.Append(declaration.Property);
        _output.Append(_minify ? ":" : ": ");
        _output.Append(declaration.Value);
        
        if (declaration.Important)
        {
            _output.Append(_minify ? "!important" : " !important");
        }
    }

    private void GenerateMediaQuery(CssMediaQuery mediaQuery)
    {
        WriteIndent();
        _output.Append("@media ");
        _output.Append(mediaQuery.Query);
        _output.Append(_minify ? "{" : " {");
        if (!_minify) _output.AppendLine();

        _indentLevel++;
        for (int i = 0; i < mediaQuery.Rules.Count; i++)
        {
            GenerateRule(mediaQuery.Rules[i]);
            
            if (i < mediaQuery.Rules.Count - 1 && !_minify)
            {
                _output.AppendLine();
            }
        }
        _indentLevel--;

        WriteIndent();
        _output.Append('}');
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
}
