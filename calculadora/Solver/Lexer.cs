namespace calculadora.Solver
{
    public class Lexer
    {
        private readonly string Text;
        private int Pos;

        public Lexer(string text)
        {
            Text = text;
        }

        private char Current =>
            Pos >= Text.Length ? '\0' : Text[Pos];

        private void Advance()
        {
            Pos++;
        }

        public List<Token> Tokenize()
        {
            List<Token> tokens = new();

            while (Current != '\0')
            {
                // Skip whitespace
                if (char.IsWhiteSpace(Current))
                {
                    Advance();
                    continue;
                }

                // Numbers
                if (char.IsDigit(Current))
                {
                    tokens.Add(ReadNumber());
                    continue;
                }

                switch (Current)
                {
                    case '+':
                        tokens.Add(new Token(TokenType.Plus, "+"));
                        break;

                    case '-':
                        tokens.Add(new Token(TokenType.Minus, "-"));
                        break;

                    case '*':
                        tokens.Add(new Token(TokenType.Star, "*"));
                        break;

                    case '/':
                        tokens.Add(new Token(TokenType.Slash, "/"));
                        break;

                    case '(':
                        tokens.Add(new Token(TokenType.LParen, "("));
                        break;

                    case ')':
                        tokens.Add(new Token(TokenType.RParen, ")"));
                        break;

                    default:
                        throw new Exception($"Unexpected character: {Current}");
                }

                Advance();
            }

            tokens.Add(new Token(TokenType.EOF, ""));
            return tokens;
        }

        private Token ReadNumber()
        {
            int start = Pos;

            while (char.IsDigit(Current))
                Advance();

            string text = Text[start..Pos];

            return new Token(TokenType.Number, text);
        }
    }
}