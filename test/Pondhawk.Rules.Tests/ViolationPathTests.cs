// Copyright (c) Pond Hawk Technologies Inc. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Pondhawk.Rules.Factory;
using Pondhawk.Rules.Util;
using Pondhawk.Rules.Validators;
using Shouldly;
using Xunit;

namespace Pondhawk.Rules.Tests;

public class ViolationPathTests
{

    private sealed record Command(PatchBody Patch, int Count = 0);
    private sealed record PatchBody(DomainBody Domain = null, Switches Switches = null, string Name = null);
    private sealed record DomainBody(string Name);
    private sealed record Switches(IReadOnlyList<SwitchItem> Added);
    private sealed record SwitchItem(string Pattern, SwitchItem Child = null);

    private static RuleSet SwitchRules()
    {
        var ruleSet = new RuleSet();
        ruleSet.AddValidation<SwitchItem>("pattern").Assert(s => s.Pattern).Required();
        return ruleSet;
    }

    private static Command Added(params SwitchItem[] items) => new(new PatchBody(Switches: new Switches(items)));

    private static List<string> Paths(RuleSet ruleSet, object fact) =>
        [.. ruleSet.Validate(fact).Violations.Select(v => v.Path).Order(StringComparer.Ordinal)];

    [Fact]
    public void Assert_ReportsFullPath_AndKeepsGroup()
    {
        var ruleSet = new RuleSet();
        ruleSet.AddValidation<Command>("name").Assert(c => c.Patch.Domain.Name).Required();

        var violation = ruleSet.Validate(new Command(new PatchBody(new DomainBody("")))).Violations.ShouldHaveSingleItem();

        violation.Path.ShouldBe("Patch.Domain.Name");
        violation.Group.ShouldBe("Command.Name");
    }

    [Fact]
    public void AssertOver_ReportsFullPath()
    {
        var ruleSet = new RuleSet();
        ruleSet.AddValidation<Command>("added").AssertOver<SwitchItem>(c => c.Patch.Switches.Added).Is((_, items) => items.Any()).Otherwise("empty");

        Paths(ruleSet, Added()).ShouldBe(["Patch.Switches.Added"]);
    }

    [Fact]
    public void Assert_SameLastMemberAndMessage_ReportsBothPaths()
    {
        var ruleSet = new RuleSet();
        ruleSet.Add(new SameNameValidation());

        Paths(ruleSet, new Command(new PatchBody(new DomainBody("")))).ShouldBe(["Patch.Domain.Name", "Patch.Name"]);
    }

    private sealed class SameNameValidation : ValidationBuilder<Command>
    {
        public SameNameValidation()
        {
            Assert(c => c.Patch.Name).Required();
            Assert(c => c.Patch.Domain.Name).Required();
        }
    }

    [Fact]
    public void Assert_CustomGroup_KeepsPath()
    {
        var ruleSet = new RuleSet();
        ruleSet.AddValidation<Command>("name").Assert(c => c.Patch.Name).Is((_, v) => v is not null).Otherwise("custom", "missing");

        var violation = ruleSet.Validate(new Command(new PatchBody())).Violations.ShouldHaveSingleItem();

        violation.Group.ShouldBe("custom");
        violation.Path.ShouldBe("Patch.Name");
    }

    [Fact]
    public void Assert_ConvertedMember_KeepsItsName()
    {
        var ruleSet = new RuleSet();
        ruleSet.AddValidation<Command>("count").Assert<long>(c => c.Count).IsGreaterThan(10);

        var violation = ruleSet.Validate(new Command(null, 5)).Violations.ShouldHaveSingleItem();

        violation.Path.ShouldBe("Count");
        violation.Group.ShouldBe("Command.Count");
        violation.Message.ShouldBe("Count must be greater than 10");
    }

    [Fact]
    public void Assert_NotAMember_HasEmptyPath()
    {
        var ruleSet = new RuleSet();
        ruleSet.AddValidation<Command>("self").Assert(c => c.ToString()).Is((_, _) => false).Otherwise("bad");

        Paths(ruleSet, new Command(null)).ShouldBe([""]);
    }

