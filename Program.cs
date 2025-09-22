using Taller_HU2.Menus;
using Taller_HU2.Models;

namespace Taller_HU2;
class Program
    {
        static void Main(string[] args)
        {
            var menu = new MainMenu();
            menu.Load();
        }
    }