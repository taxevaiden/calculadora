using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace calculadora.UI
{
    public enum InputDisplayDir
    {
        Left,
        Right
    }

    public enum InputState
    {
        Normal,
        Hovered,
        Pressed,
    }

    public class Input
    {
        private string OldInput = "";
        private float Transition = 1f;
        private const float TransitionSpeed = 0.1f;
        public string CurrentInput = "";
        public InputState PrevState = InputState.Normal;
        public InputState State = InputState.Normal;
        public float TextPosition = 0.0f;
        public InputDisplayDir DisplayDir = InputDisplayDir.Left;

        public int X;
        public int Y;
        public int Width;
        public int Height;
        public int Padding = 16;

        public float uiScale = 0.0f; // additive scale for the input, used for animation
        public float uiX;
        public float uiY;
        public const float AnimationSpeed = 0.1f;

        public Vector2 Center => new Vector2(uiX + Width / 2, uiY + Height / 2);

        public Input(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            uiX = x;
            uiY = y;
            Width = width;
            Height = height;
        }

        private float GetAlignedX(string text, Font font)
        {
            Vector2 size = MeasureTextEx(font, text, 32, 0);

            return DisplayDir switch
            {
                InputDisplayDir.Left =>
                    uiX + Padding,

                InputDisplayDir.Right =>
                    uiX + Width - Padding - size.X,

                _ => uiX
            };
        }

        public void SetInput(string newText)
        {
            if (newText == CurrentInput)
                return;

            OldInput = CurrentInput;
            CurrentInput = newText;

            Transition = 0f;
        }


        public bool Update(int mouseX, int mouseY, bool isMousePressed)
        {
            PrevState = State;
            Transition += (1f - Transition) * Timing.SecondsToDelta(TransitionSpeed, GetFrameTime());
            if (mouseX >= uiX + (uiX - Center.X) * uiScale * 2 && mouseX <= uiX + Width + Width * uiScale * 2 &&
                mouseY >= uiY + (uiY - Center.Y) * uiScale * 2 && mouseY <= uiY + Height + Height * uiScale * 2)
            {
                State = isMousePressed ? InputState.Pressed : InputState.Hovered;

                switch (State)
                {
                    case InputState.Pressed:
                        {
                            uiX += (X + (mouseX - (X + Width / 2)) * 0.125f - uiX) * Timing.SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiY += (Y + (mouseY - (Y + Height / 2)) * 0.125f - uiY) * Timing.SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiScale += (-0.02f - uiScale) * Timing.SecondsToDelta(AnimationSpeed * 2, GetFrameTime());
                            break;
                        }
                    case InputState.Hovered:
                        {
                            uiX += (X + (mouseX - (X + Width / 2)) * 0.125f - uiX) * Timing.SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiY += (Y + (mouseY - (Y + Height / 2)) * 0.125f - uiY) * Timing.SecondsToDelta(AnimationSpeed, GetFrameTime());
                            uiScale += (0.01f - uiScale) * Timing.SecondsToDelta(AnimationSpeed, GetFrameTime());
                            break;
                        }
                }
                return PrevState == InputState.Pressed && State == InputState.Hovered;
            }
            else
            {
                State = InputState.Normal;
                uiX += (X - uiX) * Timing.SecondsToDelta(AnimationSpeed, GetFrameTime());
                uiY += (Y - uiY) * Timing.SecondsToDelta(AnimationSpeed, GetFrameTime());
                uiScale += (0.0f - uiScale) * Timing.SecondsToDelta(AnimationSpeed, GetFrameTime());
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
            Vector2 oldSize = MeasureTextEx(font, OldInput, 32, 0);
            Vector2 newSize = MeasureTextEx(font, CurrentInput, 32, 0);

            float oldX = GetAlignedX(OldInput, font);
            float newX = GetAlignedX(CurrentInput, font);

            float baseX = oldX + (newX - oldX) * Transition;

            Vector2 oldPos = new Vector2(
                baseX,
                uiY + Height / 2f - oldSize.Y / 2f
            );

            Color oldColor = new Color(255, 255, 255, (int)(255 * (1f - Transition)));

            DrawTextEx(font, OldInput, oldPos, 32, 0, oldColor);

            Vector2 newPos = new Vector2(
                baseX,
                uiY + Height / 2f - newSize.Y / 2f
            );

            Color newColor = new Color(255, 255, 255, (int)(255 * Transition));

            DrawTextEx(font, CurrentInput, newPos, 32, 0, newColor);
        }
    }
}