namespace proect;

public partial class NewPage1 : ContentPage
{
    public NewPage1()
    {
        InitializeComponent();
        LoadSavedData();
    }

    private void LoadSavedData()
    {
        if (NameEntry != null) NameEntry.Text = Preferences.Get("user_name", "");
        if (HeightEntry != null) HeightEntry.Text = Preferences.Get("user_height", "");
        if (WeightEntry != null) WeightEntry.Text = Preferences.Get("user_weight", "");
        if (AgeEntry != null) AgeEntry.Text = Preferences.Get("user_age", "");

        // Íîâûå ïîëÿ
        if (PushupsEntry != null) PushupsEntry.Text = Preferences.Get("user_pushups", "");
        if (PullupsEntry != null) PullupsEntry.Text = Preferences.Get("user_pullups", "");
        if (SquatsEntry != null) SquatsEntry.Text = Preferences.Get("user_squats", "");
    }

    private void OnSaveClicked(object sender, EventArgs e)
    {
        if (LableSetting == null) return;

        // Ñáğàñûâàåì öâåò òåêñòà
        LableSetting.TextColor = Colors.Red;

        // Âàëèäàöèÿ èìåíè (òîëüêî áóêâû è ïğîáåëû)
        if (!string.IsNullOrWhiteSpace(NameEntry?.Text) && !IsValidName(NameEntry.Text))
        {
            LableSetting.Text = "Îøèáêà: Èìÿ äîëæíî ñîäåğæàòü òîëüêî áóêâû";
            return;
        }

        // Âàëèäàöèÿ ğîñòà (òîëüêî öèôğû, îò 50 äî 250)
        if (!string.IsNullOrWhiteSpace(HeightEntry?.Text) && !IsValidNumber(HeightEntry.Text, 50, 250))
        {
            LableSetting.Text = "Îøèáêà: Ğîñò äîëæåí áûòü ÷èñëîì îò 50 äî 250 ñì";
            return;
        }

        // Âàëèäàöèÿ âåñà (òîëüêî öèôğû, îò 20 äî 300)
        if (!string.IsNullOrWhiteSpace(WeightEntry?.Text) && !IsValidNumber(WeightEntry.Text, 20, 300))
        {
            LableSetting.Text = "Îøèáêà: Âåñ äîëæåí áûòü ÷èñëîì îò 20 äî 300 êã";
            return;
        }

        // Âàëèäàöèÿ âîçğàñòà (òîëüêî öèôğû, îò 1 äî 150)
        if (!string.IsNullOrWhiteSpace(AgeEntry?.Text) && !IsValidNumber(AgeEntry.Text, 1, 150))
        {
            LableSetting.Text = "Îøèáêà: Âîçğàñò äîëæåí áûòü ÷èñëîì îò 1 äî 150 ëåò";
            return;
        }

        // Âàëèäàöèÿ îòæèìàíèé (òîëüêî öèôğû, îò 0 äî 500)
        if (!string.IsNullOrWhiteSpace(PushupsEntry?.Text) && !IsValidNumber(PushupsEntry.Text, 0, 500))
        {
            LableSetting.Text = "Îøèáêà: Êîëè÷åñòâî îòæèìàíèé äîëæíî áûòü ÷èñëîì îò 0 äî 500";
            return;
        }

        // Âàëèäàöèÿ ïîäòÿãèâàíèé (òîëüêî öèôğû, îò 0 äî 200)
        if (!string.IsNullOrWhiteSpace(PullupsEntry?.Text) && !IsValidNumber(PullupsEntry.Text, 0, 200))
        {
            LableSetting.Text = "Îøèáêà: Êîëè÷åñòâî ïîäòÿãèâàíèé äîëæíî áûòü ÷èñëîì îò 0 äî 200";
            return;
        }

        // Âàëèäàöèÿ ïğèñåäàíèé (òîëüêî öèôğû, îò 0 äî 1000)
        if (!string.IsNullOrWhiteSpace(SquatsEntry?.Text) && !IsValidNumber(SquatsEntry.Text, 0, 1000))
        {
            LableSetting.Text = "Îøèáêà: Êîëè÷åñòâî ïğèñåäàíèé äîëæíî áûòü ÷èñëîì îò 0 äî 1000";
            return;
        }

        // Åñëè âñå äàííûå âàëèäíû - ñîõğàíÿåì
        Preferences.Set("user_name", NameEntry?.Text ?? "");
        Preferences.Set("user_height", HeightEntry?.Text ?? "");
        Preferences.Set("user_weight", WeightEntry?.Text ?? "");
        Preferences.Set("user_age", AgeEntry?.Text ?? "");
        Preferences.Set("user_pushups", PushupsEntry?.Text ?? "");
        Preferences.Set("user_pullups", PullupsEntry?.Text ?? "");
        Preferences.Set("user_squats", SquatsEntry?.Text ?? "");

        LableSetting.Text = "Äàííûå óñïåøíî ñîõğàíåíû!";
        LableSetting.TextColor = Colors.Green;
    }

    // Ïğîâåğêà èìåíè (òîëüêî áóêâû è ïğîáåëû)
    private bool IsValidName(string name)
    {
        return name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));
    }

    // Ïğîâåğêà ÷èñëà (òîëüêî öèôğû è â äèàïàçîíå)
    private bool IsValidNumber(string numberText, int min, int max)
    {
        if (int.TryParse(numberText, out int number))
        {
            return number >= min && number <= max;
        }
        return false;
    }

    private async void ongoback(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MainPage");
    }

    // Îáğàáîò÷èêè ğåàëüíîé âàëèäàöèè ïğè ââîäå
    private void OnNameTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;
        if (!string.IsNullOrEmpty(e.NewTextValue) && !IsValidName(e.NewTextValue))
        {
            // Îòêàòûâàåì ê ïğåäûäóùåìó âàëèäíîìó çíà÷åíèş
            entry.Text = e.OldTextValue;
        }
    }

    private void OnHeightTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;
        if (!string.IsNullOrEmpty(e.NewTextValue) && !IsValidNumberInput(e.NewTextValue))
        {
            entry.Text = e.OldTextValue;
        }
    }

    private void OnWeightTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;
        if (!string.IsNullOrEmpty(e.NewTextValue) && !IsValidNumberInput(e.NewTextValue))
        {
            entry.Text = e.OldTextValue;
        }
    }

    private void OnAgeTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;
        if (!string.IsNullOrEmpty(e.NewTextValue) && !IsValidNumberInput(e.NewTextValue))
        {
            entry.Text = e.OldTextValue;
        }
    }

    private void OnPushupsTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;
        if (!string.IsNullOrEmpty(e.NewTextValue) && !IsValidNumberInput(e.NewTextValue))
        {
            entry.Text = e.OldTextValue;
        }
    }

    private void OnPullupsTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;
        if (!string.IsNullOrEmpty(e.NewTextValue) && !IsValidNumberInput(e.NewTextValue))
        {
            entry.Text = e.OldTextValue;
        }
    }

    private void OnSquatsTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;
        if (!string.IsNullOrEmpty(e.NewTextValue) && !IsValidNumberInput(e.NewTextValue))
        {
            entry.Text = e.OldTextValue;
        }
    }

    // Ïğîâåğêà ââîäà öèôğ (òîëüêî öèôğû)
    private bool IsValidNumberInput(string text)
    {
        return text.All(char.IsDigit);
    }
}