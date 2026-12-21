using Soenneker.Validators.Phone.Possible.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Validators.Phone.Possible.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class PhonePossibleValidatorTests : HostedUnitTest
{
    private readonly IPhonePossibleValidator _validator;

    public PhonePossibleValidatorTests(Host host) : base(host)
    {
        _validator = Resolve<IPhonePossibleValidator>(true);
    }

    [Test]
    public void Default()
    {

    }

    [Test]
    public async System.Threading.Tasks.ValueTask Validate_handles_parse_failure_and_region(System.Threading.CancellationToken cancellationToken)
    {
        await Assert.That(await _validator.Validate("not a number", "US", cancellationToken)).IsEqualTo((bool?)false);
        await Assert.That(await _validator.Validate("+1 202 555 0123", "US", cancellationToken)).IsEqualTo((bool?)true);
        await Assert.That(await _validator.Validate("+1 202 555 0123", "GB", cancellationToken)).IsEqualTo((bool?)false);
    }
}
