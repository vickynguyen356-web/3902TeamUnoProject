using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace TeamUno.Mario.World
{
    internal sealed class TrollSettings
    {
        public bool Enabled { get; }
        public Point SlowZone { get; }
        public Point GravityZone { get; }
        public int GravityCeilingRow { get; }
        public IReadOnlyList<Point> RetreatingPlatforms { get; }
        public IReadOnlyList<Point> RisingPlatforms { get; }
        public Point RiseTriggerPlatform { get; }
        public IReadOnlyList<Point> AutomaticPipes { get; }
        public int PlatformRetreatTiles { get; }
        public int FlagRetreatTiles { get; }
        public int FlagRetreatCount { get; }
        public bool FlagSuction { get; }
        public Point StubbornPlatform { get; }
        public Point ShellGate { get; }
        public IReadOnlyList<Point> FerryPlatforms { get; }
        public int FerryDistanceTiles { get; }
        public int FerrySpeed { get; }
        public Point FerryLakitu { get; }

        public TrollSettings(
            bool enabled = false,
            Point slowZone = default(Point),
            Point gravityZone = default(Point),
            IReadOnlyList<Point> retreatingPlatforms = null,
            IReadOnlyList<Point> automaticPipes = null,
            int platformRetreatTiles = 3,
            int flagRetreatTiles = 0,
            int flagRetreatCount = 0,
            bool flagSuction = false,
            Point stubbornPlatform = default(Point),
            Point shellGate = default(Point),
            IReadOnlyList<Point> ferryPlatforms = null,
            int ferryDistanceTiles = 0,
            int ferrySpeed = 24,
            Point ferryLakitu = default(Point),
            int gravityCeilingRow = 0,
            IReadOnlyList<Point> risingPlatforms = null,
            Point riseTriggerPlatform = default(Point))
        {
            Enabled = enabled;
            SlowZone = slowZone;
            GravityZone = gravityZone;
            GravityCeilingRow = gravityCeilingRow;
            RetreatingPlatforms = new List<Point>(retreatingPlatforms ?? Array.Empty<Point>()).AsReadOnly();
            RisingPlatforms = new List<Point>(risingPlatforms ?? Array.Empty<Point>()).AsReadOnly();
            RiseTriggerPlatform = riseTriggerPlatform;
            AutomaticPipes = new List<Point>(automaticPipes ?? Array.Empty<Point>()).AsReadOnly();
            PlatformRetreatTiles = platformRetreatTiles;
            FlagRetreatTiles = flagRetreatTiles;
            FlagRetreatCount = flagRetreatCount;
            FlagSuction = flagSuction;
            StubbornPlatform = stubbornPlatform;
            ShellGate = shellGate;
            FerryPlatforms = new List<Point>(ferryPlatforms ?? Array.Empty<Point>()).AsReadOnly();
            FerryDistanceTiles = ferryDistanceTiles;
            FerrySpeed = ferrySpeed;
            FerryLakitu = ferryLakitu;
        }
    }
}
