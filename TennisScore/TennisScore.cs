using System;
using System.Collections.Generic;
using System.Text;

namespace TennisScore
{
    internal class TennisScore
    {
        //-----------------//
        //   Переменные    //
        //-----------------//
        private int redScore, blueScore;

        private int turn;

        private GameTypes gameType;

        private bool noPriority;

        readonly int maxScore = 11;
        //-----------------//
        //  Перечисление   //
        //-----------------//
        enum GameTypes
        {
            newType,
            oldType
        };

        enum Teams
        {
            red = -1,
            blue = 1
        };
        //-----------------//
        //  Конструктор    //
        //-----------------//
        public TennisScore(int whoFirst)
        {
            turn = whoFirst;
            redScore = blueScore = 0;
            gameType = (int)GameTypes.newType;
            noPriority = true;
            gameType = GameTypes.newType;
        }
        //-----------------//
        //    Свойства     //
        //-----------------//
        public int RedScore
        {
            get
            {
                return redScore;
            }
        }
        public int BlueScore
        {
            get
            {
                return blueScore;
            }
        }

        //-----------------//
        //     Методы      //
        //-----------------//
        public void ChangeScore(int whatMake)
        {
            if (noPriority)
            {
                switch (whatMake)
                {
                    case (int)Teams.red:
                        redScore += 1;
                        break;
                    case (int)Teams.blue:
                        blueScore += 1;
                        break;
                }
                if ((redScore + blueScore) % 2 == 0)
                    turn *= -1;
                CheckWinning();
            }
            else
            {
                turn *= -1;
                switch (whatMake)
                {
                    case (int)Teams.red:
                        break;
                    case (int)Teams.blue:
                        break;
                }
            }
        }
        private void ChangeScoreOnPriority(Teams teams)
        {
            if (teams == Teams.red)
            {
                if (redScore == 0)
                {
                    redScore += 1;
                    blueScore = 0;
                }
                else
                    redScore += 1;
            }
            else
            {
                if (blueScore == 0)
                {
                    blueScore += 1;
                    redScore = 0;
                }

            }
            CheckWinning();
        }
        public string CheckWinning()
        {
            if (noPriority)
            {
                if (redScore == blueScore && redScore == maxScore - 1)
                {
                    noPriority = false;
                    return "noWon";
                }

            }
            else
            {
                if (redScore == 2)
                    return "redWon";
                if (blueScore == 2)
                    return "blueWon";
            }
            return "noWon";
        }
    }
}
