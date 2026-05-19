using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace calculadora.UI
{
public class Button
    {
        public string Text;
        public int X;
        public int Y;
        public int Width;
        public int Height;
        public ButtonState PrevState;
        public ButtonState State;


        public float uiScale = 0.0f; // additive scale for the button, used for animation
        public float uiX;
        public float uiY;
        public const float AnimationSpeed = 0.1f;

        private float SecondsToDelta(float seconds, float deltaTime)
        {
            return MathF.Min(MathF.Max(deltaTime / seconds, 0.0f), 1.0f);
        }

        public Button(string text, int x, int y, int width, int height)
        {
            Text = text;
            X = x;
            Y = y;
            uiX = x;
            uiY = y;
            Width = width;
            Height = height;
            State = ButtonState.Normal;
            PrevState = ButtonState.Normal;
        }

        public bool Update(int mouseX, int mouseY, bool isMousePressed)
        {
            Vector2 center = new Vector2(X + Width / 2, Y + Height / 2);
            PrevState = State;
            if (mouseX >= uiX + (uiX - center.X) * uiScale * 2 && mouseX <= uiX + Width + Width * uiScale * 2 &&
                mouseY >= uiY + (uiY - center.Y) * uiScale * 2 && mouseY <= uiY + Height + Height * uiScale * 2)
            {
                State = isMousePressed ? ButtonState.Pressed : ButtonState.Hovered;

                switch (State)
                {
                    case ButtonState.Pressed:
                        {
                            uiX += (X + (mouseX - (X + Width / 2)) * 0.125f - uiX) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiY += (Y + (mouseY - (Y + Height / 2)) * 0.125f - uiY) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiScale += (-0.06f - uiScale) * SecondsToDelta(AnimationSpeed * 2, GetFrameTime());
                            break;
                        }
                    case ButtonState.Hovered:
                        {
                            uiX += (X + (mouseX - (X + Width / 2)) * 0.125f - uiX) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiY += (Y + (mouseY - (Y + Height / 2)) * 0.125f - uiY) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiScale += (0.04f - uiScale) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                            break;
                        }
                }

                return PrevState == ButtonState.Pressed && State == ButtonState.Hovered;
            }
            else
            {
                State = ButtonState.Normal;
                uiX += (X - uiX) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                uiY += (Y - uiY) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                uiScale += (0.0f - uiScale) * SecondsToDelta(AnimationSpeed, GetFrameTime());
                return false;
            }
        }

        public void DrawFirst(Color color, Texture2D texture, Shader shader)
        {
            Vector2 pos =
                new Vector2(uiX, uiY) +
                (new Vector2(uiX, uiY) - new Vector2(X + Width / 2, Y + Height / 2))
                * uiScale * 2;

            Vector2 size =
                new Vector2(Width, Height) +
                new Vector2(Width, Height) * uiScale * 2;

            Shapes.Rectangle.DrawRect(pos, size, color, texture, shader);
        }

        public void DrawSecond(Font font)
        {
            Vector2 center = new Vector2(X + Width / 2f, Y + Height / 2f);

            Vector2 textSize = MeasureTextEx(font, Text, 32, 0);

            Vector2 pos = new Vector2(
                center.X - textSize.X / 2f,
                center.Y - textSize.Y / 2f
            );

            pos.X = MathF.Floor(pos.X);
            pos.Y = MathF.Floor(pos.Y);

            DrawTextEx(font, Text, pos, 32, 0, Color.White);
        }
    }

    public enum ButtonState
    {
        Normal,
        Hovered,
        Pressed
    }}