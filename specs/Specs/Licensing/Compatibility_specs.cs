using DotNetProjectFile.Licensing;
using System.Collections.Immutable;

namespace Licensing.Compatibility_specs;

public class Is
{
    private static readonly ImmutableArray<LicenseExpression> All = Licenses.All;
    private static readonly ImmutableArray<PermissiveLicense> Permissive = [.. All.OfType<PermissiveLicense>()];
    private static readonly ImmutableArray<CopyLeftLicense> CopyLeft = [.. All.OfType<CopyLeftLicense>()];
    private static readonly ImmutableArray<PropietaryLicense> Propietary = [.. All.OfType<PropietaryLicense>()];

    public sealed class Compatible
    {
        [Test]
        [MethodDataSource(typeof(Is), nameof(All))]
        public void Any_with_self(LicenseExpression license)
            => license.CompatibleWith(license).Should().BeTrue();

        [Test]
        [MethodDataSource(typeof(Is), nameof(All))]
        public void Any_with_self_reparsed(LicenseExpression license)
            => license.CompatibleWith(license.Expression).Should().BeTrue();

        [Test]
        [MethodDataSource(typeof(Is), nameof(Permissive))]
        public void Permissive_with_all(LicenseExpression permissive)
        {
            foreach (var other in All)
            {
                permissive.CompatibleWith(other).Should().BeTrue();
            }
        }
    }

    public sealed class Not_compatible
    {
        [Test]
        [MethodDataSource(typeof(Is), nameof(CopyLeft))]
        public void Copy_left_with_permissive(LicenseExpression copyLeft)
        {
            foreach (var other in Permissive)
            {
                copyLeft.CompatibleWith(other).Should().BeFalse();
            }
        }

        [Test]
        [MethodDataSource(typeof(Is), nameof(CopyLeft))]
        public void Copy_left_with_propietary(LicenseExpression copyLeft)
        {
            foreach (var other in Propietary)
            {
                copyLeft.CompatibleWith(other).Should().BeFalse();
            }
        }

        [Test]
        [MethodDataSource(typeof(Is), nameof(CopyLeft))]
        public void Copy_left_with_unknown(LicenseExpression copyLeft)
            => copyLeft.CompatibleWith(Licenses.Unknown).Should().BeFalse();
    }

    [Test]
    [Arguments("GPL-3.0", "GPL-3.0-only", true)]
    [Arguments("GPL-3.0+", "GPL-3.0-only", true)]
    [Arguments("GPL-3.0-only", "GPL-3.0", true)]
    [Arguments("GPL-3.0-only", "GPL-3.0+", false)]
    [Arguments("GPL-1.0+", "GPL-3.0+", true)]
    [Arguments("GPL-2.0+", "GPL-3.0+", true)]
    [Arguments("GPL-3.0+", "GPL-3.0+", true)]
    [Arguments("GPL-3.0+", "GPL-1.0+", false)]
    [Arguments("GPL-3.0", "AGPL-3.0", true)] // GPL3 clause 13
    [Arguments("AGPL-3.0", "GPL-3.0", false)]
    [Arguments("NET_Library_EULA_ENU", "MIT", true)]
    public void Compatiblity(string dependency, string target, bool expectedCompatibility)
    {
        var dep = Licenses.FromExpression(dependency);
        var tar = Licenses.FromExpression(target);

        dep.CompatibleWith(tar).Should().Be(expectedCompatibility);
    }
}
