using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core.Extensions;
using KapyTask.Mobile.Database;
using KapyTask.Shared.Models;
using KapyTask.Mobile.Database.Tables;

namespace KapyTask.Mobile.Views.Modals;

/// <summary>
/// Modal for editing task. 
/// </summary>
public partial class TaskEditModal : ContentPage, INotifyPropertyChanged
{
    
    private sealed class StepTimer
    {
        private readonly Stopwatch _sw = Stopwatch.StartNew();
        private long _lastMs = 0;

        public void Mark(string stepName)
        {
            var now = _sw.ElapsedMilliseconds;
            var delta = now - _lastMs;
            Debug.WriteLine($"[PROFILE][TaskEditModal] {stepName,-35} | +{delta,4} ms | Total: {now,4} ms");
            _lastMs = now;
        }
    }

    private StepTimer? _loadTimer;
    private static KapyTaskDatabase db;

    private List<KSchedule> _globalSchedule { get; set; }

    public KTask KTask
    {
        get;
        set
        {
            if (ReferenceEquals(field, value)) return;
            field = value;
            CreatedAt = value.CreatedAt.ToString();
            OnPropertyChanged();

            DisplayedDeadline = value.Deadline?.ToString();
            DisplayedAttachments =
                new ObservableCollection<KAttachmentItem>(value.Attachments ?? new List<KAttachmentItem>());

            if (Disciplines != null)
            {
                SelectedDiscipline = Disciplines.FirstOrDefault(d => d.Id == value.DisciplineId);
            }
        }
    } = new();

    public string? CreatedAt { 
        get => DateTime.TryParse(field, out var dt) ? dt.ToString("dMMM") : "?";
        set
        {
            field = value;
            OnPropertyChanged();
        } }

    public KDiscipline SelectedDiscipline
    {
        get;
        set
        {
            if (ReferenceEquals(field, value)) return;
            field = value;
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

    public ObservableCollection<KAttachmentItem> DisplayedAttachments
    {
        get;
        set
        {
            if (ReferenceEquals(field, value)) return;
            field = value;
            OnPropertyChanged();
        }
    }

    public List<KDiscipline> Disciplines
    {
        get;
        set
        {
            if (ReferenceEquals(field, value)) return;
            field = value;
            OnPropertyChanged();

            // После загрузки дисциплин устанавливаем выбранную
            if (value != null)
            {
                SelectedDiscipline = value.FirstOrDefault(d => d.Id == KTask.DisciplineId);
            }
        }
    }


    public List<KSchedule> ScheduleForCurrentDiscipline
    {
        get;
        private set
        {
            field = value;
            OnPropertyChanged();
        }
    }

    // Свойства для предложения дат
    public List<DateTime> SuggestedDeadlines
    {
        get;
        private set
        {
            field = value;
            OnPropertyChanged();
        }
    }


    public string? DisplayedDeadline
    {
        get 
        {
            if (field == "" || field == null)
                return "Не установлено";
            return DateTime.TryParse(field, out var dt) ? dt.ToString("dMMM, ddd") : "Err of parsing";
        }
        set
        {
            field = value;
            OnPropertyChanged();
        }
    }

    public DateTime? SelectedCustomDeadline
    {
        get;
        set
        {
            if (ReferenceEquals(field, value)) return;
            field = value;

            DisplayedDeadline = value.ToString();
            KTask.Deadline = value;
            OnPropertyChanged();
        }
    } = null;

    public DateTime? SelectedSuggestedDeadline
    {
        get;
        set
        {
            if (ReferenceEquals(field, value)) return;
            field = value;

            DisplayedDeadline = value.ToString();
            KTask.Deadline = value;
            OnPropertyChanged();
        }
    }

    public bool IsNewTask
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged();
        }
    }

    public bool IsOldTask { get => !IsNewTask; }
    
    /// Returns 'new task' or 'apply changes' text
    public string ButtonConfirmText => IsNewTask ? "Создать задачу" : "Применить изменения";

