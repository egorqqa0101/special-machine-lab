using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SpecialMachineApp;

namespace Lab6Avalonia
{
    public partial class MainWindow : Window
    {
        private readonly MachineContainer _container = new MachineContainer();

        public MainWindow()
        {
            InitializeComponent();
            SeedInitialData();
            RefreshValueComboBox();
            ExecuteQuery(_ => true);
        }

        private void SeedInitialData()
        {
            _container.Add(new Ambulance("Скорая-1", "А101МР", 1.5, 3, 2));
            _container.Add(new FireTruck("Пожарная-1", "П202КХ", 5.0, 6, 3000));
            _container.Add(new FireLadderTruck("Автолестница-1", "Л303ВТ", 7.2, 4, 2000, 32.5));
            _container.Add(new PoliceCar("Патруль-1", "М404ОО", 0.8, 2, "ГИБДД"));
        }

        private void ClassComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ExtraLabel == null || ExtraTextBox == null) return;

            switch (ClassComboBox.SelectedIndex)
            {
                case 0:
                    ExtraLabel.Text = "Вместимость пациентов (PatientCapacity, int):";
                    ExtraTextBox.PlaceholderText = "Например: 2";
                    break;
                case 1:
                    ExtraLabel.Text = "Объём воды (WaterCapacity, double):";
                    ExtraTextBox.PlaceholderText = "Например: 3000";
                    break;
                case 2:
                    ExtraLabel.Text = "Высота лестницы (LadderHeight, double):";
                    ExtraTextBox.PlaceholderText = "Например: 32.5";
                    break;
                case 3:
                    ExtraLabel.Text = "Отдел (Department, string):";
                    ExtraTextBox.PlaceholderText = "Например: ГИБДД";
                    break;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = NameTextBox.Text?.Trim() ?? "";
                string number = NumberTextBox.Text?.Trim() ?? "";

                if (!double.TryParse(LoadCapacityTextBox.Text?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double loadCapacity))
                    throw new ArgumentException("Некорректная грузоподъёмность (ожидается число).");

                if (!int.TryParse(CrewSizeTextBox.Text, out int crewSize))
                    throw new ArgumentException("Некорректный размер экипажа (ожидается целое число).");

                string extra = ExtraTextBox.Text?.Trim() ?? "";
                SpecialMachine machine = ClassComboBox.SelectedIndex switch
                {
                    0 => new Ambulance(name, number, loadCapacity, crewSize,
                        int.TryParse(extra, out int patients) ? patients : throw new ArgumentException("Вместимость пациентов должна быть целым числом.")),
                    1 => new FireTruck(name, number, loadCapacity, crewSize,
                        double.TryParse(extra.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double water) ? water : throw new ArgumentException("Объём воды должен быть числом.")),
                    2 => new FireLadderTruck(name, number, loadCapacity, crewSize, 2000,
                        double.TryParse(extra.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double height) ? height : throw new ArgumentException("Высота лестницы должна быть числом.")),
                    3 => new PoliceCar(name, number, loadCapacity, crewSize, extra),
                    _ => throw new InvalidOperationException("Неизвестный тип машины.")
                };

                _container.Add(machine);
                StatusTextBlock.Text = $"Добавлено: {machine.Name} (всего в коллекции: {_container.Count})";

                NameTextBox.Text = "";
                NumberTextBox.Text = "";
                LoadCapacityTextBox.Text = "";
                CrewSizeTextBox.Text = "";
                ExtraTextBox.Text = "";

                RefreshValueComboBox();
                ExecuteQuery(_ => true);
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void FieldComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshValueComboBox();
        }

        private string GetSelectedField()
        {
            return (FieldComboBox?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Name";
        }

        private void RefreshValueComboBox()
        {
            if (ValueComboBox == null) return;

            string field = GetSelectedField();
            var values = _container
                .Select(m => GetFieldValue(m, field))
                .Distinct()
                .ToList();

            ValueComboBox.ItemsSource = values;
            if (values.Count > 0)
            {
                ValueComboBox.SelectedIndex = 0;
            }
        }

        private static string GetFieldValue(SpecialMachine machine, string field)
        {
            return field switch
            {
                "Name" => machine.Name,
                "Number" => machine.Number,
                "LoadCapacity" => machine.LoadCapacity.ToString(CultureInfo.InvariantCulture),
                "CrewSize" => machine.CrewSize.ToString(CultureInfo.InvariantCulture),
                _ => ""
            };
        }

        private void QueryButton_Click(object sender, RoutedEventArgs e)
        {
            string field = GetSelectedField();
            string op = (OperatorComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "все";
            string selectedValue = ValueComboBox.SelectedItem?.ToString() ?? "";

            Func<SpecialMachine, bool> predicate = BuildPredicate(field, op, selectedValue);
            ExecuteQuery(predicate);
        }

        private static Func<SpecialMachine, bool> BuildPredicate(string field, string op, string targetValue)
        {
            if (op == "все" || string.IsNullOrEmpty(targetValue))
                return _ => true;

            return machine =>
            {
                if (field == "LoadCapacity")
                {
                    double target = double.Parse(targetValue, CultureInfo.InvariantCulture);
                    return op switch
                    {
                        "=" => Math.Abs(machine.LoadCapacity - target) < 1e-9,
                        ">" => machine.LoadCapacity > target,
                        "<" => machine.LoadCapacity < target,
                        _ => true
                    };
                }

                if (field == "CrewSize")
                {
                    int target = int.Parse(targetValue, CultureInfo.InvariantCulture);
                    return op switch
                    {
                        "=" => machine.CrewSize == target,
                        ">" => machine.CrewSize > target,
                        "<" => machine.CrewSize < target,
                        _ => true
                    };
                }

                string actual = GetFieldValue(machine, field);
                int cmp = string.Compare(actual, targetValue, StringComparison.OrdinalIgnoreCase);
                return op switch
                {
                    "=" => cmp == 0,
                    ">" => cmp > 0,
                    "<" => cmp < 0,
                    _ => true
                };
            };
        }

        private void ExecuteQuery(Func<SpecialMachine, bool> filter)
        {
            var results = _container.Where(filter).Select(m => m.ToString()).ToList();
            ResultsListBox.ItemsSource = results;
            ResultsHeaderTextBlock.Text = $"Результаты ({results.Count}):";
        }
    }
}