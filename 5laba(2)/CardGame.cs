using System;
using System.Collections.Generic;
using System.Text;

namespace _5laba_2_
{
    class CardGame : BoardGame
    {

        
        public override string GameMaster()
        {
            if (game == "Покер")
            {
                return base.GameMaster() + "Гамбит! Ну кто же еще!\n";
            }
            return "Никак не иогу вспомнить\n";
        }

        public override string GetInfo()
        {
            return "Текущая игра Покер!";
        }
    }
}
