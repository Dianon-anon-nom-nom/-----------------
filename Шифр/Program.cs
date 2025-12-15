using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VigenereCracker
{
    public partial class MainForm : Form
    {
        private TextBox inputTextBox;
        private TextBox keyLengthTextBox;
        private TextBox resultTextBox;
        private Button crackButton;
        private Button encryptButton;
        private Button decryptButton;
        private Button aboutButton;
        private Button helpButton;
        private Label titleLabel;
        private Label inputLabel;
        private Label resultLabel;
        private Label keyLengthLabel;
        private MenuStrip mainMenu;
        private Panel formulaPanel;
        private ComboBox languageComboBox;

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
            this.BackColor = Color.FromArgb(240, 240, 240);
        }

        private void InitializeComponent()
        {
            this.Text = "Взломщик шифра Виженера";
            this.Size = new Size(900, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void SetupUI()
        {
            // Главное меню
            mainMenu = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("Файл");
            var helpMenu = new ToolStripMenuItem("Справка");
            var aboutMenu = new ToolStripMenuItem("О программе");

            var exitItem = new ToolStripMenuItem("Выход");
            exitItem.Click += (s, e) => Application.Exit();

            fileMenu.DropDownItems.Add(exitItem);
            helpMenu.Click += (s, e) => ShowHelp();
            aboutMenu.Click += (s, e) => ShowAbout();

            mainMenu.Items.Add(fileMenu);
            mainMenu.Items.Add(helpMenu);
            mainMenu.Items.Add(aboutMenu);
            this.Controls.Add(mainMenu);

            // Заголовок
            titleLabel = new Label
            {
                Text = "ВЗЛОМЩИК ШИФРА ВИЖЕНЕРА",
                Font = new Font("Arial", 20, FontStyle.Bold),
                ForeColor = Color.Black,
                Location = new Point(250, 40),
                Size = new Size(400, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(titleLabel);

            // Выбор языка
            var languageLabel = new Label
            {
                Text = "Выберите алфавит:",
                Font = new Font("Arial", 11),
                Location = new Point(50, 90),
                Size = new Size(150, 25)
            };
            this.Controls.Add(languageLabel);

            languageComboBox = new ComboBox
            {
                Location = new Point(200, 90),
                Size = new Size(150, 25),
                Font = new Font("Arial", 11),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            languageComboBox.Items.AddRange(new object[] { "Русский", "Английский" });
            languageComboBox.SelectedIndex = 0;
            this.Controls.Add(languageComboBox);

            // Метка и поле для ввода текста
            inputLabel = new Label
            {
                Text = "Введите зашифрованный текст:",
                Font = new Font("Arial", 11),
                Location = new Point(50, 130),
                Size = new Size(300, 25)
            };
            this.Controls.Add(inputLabel);

            inputTextBox = new TextBox
            {
                Multiline = true,
                Location = new Point(50, 160),
                Size = new Size(800, 150),
                Font = new Font("Courier New", 10),
                ScrollBars = ScrollBars.Vertical
            };
            this.Controls.Add(inputTextBox);

            // Метка и поле для длины ключа
            keyLengthLabel = new Label
            {
                Text = "Длина ключа (определяется автоматически):",
                Font = new Font("Arial", 11),
                Location = new Point(50, 330),
                Size = new Size(350, 25)
            };
            this.Controls.Add(keyLengthLabel);

            keyLengthTextBox = new TextBox
            {
                Location = new Point(400, 330),
                Size = new Size(100, 25),
                Font = new Font("Arial", 11),
                ReadOnly = true
            };
            this.Controls.Add(keyLengthTextBox);

            // Кнопки
            crackButton = new Button
            {
                Text = "ВЗЛОМАТЬ",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Location = new Point(50, 380),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White
            };
            crackButton.Click += CrackButton_Click;
            this.Controls.Add(crackButton);

            encryptButton = new Button
            {
                Text = "ЗАШИФРОВАТЬ",
                Font = new Font("Arial", 11),
                Location = new Point(220, 380),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White
            };
            encryptButton.Click += EncryptButton_Click;
            this.Controls.Add(encryptButton);

            decryptButton = new Button
            {
                Text = "РАСШИФРОВАТЬ",
                Font = new Font("Arial", 11),
                Location = new Point(390, 380),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White
            };
            decryptButton.Click += DecryptButton_Click;
            this.Controls.Add(decryptButton);

            aboutButton = new Button
            {
                Text = "О ШИФРЕ",
                Font = new Font("Arial", 11),
                Location = new Point(560, 380),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White
            };
            aboutButton.Click += AboutButton_Click;
            this.Controls.Add(aboutButton);

            helpButton = new Button
            {
                Text = "СПРАВКА (F1)",
                Font = new Font("Arial", 11),
                Location = new Point(730, 380),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White
            };
            helpButton.Click += HelpButton_Click;
            this.Controls.Add(helpButton);

            // Метка и поле для результата
            resultLabel = new Label
            {
                Text = "Результат:",
                Font = new Font("Arial", 11),
                Location = new Point(50, 440),
                Size = new Size(100, 25)
            };
            this.Controls.Add(resultLabel);

            resultTextBox = new TextBox
            {
                Multiline = true,
                Location = new Point(50, 470),
                Size = new Size(800, 200),
                Font = new Font("Courier New", 10),
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true
            };
            this.Controls.Add(resultTextBox);

            // Панель с формулой
            formulaPanel = new Panel
            {
                Location = new Point(50, 680),
                Size = new Size(800, 60),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(250, 250, 250)
            };

            var formulaLabel = new Label
            {
                Text = "Формулы шифра Виженера:\n" +
                       "Шифрование: C = (P + K) mod N  |  Расшифровка: P = (C - K + N) mod N\n" +
                       "где C - зашифрованный символ, P - открытый текст, K - ключ, N - размер алфавита",
                Font = new Font("Arial", 9),
                Location = new Point(10, 10),
                Size = new Size(780, 40)
            };
            formulaPanel.Controls.Add(formulaLabel);
            this.Controls.Add(formulaPanel);

            // Настройка горячих клавиш
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                ShowHelp();
            }
        }

        // Основные функции работы с алфавитом
        private string GetAlphabet()
        {
            return languageComboBox.SelectedIndex == 0 ?
                "АБВГДЕЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ" :
                "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        }

        private int GetAlphabetSize()
        {
            return GetAlphabet().Length;
        }

        private bool IsValidChar(char c)
        {
            string alphabet = GetAlphabet();
            return alphabet.Contains(char.ToUpper(c));
        }

        private int CharToIndex(char c)
        {
            string alphabet = GetAlphabet();
            return alphabet.IndexOf(char.ToUpper(c));
        }

        private char IndexToChar(int index)
        {
            string alphabet = GetAlphabet();
            return alphabet[index % alphabet.Length];
        }

        private string PrepareText(string text)
        {
            StringBuilder result = new StringBuilder();
            foreach (char c in text)
            {
                if (IsValidChar(c))
                {
                    result.Append(char.ToUpper(c));
                }
                else if (c == ' ' || c == '\n' || c == '\r' || c == '\t')
                {
                    result.Append(' ');
                }
            }
            return result.ToString();
        }

        private void CrackButton_Click(object sender, EventArgs e)
        {
            string ciphertext = inputTextBox.Text;
            string alphabet = GetAlphabet();

            // Подготавливаем текст
            ciphertext = PrepareText(ciphertext);

            if (string.IsNullOrEmpty(ciphertext))
            {
                MessageBox.Show("Введите зашифрованный текст!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Определяем длину ключа с помощью индекса совпадений
                int keyLength = FindKeyLength(ciphertext);
                keyLengthTextBox.Text = keyLength.ToString();

                // Взламываем шифр
                string key = CrackVigenere(ciphertext, keyLength);
                string plaintext = DecryptVigenere(ciphertext, key);

                resultTextBox.Text = $"Найденный ключ: {key}\n\n" +
                                    $"Расшифрованный текст:\n{FormatText(plaintext)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при взломе: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int FindKeyLength(string text)
        {
            int maxLength = 15; // Максимальная предполагаемая длина ключа
            int alphabetSize = GetAlphabetSize();
            List<double> icValues = new List<double>();

            for (int keyLen = 1; keyLen <= maxLength; keyLen++)
            {
                double totalIC = 0;
                int validGroups = 0;

                for (int offset = 0; offset < keyLen; offset++)
                {
                    string subsequence = "";
                    for (int i = offset; i < text.Length; i += keyLen)
                    {
                        subsequence += text[i];
                    }

                    if (subsequence.Length > 1)
                    {
                        double ic = CalculateIndexOfCoincidence(subsequence);
                        if (!double.IsNaN(ic))
                        {
                            totalIC += ic;
                            validGroups++;
                        }
                    }
                }

                if (validGroups > 0)
                {
                    icValues.Add(totalIC / validGroups);
                }
                else
                {
                    icValues.Add(0);
                }
            }

            // Находим длину ключа с максимальным IC
            int bestLength = 1;
            double maxIC = icValues[0];

            for (int i = 1; i < icValues.Count; i++)
            {
                if (icValues[i] > maxIC * 1.1) // Ищем значительное увеличение
                {
                    maxIC = icValues[i];
                    bestLength = i + 1;
                }
            }

            return bestLength;
        }

        private double CalculateIndexOfCoincidence(string text)
        {
            int alphabetSize = GetAlphabetSize();
            int[] frequencies = new int[alphabetSize];

            foreach (char c in text)
            {
                if (IsValidChar(c))
                {
                    frequencies[CharToIndex(c)]++;
                }
            }

            double ic = 0;
            int n = text.Length;

            if (n <= 1)
                return 0;

            for (int i = 0; i < alphabetSize; i++)
            {
                ic += frequencies[i] * (frequencies[i] - 1);
            }

            return ic / (n * (n - 1));
        }

        private string CrackVigenere(string ciphertext, int keyLength)
        {
            int alphabetSize = GetAlphabetSize();
            char[] key = new char[keyLength];

            for (int i = 0; i < keyLength; i++)
            {
                // Собираем подпоследовательность для этой позиции ключа
                StringBuilder subsequence = new StringBuilder();
                for (int j = i; j < ciphertext.Length; j += keyLength)
                {
                    if (j < ciphertext.Length && ciphertext[j] != ' ')
                    {
                        subsequence.Append(ciphertext[j]);
                    }
                }

                if (subsequence.Length > 0)
                {
                    // Находим наиболее вероятный сдвиг
                    key[i] = FindBestShift(subsequence.ToString());
                }
                else
                {
                    key[i] = IndexToChar(0); // По умолчанию A или А
                }
            }

            return new string(key);
        }

        private char FindBestShift(string text)
        {
            int alphabetSize = GetAlphabetSize();

            // Частоты букв в русском языке
            double[] russianFrequencies = {
                0.0801, 0.0159, 0.0454, 0.0170, 0.0298, 0.0845, 0.0094, 0.0165,
                0.0735, 0.0121, 0.0349, 0.0440, 0.0321, 0.0670, 0.1097, 0.0281,
                0.0473, 0.0547, 0.0626, 0.0262, 0.0026, 0.0097, 0.0048, 0.0144,
                0.0073, 0.0036, 0.0004, 0.0190, 0.0174, 0.0032, 0.0064, 0.0201
            };

            // Частоты букв в английском языке
            double[] englishFrequencies = {
                0.082, 0.015, 0.028, 0.043, 0.127, 0.022, 0.020, 0.061, 0.070,
                0.002, 0.008, 0.040, 0.024, 0.067, 0.075, 0.019, 0.001, 0.060,
                0.063, 0.091, 0.028, 0.010, 0.023, 0.001, 0.020, 0.001
            };

            double[] frequencies = languageComboBox.SelectedIndex == 0 ?
                russianFrequencies : englishFrequencies;

            double maxCorrelation = 0;
            int bestShift = 0;

            for (int shift = 0; shift < alphabetSize; shift++)
            {
                double correlation = 0;
                int[] charFrequencies = new int[alphabetSize];
                int totalChars = 0;

                // Подсчитываем частоты в тексте со сдвигом
                foreach (char c in text)
                {
                    if (IsValidChar(c))
                    {
                        int originalIndex = CharToIndex(c);
                        int shiftedIndex = (originalIndex - shift + alphabetSize) % alphabetSize;
                        charFrequencies[shiftedIndex]++;
                        totalChars++;
                    }
                }

                if (totalChars == 0)
                    continue;

                // Вычисляем корреляцию с частотами языка
                for (int i = 0; i < alphabetSize && i < frequencies.Length; i++)
                {
                    correlation += (charFrequencies[i] / (double)totalChars) * frequencies[i];
                }

                if (correlation > maxCorrelation)
                {
                    maxCorrelation = correlation;
                    bestShift = shift;
                }
            }

            return IndexToChar(bestShift);
        }

        private void EncryptButton_Click(object sender, EventArgs e)
        {
            string plaintext = inputTextBox.Text;
            string key = ShowKeyInputDialog("Введите ключ для шифрования:");

            if (!string.IsNullOrEmpty(key))
            {
                try
                {
                    string alphabet = GetAlphabet();
                    key = PrepareText(key);
                    plaintext = PrepareText(plaintext);

                    string ciphertext = EncryptVigenere(plaintext, key);
                    resultTextBox.Text = $"Зашифрованный текст:\n{FormatText(ciphertext)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при шифровании: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DecryptButton_Click(object sender, EventArgs e)
        {
            string ciphertext = inputTextBox.Text;
            string key = ShowKeyInputDialog("Введите ключ для расшифровки:");

            if (!string.IsNullOrEmpty(key))
            {
                try
                {
                    string alphabet = GetAlphabet();
                    key = PrepareText(key);
                    ciphertext = PrepareText(ciphertext);

                    string plaintext = DecryptVigenere(ciphertext, key);
                    resultTextBox.Text = $"Расшифрованный текст:\n{FormatText(plaintext)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при расшифровке: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string EncryptVigenere(string plaintext, string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Ключ не может быть пустым");

            StringBuilder result = new StringBuilder();
            int alphabetSize = GetAlphabetSize();
            int keyIndex = 0;

            foreach (char c in plaintext)
            {
                if (c == ' ')
                {
                    result.Append(' ');
                }
                else if (IsValidChar(c))
                {
                    int p = CharToIndex(c);
                    int k = CharToIndex(key[keyIndex % key.Length]);
                    int encrypted = (p + k) % alphabetSize;
                    result.Append(IndexToChar(encrypted));
                    keyIndex++;
                }
            }

            return result.ToString();
        }

        private string DecryptVigenere(string ciphertext, string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Ключ не может быть пустым");

            StringBuilder result = new StringBuilder();
            int alphabetSize = GetAlphabetSize();
            int keyIndex = 0;

            foreach (char c in ciphertext)
            {
                if (c == ' ')
                {
                    result.Append(' ');
                }
                else if (IsValidChar(c))
                {
                    int c_val = CharToIndex(c);
                    int k = CharToIndex(key[keyIndex % key.Length]);
                    int decrypted = (c_val - k + alphabetSize) % alphabetSize;
                    result.Append(IndexToChar(decrypted));
                    keyIndex++;
                }
            }

            return result.ToString();
        }

        private string FormatText(string text)
        {
            // Разбиваем текст на группы по 5 символов для лучшей читаемости
            StringBuilder result = new StringBuilder();
            int count = 0;

            foreach (char c in text)
            {
                result.Append(c);
                count++;

                if (count % 5 == 0)
                {
                    result.Append(' ');
                }
            }

            return result.ToString();
        }

        private string ShowKeyInputDialog(string message)
        {
            Form inputForm = new Form
            {
                Width = 300,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Ввод ключа",
                StartPosition = FormStartPosition.CenterParent
            };

            Label label = new Label { Text = message, Left = 20, Top = 20, Width = 250 };
            TextBox textBox = new TextBox { Left = 20, Top = 50, Width = 240 };
            Button okButton = new Button { Text = "OK", Left = 160, Top = 80, Width = 100 };

            okButton.Click += (s, e) => { inputForm.DialogResult = DialogResult.OK; };
            inputForm.AcceptButton = okButton;

            inputForm.Controls.Add(label);
            inputForm.Controls.Add(textBox);
            inputForm.Controls.Add(okButton);

            return inputForm.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        private void AboutButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Шифр Виженера - это метод полиалфавитного шифрования текста.\n\n" +
                "Особенности:\n" +
                "• Использует ключевое слово для шифрования\n" +
                "• Каждая буква ключа определяет сдвиг для соответствующей буквы текста\n" +
                "• Более устойчив к частотному анализу, чем простой шифр Цезаря\n\n" +
                "Формулы:\n" +
                "Шифрование: C = (P + K) mod N\n" +
                "Расшифровка: P = (C - K + N) mod N\n" +
                "где N - размер алфавита (32 для русского, 26 для английского)",
                "О шифре Виженера",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void ShowHelp()
        {
            MessageBox.Show(
                "ИНСТРУКЦИЯ ПО ИСПОЛЬЗОВАНИЮ:\n\n" +
                "1. Выберите алфавит (русский или английский)\n" +
                "2. Введите текст в поле ввода\n" +
                "3. Нажмите кнопку 'ВЗЛОМАТЬ' для автоматического определения ключа\n" +
                "4. Программа определит длину ключа и попытается его расшифровать\n" +
                "5. Для ручного шифрования/расшифровки используйте соответствующие кнопки\n" +
                "6. Кнопка 'О ШИФРЕ' показывает информацию о шифре Виженера\n" +
                "7. Горячая клавиша F1 - вызов справки\n\n" +
                "Метод взлома основан на индексе совпадений (Index of Coincidence)\n" +
                "и частотном анализе текста.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void ShowAbout()
        {
            MessageBox.Show(
                "ПРОГРАММА ДЛЯ ВЗЛОМА ШИФРА ВИЖЕНЕРА\n\n" +
                "Автор: Маяренко Даниил Владимирович\n" +
                "Группа: 337\n" +
                "Год: 2025\n" +
                "Колледж: Колледж электроники и информационных технологий\n" +
                "Кафедра: МДК 02.02 Криптографическая защита информации\n\n" +
                "Программа использует метод индекса совпадений\n" +
                "для статистического определения длины ключа\n" +
                "и частотный анализ для определения символов ключа.\n\n" +
                "Поддерживает русский (32 буквы) и английский (26 букв) алфавиты.",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void HelpButton_Click(object sender, EventArgs e)
        {
            ShowHelp();
        }
    }

    class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}