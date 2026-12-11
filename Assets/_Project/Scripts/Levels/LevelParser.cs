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
                    // Missing cells in a ragged text row are outside the level and become walls.
                    if (x >= rows[row].Length) { walls.Add(new GridPoint(x, y)); continue; }
                    char symbol = rows[row][x];
                    var point = new GridPoint(x, y);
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
            for (int x = 0; x < width; x++)
            {
                if (!walls.Contains(new GridPoint(x, 0))) { error = $"Board is not enclosed by walls along the bottom edge (column {x + 1})."; return false; }
                if (!walls.Contains(new GridPoint(x, height - 1))) { error = $"Board is not enclosed by walls along the top edge (column {x + 1})."; return false; }
            }
            for (int y = 0; y < height; y++)
            {
                if (!walls.Contains(new GridPoint(0, y))) { error = $"Board is not enclosed by walls along the left edge (row {height - y})."; return false; }
                if (!walls.Contains(new GridPoint(width - 1, y))) { error = $"Board is not enclosed by walls along the right edge (row {height - y})."; return false; }
            }

            try { definition = new LevelDefinition(width, height, walls, goals, player, boxes); return true; }
            catch (ArgumentException exception) { error = exception.Message; return false; }
        }

        public static LevelDefinition Parse(string text)
        {
            if (TryParse(text, out LevelDefinition definition, out string error)) return definition;
            throw new FormatException(error);
        }
    }
}
