using System.ComponentModel;
using System.Diagnostics;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Alerts;
using KapyTask.Database;
using KapyTask.Database.Tables;
using DatePicker = Microsoft.Maui.Controls.DatePicker;

namespace KapyTask.Views.Modals;

/// <summary>
/// Modal for editing task. 
/// </summary>
public partial class TaskEditModal : ContentPage, INotifyPropertyChanged
{
    private static KapyTaskDatabase? db;

    private KTask _kTask = new();

    public KTask KTask
    {
        get => _kTask;
        set
        {
            if (ReferenceEquals(_kTask, value)) return;
            _kTask = value;
            CreatedAt = value.CreatedAt.ToString();
            OnPropertyChanged();

            if (value != null && Disciplines != null)
            {
                SelectedDiscipline = Disciplines.FirstOrDefault(d => d.Id == value.DisciplineId);
            }
        }
    }

    private string? _createdAt;
    public string? CreatedAt { get
        {
            return DateTime.TryParse(_createdAt, out var dt)
    ? dt.ToString("dMMM")
    : "?";
        }
        set
        {
            _createdAt = value;
            OnPropertyChanged();
        } }

    private KDiscipline _selectedDiscipline;
    public KDiscipline SelectedDiscipline
    {
        get => _selectedDiscipline;
        set
        {
            if (ReferenceEquals(_selectedDiscipline, value)) return;
            _selectedDiscipline = value;
            OnPropertyChanged();
            
            // Когда выбирается дисциплина, обновляем KTask
            if (value != null)
            {
                KTask.DisciplineId = value.Id;
                KTask.Discipline = value;
                SetCurrentScheduleForDiscipline();
                SuggestDeadlineDates();
            }
        }
    }

    private List<KDiscipline> _disciplines;
    public List<KDiscipline> Disciplines
    {
        get => _disciplines;
        set
        {
            if (ReferenceEquals(_disciplines, value)) return;
            _disciplines = value;
            OnPropertyChanged();
            
            // После загрузки дисциплин устанавливаем выбранную
            if (value != null)
            {
                SelectedDiscipline = value.FirstOrDefault(d => d.Id == KTask.DisciplineId);
            }
        }
    }

    private List<KSchedule> _globalSchedule { get; set; }

    private List<KSchedule> _scheduleForCurrentDiscipline;
    public List<KSchedule> ScheduleForCurrentDiscipline
    {
        get => _scheduleForCurrentDiscipline;
        private set
        {
            _scheduleForCurrentDiscipline = value;
            OnPropertyChanged();
        }
    }

    // Свойства для предложения дат
    private List<DateTime> _suggestedDeadlines;
    public List<DateTime> SuggestedDeadlines
    {
        get => _suggestedDeadlines;
        private set
        {
            _suggestedDeadlines = value;
            OnPropertyChanged();
        }
    }

    private string? _displayedDeadline;

    public string? DisplayedDeadline
    {
        get 
        {
            if (_displayedDeadline == "" || _displayedDeadline == null)
                return "Не установлено";
            return DateTime.TryParse(_displayedDeadline, out var dt) ? dt.ToString("dMMM, ddd") : "Err of parsing";
        }
        set
        {
            _displayedDeadline = value;
            OnPropertyChanged();
        }
    }
    
    private DateTime? _selectedCustomDeadline = null;
    public DateTime? SelectedCustomDeadline
    {
        get => _selectedCustomDeadline;
        set
        {
            if (ReferenceEquals(_selectedCustomDeadline, value)) return;
            _selectedCustomDeadline = value;
            
            DisplayedDeadline = value.ToString();
            KTask.Deadline = value;
            OnPropertyChanged();
        }
    }
    
    private DateTime? _selectedSuggestedDeadline;
    public DateTime? SelectedSuggestedDeadline
    {
        get => _selectedSuggestedDeadline;
        set
        {
            if (ReferenceEquals(_selectedSuggestedDeadline, value)) return;
            _selectedSuggestedDeadline = value;
            
            DisplayedDeadline = value.ToString();
            KTask.Deadline = value;
            OnPropertyChanged();
        }
    }

    private bool _isNewTask;
    public bool IsNewTask
    {
        get => _isNewTask;
        set
        {
            _isNewTask = value;
            OnPropertyChanged();
        }
    }

    public bool IsOldTask { get => !IsNewTask; }
    
    /// Returns 'new task' or 'apply changes' text
    public string ButtonConfirmText => IsNewTask ? "Создать задачу" : "Применить изменения";

