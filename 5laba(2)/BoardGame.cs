using System;
using System.Collections.Generic;
using System.Text;

namespace _5laba_2_
{
    abstract class BoardGame
    {
        private int gamers = 0;
        public string game = string.Empty;

        public int GamersNum
        {
            get { return gamers; }
            set { if (value != 0)
                {
                    gamers = value;
                }
            }
        }

        public bool TrueGame(int gamers, string game)
        {
            if (game == "Покер" && gamers >= 2)
            {
                return true;
            }
            else if (game == "Монополия в Особняке\"X\"" && gamers <= 9 && gamers != 1)
            {
                return true;
            }
            else if (game == "Шашки" && gamers == 2)
            {
                return true;
            }
            else if (game == "Шахматы" && gamers == 2)
            {
                return true;
            }
            return false;
        }

        public string TrueGame(string game)
        {
            return "Введите колличество играков";
        }

        public string TrueGame(int gamers)
        {
            return "Выберите игру";
        }

        public virtual string GameMaster()
        {
            return "За добавление этой игры отвечал...\n";
        }

        public abstract string GetInfo();

        

    }
}
