// Copyright (c) Pond Hawk Technologies Inc. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Pondhawk.Rules.Factory;
using Pondhawk.Rules.Validators;
using Shouldly;
using Xunit;

namespace Pondhawk.Rules.Tests;

public class ValidationCascadeTests
{

    private static RuleSet AddressRules()
    {
        var ruleSet = new RuleSet();
        ruleSet.AddValidation<Address>("city").Assert<string>(a => a.City).Required();
        return ruleSet;
    }

    private static Person WithInvalidAddress(bool active) => new() { IsActive = active, Addresses = [new Address()] };

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Cascade_WithoutCondition_AlwaysFires(bool active)
    {
        var single = AddressRules();
        single.AddValidation<Person>("cascade").Cascade(p => p.Addresses[0]);
        single.Validate(WithInvalidAddress(active)).Violations.Count.ShouldBe(1);

        var all = AddressRules();
        all.AddValidation<Person>("cascade").CascadeAll(p => p.Addresses);
        all.Validate(WithInvalidAddress(active)).Violations.Count.ShouldBe(1);
    }

    [Fact]
    public void Cascade_WithoutCondition_FiresWhenFactHasNoViolations()
    {
        var ruleSet = new RuleSet();
        ruleSet.AddValidation<Person>("cascade").CascadeAll(p => p.Addresses);

        var result = ruleSet.Validate(new Person { Addresses = null });

        result.IsValid.ShouldBeTrue();
        result.Results.TotalFired.ShouldBe(1);
    }

    [Fact]
    public void CascadeAll_HonorsWhenAndUnless()
    {
        var when = AddressRules();
        when.AddValidation<Person>("cascade").When(p => p.IsActive).CascadeAll(p => p.Addresses);
        when.Validate(WithInvalidAddress(active: true)).IsValid.ShouldBeFalse();
        when.Validate(WithInvalidAddress(active: false)).IsValid.ShouldBeTrue();

        var unless = AddressRules();
        unless.AddValidation<Person>("cascade").Unless(p => p.IsActive).CascadeAll(p => p.Addresses);
        unless.Validate(WithInvalidAddress(active: true)).IsValid.ShouldBeTrue();
        unless.Validate(WithInvalidAddress(active: false)).IsValid.ShouldBeFalse();
    }

    [Fact]
    public void Cascade_HonorsWhen()
    {
        var ruleSet = AddressRules();
        ruleSet.AddValidation<Person>("cascade").When(p => p.IsActive).Cascade(p => p.Addresses[0]);

        ruleSet.Validate(WithInvalidAddress(active: true)).IsValid.ShouldBeFalse();
        ruleSet.Validate(WithInvalidAddress(active: false)).IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Cascade_SkipsNullReference()
    {
        var ruleSet = AddressRules();
        ruleSet.AddValidation<Person>("cascade").Cascade(p => p.Addresses.FirstOrDefault());

        ruleSet.Validate(new Person()).IsValid.ShouldBeTrue();
    }

    [Fact]
    public void CascadeAll_SkipsNullCollectionAndNullElements()
    {
        var ruleSet = AddressRules();
        ruleSet.AddValidation<Person>("cascade").CascadeAll(p => p.Addresses);

        ruleSet.Validate(new Person { Addresses = null }).IsValid.ShouldBeTrue();
        ruleSet.Validate(new Person { Addresses = [null, new Address()] }).Violations.Count.ShouldBe(1);
    }

}
