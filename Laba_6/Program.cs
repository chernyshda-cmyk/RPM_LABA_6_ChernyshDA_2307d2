using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Laba_6;

class Program
{
    static void Main(string[] args)
    {
        var charFactory = new CharacterFactory();

        string textToRender = "ДАРОУ ДАРОУ";
        int startX = 10, startY = 10;

        foreach (char c in textToRender)
        {
            if (c == ' ') { startX += 15; continue; }
            var character = charFactory.GetCharacter(c, "Arial", 12);
            character.Draw(startX, startY);
            startX += 15;
        }
        Console.WriteLine($"Всего уникальных объектов символов создано: {charFactory.GetCount()} (вместо {textToRender.Replace(" ", "").Length})\n");


        Console.WriteLine("2. Работа с Документом (Proxy, Bridge, Decorator)");

        IRenderingEngine screenEngine = new ScreenRenderer();
        IRenderingEngine printEngine = new PrintRenderer();

        var doc = new Document(screenEngine);
        var page1 = doc.CreatePage();

        IDrawable rect = new Rectangle(screenEngine, 50, 50, 200, 100);
        page1.AddElement(rect);

        IDrawable ellipse = new Ellipse(screenEngine, 100, 100, 50, 50);
        ellipse = new BorderDecorator(ellipse);
        ellipse = new ShadowDecorator(ellipse);
        page1.AddElement(ellipse);

        IDrawable img = new ImageProxy("C:\\Images\\high_res_photo.png");
        page1.AddElement(img);

        doc.RenderAll();

        Console.WriteLine("\n Обрати внимание! При повторной отрисовке картинка загружаться не будет");
        Console.WriteLine("Повторный рендер страницы");
        page1.Render();

        Console.ReadLine();
    }
}