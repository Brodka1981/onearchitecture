using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using System;
using System.IO;

namespace Aruba.Interfaces.Notifications.Model.TemplateParser
{
    public sealed class TemplateReader
    {
        readonly ParsingContext _context;
        readonly TextReader _reader;
        bool _isEOF;
        int _templateLen, _templatePos;

        public TemplateReader(ParsingContext context, string templateContent)
        {
            _context = context;
            _reader = new StringReader(templateContent);
            _templateLen = templateContent.Length;
        }

        public CompositeNode BuildTemplateTree()
        {
            var rootNode = new CompositeNode("ROOT");
            _context.NodesHierarchy.Push(rootNode);
            _isEOF = false;
            _templatePos = 0;
            string line = null;
            while ((line = ReadNextBlock()) != null)
            {
                if (!_isEOF)
                {
                    line = line + Environment.NewLine;
                }
                ParseBlock(line);
            }

            try
            {
                _context.NodesHierarchy.Pop();
                if (_context.NodesHierarchy.Count != 0)
                {
                    throw new TemplateFormatException();
                }
            }
            catch (InvalidOperationException)
            {
                throw new TemplateFormatException();
            }

            return rootNode;
        }

        string ReadNextBlock()
        {
            var block = _reader.ReadLine();
            if (block != null)
            {
                _templatePos += block.Length + Environment.NewLine.Length;
                _isEOF = _templatePos >= _templateLen;
            }
            return block;
        }

        void ParseBlock(string block, int time = 1)
        {
            string originalBlock = block;

            foreach (var parser in _context.Parsers)
            {
                parser.Parse(_context, ref block);
                if (String.IsNullOrEmpty(block))
                    break;
            }

            if (!String.IsNullOrEmpty(block))
            {
                if (originalBlock == block)
                {
                    _context.LastChanceParser?.Parse(_context, ref block);
                    if (originalBlock == block)
                        throw new TemplateFormatException($"Can't parse the whole line. Remaining text: {block}");
                }

                ParseBlock(block, time + 1);
            }
        }
    }
}
