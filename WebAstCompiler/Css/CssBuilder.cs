using WebAstCompiler.Css.Nodes;

namespace WebAstCompiler.Css;

public class CssBuilder
{
    public static CssStylesheet Stylesheet(Action<CssStylesheetBuilder> build)
    {
        var stylesheet = new CssStylesheet();
        var builder = new CssStylesheetBuilder(stylesheet);
        build(builder);
        return stylesheet;
    }
}

public class CssStylesheetBuilder
{
    private readonly CssStylesheet _stylesheet;

    public CssStylesheetBuilder(CssStylesheet stylesheet)
    {
        _stylesheet = stylesheet;
    }

    public CssStylesheetBuilder Rule(string selector, Action<CssRuleBuilder> build)
    {
        var rule = new CssRule();
        rule.Selectors.Add(new CssSelector(selector));
        var builder = new CssRuleBuilder(rule);
        build(builder);
        _stylesheet.Rules.Add(rule);
        return this;
    }

    public CssStylesheetBuilder MediaQuery(string query, Action<CssMediaQueryBuilder> build)
    {
        var mediaQuery = new CssMediaQuery(query);
        var builder = new CssMediaQueryBuilder(mediaQuery);
        build(builder);
        // Add media query to stylesheet (you may need to extend CssStylesheet to support this)
        return this;
    }
}

public class CssRuleBuilder
{
    private readonly CssRule _rule;

    public CssRuleBuilder(CssRule rule)
    {
        _rule = rule;
    }

    public CssRuleBuilder Declaration(string property, string value, bool important = false)
    {
        _rule.Declarations.Add(new CssDeclaration(property, value, important));
        return this;
    }

    public CssRuleBuilder Prop(string property, string value) => Declaration(property, value);
}

public class CssMediaQueryBuilder
{
    private readonly CssMediaQuery _mediaQuery;

    public CssMediaQueryBuilder(CssMediaQuery mediaQuery)
    {
        _mediaQuery = mediaQuery;
    }

    public CssMediaQueryBuilder Rule(string selector, Action<CssRuleBuilder> build)
    {
        var rule = new CssRule();
        rule.Selectors.Add(new CssSelector(selector));
        var builder = new CssRuleBuilder(rule);
        build(builder);
        _mediaQuery.Rules.Add(rule);
        return this;
    }
}
