using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;

namespace LinqTasksApp
{
    //Модель страны для Задания 4
    public class Country
    {
        public string Name { get; set; }
        public long Population { get; set; }
    }

    public partial class MainWindow : Window
    {
        private readonly string projectDir =
            Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\"));

        public MainWindow()
        {
            InitializeComponent();
        }


        //Скрывает все панели заданий
        private void HideAll()
        {
            Panel1.Visibility = Visibility.Collapsed;
            Panel2.Visibility = Visibility.Collapsed;
            Panel3.Visibility = Visibility.Collapsed;
            Panel4.Visibility = Visibility.Collapsed;
        }

        //Показывает панель Задания 1
        private void Task1_Click(object sender, RoutedEventArgs e)
        {
            HideAll();
            Panel1.Visibility = Visibility.Visible;
        }

        //Показывает панель Задания 2
        private void Task2_Click(object sender, RoutedEventArgs e)
        {
            HideAll();
            Panel2.Visibility = Visibility.Visible;
        }

        //Показывает панель Задания 3
        private void Task3_Click(object sender, RoutedEventArgs e)
        {
            HideAll();
            Panel3.Visibility = Visibility.Visible;
        }

        //Показывает панель Задания 4
        private void Task4_Click(object sender, RoutedEventArgs e)
        {
            HideAll();
            Panel4.Visibility = Visibility.Visible;
        }

        //Закрывает приложение
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        //Загружает содержимое выбранного файла из директории
        private void Load1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fileName = txtPath1.Text.Trim();
                string fullPath = Path.Combine(projectDir, fileName);

