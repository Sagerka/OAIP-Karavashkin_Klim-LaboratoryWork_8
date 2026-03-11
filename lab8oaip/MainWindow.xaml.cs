using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace lab8oaip
{
    public partial class MainWindow : Window
    {
        
        private Stack<string> booksStack = new Stack<string>();

        public MainWindow()
        {
            InitializeComponent();
            ListBoxLog.Items.Add("Готово. Команды: put, take, top, clear");
        }

        private void TextBoxInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string input = TextBoxInput.Text.Trim();
                if (input == "") return;

                
                string[] parts = input.Split(' ', 2);
                string cmd = parts[0].ToLower();
                string arg = parts.Length > 1 ? parts[1] : "";

                
                switch (cmd)
                {
                    case "put":
                        if (arg != "")
                        {
                            booksStack.Push(arg);
                            ListBoxLog.Items.Add($"[OK] Положена книга: {arg}");
                        }
                        else
                        {
                            ListBoxLog.Items.Add("[Ошибка] Введите: put НазваниеКниги");
                        }
                        break;

                    case "take":
                        if (booksStack.Count > 0)
                        {
                            string book = booksStack.Pop();
                            ListBoxLog.Items.Add($"[OK] Взята книга: {book}");
                        }
                        else
                        {
                            ListBoxLog.Items.Add("[Ошибка] Стол пуст (нечего брать)");
                        }
                        break;

                    case "top":
                        if (booksStack.Count > 0)
                        {
                            ListBoxLog.Items.Add($"[Инфо] Верхняя книга: {booksStack.Peek()}");
                        }
                        else
                        {
                            ListBoxLog.Items.Add("[Ошибка] Стол пуст");
                        }
                        break;

                    case "clear":
                        booksStack.Clear();
                        ListBoxLog.Items.Add("[OK] Все книги убраны");
                        break;

                    default:
                        ListBoxLog.Items.Add($"[Ошибка] Неизвестная команда: {cmd}");
                        break;
                }

                // обнова интерфейса
                ListBoxState.Items.Clear();
                foreach (var item in booksStack)
                {
                    ListBoxState.Items.Add(item);
                }

                TextBoxInput.Clear();
            }
        }
    }
}