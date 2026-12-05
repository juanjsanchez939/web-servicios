using StackFive.Domain.Common;
using StackFive.Domain.Exceptions;
using Xunit;

namespace StackFive.Domain.Tests.Common;

public sealed class EntityAndValueObjectTests
{
    private sealed class SampleEntity : Entity
    {
        public void MarkModified() => Touch();
    }

    private sealed class SampleValueObject(string code, int number) : ValueObject
    {
        public string Code { get; } = code;
        public int Number { get; } = number;

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Code;
            yield return Number;
        }
    }

    [Fact]
    public void Entity_ShouldInitializeIdAndTimestamp_AndUpdateOnTouch()
    {
        var entity = new SampleEntity();

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.Null(entity.UpdatedAtUtc);

        entity.MarkModified();

        Assert.NotNull(entity.UpdatedAtUtc);
        Assert.True(entity.UpdatedAtUtc >= entity.CreatedAtUtc);
    }

    [Fact]
    public void ValueObject_ShouldCompareByStructure()
    {
        var a = new SampleValueObject("DEV", 5);
        var b = new SampleValueObject("DEV", 5);
        var c = new SampleValueObject("OPS", 5);

        Assert.Equal(a, b);
        Assert.True(a == b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.NotEqual(a, c);
        Assert.True(a != c);
    }

    [Fact]
    public void DomainException_ShouldKeepMessage()
    {
        var exception = new DomainException("Regla de dominio incumplida.");

        Assert.Equal("Regla de dominio incumplida.", exception.Message);
    }
}
