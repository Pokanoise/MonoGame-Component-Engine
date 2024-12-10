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
    public Building(string name)
    {
        Name = name;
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

    public enum BuildingRevenue
    {
        small_A = 25,
        small_B = 70,
        small_C = 150,
        small_D = 305,
        large_A = 700,
        large_B = 1400,
        large_C = 2700,
        large_D = 4350
    }
    public enum BuildingMaintenance
    {
        small_A = 400,
        small_B = 950,
        small_C = 1350,
        small_D = 1705,
        large_A = 3000,
        large_B = 5400,
        large_C = 7874,
        large_D = 12000
    }

    public enum BuildingHappiness
    {
        small_A = 30,
        small_B = 80,
        small_C = 150,
        small_D = 305,
        large_A = -20,
        large_B = -15,
        large_C = 10,
        large_D = 200
    }
}

