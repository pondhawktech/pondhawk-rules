// Copyright (c) Pond Hawk Technologies Inc. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Pondhawk.Rules.Factory;
using Pondhawk.Rules.Validators;
using Shouldly;
using Xunit;

namespace Pondhawk.Rules.Tests;

public class NullableValidatorTests
{

    private sealed class Patch
    {
        public int? Minutes { get; set; }
        public double? Ratio { get; set; }
        public float? Factor { get; set; }
        public decimal? Price { get; set; }
        public DateTime? Due { get; set; }
        public Guid? Key { get; set; }
        public int Limit { get; set; } = 10;
    }

    private static bool IsValid<TType>(Patch patch, System.Linq.Expressions.Expression<Func<Patch, TType>> property, Action<IValidator<Patch, TType>> define)
    {
        var ruleSet = new RuleSet();
        define(ruleSet.AddValidation<Patch>("test").Assert(property));
        return ruleSet.Validate(patch).IsValid;
    }

    public static TheoryData<string, Action<IValidator<PatchCommand, int?>>, int, int> Checks => new()
    {
        { "IsNotZero", v => v.IsNotZero(), 1, 0 },
        { "IsZero", v => v.IsZero(), 0, 1 },
        { "IsEqual", v => v.IsEqual(5), 5, 6 },
        { "IsEqual extractor", v => v.IsEqual(p => p.Limit), 10, 9 },
        { "IsNotEqual", v => v.IsNotEqual(5), 6, 5 },
        { "IsNotEqual extractor", v => v.IsNotEqual(p => p.Limit), 9, 10 },
        { "IsGreaterThan", v => v.IsGreaterThan(0), 1, 0 },
        { "IsGreaterThan extractor", v => v.IsGreaterThan(p => p.Limit), 11, 10 },
        { "IsLessThan", v => v.IsLessThan(5), 4, 5 },
        { "IsLessThan extractor", v => v.IsLessThan(p => p.Limit), 9, 10 },
        { "IsGreaterThanOrEqual", v => v.IsGreaterThanOrEqual(5), 5, 4 },
        { "IsGreaterThanOrEqual extractor", v => v.IsGreaterThanOrEqual(p => p.Limit), 10, 9 },
        { "IsLessThanOrEqual", v => v.IsLessThanOrEqual(5), 5, 6 },
        { "IsLessThanOrEqual extractor", v => v.IsLessThanOrEqual(p => p.Limit), 10, 11 },
        { "IsBetween", v => v.IsBetween(1, 5), 5, 6 },
        { "IsBetween extractor", v => v.IsBetween(p => 1, p => p.Limit), 10, 11 },
        { "IsNotBetween", v => v.IsNotBetween(1, 5), 6, 5 },
        { "IsNotBetween extractor", v => v.IsNotBetween(p => 1, p => p.Limit), 11, 10 },
        { "IsExclusiveBetween", v => v.IsExclusiveBetween(1, 5), 4, 5 },
        { "IsExclusiveBetween extractor", v => v.IsExclusiveBetween(p => 1, p => p.Limit), 9, 10 },
        { "IsIn", v => v.IsIn(1, 2), 2, 3 },
        { "IsNotIn", v => v.IsNotIn(1, 2), 3, 2 },
        { "IsPositive", v => v.IsPositive(), 1, 0 },
        { "IsNegative", v => v.IsNegative(), -1, 0 },
        { "IsNonNegative", v => v.IsNonNegative(), 0, -1 },
        { "IsNonPositive", v => v.IsNonPositive(), 0, 1 },
    };

    public sealed class PatchCommand
    {
        public int? Minutes { get; set; }
        public int Limit { get; set; } = 10;
    }

    [Theory]
    [MemberData(nameof(Checks))]
    public void Check_PassesForNull_AndChecksSetValue(string name, Action<IValidator<PatchCommand, int?>> define, int good, int bad)
    {
        var ruleSet = new RuleSet();
        define(ruleSet.AddValidation<PatchCommand>(name).Assert(p => p.Minutes));

        ruleSet.Validate(new PatchCommand { Minutes = null }).IsValid.ShouldBeTrue($"{name}: null");
        ruleSet.Validate(new PatchCommand { Minutes = good }).IsValid.ShouldBeTrue($"{name}: {good}");
        ruleSet.Validate(new PatchCommand { Minutes = bad }).IsValid.ShouldBeFalse($"{name}: {bad}");
    }

    [Fact]
    public void Required_FailsForNull_AndAcceptsZero()
    {
        IsValid(new Patch(), p => p.Minutes, v => v.Required()).ShouldBeFalse();
        IsValid(new Patch { Minutes = 0 }, p => p.Minutes, v => v.Required()).ShouldBeTrue();
        IsValid(new Patch(), p => p.Key, v => v.Required()).ShouldBeFalse();
        IsValid(new Patch { Key = Guid.NewGuid() }, p => p.Key, v => v.Required()).ShouldBeTrue();
    }

    [Fact]
    public void FloatingPoint_UsesToleranceAndPassesForNull()
    {
        IsValid(new Patch { Ratio = 0.1 + 0.2 }, p => p.Ratio, v => v.IsEqual(0.3)).ShouldBeTrue();
        IsValid(new Patch { Ratio = 0.1 + 0.2 }, p => p.Ratio, v => v.IsNotEqual(0.3)).ShouldBeFalse();
        IsValid(new Patch { Ratio = 0.1 + 0.2 }, p => p.Ratio, v => v.IsIn(0.3)).ShouldBeTrue();
        IsValid(new Patch { Factor = 0.1f + 0.2f }, p => p.Factor, v => v.IsNotIn(0.3f)).ShouldBeFalse();
        IsValid(new Patch(), p => p.Ratio, v => v.IsEqual(0.3)).ShouldBeTrue();
        IsValid(new Patch(), p => p.Factor, v => v.IsIn(0.3f)).ShouldBeTrue();
    }

    [Fact]
    public void HasPrecision_PassesForNull_AndChecksSetValue()
    {
        IsValid(new Patch(), p => p.Price, v => v.HasPrecision(4, 2)).ShouldBeTrue();
        IsValid(new Patch { Price = 12.34m }, p => p.Price, v => v.HasPrecision(4, 2)).ShouldBeTrue();
        IsValid(new Patch { Price = 12.345m }, p => p.Price, v => v.HasPrecision(4, 2)).ShouldBeFalse();
    }

    [Fact]
    public void DateTime_PassesForNull_AndChecksSetValue()
    {
        var limit = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        IsValid(new Patch(), p => p.Due, v => v.IsGreaterThan(limit)).ShouldBeTrue();
        IsValid(new Patch { Due = limit.AddDays(1) }, p => p.Due, v => v.IsGreaterThan(limit)).ShouldBeTrue();
        IsValid(new Patch { Due = limit }, p => p.Due, v => v.IsGreaterThan(limit)).ShouldBeFalse();
    }

}
