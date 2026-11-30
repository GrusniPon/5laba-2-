using System;
using System.Collections.Generic;
using System.Text;

namespace _5laba_2_
{
    class GameWichFigure : GameWithBoard
    {
        public override string GameMaster()
        {
            if (game == "Шашки")
            {
                return "За добавление этой игры отвечал...\n" + "Полярис! Ну кто же еще!\n";
            }
            return "Никак не могу вспомнить\n";
        }

        public override string GetInfo()
        {
            return "Текущая игра Шашки!\n";
        }
    }
}
