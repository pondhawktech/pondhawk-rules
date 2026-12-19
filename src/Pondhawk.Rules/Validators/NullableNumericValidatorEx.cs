// Copyright (c) Pond Hawk Technologies Inc. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Diagnostics.CodeAnalysis;
using Humanizer;

namespace Pondhawk.Rules.Validators;

/// <summary>
/// Validation extensions for nullable comparable value types (e.g. <c>int?</c>, <c>decimal?</c>, <c>DateTime?</c>).
/// Every check passes when the value is null, except <c>Required</c>, which fails. Combine with <c>Required</c> when a value must be set.
/// </summary>
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "Ex suffix is an intentional domain convention for extension method classes")]
public static class NullableNumericValidatorEx
{

    private const float FloatTolerance = 1e-6f;
    private const double DoubleTolerance = 1e-9;

    /// <summary>
    /// Validates that the nullable value is set. Zero is a set value, so it passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> Required<TFact, TType>(this IValidator<TFact, TType?> validator)
        where TFact : class where TType : struct
    {
        var v = validator.Is((f, value) => value.HasValue);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} is required");
        return v;
    }

    /// <summary>
    /// Validates that the value is not zero (not the default for its type). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsNotZero<TFact, TType>(this IValidator<TFact, TType?> validator)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || !EqualityComparer<TType>.Default.Equals(value.Value, default));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not be zero");
        return v;
    }

    /// <summary>
    /// Validates that the value is zero (the default for its type). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsZero<TFact, TType>(this IValidator<TFact, TType?> validator)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || EqualityComparer<TType>.Default.Equals(value.Value, default));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be zero");
        return v;
    }

    /// <summary>
    /// Validates that the value equals the specified constant. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="test">The value to compare against.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsEqual<TFact, TType>(this IValidator<TFact, TType?> validator, TType test)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || EqualityComparer<TType>.Default.Equals(value.Value, test));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must equal {test}");
        return v;
    }

    /// <summary>
    /// Validates that the value equals a value extracted from the fact. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="extractor">A function that extracts the comparison value from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsEqual<TFact, TType>(this IValidator<TFact, TType?> validator, Func<TFact, TType> extractor)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || EqualityComparer<TType>.Default.Equals(value.Value, extractor(f)));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must equal the specified value");
        return v;
    }

    /// <summary>
    /// Validates that the value does not equal the specified constant. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="test">The value to compare against.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsNotEqual<TFact, TType>(this IValidator<TFact, TType?> validator, TType test)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || !EqualityComparer<TType>.Default.Equals(value.Value, test));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not equal {test}");
        return v;
    }

    /// <summary>
    /// Validates that the value does not equal a value extracted from the fact. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="extractor">A function that extracts the comparison value from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsNotEqual<TFact, TType>(this IValidator<TFact, TType?> validator, Func<TFact, TType> extractor)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || !EqualityComparer<TType>.Default.Equals(value.Value, extractor(f)));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not equal the specified value");
        return v;
    }

    /// <summary>
    /// Validates that the value is strictly greater than the specified constant. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="test">The lower bound (exclusive).</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsGreaterThan<TFact, TType>(this IValidator<TFact, TType?> validator, TType test)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(test) > 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be greater than {test}");
        return v;
    }

    /// <summary>
    /// Validates that the value is strictly greater than a value extracted from the fact. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="extractor">A function that extracts the lower bound from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsGreaterThan<TFact, TType>(this IValidator<TFact, TType?> validator, Func<TFact, TType> extractor)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(extractor(f)) > 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be greater than the specified value");
        return v;
    }

    /// <summary>
    /// Validates that the value is strictly less than the specified constant. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="test">The upper bound (exclusive).</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsLessThan<TFact, TType>(this IValidator<TFact, TType?> validator, TType test)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(test) < 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be less than {test}");
        return v;
    }

    /// <summary>
    /// Validates that the value is strictly less than a value extracted from the fact. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="extractor">A function that extracts the upper bound from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsLessThan<TFact, TType>(this IValidator<TFact, TType?> validator, Func<TFact, TType> extractor)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(extractor(f)) < 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be less than the specified value");
        return v;
    }

    /// <summary>
    /// Validates that the value is greater than or equal to the specified constant. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="test">The lower bound (inclusive).</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsGreaterThanOrEqual<TFact, TType>(this IValidator<TFact, TType?> validator, TType test)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(test) >= 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be greater than or equal to {test}");
        return v;
    }

    /// <summary>
    /// Validates that the value is greater than or equal to a value extracted from the fact. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="extractor">A function that extracts the lower bound from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsGreaterThanOrEqual<TFact, TType>(this IValidator<TFact, TType?> validator, Func<TFact, TType> extractor)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(extractor(f)) >= 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be greater than or equal to the specified value");
        return v;
    }

    /// <summary>
    /// Validates that the value is less than or equal to the specified constant. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="test">The upper bound (inclusive).</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsLessThanOrEqual<TFact, TType>(this IValidator<TFact, TType?> validator, TType test)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(test) <= 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be less than or equal to {test}");
        return v;
    }

    /// <summary>
    /// Validates that the value is less than or equal to a value extracted from the fact. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="extractor">A function that extracts the upper bound from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsLessThanOrEqual<TFact, TType>(this IValidator<TFact, TType?> validator, Func<TFact, TType> extractor)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(extractor(f)) <= 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be less than or equal to the specified value");
        return v;
    }

    /// <summary>
    /// Validates that the value is between the specified low and high bounds (inclusive). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="low">The lower bound (inclusive).</param>
    /// <param name="high">The upper bound (inclusive).</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsBetween<TFact, TType>(this IValidator<TFact, TType?> validator, TType low, TType high)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || (value.Value.CompareTo(low) >= 0 && value.Value.CompareTo(high) <= 0));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be between {low} and {high}");
        return v;
    }

    /// <summary>
    /// Validates that the value is not between the specified low and high bounds (inclusive). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="low">The lower bound (inclusive).</param>
    /// <param name="high">The upper bound (inclusive).</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsNotBetween<TFact, TType>(this IValidator<TFact, TType?> validator, TType low, TType high)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || (value.Value.CompareTo(low) < 0 || value.Value.CompareTo(high) > 0));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not be between {low} and {high}");
        return v;
    }

    /// <summary>
    /// Validates that the value is between bounds extracted from the fact (inclusive). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="lowExtractor">A function that extracts the lower bound from the fact.</param>
    /// <param name="highExtractor">A function that extracts the upper bound from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsBetween<TFact, TType>(this IValidator<TFact, TType?> validator, Func<TFact, TType> lowExtractor, Func<TFact, TType> highExtractor)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || (value.Value.CompareTo(lowExtractor(f)) >= 0 && value.Value.CompareTo(highExtractor(f)) <= 0));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be between the specified values");
        return v;
    }

    /// <summary>
    /// Validates that the value is not between bounds extracted from the fact (inclusive). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="lowExtractor">A function that extracts the lower bound from the fact.</param>
    /// <param name="highExtractor">A function that extracts the upper bound from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsNotBetween<TFact, TType>(this IValidator<TFact, TType?> validator, Func<TFact, TType> lowExtractor, Func<TFact, TType> highExtractor)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || (value.Value.CompareTo(lowExtractor(f)) < 0 || value.Value.CompareTo(highExtractor(f)) > 0));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not be between the specified values");
        return v;
    }

    /// <summary>
    /// Validates that the value is between the specified low and high bounds (exclusive on both ends). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="low">The lower bound (exclusive).</param>
    /// <param name="high">The upper bound (exclusive).</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsExclusiveBetween<TFact, TType>(this IValidator<TFact, TType?> validator, TType low, TType high)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || (value.Value.CompareTo(low) > 0 && value.Value.CompareTo(high) < 0));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be between {low} and {high} (exclusive)");
        return v;
    }

    /// <summary>
    /// Validates that the value is between bounds extracted from the fact (exclusive on both ends). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="lowExtractor">A function that extracts the lower bound from the fact.</param>
    /// <param name="highExtractor">A function that extracts the upper bound from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsExclusiveBetween<TFact, TType>(this IValidator<TFact, TType?> validator, Func<TFact, TType> lowExtractor, Func<TFact, TType> highExtractor)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || (value.Value.CompareTo(lowExtractor(f)) > 0 && value.Value.CompareTo(highExtractor(f)) < 0));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be between the specified values (exclusive)");
        return v;
    }

    /// <summary>
    /// Validates that the value is one of the specified allowed values. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="values">The allowed values.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsIn<TFact, TType>(this IValidator<TFact, TType?> validator, params TType[] values)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || values.Contains(value.Value));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be one of the allowed values");
        return v;
    }

    /// <summary>
    /// Validates that the value is not one of the specified prohibited values. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="values">The prohibited values.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsNotIn<TFact, TType>(this IValidator<TFact, TType?> validator, params TType[] values)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || !values.Contains(value.Value));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not be one of the prohibited values");
        return v;
    }

    /// <summary>
    /// Validates that the value is strictly positive (greater than zero/default). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsPositive<TFact, TType>(this IValidator<TFact, TType?> validator)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(default) > 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be positive");
        return v;
    }

    /// <summary>
    /// Validates that the value is strictly negative (less than zero/default). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsNegative<TFact, TType>(this IValidator<TFact, TType?> validator)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(default) < 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be negative");
        return v;
    }

    /// <summary>
    /// Validates that the value is zero or positive (greater than or equal to zero/default). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsNonNegative<TFact, TType>(this IValidator<TFact, TType?> validator)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(default) >= 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not be negative");
        return v;
    }

    /// <summary>
    /// Validates that the value is zero or negative (less than or equal to zero/default). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <typeparam name="TType">The underlying comparable value type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, TType?> IsNonPositive<TFact, TType>(this IValidator<TFact, TType?> validator)
        where TFact : class where TType : struct, IComparable<TType>
    {
        var v = validator.Is((f, value) => !value.HasValue || value.Value.CompareTo(default) <= 0);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not be positive");
        return v;
    }

    /// <summary>
    /// Validates that the float value equals the specified constant (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="test">The value to compare against.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, float?> IsEqual<TFact>(this IValidator<TFact, float?> validator, float test) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || Math.Abs(value.Value - test) < FloatTolerance);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must equal {test}");
        return v;
    }

    /// <summary>
    /// Validates that the float value equals a value extracted from the fact (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="extractor">A function that extracts the comparison value from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, float?> IsEqual<TFact>(this IValidator<TFact, float?> validator, Func<TFact, float> extractor) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || Math.Abs(value.Value - extractor(f)) < FloatTolerance);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must equal the specified value");
        return v;
    }

    /// <summary>
    /// Validates that the float value does not equal the specified constant (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="test">The value to compare against.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, float?> IsNotEqual<TFact>(this IValidator<TFact, float?> validator, float test) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || Math.Abs(value.Value - test) >= FloatTolerance);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not equal {test}");
        return v;
    }

    /// <summary>
    /// Validates that the float value does not equal a value extracted from the fact (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="extractor">A function that extracts the comparison value from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, float?> IsNotEqual<TFact>(this IValidator<TFact, float?> validator, Func<TFact, float> extractor) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || Math.Abs(value.Value - extractor(f)) >= FloatTolerance);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not equal the specified value");
        return v;
    }

    /// <summary>
    /// Validates that the float value is one of the specified allowed values (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="values">The allowed values.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, float?> IsIn<TFact>(this IValidator<TFact, float?> validator, params float[] values) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || values.Any(val => Math.Abs(value.Value - val) < FloatTolerance));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be one of the allowed values");
        return v;
    }

    /// <summary>
    /// Validates that the float value is not one of the specified prohibited values (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="values">The prohibited values.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, float?> IsNotIn<TFact>(this IValidator<TFact, float?> validator, params float[] values) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || values.All(val => Math.Abs(value.Value - val) >= FloatTolerance));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not be one of the prohibited values");
        return v;
    }

    /// <summary>
    /// Validates that the double value equals the specified constant (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="test">The value to compare against.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, double?> IsEqual<TFact>(this IValidator<TFact, double?> validator, double test) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || Math.Abs(value.Value - test) < DoubleTolerance);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must equal {test}");
        return v;
    }

    /// <summary>
    /// Validates that the double value equals a value extracted from the fact (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="extractor">A function that extracts the comparison value from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, double?> IsEqual<TFact>(this IValidator<TFact, double?> validator, Func<TFact, double> extractor) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || Math.Abs(value.Value - extractor(f)) < DoubleTolerance);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must equal the specified value");
        return v;
    }

    /// <summary>
    /// Validates that the double value does not equal the specified constant (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="test">The value to compare against.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, double?> IsNotEqual<TFact>(this IValidator<TFact, double?> validator, double test) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || Math.Abs(value.Value - test) >= DoubleTolerance);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not equal {test}");
        return v;
    }

    /// <summary>
    /// Validates that the double value does not equal a value extracted from the fact (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="extractor">A function that extracts the comparison value from the fact.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, double?> IsNotEqual<TFact>(this IValidator<TFact, double?> validator, Func<TFact, double> extractor) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || Math.Abs(value.Value - extractor(f)) >= DoubleTolerance);
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not equal the specified value");
        return v;
    }

    /// <summary>
    /// Validates that the double value is one of the specified allowed values (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="values">The allowed values.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, double?> IsIn<TFact>(this IValidator<TFact, double?> validator, params double[] values) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || values.Any(val => Math.Abs(value.Value - val) < DoubleTolerance));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must be one of the allowed values");
        return v;
    }

    /// <summary>
    /// Validates that the double value is not one of the specified prohibited values (using epsilon-based comparison). A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="values">The prohibited values.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, double?> IsNotIn<TFact>(this IValidator<TFact, double?> validator, params double[] values) where TFact : class
    {
        var v = validator.Is((f, value) => !value.HasValue || values.All(val => Math.Abs(value.Value - val) >= DoubleTolerance));
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must not be one of the prohibited values");
        return v;
    }

    /// <summary>
    /// Validates that the decimal value conforms to the specified precision and scale constraints. A null value passes.
    /// </summary>
    /// <typeparam name="TFact">The fact type.</typeparam>
    /// <param name="validator">The validator to extend.</param>
    /// <param name="precision">The maximum total number of digits.</param>
    /// <param name="scale">The maximum number of decimal places.</param>
    /// <param name="ignoreTrailingZeros">Whether to ignore trailing zeros when counting decimal places.</param>
    /// <returns>The validator for fluent chaining.</returns>
    public static IValidator<TFact, decimal?> HasPrecision<TFact>(this IValidator<TFact, decimal?> validator, int precision, int scale, bool ignoreTrailingZeros = false) where TFact : class
    {
        var v = validator.Is((f, value) =>
        {
            if (!value.HasValue)
                return true;

            var d = Math.Abs(value.Value);
            if (ignoreTrailingZeros)
                d = d / 1.0000000000000000000000000000m;

            var bits = decimal.GetBits(d);
            var decimalPlaces = (bits[3] >> 16) & 0x7F;
            var unscaled = new decimal(bits[0], bits[1], bits[2], false, 0);
            var totalDigits = unscaled == 0m ? 1 : unscaled.ToString(System.Globalization.CultureInfo.InvariantCulture).Length;
            var integerDigits = totalDigits - decimalPlaces;
            var expectedIntDigits = precision - scale;

            return integerDigits <= expectedIntDigits && decimalPlaces <= scale;
        });
        var propName = validator.PropertyName.Humanize(LetterCasing.Title);
        v.Otherwise($"{propName} must have no more than {precision} digits in total, with {scale} decimal places");
        return v;
    }

}
