using System.Collections.Generic;
using NUnit.Framework;
using Sokoban.Core;
using Sokoban.Levels;

namespace Sokoban.Tests
{
    public sealed class CoreLogicTests
    {
        [Test]
        public void LevelDefinition_MismatchedEntityCounts_RejectsLevel()
        {
            Assert.Throws<System.ArgumentException>(() => new LevelDefinition(
                5, 5, PerimeterWalls(), new[] { new GridPoint(2, 2) }, new GridPoint(1, 1),
                new[] { new GridPoint(2, 1), new GridPoint(3, 1) }));
        }

        [Test]
        public void LevelDefinition_DuplicateEntityOccupancy_RejectsLevel()
        {
            Assert.Throws<System.ArgumentException>(() => new LevelDefinition(
                5, 5, PerimeterWalls(), new[] { new GridPoint(2, 2) }, new GridPoint(1, 1),
                new[] { new GridPoint(1, 1) }));
        }

        [Test]
        public void LevelDefinition_EntityOnWallOrOutsideBoard_RejectsLevel()
        {
            Assert.Throws<System.ArgumentException>(() => new LevelDefinition(
                5, 5, PerimeterWalls(), new[] { new GridPoint(2, 2) }, new GridPoint(0, 1),
                new[] { new GridPoint(2, 1) }));
            Assert.Throws<System.ArgumentException>(() => new LevelDefinition(
                5, 5, PerimeterWalls(), new[] { new GridPoint(2, 2) }, new GridPoint(-1, 1),
                new[] { new GridPoint(2, 1) }));
        }

        [Test]
        public void Parse_ValidSymbolsAndCombinedTiles_ReturnsDefinition()
        {
            LevelDefinition level = LevelParser.Parse("#####\n#+*$#\n#   #\n#####\n");
            Assert.AreEqual(5, level.Width);
            Assert.AreEqual(4, level.Height);
            Assert.AreEqual(2, level.Goals.Count);
            Assert.AreEqual(2, level.BoxStarts.Count);
            Assert.AreEqual(new GridPoint(1, 2), level.PlayerStart);
        }

        [TestCase("#####\n#   #\n# $.#\n#####", "player")]
        [TestCase("#####\n#@@ #\n# $.#\n#####", "player")]
        [TestCase("#####\n#@$$#\n# . #\n#####", "box")]
        [TestCase("#####\n#@x.#\n# $ #\n#####", "Unsupported symbol")]
        [TestCase("#####\n#@$.#", "enclosed")]
        public void Parse_MalformedText_ReturnsUsefulError(string text, string expected)
        {
            Assert.IsFalse(LevelParser.TryParse(text, out LevelDefinition _, out string error));
            StringAssert.Contains(expected, error);
        }

        [Test]
        public void Move_NormalStep_AdvancesOneCellAndCountsMove()
        {
            var session = new GameSession(LevelParser.Parse("#####\n#@ $.#\n#####"));
            MoveResult result = session.Move(MoveDirection.Right);
            Assert.AreEqual(MoveStatus.Moved, result.Status);
            Assert.AreEqual(new GridPoint(2, 1), session.State.PlayerPosition);
            Assert.AreEqual(1, session.State.MoveCount);
            Assert.AreEqual(0, session.State.PushCount);
        }

        [Test]
        public void Move_WallBlocked_DoesNotChangeState()
        {
            var session = new GameSession(LevelParser.Parse("#####\n#@$.#\n#####"));
            GridState before = session.State;
            MoveResult result = session.Move(MoveDirection.Left);
            Assert.AreEqual(MoveStatus.BlockedByWall, result.Status);
            Assert.AreSame(before, session.State);
            Assert.AreEqual(0, session.State.MoveCount);
            Assert.IsFalse(session.Undo());
        }

        [Test]
        public void Move_BoxPush_AdvancesPlayerAndBoxAndCountsPush()
        {
            var session = new GameSession(LevelParser.Parse("#####\n#@$.#\n#####"));
            MoveResult result = session.Move(MoveDirection.Right);
            Assert.AreEqual(MoveStatus.Pushed, result.Status);
            Assert.AreEqual(new GridPoint(2, 1), session.State.PlayerPosition);
            Assert.AreEqual(new GridPoint(3, 1), session.State.BoxPositions[0]);
            Assert.AreEqual(1, session.State.MoveCount);
            Assert.AreEqual(1, session.State.PushCount);
            Assert.IsTrue(result.IsWin);
        }

        [Test]
        public void Move_BoxBlockedByWallOrAnotherBox_DoesNotChangeState()
        {
            var wallSession = new GameSession(LevelParser.Parse("#####\n#@$##\n# . #\n#####"));
            GridState beforeWall = wallSession.State;
            Assert.AreEqual(MoveStatus.BlockedByWall, wallSession.Move(MoveDirection.Right).Status);
            Assert.AreSame(beforeWall, wallSession.State);

            var boxSession = new GameSession(LevelParser.Parse("######\n#@$$.#\n# .  #\n######"));
            GridState beforeBox = boxSession.State;
            Assert.AreEqual(MoveStatus.BlockedByBox, boxSession.Move(MoveDirection.Right).Status);
            Assert.AreSame(beforeBox, boxSession.State);
        }

        [Test]
        public void Undo_AfterMoveAndPush_RestoresPositionsAndBothCounters()
        {
            var session = new GameSession(LevelParser.Parse("######\n#@ $.#\n######"));
            GridState initial = session.State;
            session.Move(MoveDirection.Right);
            session.Move(MoveDirection.Right);
            Assert.AreEqual(2, session.State.MoveCount);
            Assert.AreEqual(1, session.State.PushCount);
            Assert.IsTrue(session.Undo());
            Assert.AreEqual(new GridPoint(2, 1), session.State.PlayerPosition);
            Assert.AreEqual(0, session.State.PushCount);
            Assert.IsTrue(session.Undo());
            Assert.IsTrue(initial.ContentEquals(session.State));
            Assert.IsFalse(session.Undo());
        }

        [Test]
        public void Restart_AfterMoves_RestoresInitialStateAndClearsHistory()
        {
            var session = new GameSession(LevelParser.Parse("######\n#@ $.#\n######"));
            GridState initial = session.State;
            session.Move(MoveDirection.Right);
            session.Move(MoveDirection.Right);
            session.Restart();
            Assert.IsTrue(initial.ContentEquals(session.State));
            Assert.IsFalse(session.Undo());
        }

        [Test]
        public void Move_RepeatedIdenticalInputs_ProduceDeterministicStates()
        {
            LevelDefinition level = LevelParser.Parse("######\n#@ $.#\n######");
            var first = new GameSession(level);
            var second = new GameSession(level);
            first.Move(MoveDirection.Right); second.Move(MoveDirection.Right);
            first.Move(MoveDirection.Right); second.Move(MoveDirection.Right);
            Assert.IsTrue(first.State.ContentEquals(second.State));
        }

        private static IEnumerable<GridPoint> PerimeterWalls()
        {
            for (int x = 0; x < 5; x++)
            {
                yield return new GridPoint(x, 0);
                yield return new GridPoint(x, 4);
            }
            for (int y = 1; y < 4; y++)
            {
                yield return new GridPoint(0, y);
                yield return new GridPoint(4, y);
            }
        }
    }
}