    [Fact]
    public void CascadeAll_ReportsOriginalIndex_PastNullElements()
    {
        var ruleSet = SwitchRules();
        ruleSet.AddValidation<Command>("cascade").CascadeAll(c => c.Patch.Switches?.Added);

        Paths(ruleSet, Added(new SwitchItem("ok"), null, new SwitchItem(""))).ShouldBe(["Patch.Switches.Added[2].Pattern"]);
    }

    [Fact]
    public void CascadeAll_EqualRecords_ReportsEach()
    {
        var ruleSet = SwitchRules();
        ruleSet.AddValidation<Command>("cascade").CascadeAll(c => c.Patch.Switches.Added);

        Paths(ruleSet, Added(new SwitchItem(""), new SwitchItem("")))
            .ShouldBe(["Patch.Switches.Added[0].Pattern", "Patch.Switches.Added[1].Pattern"]);
    }

    [Fact]
    public void CascadeAll_SameInstanceTwice_ReportsFirstPath()
    {
        var ruleSet = SwitchRules();
        ruleSet.AddValidation<Command>("cascade").CascadeAll(c => c.Patch.Switches.Added);
        var item = new SwitchItem("");

        Paths(ruleSet, Added(item, item)).ShouldBe(["Patch.Switches.Added[0].Pattern"]);
    }

    [Fact]
    public void Cascade_Nested_BuildsPathFromRoot()
    {
        var ruleSet = SwitchRules();
        ruleSet.AddValidation<Command>("switches").Cascade(c => c.Patch.Switches);
        ruleSet.AddValidation<Switches>("added").CascadeAll(s => s.Added);
        ruleSet.AddValidation<SwitchItem>("child").Cascade(s => s.Child);

        Paths(ruleSet, Added(new SwitchItem("ok", new SwitchItem("")))).ShouldBe(["Patch.Switches.Added[0].Child.Pattern"]);
    }

    [Fact]
    public void CascadeAll_ComputedExtractor_UsesGivenPath_ElseStartsAtChild()
    {
        var fact = Added(new SwitchItem(""));

        var withPath = SwitchRules();
        withPath.AddValidation<Command>("cascade").CascadeAll(c => c.Patch.Switches.Added.ToList(), "Added");
        Paths(withPath, fact).ShouldBe(["Added[0].Pattern"]);

        var without = SwitchRules();
        without.AddValidation<Command>("cascade").CascadeAll(c => c.Patch.Switches.Added.ToList());
        Paths(without, fact).ShouldBe(["Pattern"]);
    }

    [Theory]
    [InlineData("x => x.A", "A")]
    [InlineData("x => x.A!.B?.C", "A.B.C")]
    [InlineData("static (x) => x.A[0].B", "A[0].B")]
    [InlineData("(Foo<Bar> x) => x.A", "A")]
    [InlineData("x =>\n    x.A\n     .B", "A.B")]
    [InlineData("@event => @event.@class", "class")]
    [InlineData("x => x", null)]
    [InlineData("x => y.A", null)]
    [InlineData("x => x.A.ToList()", null)]
    [InlineData("x => x.A ?? x.B", null)]
    [InlineData("x => x.A[i]", null)]
    [InlineData("GetItems", null)]
    [InlineData(null, null)]
    public void FromSource_ReadsPlainMemberPaths(string source, string expected)
    {
        MemberPath.FromSource(source).ShouldBe(expected);
    }

    [Fact]
    public void FromExpression_ReadsConstantIndexes()
    {
        System.Linq.Expressions.Expression<Func<Person, string>> list = p => p.Addresses[1].City;
        System.Linq.Expressions.Expression<Func<int[][], int>> array = a => a[1][2];

        MemberPath.FromExpression(list).ShouldBe("Addresses[1].City");
        MemberPath.FromExpression(array).ShouldBe("[1][2]");
    }

}
