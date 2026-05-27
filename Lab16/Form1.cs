using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Lab16
{
    public partial class Form1 : Form
    {
        bool alive = false; // чи буде працювати потік для приймання
        UdpClient client;
        int LOCALPORT = 8001;
        int REMOTEPORT = 8001;
        string HOST = "235.5.5.1";
        const int TTL = 20;
        IPAddress groupAddress; // адреса для групового розсилання
        string userName; // ім’я користувача в чаті
        string logFile = "chatlog.txt";
        public Form1()
        {
            InitializeComponent();
            loginButton.Enabled = true; // кнопка входу
            logoutButton.Enabled = false; // кнопка виходу
            sendButton.Enabled = false; // кнопка отправки
            chatTextBox.ReadOnly = true; // поле для повідомлень
            groupAddress = IPAddress.Parse(HOST);
            tbHost.Text = HOST;
            tbPort.Text = LOCALPORT.ToString();
        }
        // обробник натискання кнопок loginButton
        private void loginButton_Click(object sender, EventArgs e)
        {
            try
            {
                HOST = tbHost.Text.Trim();

                LOCALPORT = int.Parse(tbPort.Text);
                REMOTEPORT = int.Parse(tbPort.Text);

                groupAddress = IPAddress.Parse(HOST);

                userName = userNameTextBox.Text;

                userNameTextBox.ReadOnly = true;

                client = new UdpClient();

                client.Client.SetSocketOption(
                    SocketOptionLevel.Socket,
                    SocketOptionName.ReuseAddress,
                    true);

                client.ExclusiveAddressUse = false;

                client.Client.Bind(
                    new IPEndPoint(IPAddress.Any, LOCALPORT));

                client.JoinMulticastGroup(groupAddress, TTL);

                Task receiveTask = new Task(ReceiveMessages);
                receiveTask.Start();

                string message = userName + " вошел в чат";

                byte[] data = Encoding.Unicode.GetBytes(message);

                client.Send(data, data.Length, HOST, REMOTEPORT);

                loginButton.Enabled = false;
                logoutButton.Enabled = true;
                sendButton.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // метод приймання повідомлення
        private void ReceiveMessages()
        {
            alive = true;
            try
            {
                while (alive)
                {
                    IPEndPoint remoteIp = null;
                    byte[] data = client.Receive(ref remoteIp);
                    string message = Encoding.Unicode.GetString(data);
                    // добавляем полученное сообщение в текстовое поле
                    this.Invoke(new MethodInvoker(() =>
                    {
                        string time = DateTime.Now.ToShortTimeString();
                        chatTextBox.Text = time + " " + message + "\r\n"
                        + chatTextBox.Text;
                        File.AppendAllText(logFile, time + " " + message + Environment.NewLine);
                    }));
                }
            }
            catch (ObjectDisposedException)
            {
                if (!alive)
                    return;
                throw;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // обробник натискання кнопки sendButton
        private void sendButton_Click(object sender, EventArgs e)
        {
            try
            {
                string message = String.Format("{0}: {1}", userName,
               messageTextBox.Text);
                byte[] data = Encoding.Unicode.GetBytes(message);
                client.Send(data, data.Length, HOST, REMOTEPORT);
                messageTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        // обробник натискання кнопки logoutButton
        private void logoutButton_Click(object sender, EventArgs e)
        {
            ExitChat();
        }
        // вихід з чату
        private void ExitChat()
        {
            string message = userName + " покидает чат";
            byte[] data = Encoding.Unicode.GetBytes(message);
            client.Send(data, data.Length, HOST, REMOTEPORT);
            client.DropMulticastGroup(groupAddress);
            alive = false;
            client.Close();
            loginButton.Enabled = true;
            logoutButton.Enabled = false;
            sendButton.Enabled = false;
        }
        // обработчик события закрытия формы
        private void Form1_FormClosing(object sender,
       FormClosingEventArgs e)
        {
            if (alive)
                ExitChat();
        }
        private void btnSaveLog_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Text files|*.txt";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(
                    saveFileDialog1.FileName,
                    chatTextBox.Text);

                MessageBox.Show("Log saved");
            }
        }
        private void btnFont_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                chatTextBox.Font = fontDialog1.Font;
            }
        }
    }
}