                if (!File.Exists(fullPath))
                {
                    MessageBox.Show("Файл не найден: " + fullPath, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                txtFile1.Text = File.ReadAllText(fullPath);
                txtResult1.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //Подсчёт вхождений слова в текст без учёта регистра
        private void Find1_Click(object sender, RoutedEventArgs e)
        {
            string word = txtWord1.Text.Trim();
            string text = txtFile1.Text;

            if (string.IsNullOrWhiteSpace(word))
            {
                MessageBox.Show("Введите искомое слово.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Сначала загрузите текстовый файл.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int count = CountOccurrences(text, word);
            txtResult1.Text = $"Были найдены {count} вхождения(ий) поискового запроса \"{word}\"";
        }

        //Разбивает текст на слова и через LINQ считает совпадения
        private int CountOccurrences(string text, string word)
        {
            string[] words = Regex.Split(text, @"\W+");

            int count = words
                .Where(w => !string.IsNullOrEmpty(w))
                .Count(w => string.Equals(w, word, StringComparison.OrdinalIgnoreCase));

            return count;
        }

        //Возвращает массив строк из текста ввода
        private string[] GetArray2()
        {
            string[] arr = txtInput2.Text.Split(
                new char[] { ' ', ',', '\r', '\n', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            return arr;
        }

        //А) Подсчёт всех цифр во всех элементах массива
        private void Digits2_Click(object sender, RoutedEventArgs e)
        {
            string[] arr = GetArray2();
            if (arr.Length == 0) { Warn2(); return; }

            List<char> digits = arr.SelectMany(s => s.Where(char.IsDigit)).ToList();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Найденные цифры: " + string.Join(" ", digits));
            sb.AppendLine("Количество: " + digits.Count);
            txtOutput2.Text = sb.ToString();
        }

        //Б) Все элементы до первого "/"
        private void Before2_Click(object sender, RoutedEventArgs e)
        {
            string[] arr = GetArray2();
            if (arr.Length == 0) { Warn2(); return; }

            List<string> before = arr.TakeWhile(s => s != "/").ToList();
            txtOutput2.Text = "Элементы до '/':\n" + string.Join("\n", before);
        }

        //В) Элементы после "/" с инверсией регистра + запись в файл
        private void After2_Click(object sender, RoutedEventArgs e)
        {
            string[] arr = GetArray2();
            if (arr.Length == 0) { Warn2(); return; }

            if (!arr.Contains("/"))
            {
                MessageBox.Show("Символ '/' не найден в массиве.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            List<string> after = arr
                .SkipWhile(s => s != "/")
                .Skip(1)
                .Select(InvertCase)
                .ToList();

            //Файл создаётся в директории проекта
            string outPath = Path.Combine(projectDir, "task2_result.txt");
            File.WriteAllLines(outPath, after);

            txtOutput2.Text = "Элементы после '/' с инверсией регистра:\n" +
                              string.Join("\n", after) +
                              $"\n\nРезультат сохранён в файл: {outPath}";
        }

        //Инвертирует регистр каждого символа строки
        private string InvertCase(string s)
        {
            char[] chars = s.Select(c =>
                char.IsUpper(c) ? char.ToLower(c) :
                char.IsLower(c) ? char.ToUpper(c) : c).ToArray();

            return new string(chars);
        }

        //Предупреждение о пустом массиве
        private void Warn2()
        {
            MessageBox.Show("Введите хотя бы один элемент массива.", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        //Разбирает строку ввода в массив
        private double[] ParseNumbers3()
        {
            string[] parts = txtInput3.Text.Split(
                new char[] { ';', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            CultureInfo ru = new CultureInfo("ru-RU");
            List<double> list = new List<double>();

            foreach (string raw in parts)
            {
                string p = raw.Trim().Replace('.', ',');
                if (p.Length == 0) continue;
                list.Add(double.Parse(p, ru));
            }

            return list.ToArray();
        }

        //а) Группировка чисел и подсчёт их частот
        private void Freq3_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double[] arr = ParseNumbers3();
                if (arr.Length == 0) { Warn3(); return; }

                IEnumerable<IGrouping<double, double>> groups = arr.GroupBy(x => x);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Число       Частота");
                sb.AppendLine("------------------------");

                foreach (IGrouping<double, double> g in groups.OrderByDescending(g => g.Count()))
                {
                    double number = g.Key;
                    int cnt = g.Count();
                    sb.AppendLine($"{number,-10} {cnt}");
                }
                txtOutput3.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //б) Новый массив, где каждое число умножено на его частоту
        private void Mul3_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double[] arr = ParseNumbers3();
                if (arr.Length == 0) { Warn3(); return; }

                Dictionary<double, int> freq = arr
                    .GroupBy(x => x)
                    .ToDictionary(g => g.Key, g => g.Count());

                double[] newArr = arr.Select(x => x * freq[x]).ToArray();

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Старый массив : " + string.Join("; ", arr));
                sb.AppendLine("Новый массив  : " + string.Join("; ", newArr));
                sb.AppendLine();
                sb.AppendLine("Число (нового)   Частота (старого)");
                sb.AppendLine("---------------------------------------");

                for (int i = 0; i < newArr.Length; i++)
                {
                    double val = newArr[i];
                    int oldFreq = freq[arr[i]];
                    sb.AppendLine($"{val,-15} {oldFreq}");
                }

                txtOutput3.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //Предупреждение о пустом массиве
        private void Warn3()
        {
            MessageBox.Show("Введите хотя бы одно число.", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        //Чтение файла стран и сортировка по длине названия затем по имени
        private void Show4_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fileName = txtPath4.Text.Trim();
                string fullPath = Path.Combine(projectDir, fileName);

                if (!File.Exists(fullPath))
                {
                    MessageBox.Show("Файл не найден: " + fullPath, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                long n;
                if (!long.TryParse(txtN4.Text.Replace(" ", ""), out n))
                {
                    MessageBox.Show("Введите корректное число n.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                List<Country> countries = ReadCountries(fullPath);

                List<Country> result = countries
                    .Where(c => c.Population > n)
                    .OrderBy(c => c.Name.Length)
                    .ThenBy(c => c.Name)
                    .ToList();

                dgCountries.ItemsSource = result;

                if (result.Count == 0)
                {
                    MessageBox.Show("Нет стран с населением больше " + n, "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //Парсит файл стран: «Название Население»
        private List<Country> ReadCountries(string path)
        {
            List<Country> list = new List<Country>();
            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                Match match = Regex.Match(line.Trim(), @"^(.+?)\s+([\d\s]+)$");
                if (!match.Success) continue;

                string name = match.Groups[1].Value.Trim();
                string popStr = match.Groups[2].Value.Replace(" ", "");

                long pop;
                if (long.TryParse(popStr, out pop))
                {
                    Country c = new Country();
                    c.Name = name;
                    c.Population = pop;
                    list.Add(c);
                }
            }
            return list;
        }
    }
}