using DotNetProjectFile.Licensing;
using System.Collections.Immutable;

namespace Licensing.Design_specs;

public class Is_defined
{
    private static readonly ImmutableArray<string> DeprecatedExpressions =
    [
        .. Licenses.All
        .OfType<SingleLicense>()
        .SelectMany(l => l.Deprecated)
        .Distinct()
    ];

    private static readonly ImmutableArray<string> CompatibleExpressions =
    [
        .. Licenses.All
        .OfType<CopyLeftLicense>()
        .SelectMany(l => l.Compatibilities)
        .Distinct()
    ];

    private static readonly ImmutableArray<string> BaseExpressions =
    [
        .. Licenses.All
        .OfType<SingleLicense>()
        .Select(l => l.BaseLicense)
        .OfType<string>()
        .Distinct()
    ];

    [Test]
    [MethodDataSource(nameof(DeprecatedExpressions))]
    public void Deprecated(string expressionName)
        => Licenses.FromExpression(expressionName).Should().NotBe(Licenses.Unknown);

    [Test]
    [MethodDataSource(nameof(CompatibleExpressions))]
    public void Compatibilities(string expressionName)
        => Licenses.FromExpression(expressionName).Should().NotBe(Licenses.Unknown);

    [Test]
    [MethodDataSource(nameof(BaseExpressions))]
    public void BaseLicenses(string expressionName)
        => Licenses.FromExpression(expressionName).Should().NotBe(Licenses.Unknown);
}
