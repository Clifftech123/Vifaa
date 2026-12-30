namespace Vifaa.Core.Tests.Unit;

[Trait("Category", "Unit")]
public class VifaaRetryOptionsTests {
    [Fact]
    public void ThePresetsAreValid() {
        VifaaRetryOptions.Default.Validate();
        VifaaRetryOptions.Aggressive.Validate();
        Assert.False(VifaaRetryOptions.None.Enabled);
        Assert.NotSame(VifaaRetryOptions.Default, VifaaRetryOptions.Default);
    }

    [Theory]
    [InlineData(-1, 1, 2)]
    [InlineData(3, -1, 2)]
    [InlineData(3, 5, 2)]
    public void ImpossibleLimitsAreRejected(int attempts, int initialSeconds, int maxSeconds) {
        var retry = new VifaaRetryOptions {
            MaxRetryAttempts = attempts,
            InitialDelay = TimeSpan.FromSeconds(initialSeconds),
            MaxDelay = TimeSpan.FromSeconds(maxSeconds)
        };

        Assert.Throws<ArgumentException>(retry.Validate);
    }
}
