using System;
using System.Collections.Generic;
using System.Text;

namespace _5laba_2_
{
    class Chess : GameWichFigure
    {
        public override string GameMaster()
        {
            if (game == "Шахматы")
            {
                return "За добавление этой игры отвечал...\n" + "Профессор Чарльз! Ну кто же еще!\n";
            }
            return "Никак не иогу вспомнить\n";
        }

        public override string GetInfo()
        {
            return "Текущая игра Шахматы!";
        }
    }
}
