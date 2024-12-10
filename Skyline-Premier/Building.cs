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
        small_A = 75,
        small_B = 125,
        small_C = 250,
        small_D = 400,
        large_A = 900,
        large_B = 1700,
        large_C = 3000,
        large_D = 4750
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

    public static class BuildingLevelFactor
    {
        public const float small_A = 0.1f;
        public const float small_B = 0.25f;
        public const float small_C = 0.40f;
        public const float small_D = 0.7f;
        public const float large_A = 1.5f;
        public const float large_B = 2.2f;
        public const float large_C = 3f;
        public const float large_D = 5f;
    }
}

