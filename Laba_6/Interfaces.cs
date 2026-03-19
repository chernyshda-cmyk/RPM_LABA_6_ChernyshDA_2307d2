using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_6
{
    // Интерфейс для всех отрисовываемых элементов
    public interface IDrawable
    {
        void Draw();
    }

    // Интерфейс для графических объектов (изображений)
    public interface IImage : IDrawable
    {
        int GetWidth();
        int GetHeight();
    }
}