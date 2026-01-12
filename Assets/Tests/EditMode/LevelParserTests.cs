using System.Collections.Generic;
using NUnit.Framework;
using SokobanMini.Core;

namespace SokobanMini.Tests
{
    public class LevelParserTests
    {
        [Test]
        public void ParsesValidLevel()
        {
            List<string> lines = new List<string>
            {
                "#####",
                "#P.G#",
                "#B..#",
                "#####"
            };

            bool result = LevelParser.TryParse(lines, "Test", out LevelData level, out string error);
            Assert.IsTrue(result, error);
            Assert.AreEqual(5, level.Width);
            Assert.AreEqual(4, level.Height);
        }

        [Test]
        public void RejectsNonRectangularLevel()
        {
            List<string> lines = new List<string>
            {
                "#####",
                "#P.G#",
                "#B.#",
                "#####"
            };

            bool result = LevelParser.TryParse(lines, "Test", out _, out string error);
            Assert.IsFalse(result);
            Assert.IsTrue(error.Contains("rectangular"));
        }
    }
}
