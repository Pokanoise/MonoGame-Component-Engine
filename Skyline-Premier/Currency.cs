using System;
using CPI311.GameEngine;
internal class Currency
{
    public int CurrentBalance { get; set; }

    public Currency()
    {
        CurrentBalance = 7651500; // Start with $5000
    }

    public void Earn(int amount)
    {
        CurrentBalance += amount;
    }

    public bool Spend(int amount)
    {
        if (amount <= CurrentBalance)
        {
            CurrentBalance -= amount;
            return true;
        }

        return false;
    }

    public int GetBalance()
    {
        return CurrentBalance;
    }

    void Update()
    {

    }

}
