using System.Numerics;
using System.Reflection.Emit;
using calculadora.UI;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace calculadora
{
    
    class Program
    {
        static void Main(string[] args)
        {
            App app = new App(350, 500);
            app.Loop();
            app.Dispose();
        }

        
    }
}
