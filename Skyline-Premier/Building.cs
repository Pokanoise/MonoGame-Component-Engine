using CPI311.GameEngine;
using System;

internal class Building : GameObject
{
    public string Name { get; private set; }
    public float Price { get; private set; }
    public bool IsOwned { get; private set; }

    public Building()
    {

    }
    public Building(string name, float price)
    {
        Name = name;
        Price = price;
        IsOwned = false;
    }

    public enum BuildingPrice
    {
        small_A = 500,
        small_B = 850,
        small_C = 1125,
        small_D = 1550,
        large_A = 3250,
        large_B = 4500,
        large_C = 7750,
        large_D = 10500
    }
}

