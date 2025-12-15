using WebAstCompiler.Css;
using WebAstCompiler.Html;
using WebAstCompiler.JavaScript;
using WebAstCompiler.JavaScript.Nodes;

namespace ConsoleExample;

public static class Program
{
    public static void Main()
    {
        // 1. HTML Example
        var htmlDoc = HtmlBuilder.Document(doc =>
            doc.Html(html =>
                html.Attr("lang", "en")
                    .Child("head", head =>
                        head.Child("title", title =>
                            title.Text("My Page")))
                    .Child("body", body =>
                        body.Child("h1", h1 =>
                            h1.Attr("class", "title")
                              .Text("Hello, World!"))
                            .Child("p", p =>
                                p.Text("This is a paragraph.")))));

        var htmlGenerator = new HtmlCodeGenerator();
        var htmlCode = htmlGenerator.Generate(htmlDoc);
        File.WriteAllText("output.html", htmlCode);
        Console.WriteLine("HTML Generated:");
        Console.WriteLine(htmlCode);
        Console.WriteLine();

        // 2. CSS Example
        var cssStylesheet = CssBuilder.Stylesheet(css =>
            css.Rule("body", rule =>
                rule.Prop("margin", "0")
                    .Prop("padding", "0")
                    .Prop("font-family", "Arial, sans-serif"))
               .Rule(".title", rule =>
                rule.Prop("color", "#333")
                    .Prop("font-size", "24px")
                    .Prop("font-weight", "bold")));

        var cssGenerator = new CssCodeGenerator(minify: false);
        var cssCode = cssGenerator.Generate(cssStylesheet);
        File.WriteAllText("output.css", cssCode);
        Console.WriteLine("CSS Generated:");
        Console.WriteLine(cssCode);
        Console.WriteLine();

        // 3. JavaScript Example
        var jsProgram = JsBuilder.Program(prog =>
            prog.Variable("const", "message", new JsLiteral("Hello, World!"))
                .Function("greet", func =>
                    func.Param("name")
                        .Body(body =>
                            body.Variable("const", "greeting",
                                new JsBinaryExpression
                                {
                                    Operator = "+",
                                    Left = new JsLiteral("Hello, "),
                                    Right = new JsIdentifier("name")
                                })
                                .Expression(new JsCallExpression
                                {
                                    Callee = new JsMemberExpression
                                    {
                                        Object = new JsIdentifier("console"),
                                        Property = new JsIdentifier("log")
                                    },
                                    Arguments = { new JsIdentifier("greeting") }
                                })
                                .Return(new JsIdentifier("greeting"))))
                .Statement(new JsExpressionStatement
                {
                    Expression = new JsCallExpression
                    {
                        Callee = new JsIdentifier("greet"),
                        Arguments = { new JsLiteral("World") }
                    }
                }));

        var jsGenerator = new JsCodeGenerator(minify: false);
        var jsCode = jsGenerator.Generate(jsProgram);
        File.WriteAllText("output.js", jsCode);
        Console.WriteLine("JavaScript Generated:");
        Console.WriteLine(jsCode);
        Console.WriteLine();

        // 4. Complete Web Page Example
        GenerateCompleteWebPage();
    }

    private static void GenerateCompleteWebPage()
    {
        // HTML with embedded CSS and JS references
        var page = HtmlBuilder.Document(doc =>
            doc.Html(html =>
                html.Attr("lang", "en")
                    .Child("head", head =>
                        head.Child("meta", meta =>
                                meta.Attr("charset", "UTF-8")
                                    .IsSelfClosing = true)
                            .Child("meta", meta =>
                            {
                                meta.Attr("name", "viewport")
                                    .Attr("content", "width=device-width, initial-scale=1.0");
                                meta.IsSelfClosing = true;
                            })
                            .Child("title", title =>
                                title.Text("Generated Web Page"))
                            .Child("link", link =>
                            {
                                link.Attr("rel", "stylesheet")
                                    .Attr("href", "styles.css");
                                link.IsSelfClosing = true;
                            }))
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

        // CSS
        var styles = CssBuilder.Stylesheet(css =>
            css.Rule("* ", rule =>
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
                    .Prop("box-shadow", "0 5px 15px rgba(0,0,0,0.2)")));

        var cssGen = new CssCodeGenerator();
        File.WriteAllText("styles.css", cssGen.Generate(styles));

        // JavaScript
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

        Console.WriteLine("✅ Complete web page generated!");
        Console.WriteLine("   - index.html");
        Console.WriteLine("   - styles.css");
        Console.WriteLine("   - app.js");
    }
}
