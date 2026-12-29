using System;
using System.IO;
using System.Collections.Generic;
using SimpleScanner;
using SimpleParser;
using Newtonsoft.Json;

namespace SimpleCompiler
{
    public class SimpleCompilerMain
    {
        public static void Main()
        {
            string FileName = @"..\..\..\a.txt";
            try
            {
                string Text = File.ReadAllText(FileName);
                Scanner scanner = new Scanner();
                scanner.SetSource(Text, 0);
                Parser parser = new Parser(scanner);
                var b = parser.Parse();
                if (b)
                {
                    JsonSerializerSettings jsonSettings = new JsonSerializerSettings();
                    jsonSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
                    jsonSettings.TypeNameHandling = TypeNameHandling.All;
                    string output = JsonConvert.SerializeObject(parser.root, jsonSettings);
                    File.WriteAllText(@"..\..\..\a.json", output);
                    Console.WriteLine("AST saved to a.json");
                }
                else
                    Console.WriteLine("Parsing failed");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("File {0} not found", FileName);
            }
            catch (LexException e)
            {
                Console.WriteLine("Lexical error: " + e.Message);
            }
            catch (SyntaxException e)
            {
                Console.WriteLine("Syntax error: " + e.Message);
            }
            Console.ReadLine();
        }
    }
}