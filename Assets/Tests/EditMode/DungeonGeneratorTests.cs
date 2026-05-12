using NUnit.Framework;
using Project.Systems.LevelGen;
using UnityEngine;

namespace Project.Tests.EditMode
{
    public class DungeonGeneratorTests
    {
        private DungeonGenerationSettings _settings;
        private DungeonGenerator _gen;

        [SetUp]
        public void SetUp()
        {
            _settings = ScriptableObject.CreateInstance<DungeonGenerationSettings>();
            _gen = new DungeonGenerator(_settings);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_settings);

        [Test]
        public void Generate_SameSeed_ProducesIdenticalGrid()
        {
            // Determinism guarantees the seed-only save strategy works — if this ever fails,
            // saves break.
            var a = _gen.Generate(42);
            var b = _gen.Generate(42);

            Assert.AreEqual(a.Map.Width, b.Map.Width);
            Assert.AreEqual(a.Map.Height, b.Map.Height);
            for (int y = 0; y < a.Map.Height; y++)
                for (int x = 0; x < a.Map.Width; x++)
                    Assert.AreEqual(a.Map.Get(x, y), b.Map.Get(x, y), $"Mismatch at ({x},{y})");
        }

        [Test]
        public void Generate_DifferentSeeds_ProduceDifferentGrids()
        {
            var a = _gen.Generate(1);
            var b = _gen.Generate(2);

            bool anyDifferent = false;
            for (int y = 0; y < a.Map.Height && !anyDifferent; y++)
                for (int x = 0; x < a.Map.Width && !anyDifferent; x++)
                    if (a.Map.Get(x, y) != b.Map.Get(x, y)) anyDifferent = true;

            Assert.IsTrue(anyDifferent, "Different seeds should produce different dungeons.");
        }

        [Test]
        public void Generate_AlwaysProducesAtLeastOneRoom()
        {
            var r = _gen.Generate(999);
            Assert.IsTrue(r.Rooms.Count >= 1);
        }
    }
}
