namespace Smart.ComponentModel;

using System.Reactive.Linq;

public sealed class ObservableValueTests
{
    [Fact]
    public void AsObservableEmitsValue()
    {
        // Arrange
        var source = new ObservableValue<int>();
        var results = new List<int>();
        using var subscription = source.AsObservable().Subscribe(results.Add);

        // Act
        source.Value = 1;
        source.Value = 2;

        // Assert
        Assert.Equal([1, 2], results);
    }
}
