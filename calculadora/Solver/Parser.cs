namespace calculadora.Solver
{
    public abstract class Expr { }

    public class NumberExpr : Expr
    {
        public double Value;
    }

    public class BinaryExpr : Expr
    {
        public Expr Left;
        public TokenType Op;
        public Expr Right;
    }

    public class Parser
    {
        private readonly List<Token> _tokens;
        private int _pos;

        public Parser(List<Token> tokens)
        {
            _tokens = tokens;
        }

        private Token Current => _tokens[_pos];

        private Token Advance()
        {
            return _tokens[_pos++];
        }

        private bool Match(TokenType type)
        {
            if (Current.Type == type)
            {
                Advance();
                return true;
            }

            return false;
        }

        public Expr Parse()
        {
            return ParseExpression();
        }

        private Expr ParseExpression()
        {
            Expr expr = ParseTerm();

            while (Current.Type == TokenType.Plus ||
                   Current.Type == TokenType.Minus)
            {
                TokenType op = Advance().Type;

                Expr right = ParseTerm();

                expr = new BinaryExpr
                {
                    Left = expr,
                    Op = op,
                    Right = right
                };
            }

            return expr;
        }

        private Expr ParseTerm()
        {
            Expr expr = ParseFactor();

            while (Current.Type == TokenType.Star ||
                   Current.Type == TokenType.Slash)
            {
                TokenType op = Advance().Type;

                Expr right = ParseFactor();

                expr = new BinaryExpr
                {
                    Left = expr,
                    Op = op,
                    Right = right
                };
            }

            return expr;
        }

        private Expr ParseFactor()
        {
            if (Match(TokenType.Number))
            {
                Token prev = _tokens[_pos - 1];

                return new NumberExpr
                {
                    Value = double.Parse(prev.Value)
                };
            }

            if (Match(TokenType.LParen))
            {
                Expr expr = ParseExpression();

                if (!Match(TokenType.RParen))
                    throw new Exception("Expected ')'");

                return expr;
            }

            throw new Exception($"Unexpected token: {Current.Type}");
        }
    }
}