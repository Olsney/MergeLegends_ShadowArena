using System;

namespace Code.Logic.BattleServices
{
    public interface IBattleService
    {
        event Action FightStarting;
        void StartFight();
    }
}