using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;
using static TeamUno.Mario.World.LevelProperties;

namespace TeamUno.Mario.World
{
    internal static class TrollSettingsParser
    {
        private static readonly Regex PointPattern = new Regex(@"\((\d+)\s*,\s*(\d+)\)");

        public static TrollSettings Read(string properties, string path)
        {
            bool enabled = ReadBoolean(properties, "TROLL_LEVEL");
            if (!enabled)
            {
                return new TrollSettings();
            }

            return new TrollSettings(
                enabled: true,
                slowZone: ReadPoint(properties, "TROLL_SLOW_ZONE", path),
                gravityZone: ReadPoint(properties, "TROLL_GRAVITY_ZONE", path),
                gravityCeilingRow: ReadNumber(properties, "TROLL_GRAVITY_CEILING_ROW", 0),
                retreatingPlatforms: ReadPoints(properties, "TROLL_RETREAT_PLATFORMS"),
                risingPlatforms: ReadPoints(properties, "TROLL_RISING_PLATFORMS"),
                riseTriggerPlatform: ReadPoint(properties, "TROLL_RISE_TRIGGER_PLATFORM", path),
                automaticPipes: ReadPoints(properties, "TROLL_AUTO_PIPES"),
                platformRetreatTiles: ReadNumber(properties, "TROLL_PLATFORM_DISTANCE", 3),
                flagRetreatTiles: ReadNumber(properties, "TROLL_FLAG_DISTANCE", 0),
                flagRetreatCount: ReadNumber(properties, "TROLL_FLAG_RETREATS", 0),
                flagSuction: ReadBoolean(properties, "TROLL_FLAG_SUCTION"),
                stubbornPlatform: ReadPoint(properties, "TROLL_STUBBORN_PLATFORM", path),
                shellGate: ReadPoint(properties, "TROLL_SHELL_GATE", path),
                ferryPlatforms: ReadPoints(properties, "TROLL_FERRY_PLATFORMS"),
                ferryDistanceTiles: ReadNumber(properties, "TROLL_FERRY_DISTANCE", 0),
                ferrySpeed: ReadNumber(properties, "TROLL_FERRY_SPEED", 24),
                ferryLakitu: ReadPoint(properties, "TROLL_FERRY_LAKITU", path));
        }

        private static bool ReadBoolean(string properties, string key)
        {
            return string.Equals(GetOptionalSingleProperty(properties, key), "TRUE", StringComparison.OrdinalIgnoreCase);
        }

        private static int ReadNumber(string properties, string key, int fallback)
        {
            string value = GetOptionalSingleProperty(properties, key);
            if (value == null)
            {
                return fallback;
            }

            return int.Parse(value, CultureInfo.InvariantCulture);
        }

        private static Point ReadPoint(string properties, string key, string path)
        {
            if (GetOptionalSingleProperty(properties, key) == null)
            {
                return Point.Zero;
            }

            Tuple<int, int> coordinates = ReadRequiredTuple(properties, key, path);
            return new Point(coordinates.Item1, coordinates.Item2);
        }

        private static IReadOnlyList<Point> ReadPoints(string properties, string key)
        {
            List<Point> points = new List<Point>();
            foreach (Match match in PointPattern.Matches(GetProperty(properties, key)))
            {
                int column = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                int row = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
                points.Add(new Point(column, row));
            }

            return points;
        }
    }
}
