using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_6
{
    // Способы отрисовки

    public interface IRenderingEngine
    {
        void BeginRender();
        void EndRender();
        void RenderRectangle(float x, float y, float width, float height);
        void RenderEllipse(float x, float y, float radiusX, float radiusY);
        void RenderLine(float x1, float y1, float x2, float y2);
    }

    public class ScreenRenderer : IRenderingEngine
    {
        public void BeginRender() => Console.WriteLine("[Screen] Начало экранного рендеринга");
        public void EndRender() => Console.WriteLine("[Screen] Конец экранного рендеринга");
        public void RenderRectangle(float x, float y, float w, float h) => Console.WriteLine($"[Screen] Прямоугольник ({x},{y}) размер {w}x{h}");
        public void RenderEllipse(float x, float y, float rx, float ry) => Console.WriteLine($"[Screen] Эллипс ({x},{y}) радиусы {rx},{ry}");
        public void RenderLine(float x1, float y1, float x2, float y2) => Console.WriteLine($"[Screen] Линия от ({x1},{y1}) до ({x2},{y2})");
    }

    public class PrintRenderer : IRenderingEngine
    {
        public void BeginRender() => Console.WriteLine("[Print] Подготовка к печати на бумаге");
        public void EndRender() => Console.WriteLine("[Print] Завершение печати");
        public void RenderRectangle(float x, float y, float w, float h) => Console.WriteLine($"[Print] Прямоугольник ({x},{y}) размер {w}x{h}");
        public void RenderEllipse(float x, float y, float rx, float ry) => Console.WriteLine($"[Print] Эллипс ({x},{y}) радиусы {rx},{ry}");
        public void RenderLine(float x1, float y1, float x2, float y2) => Console.WriteLine($"[Print] Линия от ({x1},{y1}) до ({x2},{y2})");
    }

    // Фигуры

    public abstract class GraphicObject : IDrawable
    {
        protected IRenderingEngine _engine;

        public GraphicObject(IRenderingEngine engine)
        {
            _engine = engine;
        }

        public abstract void Draw();
        public abstract void Move(float dx, float dy);
    }

    public class Rectangle : GraphicObject
    {
        private float _x, _y, _width, _height;

        public Rectangle(IRenderingEngine engine, float x, float y, float width, float height) : base(engine)
        {
            _x = x; _y = y; _width = width; _height = height;
        }

        public override void Draw() => _engine.RenderRectangle(_x, _y, _width, _height);
        public override void Move(float dx, float dy) { _x += dx; _y += dy; }
    }

    public class Ellipse : GraphicObject
    {
        private float _x, _y, _rx, _ry;

        public Ellipse(IRenderingEngine engine, float x, float y, float rx, float ry) : base(engine)
        {
            _x = x; _y = y; _rx = rx; _ry = ry;
        }

        public override void Draw() => _engine.RenderEllipse(_x, _y, _rx, _ry);
        public override void Move(float dx, float dy) { _x += dx; _y += dy; }
    }
}
