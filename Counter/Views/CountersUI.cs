using Counter.Services;
using Counter.Models;
namespace Counter.Views;


public static class CountersUI
{
    public static void RefreshUI(VerticalStackLayout countersLayout, List<CounterModel> counters)
    {
        countersLayout.Children.Clear();

        foreach (var counter in counters)
        {
            var label = new Label
            {
                Text = $"{counter.Name}: {counter.Value}",
                FontSize = 20
            };

            var plusButton = new Button { Text = "+" };
            var minusButton = new Button { Text = "-" };

            plusButton.Clicked += (s, e) =>
            {
                counter.Value++;
                CountersStorage.SaveCounters(counters);
                RefreshUI(countersLayout, counters);
            };

            minusButton.Clicked += (s, e) =>
            {
                counter.Value--;
                CountersStorage.SaveCounters(counters);
                RefreshUI(countersLayout, counters);
            };

            var horizontal = new HorizontalStackLayout { Spacing = 10 };

            horizontal.Children.Add(label);
            horizontal.Children.Add(plusButton);
            horizontal.Children.Add(minusButton);

            countersLayout.Children.Add(horizontal);
        }
    }
}
