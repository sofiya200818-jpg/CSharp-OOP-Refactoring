using System.Drawing;
using Game.Core.Characters;
using Game.Core.Engine;
using Infra.Data;
using Infra.WebApi;

namespace GUI.App;

public sealed class MainForm : Form
{
    private readonly JsonCharacterRepository _repository = new();
    private readonly GenshinApiClient _api = new();
    private readonly CharacterImageCache _imageCache = new();
    private readonly FlowLayoutPanel _cards = new();
    private readonly ComboBox _first = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
    private readonly ComboBox _second = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };
    private readonly TextBox _log = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Font = new Font("Consolas", 10) };
    private readonly TextBox _apiId = new() { Width = 180, PlaceholderText = "Наприклад: amber" };
    private TurnBasedGame? _game;

    public MainForm()
    {
        Text = "Genshin — каталог персонажів та гра";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 650);
        Size = new Size(1120, 780);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        var catalogTab = new TabPage("Каталог персонажів");
        var gameTab = new TabPage("Текстова гра");
        tabs.TabPages.Add(catalogTab);
        tabs.TabPages.Add(gameTab);
        Controls.Add(tabs);

        var catalogRoot = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        catalogTab.Controls.Add(catalogRoot);
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
        var loadButton = new Button { Text = "Оновити каталог", AutoSize = true };
        var importButton = new Button { Text = "Завантажити персонажа з API", AutoSize = true };
        top.Controls.Add(new Label { Text = "ID персонажа:", AutoSize = true, Padding = new Padding(0, 9, 0, 0) });
        top.Controls.Add(_apiId);
        top.Controls.Add(importButton);
        top.Controls.Add(loadButton);
        catalogRoot.Controls.Add(_cards);
        catalogRoot.Controls.Add(top);
        _cards.Dock = DockStyle.Fill;
        _cards.AutoScroll = true;
        _cards.Padding = new Padding(5);
        _cards.WrapContents = true;
        _cards.FlowDirection = FlowDirection.LeftToRight;
        loadButton.Click += async (_, _) => await RefreshCatalogAsync();
        importButton.Click += async (_, _) => await ImportCharacterAsync();

        BuildGameTab(gameTab);
        RefreshCharacterSelectors();
        _ = RefreshCatalogAsync();
    }

    private void BuildGameTab(TabPage tab)
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), RowCount = 3, ColumnCount = 1 };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tab.Controls.Add(root);

        var setup = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        setup.Controls.Add(new Label { Text = "Перший персонаж:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
        setup.Controls.Add(_first);
        setup.Controls.Add(new Label { Text = "Другий персонаж:", AutoSize = true, Padding = new Padding(8, 8, 0, 0) });
        setup.Controls.Add(_second);
        var start = new Button { Text = "Нова гра", AutoSize = true };
        var load = new Button { Text = "Завантажити сейв", AutoSize = true };
        var save = new Button { Text = "Зберегти сейв як...", AutoSize = true };
        setup.Controls.Add(start); setup.Controls.Add(load); setup.Controls.Add(save);
        root.Controls.Add(setup, 0, 0);
        root.Controls.Add(_log, 0, 1);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        foreach (var item in new[] { ("Атака", GameAction.Attack), ("Здібність", GameAction.Ability), ("Лікування", GameAction.Heal), ("Захист", GameAction.Defend) })
        {
            var button = new Button { Text = item.Item1, AutoSize = true, Enabled = false, Tag = item.Item2 };
            button.Click += async (_, _) => await PerformActionAsync((GameAction)button.Tag!);
            actions.Controls.Add(button);
        }
        root.Controls.Add(actions, 0, 2);

        start.Click += (_, _) => StartGame();
        save.Click += async (_, _) => await SaveGameAsAsync();
        load.Click += async (_, _) => await LoadGameFromFileAsync();
        _log.Tag = actions;
    }

    private async Task RefreshCatalogAsync()
    {
        try
        {
            _cards.Controls.Clear();
            foreach (var character in _repository.GetAll())
                await AddCharacterCardAsync(character);
            Append("Каталог оновлено. Персонажів: " + _repository.GetAll().Count);
            RefreshCharacterSelectors();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task ImportCharacterAsync()
    {
        string id = _apiId.Text.Trim();
        if (id.Length == 0) { MessageBox.Show("Введіть ID персонажа, наприклад amber."); return; }
        try
        {
            UseWaitCursor = true;
            var data = await _api.GetCharacterAsync(id);
            var character = new GenshinCharacter(data.Id, data.Name, data.Description, data.Element, data.WeaponType, data.Rarity, data.Abilities);
            _repository.Add(character);
            string imagePath = await _imageCache.GetPortraitAsync(id);
            Append($"Додано {data.Name}. Портрет: {imagePath}");
            await RefreshCatalogAsync();
        }
        catch (Exception ex) { ShowError(ex); }
        finally { UseWaitCursor = false; }
    }

    private async Task AddCharacterCardAsync(Character character)
    {
        var card = new Panel { Width = 245, Height = 300, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(8), Padding = new Padding(8) };
        var picture = new PictureBox { Width = 210, Height = 165, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Gainsboro, Dock = DockStyle.Top };
        card.Controls.Add(picture);
        string details = $"{character.Name}\nHP: {character.Health} | Броня: {character.Armor}\nАтака: {character.AttackPower}";
        if (character is GenshinCharacter g)
        {
            details += $"\nЕлемент: {g.Element}\nЗброя: {g.WeaponType}\nРідкість: {g.Rarity}★\n{g.Description}";
            try
            {
                string path = await _imageCache.GetPortraitAsync(g.ApiId);
                using var stream = File.OpenRead(path);
                using var loaded = Image.FromStream(stream);
                picture.Image = new Bitmap(loaded);
            }
            catch { /* картка залишається доступною навіть без портрета */ }
        }
        var label = new Label { Text = details, Dock = DockStyle.Fill, AutoEllipsis = true, Padding = new Padding(3), AutoSize = false };
        card.Controls.Add(label);
        _cards.Controls.Add(card);
    }

    private void RefreshCharacterSelectors()
    {
        var names = _repository.GetAll().Select(c => c.Name).ToArray();
        string? first = _first.SelectedItem as string;
        string? second = _second.SelectedItem as string;
        _first.Items.Clear(); _second.Items.Clear();
        _first.Items.AddRange(names); _second.Items.AddRange(names);
        if (names.Length > 0) { _first.SelectedItem = names.Contains(first) ? first : names[0]; _second.SelectedItem = names.Contains(second) ? second : names[Math.Min(1, names.Length - 1)]; }
    }

    private void StartGame()
    {
        if (_first.SelectedItem is not string firstName || _second.SelectedItem is not string secondName || firstName == secondName)
        { MessageBox.Show("Оберіть двох різних персонажів."); return; }
        if (!_repository.TryGet(firstName, out var first) || !_repository.TryGet(secondName, out var second)) return;
        _game = new TurnBasedGame(first!, second!);
        _log.Clear(); Append("Гру розпочато!"); UpdateGameStatus(); SetActionsEnabled(true);
    }

    private async Task PerformActionAsync(GameAction action)
    {
        if (_game is null || _game.IsFinished) return;
        try
        {
            string result = _game.Perform(action);
            Append(result);
            UpdateGameStatus();
            await SaveGameAsync(false);
            if (_game.IsFinished) { Append("Гру завершено!"); SetActionsEnabled(false); }
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task SaveGameAsync(bool showMessage = true)
    {
        if (_game is null) { if (showMessage) MessageBox.Show("Спочатку розпочніть або завантажте гру."); return; }
        try { await TurnBasedGame.SaveAsync(_game); if (showMessage) Append("Сейв збережено: " + TurnBasedGame.LastSavePath); }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task SaveGameAsAsync()
    {
        if (_game is null) { MessageBox.Show("Спочатку розпочніть або завантажте гру."); return; }
        using var dialog = new SaveFileDialog { Filter = "Файл збереження (*.json)|*.json", FileName = "game-save.json", InitialDirectory = Path.Combine(Environment.CurrentDirectory, "data") };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try { await TurnBasedGame.SaveAsync(_game, dialog.FileName); Append("Сейв збережено: " + dialog.FileName); }
        catch (Exception ex) { ShowError(ex); }
    }

    private async Task LoadGameFromFileAsync()
    {
        using var dialog = new OpenFileDialog { Filter = "Файл збереження (*.json)|*.json", InitialDirectory = Path.Combine(Environment.CurrentDirectory, "data"), Title = "Оберіть файл збереження" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        await LoadGameAsync(dialog.FileName);
    }

    private async Task LoadGameAsync(string? path = null)
    {
        try
        {
            var data = await TurnBasedGame.LoadAsync(path ?? TurnBasedGame.LastSavePath);
            if (!_repository.TryGet(data.FirstCharacter, out var first) || !_repository.TryGet(data.SecondCharacter, out var second))
            { MessageBox.Show("Спочатку додайте обох персонажів до каталогу."); return; }
            _game = TurnBasedGame.Restore(data, first!, second!);
            _log.Clear(); Append($"Сейв завантажено. Хід {_game.Turn}.");
            foreach (var entry in _game.History) Append($"Хід {entry.Turn}: {entry.Actor} — {entry.Action}; {entry.Result}");
            UpdateGameStatus(); SetActionsEnabled(!_game.IsFinished);
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void UpdateGameStatus()
    {
        if (_game is null) return;
        Append($"Хід {_game.Turn}. Діє: {_game.CurrentPlayer.Name}; ціль: {_game.CurrentTarget.Name}.");
        Append($"{_game.Players[0].Name}: HP {_game.Players[0].Health}, броня {_game.Players[0].Armor} | {_game.Players[1].Name}: HP {_game.Players[1].Health}, броня {_game.Players[1].Armor}");
    }

    private void SetActionsEnabled(bool enabled)
    {
        if (_log.Tag is FlowLayoutPanel panel)
            foreach (Control control in panel.Controls) control.Enabled = enabled;
    }

    private void Append(string message) => _log.AppendText(message + Environment.NewLine);
    private static void ShowError(Exception ex) => MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