    public TaskEditModal(int? givenKTaskId = null)
    {
        _loadTimer = new StepTimer();
    
        InitializeComponent();
        _loadTimer.Mark("1. InitializeComponent (XAML parse)");

        db = KapyTaskDatabase.Instance;
        _loadTimer.Mark("2. KapyTaskDatabase init");

        IsNewTask = givenKTaskId == null;
        BindingContext = this;
        if (givenKTaskId != null)
        {
            KTask = new KTask { Id = (int)givenKTaskId! };
        }
    
        DisplayedAttachments = (KTask.Attachments ?? new List<KAttachmentItem>()).ToObservableCollection();
        _loadTimer.Mark("3. Constructor bindings ready");

        // Measure when MAUI finishes laying out the page on screen
        this.Loaded += OnPageLoaded;
    }
    private void OnPageLoaded(object? sender, EventArgs e)
    {
        this.Loaded -= OnPageLoaded;
        _loadTimer?.Mark("8. Page Loaded (First UI frame rendered)");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _loadTimer?.Mark("4. OnAppearing started");

        try
        {
            // Measure each DB call individually while still running them in parallel
            var getTaskTask = IsNewTask 
                ? Task.FromResult<KTask?>(null) 
                : MeasureAsync<KTask?>("DB: GetTaskById",  () => db.Tasks.GetTaskById(KTask.Id));
    
            var disciplinesTask = MeasureAsync("DB: GetDisciplines", () => db.Disciplines.GetDisciplines());
            var scheduleTask = MeasureAsync("DB: GetSchedule", () => db.Schedule.GetSchedule());

            await Task.WhenAll(getTaskTask, disciplinesTask, scheduleTask);

            await Task.WhenAll(getTaskTask, disciplinesTask, scheduleTask);

            _loadTimer?.Mark("5. All DB queries finished");

            _globalSchedule = await scheduleTask;
            Disciplines = (await disciplinesTask).OrderBy(d => d.Name).ToList();

            _loadTimer?.Mark("6. Disciplines assigned (triggers UI Picker)");

            if (await getTaskTask is { } loadedTask)
            {
                KTask = loadedTask;
                _loadTimer?.Mark("6b. Loaded KTask assigned");
            }

            SetCurrentScheduleForDiscipline();
            CreatedAt = KTask.CreatedAt.ToString();
        
            if (SelectedDiscipline is not null)
            {
                SuggestDeadlineDates();
                _loadTimer?.Mark("7. SuggestDeadlineDates (60-day loop)");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
        }
    }
    private static async Task<T> MeasureAsync<T>(string label, Func<Task<T>> work)
    {
        var sw = Stopwatch.StartNew();
        var result = await Task.Run(async () =>
        {
            var r = await work();
            sw.Stop(); // Measures actual DB/Cache time, not UI thread wait time
            return r;
        });
        Debug.WriteLine($"[PROFILE][TaskEditModal]   -> {label,-30} took {sw.ElapsedMilliseconds,4} ms");
        return result;
    }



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
        if (SelectedDiscipline == null)
        {
            await DisplayAlertAsync("Ошибка", "Введите название задачи", "OK");
            return;
        }

        if (IsNewTask)
        {
            await db.Tasks.InsertTask(KTask);
            Debug.WriteLine($"Inserted: {KTask}");
            await Toast.Make($"Задача '{KTask.Name}' добавлена.").Show();    
        }
        else if (await DisplayAlertAsync("Подтверждение", "Сохранить задачу?", "Да", "Нет"))
        {
            await db.Tasks.InsertTask(KTask);
            Debug.WriteLine($"Inserted: {KTask}");
            await Toast.Make($"Задача '{KTask.Name}' сохранена.").Show();
        }
        foreach (var attachment in DisplayedAttachments)
        {
            attachment.TaskId = KTask.Id;
        }
        KTask.Attachments = DisplayedAttachments.ToList();
        await db.Attachments.SetAttachmentsForTask(DisplayedAttachments.ToList(), KTask.Id);
        await Navigation.PopModalAsync();
        return;
    }
    
    /// <summary>
    /// doesnt reachable from ui if IsNewTask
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

    private async void MaterialIconButtonNewLink_OnClicked(object? sender, EventArgs e)
    {
        string url = await DisplayPromptAsync("Новая ссылка", "Введите URL:", "OK", "Отмена", "https://...");

        if (string.IsNullOrWhiteSpace(url))
            return;

        url = url.Trim();
        if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
            !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            url = "https://" + url;
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            await Toast.Make("Неверный URL").Show();
            return;
        }

        var newAttachment = new KAttachmentItem
        {
            TaskId = KTask.Id,
            AttachmentType = AttachmentType.WebLink,
            Path = uri.ToString(),
            Name = uri.Host
        };

        DisplayedAttachments.Add(newAttachment);
    }

    private async void MaterialIconButtonNewFile_OnClicked(object? sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Выберите файл"
            });

            if (result is null)
                return;

            var attachmentsDir = Path.Combine(FileSystem.AppDataDirectory, "Attachments");
            Directory.CreateDirectory(attachmentsDir);

            var safeFileName = $"{Guid.NewGuid()}_{result.FileName}";
            var localFilePath = Path.Combine(attachmentsDir, safeFileName);

            await using (var sourceStream = await result.OpenReadAsync())
            await using (var destinationStream = File.Create(localFilePath))
            {
                await sourceStream.CopyToAsync(destinationStream);
            }

            var newAttachment = new KAttachmentItem
            {
                TaskId = KTask.Id,
                Name = result.FileName,
                Path = localFilePath,
                AttachmentType = AttachmentType.File
            };
            
            
            DisplayedAttachments.Add(newAttachment);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error picking attachment: {ex}");
            await Toast.Make("Не удалось прикрепить файл").Show();
        }
    }
    
    private async void MaterialButtonOpenAttachment_OnClicked(object? sender, EventArgs e)
    {
        if (sender is not VisualElement ve) return;
        if (ve.BindingContext is not KAttachmentItem attachment) return;

        if (attachment is null || string.IsNullOrWhiteSpace(attachment.Path)) return;

        await attachment.OpenAsync();
    }

    /// TODO: 1. Check files for leaks
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void MaterialButtonDeleteAttachment_OnClicked(object? sender, EventArgs e)
    {
        if (sender is not VisualElement ve) return;
        if (ve.BindingContext is not KAttachmentItem attachment) return;
        
        if (attachment is null || KTask.Attachments is null)
            return;

            
        DisplayedAttachments.Remove(attachment);

        try
        {
            if (!string.IsNullOrWhiteSpace(attachment.Path) &&
                attachment.Path.StartsWith(FileSystem.AppDataDirectory, StringComparison.OrdinalIgnoreCase) &&
                File.Exists(attachment.Path))
            {
                Debug.Print($"Deleting file {attachment.Name}");
                File.Delete(attachment.Path);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error deleting attachment file: {ex}");
        }
    }
}