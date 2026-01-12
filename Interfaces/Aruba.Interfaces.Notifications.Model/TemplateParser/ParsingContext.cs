using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Parsing;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser
{
    public sealed class ParsingContext
    {
        public sealed class ParsingContextBuilder
        {
            List<IParser> _parsers;
            IParser _lastChanceParser;

            public ParsingContextBuilder()
            {
                _parsers = new List<IParser>();
            }

            public ParsingContextBuilder AddAllKnownParsers()
            {
                AddParsers(GetAllKnownParsers());
                return this;
            }

            public ParsingContextBuilder AddParser(IParser parser)
            {
                if (_parsers.Any(p => p.GetType() == parser.GetType()))
                    throw new ArgumentException($"A parser of type { parser.GetType().Name } has already been added to the parsers list.");

                _parsers.Add(parser);
                return this;
            }

            public ParsingContextBuilder AddParsers(params IParser[] parsers)
            {
                foreach (var parser in parsers)
                {
                    AddParser(parser);
                }
                return this;
            }

            public ParsingContextBuilder WithLastChanceParser(IParser lastChanceParser)
            {
                _lastChanceParser = lastChanceParser;
                return this;
            }

            public ParsingContextBuilder WithDefaultLastChanceParsers()
            {
                _lastChanceParser = new DefaultLastChanceParser();
                return this;
            }

            public ParsingContext Build()
            {
                var ctx = new ParsingContext();
                ctx._parsers.AddRange(_parsers);
                ctx.LastChanceParser = _lastChanceParser;
                return ctx;
            }
        }

        readonly List<IParser> _parsers;

        public Stack<TreeNode> NodesHierarchy { get; }
        public IEnumerable<IParser> Parsers => _parsers.AsReadOnly();
        public IParser LastChanceParser { get; private set; }

        public static ParsingContextBuilder New()
        {
            return new ParsingContextBuilder();
        }

        public static IParser[] GetAllKnownParsers()
        {
            return new IParser[] {
                new SectionParser(),
                new SnippetParser(),
                new ForParser(),
                new ParameterParser(),
                new IfParser(),
                new TextBlockParser()
            };
        }

        private ParsingContext()
        {
            NodesHierarchy = new Stack<TreeNode>();
            _parsers = new List<IParser>();
        }
    }
}
