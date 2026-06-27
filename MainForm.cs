using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CyberSecurityBotGUI_part_3.Services;
using CyberSecurityBotGUI_part_3.Models;

namespace CyberSecurityBotGUI_part_3
{
    public partial class MainForm : Form
    {
        private Chatbot chatbot = new Chatbot();

        private DatabaseHelper database = new DatabaseHelper();
        private List<CyberTask> taskList = new List<CyberTask>();
        
        
        

        private QuizService quizService = new QuizService();
        private List<QuizQuestion> quizQuestions;
        private int currentQuestionIndex = 0;
        private int score = 0;

        public MainForm()
        {
            InitializeComponent();

            rtbChat.AppendText("=============================================\n");
            rtbChat.AppendText("   CYBER SECURITY AWARENESS CHATBOT\n");
            rtbChat.AppendText("=============================================\n\n");

            rtbChat.AppendText("Welcome!\n");
            rtbChat.AppendText("I can help you with:\n");
            rtbChat.AppendText("• Password Safety\n");
            rtbChat.AppendText("• Phishing Attacks\n");
            rtbChat.AppendText("• Privacy\n");
            rtbChat.AppendText("• Online Scams\n\n");

            rtbChat.AppendText("Type your question below.\n\n");
            CheckReminders();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                MessageBox.Show(
                    "Please enter a question.",
                    "Input Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string userMessage = txtMessage.Text.Trim();

            ActivityLogger.Log("User: " + userMessage);

            string response = chatbot.GetResponse(userMessage);

            ActivityLogger.Log("Bot: " + response);

            rtbChat.AppendText("You: " + userMessage + Environment.NewLine);

            rtbChat.AppendText("Bot: " + response + Environment.NewLine + Environment.NewLine);

            txtMessage.Clear();
            txtMessage.Focus();
        }

        private void btnShowLog_Click(object sender, EventArgs e)
        {
            lstLog.Items.Clear();

            foreach (string item in ActivityLogger.GetRecentLogs())
            {
                lstLog.Items.Add(item);
            }
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTask.Text))
            {
                MessageBox.Show("Please enter a task.");
                return;
            }

            CyberTask task = new CyberTask
            {
                Title = txtTask.Text,
                Description = txtTask.Text,
                ReminderDate = dtpReminder.Value,
                Completed = false
            };

            taskList.Add(task);

            lstTasks.Items.Add(task.Title);

            ActivityLogger.Log("Task Added: " + task.Title);

            txtTask.Clear();

            MessageBox.Show("Task added successfully.");
        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            if (lstTasks.SelectedIndex == -1)
            {
                MessageBox.Show("Select a task first.");
                return;
            }

            int index = lstTasks.SelectedIndex;

            ActivityLogger.Log("Task Deleted: " + taskList[index].Title);

            taskList.RemoveAt(index);

            lstTasks.Items.RemoveAt(index);
        }
        private void btnCompleteTask_Click(object sender, EventArgs e)
        {
            if (lstTasks.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a task.");
                return;
            }

            int index = lstTasks.SelectedIndex;

            taskList[index].Completed = true;

            // Refresh the ListBox
            lstTasks.Items[index] = taskList[index];

            ActivityLogger.Log("Task Completed: " + taskList[index].Title);

            MessageBox.Show("Task marked as completed.");
        }

        private void btnCompleteTask_Click_1(object sender, EventArgs e)
        {
            if (lstTasks.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a task.");
                return;
            }

            int index = lstTasks.SelectedIndex;

            taskList[index].Completed = true;

            // Refresh the ListBox
            lstTasks.Items[index] = taskList[index];

            ActivityLogger.Log("Task Completed: " + taskList[index].Title);

            MessageBox.Show("Task marked as completed.");
        }
        private void CheckReminders()
        {
            foreach (CyberTask task in taskList)
            {
                if (!task.Completed && task.ReminderDate.Date == DateTime.Today)
                {
                    MessageBox.Show(
                        $"Reminder: {task.Title}",
                        "Task Reminder",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
              
                }
           
            
            }


        }

        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            quizQuestions = quizService.GetQuestions();

            currentQuestionIndex = 0;
            score = 0;

            LoadQuestion();
        }

        private void LoadQuestion()
        {
            if (currentQuestionIndex >= quizQuestions.Count)
            {
                MessageBox.Show(
                    $"Quiz Complete!\n\nYour Score: {score}/{quizQuestions.Count}",
                    "Quiz Results",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblQuestion.Text = "Quiz finished!";
                cmbAnswers.Items.Clear();

                return;
            }

            QuizQuestion question = quizQuestions[currentQuestionIndex];

            lblQuestion.Text = question.Question;

            cmbAnswers.Items.Clear();

            foreach (string option in question.Options)
            {
                cmbAnswers.Items.Add(option);
            }

            cmbAnswers.SelectedIndex = -1;
        }

       private void btnSubmitAnswer_Click(object sender, EventArgs e)
{
    if (cmbAnswers.SelectedIndex == -1)
    {  
        MessageBox.Show("Please select an answer first.");
        return;
    }

    QuizQuestion currentQuestion = quizQuestions[currentQuestionIndex];

    if (cmbAnswers.SelectedIndex == currentQuestion.CorrectAnswerIndex)
    {
        score++;
        MessageBox.Show("✅ Correct!", "Quiz");
    }
    else
    {
        MessageBox.Show(
            $"❌ Incorrect!\n\nCorrect Answer:\n{currentQuestion.Options[currentQuestion.CorrectAnswerIndex]}",
            "Quiz");
    }

    currentQuestionIndex++;

    LoadQuestion();
}
        

          
       
        }

    }
