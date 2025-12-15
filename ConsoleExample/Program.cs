using WebAstCompiler.Css;
using WebAstCompiler.Html;
using WebAstCompiler.JavaScript;
using WebAstCompiler.JavaScript.Nodes;

namespace ConsoleExample;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        // Simple HTML example
        GenerateSimpleHtml();
        
        Console.WriteLine();
        
        // Complete web page example
        GenerateCompleteWebPage();
    }

    private static void GenerateSimpleHtml()
    {
        var htmlDoc = HtmlBuilder.Document(doc =>
            doc.Html(html =>
                html.Attr("lang", "en")
                    .Child("head", head =>
                        head.Child("meta", meta =>
                                meta.Attr("charset", "UTF-8")
                                    .SelfClosing())
                            .Child("title", title =>
                                title.Text("My Page")))
                    .Child("body", body =>
                        body.Child("h1", h1 =>
                                h1.Attr("class", "title")
                                    .Text("Hello, World!"))
                            .Child("p", p =>
                                p.Text("This is a paragraph.")))));

        var htmlGenerator = new HtmlCodeGenerator();
        var htmlCode = htmlGenerator.Generate(htmlDoc);
        
        Console.WriteLine("HTML Generated:");
        Console.WriteLine(htmlCode);
    }

    private static void GenerateCompleteWebPage()
    {
        Console.WriteLine("Generating complete web page...");
        
        // Generate HTML
        var page = HtmlBuilder.Document(doc =>
            doc.Html(html =>
                html.Attr("lang", "en")
                    .Child("head", head =>
                        head.Child("meta", meta =>
                                meta.Attr("charset", "UTF-8")
                                    .SelfClosing())
                            .Child("meta", meta =>
                                meta.Attr("name", "viewport")
                                    .Attr("content", "width=device-width, initial-scale=1.0")
                                    .SelfClosing())
                            .Child("title", title =>
                                title.Text("Generated Web Page"))
                            .Child("link", link =>
                                link.Attr("rel", "stylesheet")
                                    .Attr("href", "styles.css")
                                    .SelfClosing()))
                    .Child("body", body =>
                        body.Child("div", div =>
                                div.Attr("class", "container")
                                   .Child("h1", h1 =>
                                       h1.Attr("id", "title")
                                         .Text("Welcome"))
                                   .Child("button", btn =>
                                       btn.Attr("id", "greetBtn")
                                          .Text("Click Me")))
                            .Child("script", script =>
                                script.Attr("src", "app.js")))));

        var htmlGen = new HtmlCodeGenerator();
        File.WriteAllText("index.html", htmlGen.Generate(page));

        // Generate CSS
        var styles = CssBuilder.Stylesheet(css =>
            css.Rule("*", rule =>
                rule.Prop("box-sizing", "border-box")
                    .Prop("margin", "0")
                    .Prop("padding", "0"))
               .Rule("body", rule =>
                rule.Prop("font-family", "'Segoe UI', Tahoma, Geneva, Verdana, sans-serif")
                    .Prop("background", "linear-gradient(135deg, #667eea 0%, #764ba2 100%)")
                    .Prop("min-height", "100vh")
                    .Prop("display", "flex")
                    .Prop("justify-content", "center")
                    .Prop("align-items", "center"))
               .Rule(".container", rule =>
                rule.Prop("background", "white")
                    .Prop("padding", "40px")
                    .Prop("border-radius", "10px")
                    .Prop("box-shadow", "0 10px 25px rgba(0,0,0,0.2)")
                    .Prop("text-align", "center"))
               .Rule("h1", rule =>
                rule.Prop("color", "#333")
                    .Prop("margin-bottom", "20px")
                    .Prop("font-size", "2.5em"))
               .Rule("button", rule =>
                rule.Prop("background", "#667eea")
                    .Prop("color", "white")
                    .Prop("border", "none")
                    .Prop("padding", "12px 30px")
                    .Prop("font-size", "16px")
                    .Prop("border-radius", "5px")
                    .Prop("cursor", "pointer")
                    .Prop("transition", "all 0.3s ease"))
               .Rule("button:hover", rule =>
                rule.Prop("background", "#764ba2")
                    .Prop("transform", "translateY(-2px)")
                    .Prop("box-shadow", "0 5px 15px rgba(0,0,0,0.2)"))
               .MediaQuery("(max-width: 600px)", mq =>
                mq.Rule(".container", rule =>
                    rule.Prop("padding", "20px")
                        .Prop("width", "90%"))));

        var cssGen = new CssCodeGenerator();
        File.WriteAllText("styles.css", cssGen.Generate(styles));

        // Generate JavaScript
        var script = JsBuilder.Program(prog =>
            prog.Function("init", func =>
                    func.Body(body =>
                        body.Variable("const", "btn",
                                new JsCallExpression
                                {
                                    Callee = new JsMemberExpression
                                    {
                                        Object = new JsIdentifier("document"),
                                        Property = new JsIdentifier("getElementById")
                                    },
                                    Arguments = { new JsLiteral("greetBtn") }
                                })
                            .Expression(new JsCallExpression
                            {
                                Callee = new JsMemberExpression
                                {
                                    Object = new JsIdentifier("btn"),
                                    Property = new JsIdentifier("addEventListener")
                                },
                                Arguments = 
                                { 
                                    new JsLiteral("click"),
                                    new JsArrowFunctionExpression
                                    {
                                        Params = { },
                                        Body = new JsBlockStatement
                                        {
                                            Body = 
                                            {
                                                new JsExpressionStatement
                                                {
                                                    Expression = new JsCallExpression
                                                    {
                                                        Callee = new JsIdentifier("alert"),
                                                        Arguments = { new JsLiteral("Hello from generated code!") }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            })))
                .Statement(new JsExpressionStatement
                {
                    Expression = new JsCallExpression
                    {
                        Callee = new JsMemberExpression
                        {
                            Object = new JsIdentifier("document"),
                            Property = new JsIdentifier("addEventListener")
                        },
                        Arguments = 
                        { 
                            new JsLiteral("DOMContentLoaded"),
                            new JsIdentifier("init")
                        }
                    }
                }));

        var jsGen = new JsCodeGenerator();
        File.WriteAllText("app.js", jsGen.Generate(script));

        Console.WriteLine("✅ Complete web page generated successfully!");
        Console.WriteLine("   - index.html");
        Console.WriteLine("   - styles.css");
        Console.WriteLine("   - app.js");
        Console.WriteLine();
        Console.WriteLine("Open index.html in your browser to see the result.");
    }
}
