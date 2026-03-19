using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_6
{
    public class Page
    {
        private List<IDrawable> _elements = new List<IDrawable>();

        public void AddElement(IDrawable element)
        {
            _elements.Add(element);
        }

        public void Render()
        {
            foreach (var element in _elements)
            {
                element.Draw();
            }
        }
    }

    public class Document
    {
        private List<Page> _pages = new List<Page>();
        private IRenderingEngine _engine;

        public Document(IRenderingEngine engine)
        {
            _engine = engine;
        }

        public Page CreatePage()
        {
            var page = new Page();
            _pages.Add(page);
            return page;
        }

        public void RenderAll()
        {
            _engine.BeginRender();
            for (int i = 0; i < _pages.Count; i++)
            {
                Console.WriteLine($"\n Страница {i + 1}");
                _pages[i].Render();
            }
            _engine.EndRender();
        }
    }
}
