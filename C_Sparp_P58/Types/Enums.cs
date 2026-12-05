using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Enums
    {
        public void Run() { 
            MoveDirector md;
            md = MoveDirector.left;
            switch (md)
                {
                    case MoveDirector.left:
                        break;
                    case MoveDirector.Top:
                        break;
                    case MoveDirector.Right:
                        break;
                    case MoveDirector.Bottom:
                        break;
            }
            md = (MoveDirector)10;
        }
    }
    internal enum MoveDirector
    {
        left,
        Top,
        Right,
        Bottom
    }
}
/*Переліки (перечислення Enums) - типи данних 
 * переліком можливих значень
 * технічно це цілий тип з автоматичною номерацією
 * за потреби можно змінити як повністью так і частково
 * 
 * 
 */
