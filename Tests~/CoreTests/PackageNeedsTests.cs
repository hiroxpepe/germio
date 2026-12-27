// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.IO;
using System.Linq;
using NUnit.Framework;
using Newtonsoft.Json.Linq;

namespace Germio.Tests.Core {

    /// <summary>
    /// Holds package.json and the "What it needs" part of README.md to what the
    /// code truly uses, so a person can bring germio into a new game by them.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PackageNeedsTests {
        #nullable enable

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        static readonly string ROOT = Path.GetFullPath(
            Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../.."));

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Tests

        [Test]
        public void PackageJson_AsksForUnity6_SinceTheCodeUsesLinearVelocity() {
            string human = File.ReadAllText(path: Path.Combine(ROOT, "Scripts/Players/Human.cs"));

            Assert.That(human, Does.Contain("linearVelocity"));
            Assert.That((string?) package()["unity"], Is.EqualTo("6000.0"));
        }

        [TestCase("com.unity.inputsystem")]
        [TestCase("com.unity.ugui")]
        [TestCase("com.unity.modules.unitywebrequest")]
        public void PackageJson_NamesThePackagesOfUnity(string name) {
            Assert.That(package()["dependencies"]![name], Is.Not.Null);
        }

        [Test]
        public void Readme_NamesEveryPartTheCodeRefersTo() {
            var asmdef = JObject.Parse(json: File.ReadAllText(path: Path.Combine(ROOT, "Scripts/Germio.asmdef")));
            var names = asmdef["references"]!.Select(r => (string) r!).Append(element: "Newtonsoft.Json");

            Assert.That(names.Where(name => !needs().Contains(value: $"`{name}`")), Is.Empty);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static JObject package() {
            return JObject.Parse(json: File.ReadAllText(path: Path.Combine(ROOT, "package.json")));
        }

        static string needs() {
            string readme = File.ReadAllText(path: Path.Combine(ROOT, "README.md"));
            int start = readme.IndexOf(value: "### What it needs", comparisonType: System.StringComparison.Ordinal);
            return start < 0 ? string.Empty : readme[start..readme.IndexOf(value: "\n---", startIndex: start, comparisonType: System.StringComparison.Ordinal)];
        }
    }
}
