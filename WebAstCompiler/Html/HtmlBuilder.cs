using WebAstCompiler.Html.Nodes;

namespace WebAstCompiler.Html;

public class HtmlBuilder
{
    public static HtmlDocument Document(Action<HtmlDocumentBuilder> build)
    {
        var doc = new HtmlDocument();
        var builder = new HtmlDocumentBuilder(doc);
        build(builder);
        return doc;
    }
}

public class HtmlDocumentBuilder
{
    private readonly HtmlDocument _document;

    public HtmlDocumentBuilder(HtmlDocument document)
    {
        _document = document;
    }

    public HtmlDocumentBuilder Html(Action<HtmlElementBuilder> build)
    {
        var element = new HtmlElement("html");
        var builder = new HtmlElementBuilder(element);
        build(builder);
        _document.Html = element;
        return this;
    }
}

public class HtmlElementBuilder
{
    private readonly HtmlElement _element;

    public HtmlElementBuilder(HtmlElement element)
    {
        _element = element;
    }

    public HtmlElementBuilder Attr(string name, string? value = null)
    {
        _element.Attributes.Add(new HtmlAttribute(name, value));
        return this;
    }

    public HtmlElementBuilder SelfClosing()
    {
        _element.IsSelfClosing = true;
        return this;
    }

    public HtmlElementBuilder Child(string tagName, Action<HtmlElementBuilder>? build = null)
    {
        var child = new HtmlElement(tagName);
        if (build != null)
        {
            var builder = new HtmlElementBuilder(child);
            build(builder);
        }
        _element.Children.Add(child);
        return this;
    }

    public HtmlElementBuilder Text(string content)
    {
        _element.Children.Add(new HtmlText(content));
        return this;
    }

    public HtmlElementBuilder Comment(string content)
    {
        _element.Children.Add(new HtmlComment(content));
        return this;
    }

    public HtmlElementBuilder Meta(string name, string content)
    {
        return Child("meta", meta =>
            meta.Attr("name", name)
                .Attr("content", content)
                .SelfClosing());
    }

    public HtmlElementBuilder Link(string rel, string href)
    {
        return Child("link", link =>
            link.Attr("rel", rel)
                .Attr("href", href)
                .SelfClosing());
    }
}
