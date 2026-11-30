using System;
using System.Collections.Generic;
using System.Text;

namespace _5laba_2_
{
    class GameWithBoard : CardGame
    {

        public override string GameMaster()
        {
            if (game == "Монополия в Особняке\"X\"")
            {
                return "За добавление этой игры отвечал...\n" + "Джубили! Ну кто же еще!\n";
            }
            return "Никак не иогу вспомнить...\n";
        }

        public override string GetInfo()
        {
            return "Текущая игра Монополия!";
        }
    }
}
