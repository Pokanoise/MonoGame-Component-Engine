using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPI311.GameEngine
{
    public class GameConstants
    {
        //camera constants
        public const float CameraHeight = 8000.0f;
        public const float PlayfieldSizeX = 1920f * 5.5f;
        public const float PlayfieldSizeY = 1080f *5.5f;

        // Speed
        public const float ShipSpeed = 3000.0f;
        public const float BulletSpeed = 12000.0f;
        public const float AsteroidSpeed = 10000.0f;
        public const float AsteroidMinSpeed = 2000.0f;
        public const float AsteroidMaxSpeed = 15000f;
        public const float BulletSpeedAdjustment = 20000f;

        //Gameplay Quantities
        public const int NumBullets = 30;
        public const int NumAsteroids = 24;
        public const int ShotPenalty = 10;
        public const int DeathPenalty = 100;
        public const int KillBonus = 3;

        // Playr Spawn
        public const float PlayerSpawnX = 1920f;
        public const float PlayerSpawnY = 1080f;


    }
}
