using System;
using System.Collections.Generic;
using Sokoban.Core;

namespace Sokoban.Levels
{
    /// <summary>Parses standard Sokoban text notation into validated board data.</summary>
    public static class LevelParser
    {
        public static bool TryParse(string text, out LevelDefinition definition, out string error)
        {
            definition = null;
            error = null;
            if (text == null) { error = "Level text is null."; return false; }
            string normalized = text.Replace("\r\n", "\n").Replace('\r', '\n');
            string[] rows = normalized.Split('\n');
            int rowCount = rows.Length;
            if (rowCount > 0 && rows[rowCount - 1].Length == 0) rowCount--;
            if (rowCount == 0) { error = "Level is empty."; return false; }

            int width = 0;
            for (int y = 0; y < rowCount; y++) width = Math.Max(width, rows[y].Length);
            if (width == 0) { error = "Level has no board cells."; return false; }

            HashSet<GridPoint> outside = FindOutsideSpaces(rows, width, rowCount);

            var walls = new List<GridPoint>();
            var goals = new List<GridPoint>();
            var boxes = new List<GridPoint>();
            GridPoint player = default;
            int playerCount = 0;
            int height = rowCount;
            for (int row = 0; row < rowCount; row++)
            {
                int y = height - 1 - row;
                for (int x = 0; x < width; x++)
                {
                    var point = new GridPoint(x, y);
                    if (outside.Contains(point)) continue;
                    // Missing cells that are not connected to the outside are malformed gaps;
                    // keep them blocked so they can never become accidental floor.
                    if (x >= rows[row].Length) { walls.Add(point); continue; }
                    char symbol = rows[row][x];
                    switch (symbol)
                    {
                        case '#': walls.Add(point); break;
                        case ' ': break;
                        case '@': player = point; playerCount++; break;
                        case '+': player = point; playerCount++; goals.Add(point); break;
                        case '$': boxes.Add(point); break;
                        case '*': boxes.Add(point); goals.Add(point); break;
                        case '.': goals.Add(point); break;
                        default: error = $"Unsupported symbol '{symbol}' at row {row + 1}, column {x + 1}. Allowed symbols are #, space, @, +, $, *, and ."; return false;
                    }
                }
            }

            if (playerCount != 1) { error = $"Expected exactly one player (@ or +), found {playerCount}."; return false; }
            if (boxes.Count == 0) { error = "Level must contain at least one box ($ or *)."; return false; }
            if (boxes.Count != goals.Count) { error = $"Box and goal counts must match; found {boxes.Count} boxes and {goals.Count} goals."; return false; }
            if (!AllEntitiesEnclosed(width, height, outside, player, boxes, goals, out error)) return false;

            try { definition = new LevelDefinition(width, height, walls, goals, player, boxes, outside); return true; }
            catch (ArgumentException exception) { error = exception.Message; return false; }
        }

        private static HashSet<GridPoint> FindOutsideSpaces(string[] rows, int width, int height)
        {
            var outside = new HashSet<GridPoint>();
            var pending = new Queue<GridPoint>();
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    bool isBoundary = x == 0 || y == 0 || x == width - 1 || y == height - 1;
                    if (isBoundary && IsWhitespaceOrMissing(rows, x, y))
                        EnqueueOutside(rows, width, height, x, y, outside, pending);
                }
            }

            while (pending.Count > 0)
            {
                GridPoint point = pending.Dequeue();
                EnqueueOutside(rows, width, height, point.X - 1, point.Y, outside, pending);
                EnqueueOutside(rows, width, height, point.X + 1, point.Y, outside, pending);
                EnqueueOutside(rows, width, height, point.X, point.Y - 1, outside, pending);
                EnqueueOutside(rows, width, height, point.X, point.Y + 1, outside, pending);
            }

            var boardCoordinates = new HashSet<GridPoint>();
            foreach (GridPoint point in outside)
                boardCoordinates.Add(new GridPoint(point.X, height - 1 - point.Y));
            return boardCoordinates;
        }

        private static void EnqueueOutside(string[] rows, int width, int height, int x, int y,
            HashSet<GridPoint> outside, Queue<GridPoint> pending)
        {
            if (x < 0 || x >= width || y < 0 || y >= height || !IsWhitespaceOrMissing(rows, x, y))
                return;

            var point = new GridPoint(x, y);
            if (outside.Add(point)) pending.Enqueue(point);
        }

        private static bool IsWhitespaceOrMissing(string[] rows, int x, int y)
        {
            return x >= rows[y].Length || rows[y][x] == ' ';
        }

        private static bool AllEntitiesEnclosed(int width, int height, HashSet<GridPoint> outside,
            GridPoint player, List<GridPoint> boxes, List<GridPoint> goals, out string error)
        {
            var occupiedAndGoals = new HashSet<GridPoint> { player };
            occupiedAndGoals.UnionWith(boxes);
            occupiedAndGoals.UnionWith(goals);
            foreach (GridPoint point in occupiedAndGoals)
            {
                if (outside.Contains(point))
                {
                    error = $"Board is not enclosed by walls near {point}; a player, box, or goal is exposed to outside whitespace.";
                    return false;
                }

                if (point.X == 0 || point.X == width - 1 || point.Y == 0 || point.Y == height - 1 ||
                    outside.Contains(new GridPoint(point.X - 1, point.Y)) ||
                    outside.Contains(new GridPoint(point.X + 1, point.Y)) ||
                    outside.Contains(new GridPoint(point.X, point.Y - 1)) ||
                    outside.Contains(new GridPoint(point.X, point.Y + 1)))
                {
                    error = $"Board is not enclosed by walls near {point}; a player, box, or goal is exposed to outside whitespace.";
                    return false;
                }
            }

            error = null;
            return true;
        }

        public static LevelDefinition Parse(string text)
        {
            if (TryParse(text, out LevelDefinition definition, out string error)) return definition;
            throw new FormatException(error);
        }
    }
}
