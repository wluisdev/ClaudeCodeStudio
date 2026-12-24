using ClaudeStudioShared;
using Xunit;

namespace ClaudeStudioTests;

public class PricingTests
{
    [Fact]
    public void Calculate_sonnet5_exact_match_uses_sonnet_rate()
    {
        Assert.Equal(3m, Pricing.Calculate("claude-sonnet-5", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_sonnet46_exact_match_uses_sonnet_rate()
    {
        Assert.Equal(3m, Pricing.Calculate("claude-sonnet-4-6", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_opus48_exact_match_uses_opus_rate()
    {
        Assert.Equal(5m, Pricing.Calculate("claude-opus-4-8", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_fable5_exact_match_uses_fable_rate()
    {
        Assert.Equal(10m, Pricing.Calculate("claude-fable-5", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_mythos5_exact_match_uses_mythos_rate()
    {
        Assert.Equal(10m, Pricing.Calculate("claude-mythos-5", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_haiku45_exact_match_uses_haiku_rate()
    {
        Assert.Equal(1m, Pricing.Calculate("claude-haiku-4-5", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_opus5_exact_match_uses_opus5_rate()
    {
        Assert.Equal(5m, Pricing.Calculate("claude-opus-5", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_opus55_input_uses_its_own_rate_not_opus5()
    {
        // Regression: "claude-opus-5-5" starts with "claude-opus-5", so a
        // first-match scan would bill it at Opus 5's $5. Longest-prefix wins → $4.
        Assert.Equal(4m, Pricing.Calculate("claude-opus-5-5", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_opus55_output_uses_its_own_rate()
    {
        Assert.Equal(20m, Pricing.Calculate("claude-opus-5-5", 0, 1_000_000, 0, 0, 0));
    }

    [Fact]
    public void Calculate_opus55_cache_read_is_five_percent_not_ten()
    {
        // Opus 5.5 cache read is $0.20/1M, not input * 0.10 ($0.40).
        Assert.Equal(0.20m, Pricing.Calculate("claude-opus-5-5", 0, 0, 1_000_000, 0, 0));
    }

    [Fact]
    public void Calculate_opus5_dated_suffix_still_resolves_to_opus5()
    {
        // A dated Opus 5 must not be captured by the Opus 5.5 entry.
        Assert.Equal(5m, Pricing.Calculate("claude-opus-5-20260401", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_fable51_exact_match_uses_fable_rate()
    {
        Assert.Equal(10m, Pricing.Calculate("claude-fable-5-1", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_fable51_cache_read_is_lower_than_fable5()
    {
        // Fable 5.1 cache read is $0.25/1M, not input * 0.10 ($1.00).
        Assert.Equal(0.25m, Pricing.Calculate("claude-fable-5-1", 0, 0, 1_000_000, 0, 0));
    }

    [Fact]
    public void Calculate_sonnet55_input_uses_its_own_rate_not_sonnet5()
    {
        // Regression: "claude-sonnet-5-5" starts with "claude-sonnet-5", so a
        // first-match scan would bill it at Sonnet 5's $3. Longest-prefix wins → $2.
        Assert.Equal(2m, Pricing.Calculate("claude-sonnet-5-5", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_sonnet55_output_uses_its_own_rate()
    {
        Assert.Equal(10m, Pricing.Calculate("claude-sonnet-5-5", 0, 1_000_000, 0, 0, 0));
    }

    [Fact]
    public void Calculate_sonnet55_cache_read_is_five_percent_not_ten()
    {
        // Sonnet 5.5 cache read is $0.10/1M, not input * 0.10 ($0.20).
        Assert.Equal(0.10m, Pricing.Calculate("claude-sonnet-5-5", 0, 0, 1_000_000, 0, 0));
    }

    // ---- 1.1.13: Opus 5.6 / Sonnet 5.6 ----
    // Without their own entries both fell to the shorter "claude-opus-5" /
    // "claude-sonnet-5" prefix and were billed as Opus 5 ($5) / Sonnet 5 ($3).

    [Theory]
    [InlineData("claude-opus-5-6", 4, 20, 0.20)]
    [InlineData("claude-sonnet-5-6", 2, 10, 0.10)]
    public void Calculate_56_models_use_their_own_rates(string model, double input, double output, double cacheRead)
    {
        Assert.Equal((decimal)input, Pricing.Calculate(model, 1_000_000, 0, 0, 0, 0));
        Assert.Equal((decimal)output, Pricing.Calculate(model, 0, 1_000_000, 0, 0, 0));
        Assert.Equal((decimal)cacheRead, Pricing.Calculate(model, 0, 0, 1_000_000, 0, 0));
    }

    [Fact]
    public void Calculate_56_models_are_not_billed_as_their_shorter_prefix()
    {
        Assert.NotEqual(Pricing.Calculate("claude-opus-5", 1_000_000, 0, 0, 0, 0),
                        Pricing.Calculate("claude-opus-5-6", 1_000_000, 0, 0, 0, 0));
        Assert.NotEqual(Pricing.Calculate("claude-sonnet-5", 1_000_000, 0, 0, 0, 0),
                        Pricing.Calculate("claude-sonnet-5-6", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_sonnet5_dated_suffix_still_resolves_to_sonnet5()
    {
        // A dated Sonnet 5 must not be captured by the Sonnet 5.5 entry.
        Assert.Equal(3m, Pricing.Calculate("claude-sonnet-5-20260401", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_fable52_input_uses_its_own_rate_not_fable51()
    {
        // Regression: "claude-fable-5-2" starts with "claude-fable-5", so a
        // first-match scan would bill it at Fable 5's $10. Longest-prefix wins → $8.
        Assert.Equal(8m, Pricing.Calculate("claude-fable-5-2", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_fable52_output_uses_its_own_rate()
    {
        Assert.Equal(40m, Pricing.Calculate("claude-fable-5-2", 0, 1_000_000, 0, 0, 0));
    }

    [Fact]
    public void Calculate_fable52_cache_read_is_lower_than_fable5()
    {
        // Fable 5.2 cache read is $0.20/1M, not input * 0.10 ($0.80).
        Assert.Equal(0.20m, Pricing.Calculate("claude-fable-5-2", 0, 0, 1_000_000, 0, 0));
    }

    [Fact]
    public void Calculate_output_tokens_priced_at_output_rate()
    {
        Assert.Equal(15m, Pricing.Calculate("claude-sonnet-5", 0, 1_000_000, 0, 0, 0));
    }

    [Fact]
    public void Calculate_versioned_model_suffix_still_matches_via_StartsWith()
    {
        Assert.Equal(3m, Pricing.Calculate("claude-sonnet-5-20260101", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_model_name_is_case_insensitive()
    {
        Assert.Equal(3m, Pricing.Calculate("CLAUDE-SONNET-5", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_unknown_model_containing_fable_falls_back_to_fable_rate()
    {
        Assert.Equal(10m, Pricing.Calculate("some-custom-fable-variant", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_unknown_model_containing_mythos_falls_back_to_mythos_rate()
    {
        Assert.Equal(10m, Pricing.Calculate("internal-mythos-preview", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_unknown_model_containing_opus_falls_back_to_opus_rate()
    {
        Assert.Equal(5m, Pricing.Calculate("opus-mini-preview", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_unknown_model_containing_haiku_falls_back_to_haiku_rate()
    {
        Assert.Equal(1m, Pricing.Calculate("haiku-lite", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_completely_unrecognized_model_falls_back_to_sonnet_default()
    {
        Assert.Equal(3m, Pricing.Calculate("gpt-4", 1_000_000, 0, 0, 0, 0));
    }

    [Fact]
    public void Calculate_cache_read_tokens_priced_at_10_percent_of_input_rate()
    {
        Assert.Equal(0.3m, Pricing.Calculate("claude-sonnet-5", 0, 0, 1_000_000, 0, 0));
    }

    [Fact]
    public void Calculate_cache_5m_tokens_priced_at_125_percent_of_input_rate()
    {
        Assert.Equal(3.75m, Pricing.Calculate("claude-sonnet-5", 0, 0, 0, 1_000_000, 0));
    }

    [Fact]
    public void Calculate_cache_1h_tokens_priced_at_200_percent_of_input_rate()
    {
        Assert.Equal(6m, Pricing.Calculate("claude-sonnet-5", 0, 0, 0, 0, 1_000_000));
    }

    [Fact]
    public void Calculate_all_token_types_combined_end_to_end()
    {
        // sonnet-5: input=100000*3 + output=20000*15 + cacheRead=50000*0.3
        // + cache5m=10000*3.75 + cache1h=5000*6, all /1_000_000.
        Assert.Equal(0.6825m, Pricing.Calculate("claude-sonnet-5", 100000, 20000, 50000, 10000, 5000));
    }

    [Fact]
    public void Calculate_zero_tokens_returns_zero_cost()
    {
        Assert.Equal(0m, Pricing.Calculate("claude-sonnet-5", 0, 0, 0, 0, 0));
    }
}
