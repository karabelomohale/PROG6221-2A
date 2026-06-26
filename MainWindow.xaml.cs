using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MemoryRecall
{
    public partial class MainWindow : Window
    {
        private string userName = "";
        private string usersFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.txt");
        private string chatHistoryFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ChatHistory.txt");

        private Response bot = new Response();
        private VoicePlayer audioPlayer = new VoicePlayer();
        private ActivityLogger logger = new ActivityLogger();
        private DatabaseHelper dbHelper = new DatabaseHelper();
        private QuizManager quizManager = new QuizManager();

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            txtName.Focus();

            // UPGRADED: Disable Send button initially
            btnSend.IsEnabled = false;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await Task.Delay(500);
                audioPlayer.PlayGreeting();
            }
            catch { }
        }

        // LOGIN / STARTUP LOGIC

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            StartChatSession();
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) StartChatSession();
        }

        private void StartChatSession()
        {
            string name = txtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter your name.", "Input Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!Regex.IsMatch(name, @"^[a-zA-Z\s\-]+$"))
            {
                MessageBox.Show("Name may only contain letters, spaces and hyphens.", "Invalid Name", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            userName = name;
            try { bot.SetUserMemory(userName); } catch { }

            StartupScreen.Visibility = Visibility.Collapsed;
            ChatScreen.Visibility = Visibility.Visible;

            bool returningUser = false;
            try
            {
                if (File.Exists(usersFile))
                {
                    string[] users = File.ReadAllLines(usersFile);
                    returningUser = users.Any(u => u.Equals(userName, StringComparison.OrdinalIgnoreCase));
                }

                if (!returningUser)
                {
                    File.AppendAllText(usersFile, userName + Environment.NewLine);
                }
            }
            catch { }

            if (returningUser)
            {
                AppendMessage("Talkly", $"Welcome back, {userName}! It's great to see you again.");
                logger.Log($"{userName} logged back in.");
            }
            else
            {
                AppendMessage("Talkly", $"Welcome {userName}! Ask me anything about cybersecurity.");
                logger.Log($"New user created: {userName}");
            }

            UpdateActivityLogUI();
            RefreshTasksUI();
            LoadNextQuizQuestion();

            txtInput.Focus();
        }

        // TAB 1: CHAT LOGIC WITH TYPING EFFECT

        private void btnSend_Click(object sender, RoutedEventArgs e)
        {
            ProcessUserMessage();
        }

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && btnSend.IsEnabled)
            {
                e.Handled = true;
                ProcessUserMessage();
            }
        }

        private void txtInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            btnSend.IsEnabled = !string.IsNullOrWhiteSpace(txtInput.Text);
        }

        private async void ProcessUserMessage()
        {
            string message = txtInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(message)) return;

            AppendMessage(userName, message);
            logger.Log($"Asked Talkly a question.");
            UpdateActivityLogUI();

            txtInput.Clear();

            string reply;
            try
            {
                reply = bot.ChatBotResponse(message, userName);
            }
            catch (Exception ex)
            {
                reply = $"Sorry, an error occurred: {ex.Message}";
            }

            await TypeBotMessage("Talkly", reply);
        }

        private async Task TypeBotMessage(string sender, string message)
        {
            txtChatHistory.Text += $"[{DateTime.Now:HH:mm}] {sender}: ";

            foreach (char letter in message)
            {
                txtChatHistory.Text += letter;
                ChatScroll.ScrollToEnd();
                await Task.Delay(10);
            }

            txtChatHistory.Text += "\n\n";
            SaveChatToFile($"[{DateTime.Now:HH:mm}] {sender}: {message}");
        }

        private void AppendMessage(string sender, string message)
        {
            string line = $"[{DateTime.Now:HH:mm}] {sender}: {message}";
            txtChatHistory.Text += line + "\n\n";
            SaveChatToFile(line);
            ChatScroll.ScrollToEnd();
        }

        private void SaveChatToFile(string text)
        {
            try { File.AppendAllText(chatHistoryFile, text + Environment.NewLine); } catch { }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtChatHistory.Text = "";
            AppendMessage("Talkly", "Chat cleared successfully.");
            logger.Log("Cleared chat history.");
            UpdateActivityLogUI();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }

        // TAB 2: TASK MANAGER LOGIC

        private void RefreshTasksUI()
        {
            try
            {
                lstTasks.Items.Clear();

                // Try to pull from the SQL Database
                foreach (var task in dbHelper.GetTasks())
                {
                    lstTasks.Items.Add(task.ToString());
                }
            }
            catch (Exception ex)
            {
                // If the database fails, don't crash! Show us the error instead.
                MessageBox.Show($"Could not load tasks. Database Error: {ex.Message}", "Connection Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAddTask_Click(object sender, RoutedEventArgs e)
        {
            string title = txtTaskTitle.Text.Trim();
            string description = txtTaskDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Task Title is required.");
                return;
            }

            // Save to SQL Database instead of temporary memory
            dbHelper.AddTask(title, description);

            RefreshTasksUI();

            logger.Log($"Added new database task: {title}");
            UpdateActivityLogUI();

            txtTaskTitle.Clear();
            txtTaskDescription.Clear();
            // Assuming you have a DatePicker named dpReminder in your XAML.
            // If not, you can safely remove this next line.
            // dpReminder.SelectedDate = null; 
        }

        private void btnCompleteTask_Click(object sender, RoutedEventArgs e)
        {
            int index = lstTasks.SelectedIndex;
            if (index >= 0)
            {
                // Grab the list of tasks to find the specific title
                var tasks = dbHelper.GetTasks();
                string titleToComplete = tasks[index].Title;

                // Remove it from the database
                dbHelper.DeleteTask(titleToComplete);
                RefreshTasksUI();

                logger.Log($"Completed task: {titleToComplete}");
                UpdateActivityLogUI();

                MessageBox.Show("Task Completed!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Please select a task to complete.", "Complete Task", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDeleteTask_Click(object sender, RoutedEventArgs e)
        {
            int index = lstTasks.SelectedIndex;
            if (index >= 0)
            {
                // Grab the list of tasks to find the specific title
                var tasks = dbHelper.GetTasks();
                string titleToDelete = tasks[index].Title;

                // Remove it from the database
                dbHelper.DeleteTask(titleToDelete);
                RefreshTasksUI();

                logger.Log($"Deleted task: {titleToDelete}");
                UpdateActivityLogUI();
            }
            else
            {
                MessageBox.Show("Please select a task to delete.", "Delete Task", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // TAB 3: QUIZ LOGIC

        private void LoadNextQuizQuestion()
        {
            if (quizManager.QuizFinished())
            {
                txtQuestion.Text = " Quiz Completed! Great job studying cybersecurity.";
                rbA.Visibility = Visibility.Collapsed;
                rbB.Visibility = Visibility.Collapsed;
                rbC.Visibility = Visibility.Collapsed;
                rbD.Visibility = Visibility.Collapsed;
                btnSubmitAnswer.IsEnabled = false;
                txtQuizScore.Text = $"Final Score: {quizManager.Score} / {quizManager.Questions.Count}";

                logger.Log($"Finished the quiz with a score of {quizManager.Score}.");
                UpdateActivityLogUI();
                return;
            }

            QuizQuestion q = quizManager.GetCurrentQuestion();
            txtQuestion.Text = $"Q{quizManager.CurrentQuestion + 1}: {q.Question}";

            rbA.Content = q.OptionA; rbA.IsChecked = false;
            rbB.Content = q.OptionB; rbB.IsChecked = false;
            rbC.Content = q.OptionC; rbC.IsChecked = false;
            rbD.Content = q.OptionD; rbD.IsChecked = false;

            txtQuizScore.Text = $"Current Score: {quizManager.Score}";
        }

        private void btnSubmitAnswer_Click(object sender, RoutedEventArgs e)
        {
            string answer = "";
            if (rbA.IsChecked == true) answer = "A";
            else if (rbB.IsChecked == true) answer = "B";
            else if (rbC.IsChecked == true) answer = "C";
            else if (rbD.IsChecked == true) answer = "D";

            if (string.IsNullOrEmpty(answer))
            {
                MessageBox.Show("Please select an answer first!", "Quiz", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isCorrect = quizManager.CheckAnswer(answer);

            if (isCorrect) MessageBox.Show("Correct!", "Quiz Result");
            else MessageBox.Show("Incorrect.", "Quiz Result");

            logger.Log($"Answered a quiz question.");
            UpdateActivityLogUI();

            LoadNextQuizQuestion();
        }

        // TAB 4: ACTIVITY LOG LOGIC
        private void UpdateActivityLogUI()
        {
            lstActivityLog.ItemsSource = null;
            lstActivityLog.ItemsSource = logger.GetRecentActivities();
        }

        private void btnRefreshLog_Click(object sender, RoutedEventArgs e)
        {
            UpdateActivityLogUI();
        }
    }
}