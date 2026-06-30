using System.Linq;
using System.Collections.Generic;

namespace FluentInterfaceDesignPattern
{
    public class HtmlTagBuilder
    {
        private readonly string _tagName;
        private string _content;
        private Dictionary<string, string> _attributes = new Dictionary<string, string>();

        public HtmlTagBuilder(string tagName)
        {
            _tagName = tagName;
        }

        public HtmlTagBuilder WithContent(string content)
        {
            _content = content;
            return this;
        }

        public HtmlTagBuilder AddAttribute(string attribute, string value)
        {
            _attributes[attribute] = value;
            return this;
        }

        public override string ToString()
        {
            var attributes = string.Join(" ", _attributes.Select(a => $"{a.Key}='{a.Value}'"));
            return $"<{_tagName} {attributes}>{_content}</{_tagName}>";
        }
    }

    //Testing the Fluent Interface Design Pattern
    public class Program3
    {
        public static void Main1()
        {
            var tag = new HtmlTagBuilder("div")
           .AddAttribute("class", "container")
           .AddAttribute("id", "mainContainer")
           .WithContent("Hello, world!")
           .ToString();

            Console.WriteLine(tag);
            // Outputs: <div class='container' id='mainContainer'>Hello, world!</div>

            Console.ReadKey();
        }
    }
}