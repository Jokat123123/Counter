using Counter.Services;
using Counter.Models;
using Counter.Views;

namespace Counter;

public partial class MainPage : ContentPage
{
    private List<CounterModel> counters = new();

    public MainPage()
    {
        InitializeComponent();
        counters = CountersStorage.LoadCounters();
        CountersUI.RefreshUI(countersLayout, counters);
    }

    private void OnAddCounterClicked(object sender, EventArgs e)
    {
        string name = counterNameEntry.Text;

        if (!string.IsNullOrWhiteSpace(name))
        {
            counters.Add(new CounterModel { Name = name, Value = 0 });
            counterNameEntry.Text = "";
            CountersStorage.SaveCounters(counters);
            CountersUI.RefreshUI(countersLayout, counters);
        }
    }
}
