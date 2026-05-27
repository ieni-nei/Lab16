namespace Lab16
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            chatTextBox = new TextBox();
            messageTextBox = new TextBox();
            userNameTextBox = new TextBox();
            loginButton = new Button();
            logoutButton = new Button();
            sendButton = new Button();
            label1 = new Label();
            tbHost = new TextBox();
            tbPort = new TextBox();
            btnFont = new Button();
            btnSaveLog = new Button();
            fontDialog1 = new FontDialog();
            saveFileDialog1 = new SaveFileDialog();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // chatTextBox
            // 
            chatTextBox.Location = new Point(410, 32);
            chatTextBox.Multiline = true;
            chatTextBox.Name = "chatTextBox";
            chatTextBox.Size = new Size(343, 339);
            chatTextBox.TabIndex = 0;
            // 
            // messageTextBox
            // 
            messageTextBox.Location = new Point(38, 248);
            messageTextBox.Multiline = true;
            messageTextBox.Name = "messageTextBox";
            messageTextBox.Size = new Size(323, 123);
            messageTextBox.TabIndex = 1;
            // 
            // userNameTextBox
            // 
            userNameTextBox.Location = new Point(96, 32);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.Size = new Size(162, 23);
            userNameTextBox.TabIndex = 2;
            // 
            // loginButton
            // 
            loginButton.Location = new Point(304, 32);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(57, 41);
            loginButton.TabIndex = 3;
            loginButton.Text = "Login";
            loginButton.UseVisualStyleBackColor = true;
            loginButton.Click += loginButton_Click;
            // 
            // logoutButton
            // 
            logoutButton.Location = new Point(304, 88);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(57, 45);
            logoutButton.TabIndex = 4;
            logoutButton.Text = "Logout";
            logoutButton.UseVisualStyleBackColor = true;
            logoutButton.Click += logoutButton_Click;
            // 
            // sendButton
            // 
            sendButton.Location = new Point(96, 390);
            sendButton.Name = "sendButton";
            sendButton.Size = new Size(162, 48);
            sendButton.TabIndex = 5;
            sendButton.Text = "Send";
            sendButton.UseVisualStyleBackColor = true;
            sendButton.Click += sendButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 35);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 6;
            label1.Text = "Name";
            // 
            // tbHost
            // 
            tbHost.Location = new Point(96, 71);
            tbHost.Name = "tbHost";
            tbHost.Size = new Size(162, 23);
            tbHost.TabIndex = 7;
            // 
            // tbPort
            // 
            tbPort.Location = new Point(96, 110);
            tbPort.Name = "tbPort";
            tbPort.Size = new Size(162, 23);
            tbPort.TabIndex = 8;
            // 
            // btnFont
            // 
            btnFont.Location = new Point(96, 181);
            btnFont.Name = "btnFont";
            btnFont.Size = new Size(75, 42);
            btnFont.TabIndex = 9;
            btnFont.Text = "Font";
            btnFont.UseVisualStyleBackColor = true;
            btnFont.Click += btnFont_Click;
            // 
            // btnSaveLog
            // 
            btnSaveLog.Location = new Point(183, 181);
            btnSaveLog.Name = "btnSaveLog";
            btnSaveLog.Size = new Size(75, 42);
            btnSaveLog.TabIndex = 10;
            btnSaveLog.Text = "Save log";
            btnSaveLog.UseVisualStyleBackColor = true;
            btnSaveLog.Click += btnSaveLog_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 79);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 11;
            label2.Text = "IP multicast";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 118);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 12;
            label3.Text = "порт";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnSaveLog);
            Controls.Add(btnFont);
            Controls.Add(tbPort);
            Controls.Add(tbHost);
            Controls.Add(label1);
            Controls.Add(sendButton);
            Controls.Add(logoutButton);
            Controls.Add(loginButton);
            Controls.Add(userNameTextBox);
            Controls.Add(messageTextBox);
            Controls.Add(chatTextBox);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox chatTextBox;
        private TextBox messageTextBox;
        private TextBox userNameTextBox;
        private Button loginButton;
        private Button logoutButton;
        private Button sendButton;
        private Label label1;
        private TextBox tbHost;
        private TextBox tbPort;
        private Button btnFont;
        private Button btnSaveLog;
        private FontDialog fontDialog1;
        private SaveFileDialog saveFileDialog1;
        private Label label2;
        private Label label3;
    }
}
