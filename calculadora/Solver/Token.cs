namespace calculadora.Solver
{
    public enum TokenType
    {
        Number, // 5, 3.14
        Plus, // +
        Minus, // -
        Star, // *
        Slash, // /

        LParen, // (
        RParen, // )

        EOF // end of input
    }

    public class Token
    {
        public TokenType Type;
        public string Value;

        public Token(TokenType type, string value)
        {
            Type = type;
            Value = value;
        }
    }
}
