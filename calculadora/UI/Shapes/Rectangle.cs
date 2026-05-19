using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace calculadora.UI.Shapes
{
    public static class Rectangle
    {
        public static void DrawRect(Vector2 pos, Vector2 size, Color color, Texture2D texture, Shader shader)
        {
            int sizeLoc = GetShaderLocation(shader, "size");

            SetShaderValue(
                shader,
                sizeLoc,
                size,
                ShaderUniformDataType.Vec2
            );

            BeginShaderMode(shader);

            // container for calculator text
            DrawTexturePro(
                texture,
                new Raylib_cs.Rectangle(0, 0, 1, 1), // source
                new Raylib_cs.Rectangle(pos.X, pos.Y, size.X, size.Y), // destination
                Vector2.Zero,
                0f,
                color
            );

            EndShaderMode();
        }
    }
}