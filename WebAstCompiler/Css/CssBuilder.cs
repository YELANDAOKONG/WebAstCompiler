using WebAstCompiler.Css.Nodes;

namespace WebAstCompiler.Css;

/// <summary>
/// Fluent builder for CSS stylesheets
/// </summary>
public static class CssBuilder
{
    public static CssStylesheet Stylesheet(Action<CssStylesheetBuilder> configure)
    {
        if (configure == null)
            throw new ArgumentNullException(nameof(configure));
            
        var stylesheet = new CssStylesheet();
        var builder = new CssStylesheetBuilder(stylesheet);
        configure(builder);
        return stylesheet;
    }
}

/// <summary>
/// Builder for CSS stylesheets
/// </summary>
public class CssStylesheetBuilder
{
    private readonly CssStylesheet _stylesheet;

    internal CssStylesheetBuilder(CssStylesheet stylesheet)
    {
        _stylesheet = stylesheet ?? throw new ArgumentNullException(nameof(stylesheet));
    }

    /// <summary>
    /// Adds a CSS rule with the specified selector
    /// </summary>
    public CssStylesheetBuilder Rule(string selector, Action<CssRuleBuilder> configure)
    {
        if (string.IsNullOrWhiteSpace(selector))
            throw new ArgumentException("Selector cannot be null or empty", nameof(selector));
            
        if (configure == null)
            throw new ArgumentNullException(nameof(configure));
            
        var rule = new CssRule();
        rule.Selectors.Add(new CssSelector(selector));
        
        var builder = new CssRuleBuilder(rule);
        configure(builder);
        
        _stylesheet.Rules.Add(rule);
        return this;
    }

    /// <summary>
    /// Adds a media query with nested rules
    /// </summary>
    public CssStylesheetBuilder MediaQuery(string query, Action<CssMediaQueryBuilder> configure)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Query cannot be null or empty", nameof(query));
            
        if (configure == null)
            throw new ArgumentNullException(nameof(configure));
            
        var mediaQuery = new CssMediaQuery(query);
        var builder = new CssMediaQueryBuilder(mediaQuery);
        configure(builder);
        
        // Fixed: Actually add the media query to the stylesheet
        _stylesheet.MediaQueries.Add(mediaQuery);
        
        return this;
    }
}

/// <summary>
/// Builder for CSS rules
/// </summary>
public class CssRuleBuilder
{
    private readonly CssRule _rule;

    internal CssRuleBuilder(CssRule rule)
    {
        _rule = rule ?? throw new ArgumentNullException(nameof(rule));
    }

    /// <summary>
    /// Adds a CSS declaration
    /// </summary>
    public CssRuleBuilder Declaration(string property, string value, bool important = false)
    {
        _rule.Declarations.Add(new CssDeclaration(property, value, important));
        return this;
    }

    /// <summary>
    /// Alias for Declaration - adds a CSS property
    /// </summary>
    public CssRuleBuilder Prop(string property, string value) => Declaration(property, value);
}

/// <summary>
/// Builder for CSS media queries
/// </summary>
public class CssMediaQueryBuilder
{
    private readonly CssMediaQuery _mediaQuery;

    internal CssMediaQueryBuilder(CssMediaQuery mediaQuery)
    {
        _mediaQuery = mediaQuery ?? throw new ArgumentNullException(nameof(mediaQuery));
    }

    /// <summary>
    /// Adds a CSS rule within the media query
    /// </summary>
    public CssMediaQueryBuilder Rule(string selector, Action<CssRuleBuilder> configure)
    {
        if (string.IsNullOrWhiteSpace(selector))
            throw new ArgumentException("Selector cannot be null or empty", nameof(selector));
            
        if (configure == null)
            throw new ArgumentNullException(nameof(configure));
            
        var rule = new CssRule();
        rule.Selectors.Add(new CssSelector(selector));
        
        var builder = new CssRuleBuilder(rule);
        configure(builder);
        
        _mediaQuery.Rules.Add(rule);
        return this;
    }
}
