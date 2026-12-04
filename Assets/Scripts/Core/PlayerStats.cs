using System;
using System.Text;

public static class PlayerStats
{
    public static int level;
    public static int xp;
    public static int money;

    public static event Action<int> OnXpChanged;
    public static event Action<int> OnLevelChanged;
    public static event Action<int> OnMoneyChanged;



    public static void Reset()
    {
        level = 0;
        xp = 0;
        money = 0;
    }

    public static void AddMoney(int change)
    {
        money += change;
        OnMoneyChanged?.Invoke(money);
    }

    public static bool RemoveMoney(int change)
    {
        if (money - change < 0)
            return false;

        money -= change;

        OnMoneyChanged?.Invoke(money);

        return true;
    }

    public static void AddXP(int incoming)
    {
        xp += incoming;

        int levelsGot = 0;

        while (xp >= 100)
        {
            levelsGot++;
            xp -= 100;
        }

        OnXpChanged?.Invoke(xp);

        if (levelsGot > 0)
        {
            level += levelsGot;
            OnLevelChanged?.Invoke(levelsGot);
        }
    }
}
