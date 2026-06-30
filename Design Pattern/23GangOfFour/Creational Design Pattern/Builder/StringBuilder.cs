using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BuilderDesignPattern
{
    //Product: CustomString
    public class CustomString
    {
        private StringBuilder _stringBuilder = new StringBuilder();

        public void Append(string str)
        {
            _stringBuilder.Append(str);
        }

        public override string ToString()
        {
            return _stringBuilder.ToString();
        }
    }

    //Builder 
    public class StringConstructor
    {
        private CustomString _customString = new CustomString();

        public StringConstructor AppendLine(string line)
        {
            _customString.Append(line + Environment.NewLine);
            return this;
        }

        public StringConstructor AppendSpace(string word)
        {
            _customString.Append(word + " ");
            return this;
        }

        public StringConstructor AppendWords(params string[] words)
        {
            foreach (var word in words)
            {
                AppendSpace(word);
            }
            return this;
        }

        public CustomString Build()
        {
            return _customString;
        }
    }
    
    //Client Code
    //Testing the Builder Design Pattern
    public class Program6
    {
        public static void Main1()
        {
            var constructor = new StringConstructor();

            constructor.AppendLine("Hello, Builder pattern!")
                        .AppendWords("This", "is", "a", "custom", "string", "builder!")
                        .AppendLine("It's efficient.");

            var customStr = constructor.Build();

            Console.WriteLine(customStr);

            Console.ReadKey();
        }
    }
}