namespace CyberSecurityBotGUI_part_3
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.rtbChat = new System.Windows.Forms.RichTextBox();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.grpTasks = new System.Windows.Forms.GroupBox();
            this.btnCompleteTask = new System.Windows.Forms.Button();
            this.btnDeleteTask = new System.Windows.Forms.Button();
            this.btnAddTask = new System.Windows.Forms.Button();
            this.dtpReminder = new System.Windows.Forms.DateTimePicker();
            this.txtTask = new System.Windows.Forms.TextBox();
            this.lstTasks = new System.Windows.Forms.ListBox();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.btnShowLog = new System.Windows.Forms.Button();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.grpQuiz = new System.Windows.Forms.GroupBox();
            this.btnStartQuiz = new System.Windows.Forms.Button();
            this.btnSubmitAnswer = new System.Windows.Forms.Button();
            this.cmbAnswers = new System.Windows.Forms.ComboBox();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpTasks.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.grpQuiz.SuspendLayout();
            this.SuspendLayout();
            // 
            // rtbChat
            // 
            this.rtbChat.BackColor = System.Drawing.Color.Black;
            this.rtbChat.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbChat.ForeColor = System.Drawing.Color.Lime;
            this.rtbChat.Location = new System.Drawing.Point(20, 60);
            this.rtbChat.Name = "rtbChat";
            this.rtbChat.ReadOnly = true;
            this.rtbChat.Size = new System.Drawing.Size(820, 420);
            this.rtbChat.TabIndex = 1;
            this.rtbChat.Text = "";
            // 
            // txtMessage
            // 
            this.txtMessage.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMessage.Location = new System.Drawing.Point(20, 500);
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(670, 27);
            this.txtMessage.TabIndex = 2;
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSend.Location = new System.Drawing.Point(705, 500);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(130, 35);
            this.btnSend.TabIndex = 3;
            this.btnSend.Text = "send";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // grpTasks
            // 
            this.grpTasks.Controls.Add(this.btnCompleteTask);
            this.grpTasks.Controls.Add(this.btnDeleteTask);
            this.grpTasks.Controls.Add(this.btnAddTask);
            this.grpTasks.Controls.Add(this.dtpReminder);
            this.grpTasks.Controls.Add(this.txtTask);
            this.grpTasks.Controls.Add(this.lstTasks);
            this.grpTasks.Location = new System.Drawing.Point(870, 60);
            this.grpTasks.Name = "grpTasks";
            this.grpTasks.Size = new System.Drawing.Size(390, 280);
            this.grpTasks.TabIndex = 4;
            this.grpTasks.TabStop = false;
            this.grpTasks.Text = "Task Assistant";
            // 
            // btnCompleteTask
            // 
            this.btnCompleteTask.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnCompleteTask.Location = new System.Drawing.Point(265, 240);
            this.btnCompleteTask.Name = "btnCompleteTask";
            this.btnCompleteTask.Size = new System.Drawing.Size(110, 30);
            this.btnCompleteTask.TabIndex = 5;
            this.btnCompleteTask.Text = "Complete";
            this.btnCompleteTask.UseVisualStyleBackColor = false;
            this.btnCompleteTask.Click += new System.EventHandler(this.btnCompleteTask_Click_1);
            // 
            // btnDeleteTask
            // 
            this.btnDeleteTask.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnDeleteTask.Location = new System.Drawing.Point(140, 240);
            this.btnDeleteTask.Name = "btnDeleteTask";
            this.btnDeleteTask.Size = new System.Drawing.Size(110, 30);
            this.btnDeleteTask.TabIndex = 4;
            this.btnDeleteTask.Text = "Delete Task";
            this.btnDeleteTask.UseVisualStyleBackColor = false;
            this.btnDeleteTask.Click += new System.EventHandler(this.btnDeleteTask_Click);
            // 
            // btnAddTask
            // 
            this.btnAddTask.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAddTask.Location = new System.Drawing.Point(15, 240);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.Size = new System.Drawing.Size(110, 30);
            this.btnAddTask.TabIndex = 3;
            this.btnAddTask.Text = "Add Task";
            this.btnAddTask.UseVisualStyleBackColor = false;
            this.btnAddTask.Click += new System.EventHandler(this.btnAddTask_Click);
            // 
            // dtpReminder
            // 
            this.dtpReminder.Location = new System.Drawing.Point(15, 200);
            this.dtpReminder.Name = "dtpReminder";
            this.dtpReminder.Size = new System.Drawing.Size(360, 20);
            this.dtpReminder.TabIndex = 2;
            // 
            // txtTask
            // 
            this.txtTask.Location = new System.Drawing.Point(15, 160);
            this.txtTask.Name = "txtTask";
            this.txtTask.Size = new System.Drawing.Size(360, 20);
            this.txtTask.TabIndex = 1;
            // 
            // lstTasks
            // 
            this.lstTasks.FormattingEnabled = true;
            this.lstTasks.Location = new System.Drawing.Point(15, 30);
            this.lstTasks.Name = "lstTasks";
            this.lstTasks.Size = new System.Drawing.Size(360, 108);
            this.lstTasks.TabIndex = 0;
            // 
            // grpLog
            // 
            this.grpLog.Controls.Add(this.btnShowLog);
            this.grpLog.Controls.Add(this.lstLog);
            this.grpLog.Location = new System.Drawing.Point(870, 355);
            this.grpLog.Name = "grpLog";
            this.grpLog.Size = new System.Drawing.Size(390, 180);
            this.grpLog.TabIndex = 5;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "Activity Log";
            // 
            // btnShowLog
            // 
            this.btnShowLog.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnShowLog.Location = new System.Drawing.Point(15, 145);
            this.btnShowLog.Name = "btnShowLog";
            this.btnShowLog.Size = new System.Drawing.Size(360, 30);
            this.btnShowLog.TabIndex = 1;
            this.btnShowLog.Text = "Show Activity";
            this.btnShowLog.UseVisualStyleBackColor = false;
            this.btnShowLog.Click += new System.EventHandler(this.btnShowLog_Click);
            // 
            // lstLog
            // 
            this.lstLog.FormattingEnabled = true;
            this.lstLog.Location = new System.Drawing.Point(15, 30);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(360, 121);
            this.lstLog.TabIndex = 0;
            // 
            // grpQuiz
            // 
            this.grpQuiz.Controls.Add(this.btnStartQuiz);
            this.grpQuiz.Controls.Add(this.btnSubmitAnswer);
            this.grpQuiz.Controls.Add(this.cmbAnswers);
            this.grpQuiz.Controls.Add(this.lblQuestion);
            this.grpQuiz.Location = new System.Drawing.Point(20, 560);
            this.grpQuiz.Name = "grpQuiz";
            this.grpQuiz.Size = new System.Drawing.Size(1240, 140);
            this.grpQuiz.TabIndex = 6;
            this.grpQuiz.TabStop = false;
            this.grpQuiz.Text = "Cybersecurity Quiz";
            // 
            // btnStartQuiz
            // 
            this.btnStartQuiz.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnStartQuiz.Location = new System.Drawing.Point(670, 70);
            this.btnStartQuiz.Name = "btnStartQuiz";
            this.btnStartQuiz.Size = new System.Drawing.Size(150, 30);
            this.btnStartQuiz.TabIndex = 3;
            this.btnStartQuiz.Text = "Start Quiz";
            this.btnStartQuiz.UseVisualStyleBackColor = false;
            this.btnStartQuiz.Click += new System.EventHandler(this.btnStartQuiz_Click);
            // 
            // btnSubmitAnswer
            // 
            this.btnSubmitAnswer.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSubmitAnswer.Location = new System.Drawing.Point(497, 70);
            this.btnSubmitAnswer.Name = "btnSubmitAnswer";
            this.btnSubmitAnswer.Size = new System.Drawing.Size(150, 30);
            this.btnSubmitAnswer.TabIndex = 2;
            this.btnSubmitAnswer.Text = "Submit Answer";
            this.btnSubmitAnswer.UseVisualStyleBackColor = false;
            this.btnSubmitAnswer.Click += new System.EventHandler(this.btnSubmitAnswer_Click);
            // 
            // cmbAnswers
            // 
            this.cmbAnswers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAnswers.FormattingEnabled = true;
            this.cmbAnswers.Location = new System.Drawing.Point(20, 70);
            this.cmbAnswers.Name = "cmbAnswers";
            this.cmbAnswers.Size = new System.Drawing.Size(450, 21);
            this.cmbAnswers.TabIndex = 1;
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.Location = new System.Drawing.Point(20, 30);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(126, 13);
            this.lblQuestion.TabIndex = 0;
            this.lblQuestion.Text = "Press Start Quiz to begin.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.SteelBlue;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(380, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(479, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🔐CYBER SECURITY AWARENESS BOT🔐";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(1284, 711);
            this.Controls.Add(this.grpQuiz);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.grpTasks);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.rtbChat);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cyber Security Awareness Bot";
            this.grpTasks.ResumeLayout(false);
            this.grpTasks.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.grpQuiz.ResumeLayout(false);
            this.grpQuiz.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.RichTextBox rtbChat;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.GroupBox grpTasks;
        private System.Windows.Forms.ListBox lstTasks;
        private System.Windows.Forms.DateTimePicker dtpReminder;
        private System.Windows.Forms.TextBox txtTask;
        private System.Windows.Forms.Button btnDeleteTask;
        private System.Windows.Forms.Button btnAddTask;
        private System.Windows.Forms.Button btnCompleteTask;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.Button btnShowLog;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.GroupBox grpQuiz;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Button btnSubmitAnswer;
        private System.Windows.Forms.ComboBox cmbAnswers;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnStartQuiz;
    }
}

