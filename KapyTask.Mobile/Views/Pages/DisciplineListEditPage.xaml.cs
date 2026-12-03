using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using KapyTask.Mobile.Database;
using KapyTask.Mobile.Database.Tables;

namespace KapyTask.Mobile.Views.Modals;

public partial class DisciplineListEditPage : ContentPage, INotifyPropertyChanged
{
    private KapyTaskDatabase db;
    public ObservableCollection<KDiscipline> Disciplines { get; set; } = new();
    
    private string _newDisciplineName = null!;

    public string NewDisciplineName
    {
        get => _newDisciplineName;
        set
        {
            _newDisciplineName = value;
            OnPropertyChanged();
        }
    }
    
    public DisciplineListEditPage()
    {
        InitializeComponent();
        db = KapyTaskDatabase.Instance;
        BindingContext = this;
        
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDisciplines();
    }

    private async Task LoadDisciplines()
    {
        var disciplines = await db.Disciplines.GetDisciplines();
        var orderedDisciplines = disciplines.OrderBy(a => a.Name);
        
        Disciplines.Clear();
        foreach (var discipline in orderedDisciplines)
        {
            Disciplines.Add(discipline);
        }
        DisciplinenCountLabel.Text = $"Всего: {Disciplines.Count.ToString()}";
    }

    private async void ButtonNewDiscipline_OnClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NewDisciplineName))
            return;
        
        // Check if discipline already exists
        if (Disciplines.Any(d => d.Name.Equals(NewDisciplineName, StringComparison.OrdinalIgnoreCase)))
            return;
        
        await db.Disciplines.InsertDiscipline(new KDiscipline { Name = NewDisciplineName });
        
        // Clear entry and hide it
        EntryNameNewDiscipline.IsVisible = false;
        NewDisciplineAddedStatusLabel.IsVisible = true;
        
        await LoadDisciplines();
        
        // Reset entry for next use
        NewDisciplineName = string.Empty;
        EntryNameNewDiscipline.IsVisible = true;
        NewDisciplineAddedStatusLabel.IsVisible = false;
    }
    async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void ButtonDeleteItem_OnClicked(object? sender, EventArgs e)
    {
        var button = sender as Button;
        var discipline = button?.BindingContext as KDiscipline;
        
        if (discipline != null)
        {
            bool confirm = await DisplayAlertAsync("Подтверждение", 
                $"Удалить дисциплину '{discipline.Name}'?", "Да", "Нет");
                
            if (confirm)
            {
                await db.Disciplines.DeleteDiscipline(discipline);
                await LoadDisciplines();
            }
        }
    }

    private void ButtonEditDiscipline_OnClicked(object? sender, EventArgs e)
    {
        var button = sender as Button;
        var discipline = button?.BindingContext as KDiscipline;
        if (discipline is not null)
        {
            Navigation.PushModalAsync(new DisciplineEditModal(discipline));
        }
    }
}