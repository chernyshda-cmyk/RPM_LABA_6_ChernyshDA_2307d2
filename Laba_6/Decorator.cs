using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_6
{
    public abstract class GraphicDecorator : IDrawable
    {
        protected IDrawable _wrapper;

        public GraphicDecorator(IDrawable wrapper)
        {
            _wrapper = wrapper;
        }

        public virtual void Draw()
        {
            _wrapper.Draw();
        }
    }

    public class BorderDecorator : GraphicDecorator
    {
        public BorderDecorator(IDrawable wrapper) : base(wrapper) { }

        public override void Draw()
        {
            base.Draw();
            Console.WriteLine("   -> Добавлена красивая рамка (Border)");
        }
    }

    public class ShadowDecorator : GraphicDecorator
    {
        public ShadowDecorator(IDrawable wrapper) : base(wrapper) { }

        public override void Draw()
        {
            base.Draw();
            Console.WriteLine("   -> Добавлена отбрасываемая тень (Shadow)");
        }
    }
}
