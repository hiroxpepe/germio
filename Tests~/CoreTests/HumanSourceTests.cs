// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace Germio.Tests.Core {
    /// <summary>
    /// Reads the text of `Scripts/Players/Human.cs` and `Scripts/PlayTraceDriver.cs` (germio
    /// TASK-115), since those files need Unity to be built. A real run on the PC checks the rest.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class HumanSourceTests {
#nullable enable

        static readonly string SCRIPTS_DIR = Path.GetFullPath(
            Path.Combine(TestContext.CurrentContext.TestDirectory,
                         "../../../../../Scripts"));

        string _text = "";

        [SetUp]
        public void SetUp() {
            _text = File.ReadAllText(path: Path.Combine(SCRIPTS_DIR, "Players", "Human.cs"));
        }

        [Test, Description("The height of some frames before does not say what a landing is")]
        public void Human_DoesNotLookAtTheHeightBefore() {
            Assert.That(_text.Contains("isUpOrDown"), Is.False);
        }

        [Test, Description("The state of the ground is given in one place, from the FootState")]
        public void Human_GivesTheGroundInOnePlace() {
            MatchCollection given = Regex.Matches(_text, @"DoUpdate\.Grounded\s*=[^=][^;]*;");
            Assert.That(given.Count, Is.EqualTo(1));
            Assert.That(given[0].Value, Is.EqualTo("DoUpdate.Grounded = _foot.Grounded;"));
        }

        [Test, Description("The step of the FootState comes before the first push of the body")]
        public void Human_StepsBeforeTheFirstPush() {
            int step = _text.IndexOf("_foot.Step(");
            Assert.That(step, Is.GreaterThanOrEqualTo(0), "_foot.Step( is not found");
            Assert.That(step, Is.LessThan(_text.IndexOf("rb.AddForce(")));
            Assert.That(_text.Contains("_foot.Leap()"), Is.True, "_foot.Leap() is not found");
        }

        [Test, Description("The kind of a piece is read by name at the first touch only")]
        public void Human_ReadsNoNameWhileATouchGoesOn() {
            Match stay = Regex.Match(_text, @"OnCollisionStayAsObservable\(\)(?:(?!AddTo)[\s\S])*?takeTouch\((?:(?!AddTo)[\s\S])*?AddTo");
            Assert.That(stay.Success, Is.True, "no stream of a touch that goes on calls takeTouch(");
            Assert.That(stay.Value.Contains("Like("), Is.False);
        }

        [TestCase("Like("), TestCase(".name"), TestCase("Observable.Timer("), TestCase("HashSet")]
        [Description("Nothing that makes memory is in a touch or in the stop of a jump (TASK-113)")]
        public void Human_MakesNothingInATouchOrAStop(string word) {
            Assert.That(_text.Contains(word), Is.False, word);
        }

        [Test, Description("The stop of a jump comes before the position of the frame is kept, as it did with the timer (TASK-113)")]
        public void Human_StopsAJumpBeforeThePositionIsKept() {
            int stop = _text.IndexOf("_stops.TryEnd(");
            Assert.That(stop, Is.GreaterThanOrEqualTo(0), "_stops.TryEnd( is not found");
            Assert.That(stop, Is.LessThan(_text.IndexOf("cashPreviousPosition();")));
            Assert.That(_text.Contains("DelayLine _stops = new(seconds: 0.05f"), Is.True, "the time is not 0.05 seconds");
        }

        [Test, Description("The names are read before the first touch (TASK-113)")]
        public void Human_ReadsTheNamesBeforeTheFirstTouch() {
            int read = _text.IndexOf("PieceBook.ReadAll()");
            Assert.That(read, Is.GreaterThanOrEqualTo(0), "PieceBook.ReadAll() is not found");
            Assert.That(read, Is.LessThan(_text.IndexOf("OnCollisionEnterAsObservable()")));
        }

        [Test, Description("The trace of a check is read when it is there, so the trace of the master stays")]
        public void PlayTraceDriver_ReadsTheTraceOfACheckFirst() {
            string driver = File.ReadAllText(path: Path.Combine(SCRIPTS_DIR, "PlayTraceDriver.cs"));
            int check = driver.IndexOf("\"germio_check_\"");
            int master = driver.IndexOf("\"germio_master_\"");
            Assert.That(check, Is.GreaterThanOrEqualTo(0), "the file of a check is not read");
            Assert.That(master, Is.GreaterThan(check));
        }
    }
}
