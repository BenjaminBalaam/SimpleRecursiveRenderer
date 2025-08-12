using ImGuiNET;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleRecursiveRenderer.Models
{
    public abstract class WindowMode
    {
        public Window window;

        public Vector2i window_size;

        public Action Close;
        public Action SwapBuffers;

        public abstract void OnLoad();

        public abstract void OnUpdateFrame(FrameEventArgs e, MouseState mouseState, KeyboardState keyboardState);

        public abstract void OnRenderFrame(FrameEventArgs e);

        public abstract void OnResize(ResizeEventArgs e);

        public abstract void OnMouseDown(MouseButtonEventArgs e);

        public abstract void OnMouseUp(MouseButtonEventArgs e);

        public abstract void OnMouseWheel(MouseWheelEventArgs e);

        public abstract void OnKeyDown(KeyboardKeyEventArgs e);

        public abstract void OnTextInput(TextInputEventArgs e);

        public abstract void OnClosing(CancelEventArgs e);

        public abstract void Dispose();
    }
}
