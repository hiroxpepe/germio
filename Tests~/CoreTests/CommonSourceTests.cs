// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace Germio.Tests.Core {
    /// <summary>
    /// Reads the text of <c>Common.cs</c>. A block that no hand takes up does nothing in a step, so it
    /// begins nothing. A level has hundreds of such blocks.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class CommonSourceTests {
        static readonly string FILE = Path.GetFullPath(path: Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../Scripts/Levels/Common.cs"));

        [Test]
        public void Start_EndsBeforeItsStreams_WhenTheBlockIsNotTakenUp() {
            string text = File.ReadAllText(path: FILE);
            int start = text.IndexOf(value: "protected void Start()");
            int first = text.IndexOf(value: "FixedUpdateAsObservable()", startIndex: start);
            string head = text.Substring(startIndex: start, length: first - start);
            Assert.That(Regex.IsMatch(input: head, pattern: @"if \(!_CAN_HOLD\) \{\s*return;\s*\}"), Is.True);
        }

        [Test]
        public void Start_StillHasItsThreeStreams_ForABlockThatIsTakenUp() {
            string text = File.ReadAllText(path: FILE);
            string rest = text.Substring(startIndex: text.IndexOf(value: "protected void Start()"));
            Assert.That(Regex.Matches(input: rest, pattern: @"FixedUpdateAsObservable\(\)").Count, Is.EqualTo(3));
        }
    }
}
