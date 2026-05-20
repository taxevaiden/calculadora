namespace calculadora.Solver
{
    public static class ExprSolver
    {
        public static double Eval(Expr expr)
        {
            if (expr is NumberExpr n)
                return n.Value;

            if (expr is BinaryExpr b)
            {
                double left = Eval(b.Left);
                double right = Eval(b.Right);

                return b.Op switch
                {
                    TokenType.Plus => left + right,
                    TokenType.Minus => left - right,
                    TokenType.Star => left * right,
                    TokenType.Slash => left / right,
                    _ => throw new Exception()
                };
            }

            throw new Exception();
        }
    }
}