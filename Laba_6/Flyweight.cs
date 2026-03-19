using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_6
{
    public class Character
    {
        private char _symbol;
        private string _font;
        private int _fontSize;

        public Character(char symbol, string font, int fontSize)
        {
            _symbol = symbol;
            _font = font;
            _fontSize = fontSize;
        }

        public void Draw(int positionX, int positionY)
        {
            Console.WriteLine($"Отрисовка символа '{_symbol}' (Шрифт: {_font}, {_fontSize}pt) в координатах ({positionX}, {positionY})");
        }
    }

    public class CharacterFactory
    {
        private Dictionary<string, Character> _characters = new Dictionary<string, Character>();

        public Character GetCharacter(char symbol, string font, int fontSize)
        {
            string key = $"{symbol}_{font}_{fontSize}";

            if (!_characters.ContainsKey(key))
            {
                _characters[key] = new Character(symbol, font, fontSize);
                Console.WriteLine($"[FlyweightFactory] Создан новый объект для символа: '{symbol}'");
            }
            return _characters[key];
        }

        public int GetCount() => _characters.Count;
    }
}