    public TaskEditModal(KTask? givenKTask = null)
    {
        InitializeComponent();
        db = new();
        IsNewTask = givenKTask == null; // DONT MOVE. LOAD IsNewTask before binding,
                                        // so UI(archive task button) will be validly shown.
        BindingContext = this;
        KTask = givenKTask ?? new KTask();
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            // 1. Тяжёлое — в фоне, без единого касания UI
            var disciplinesTask = Task.Run(() => db.Disciplines.GetDisciplines());
            var scheduleTask = Task.Run(() => db.Schedule.GetSchedule());
            await Task.WhenAll(disciplinesTask, scheduleTask);

            var disciplines = (await disciplinesTask).OrderBy(d => d.Name).ToList();
            var schedule = await scheduleTask;

            // 2. Один выход в UI-поток — присваиваем всё сразу
            Disciplines = disciplines;
            _globalSchedule = schedule;
            SetCurrentScheduleForDiscipline();
            CreatedAt = KTask.CreatedAt.ToString();
            if (SelectedDiscipline is not null)
                SuggestDeadlineDates();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
        }
    }
    //private async Task LoadDisciplines()
    //{
    //    var disciplines = (await db.Disciplines.GetDisciplines())
    //        .OrderBy(a => a.Name)
    //        .ToList();

    //    //MainThread.BeginInvokeOnMainThread(() =>
    //    //{
    //    //    Disciplines = disciplines;
    //    //});
    //    Disciplines = disciplines;
    //}
    //private async Task LoadSchedule()
    //{
    //    _globalSchedule = await db.Schedule.GetSchedule();
    //    //MainThread.BeginInvokeOnMainThread(() =>
    //    //{
    //    //    SetCurrentScheduleForDiscipline();
    //    //    CreatedAt = KTask.CreatedAt.ToString();
    //    //    if (SelectedDiscipline != null)
    //    //        SuggestDeadlineDates();
    //    //});
    //    SetCurrentScheduleForDiscipline();
    //    CreatedAt = KTask.CreatedAt.ToString();
    //    if (SelectedDiscipline != null)
    //        SuggestDeadlineDates();
    //}

    private void SetCurrentScheduleForDiscipline()
    {
        if (SelectedDiscipline is not null && _globalSchedule != null)
        {
            ScheduleForCurrentDiscipline =
                _globalSchedule.Where(schedule => schedule.DisciplineId == SelectedDiscipline.Id).ToList();
        }
    }

    /// <summary>
    /// Suggest deadlines based on selected discipline
    /// </summary>
    private void SuggestDeadlineDates()
    {
        if (ScheduleForCurrentDiscipline == null || !ScheduleForCurrentDiscipline.Any())
        {
            SuggestedDeadlines = new List<DateTime>();
            return;
        }

        var suggestions = new List<DateTime>();
        var currentDate = DateTime.Now;
        var maxDaysToLook = 60; // Watch for 60 days

        for (int i = 0; i < maxDaysToLook; i++)
        {
            var checkDate = currentDate.AddDays(i);
            var checkWeekParity = GetWeekParity(checkDate);
            
            foreach (var schedule in ScheduleForCurrentDiscipline)
            {
                if (checkDate.DayOfWeek == schedule.DayOfWeek.ToSystemDayOfWeek() && 
                    checkWeekParity == schedule.IsEvenWeek)
                {
                    var classDateTime = checkDate.Date.Add(schedule.TimeOfClass.ToTimeSpan());
                    
                    if (classDateTime.Date > currentDate.Date && !suggestions.Contains(classDateTime))
                    {
                        suggestions.Add(classDateTime);
                    }

                    else if (classDateTime.Date == currentDate.Date && classDateTime.TimeOfDay > currentDate.TimeOfDay)
                    {
                        if (!suggestions.Contains(classDateTime))
                            suggestions.Add(classDateTime);
                    }
                }
            }
        }

        SuggestedDeadlines = suggestions
            .OrderBy(d => d)
            .Distinct()
            .Take(5)
            .ToList();

        if (KTask.Deadline == null && SuggestedDeadlines.Any())
        {
            SelectedSuggestedDeadline = SuggestedDeadlines.First();
        }
        else if (KTask.Deadline != null)
            SelectedSuggestedDeadline = (DateTime)KTask.Deadline;
    }

    /// <summary>
    /// IsEvenWeek based on DateTime?
    /// </summary>
    private bool GetWeekParity(DateTime date)
    {
        // Опорный понедельник, с которого начинается отсчёт чётности недель.
        // 2026-09-07 — понедельник. Неделя 07.09–13.09 — нечётная (IsEvenWeek = false).
        var referenceMonday = new DateTime(2026, 9, 7);

        // Приводим дату к понедельнику её недели
        int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        var mondayOfDate = date.Date.AddDays(-diff);

        int weeks = (int)((mondayOfDate - referenceMonday).TotalDays / 7);

        // weeks = 0 → нечётная (false), weeks = 1 → чётная (true), ...
        return weeks % 2 != 0;
    }

 



    /// REGION: BUTTONS 

    /// <summary>
    /// Dumps current task to database
    /// </summary>
    private async void ButtonConfirmChanges_OnClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(KTask.Name))
        {
            await DisplayAlertAsync("Ошибка", "Введите название задачи", "OK");
            return;
        }

        if (IsNewTask)
        {
            await db.Tasks.InsertTask(KTask);
            Debug.WriteLine($"Inserted: {KTask}");
            await Toast.Make($"Задача '{KTask.Name}' добавлена.").Show();
            await Navigation.PopModalAsync();
            return;
        }
        
        if (await DisplayAlertAsync("Подтверждение", "Сохранить задачу?", "Да", "Нет"))
        {
            await db.Tasks.InsertTask(KTask);
            Debug.WriteLine($"Inserted: {KTask}");
            await Toast.Make($"Задача '{KTask.Name}' сохранена.").Show();
            await Navigation.PopModalAsync();
        }
    }
    
    /// <summary>
    /// Should not be able to execute if IsNewTask
    /// </summary>
    private async void MaterialButtonArchiveTask_OnClicked(object? sender, EventArgs e)
    {
        if (await DisplayAlertAsync("Подтверждение", "Архивировать задачу?", "Да", "Нет"))
        {
            await db.ArchivedTasks.ArchiveTask(KTask);
            await Toast.Make($"Задача '{KTask.Name}' архивирована.").Show();
            await Navigation.PopModalAsync();
        }
    }

    private void ButtonClose_OnClicked(object? sender, EventArgs e)
    {
        Navigation.PopModalAsync();
    }

    private void PickerDiscipline_OnSelectedIndexChanged(object? sender, EventArgs e)
    {
        SetCurrentScheduleForDiscipline();
        SuggestDeadlineDates();
    }

    private void MaterialIconButtonResetDeadline_OnClicked(object? sender, EventArgs e)
    {
        SelectedCustomDeadline = null;
        SelectedSuggestedDeadline = null;
    }
}