namespace Vifaa.Core.Tests.Unit;

[Trait("Category", "Unit")]
public class RetryOptionsTests {
    [Fact]
    public void ThePresetsAreValid() {
        RetryOptions.Default.Validate();
        RetryOptions.Aggressive.Validate();
        Assert.False(RetryOptions.None.Enabled);
        Assert.NotSame(RetryOptions.Default, RetryOptions.Default);
    }

    [Theory]
    [InlineData(-1, 1, 2)]
    [InlineData(3, -1, 2)]
    [InlineData(3, 5, 2)]
    public void ImpossibleLimitsAreRejected(int attempts, int initialSeconds, int maxSeconds) {
        var retry = new RetryOptions {
            MaxRetryAttempts = attempts,
            InitialDelay = TimeSpan.FromSeconds(initialSeconds),
            MaxDelay = TimeSpan.FromSeconds(maxSeconds)
        };

        Assert.Throws<ArgumentException>(retry.Validate);
    }
}
