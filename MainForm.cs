using System.Net.WebSockets;
using System.Runtime;

namespace DataTransferDemo
{
    public partial class MainForm : Form
    {
        private ListBox lstUsers;
        private Button btnAdd, btnView, btnEdit, btnDelete;
        private Label lblTitle, lblUserCount;
        private Panel headerPanel;
        private FlowLayoutPanel buttonPanel;
        // Variabla për të mbajtur madhësitë origjinale
        private int originalListHeight;
        private int originalListWidth;
        private int originalButtonPanelHeight;
        private int originalButtonPanelLeft;
        private bool isRestoring = false;
        public MainForm()
        {
            InitializeMainForm();
            SetupEvents();
            LoadUsers();
            this.Resize += MainForm_Resize;
            this.MinimumSize = new Size(650, 450);
            // Ruaj madhësitë origjinale
            originalListHeight = lstUsers.Height;
            originalListWidth = lstUsers.Width;
            originalButtonPanelHeight = buttonPanel.Height;
            originalButtonPanelLeft = buttonPanel.Left;
            //this.ResumeLayout(false);  
        }

        private void InitializeMainForm()
        {
            this.Text = "Menaxhimi i Perdoruesve";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 248, 255);

            //Header Panel
            headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 80;
            headerPanel.BackColor = Color.FromArgb(52, 152, 219);

            lblTitle = new Label();
            lblTitle.Text = "Menaxhimi i  Perdoruesve";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(400, 40);

            lblUserCount = new Label();
            lblUserCount.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            lblUserCount.ForeColor = Color.White;
            lblUserCount.Location = new Point(20, 55);
            lblUserCount.Size = new Size(200, 25);

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblUserCount);

            //lista e perdoruesve 
            lstUsers = new ListBox();
            lstUsers.Location = new Point(20, 100);
            lstUsers.Size = new Size(400, 350);
            lstUsers.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lstUsers.BackColor = Color.White;
            lstUsers.BorderStyle = BorderStyle.FixedSingle;
            lstUsers.DrawMode = DrawMode.OwnerDrawFixed;
            lstUsers.DrawItem += LstUsers_DrawItem;
            // 🔥 VENDOS LARTËSINË E ITEM-AVE (E RËNDËSISHME!)
            lstUsers.ItemHeight = 45;  // 45 pixel për çdo item
            // Lista - zgjerohet në të gjitha drejtimet
            lstUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            //paneli butonave
            buttonPanel = new FlowLayoutPanel();
            buttonPanel.Location = new Point(440, 100);
            buttonPanel.Size = new Size(220, 350);
            buttonPanel.FlowDirection = FlowDirection.TopDown;
            buttonPanel.Padding = new Padding(10);
            // Paneli i butonave - zgjerohet vertikalisht dhe ngjitet djathtas
            buttonPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;

            //butonat me stil
            btnAdd = CreateStyledButton("Shto Perdorues", Color.FromArgb(46,204,113));
            btnView = CreateStyledButton("Shiko Profilin", Color.FromArgb(52, 152, 219));
            btnEdit = CreateStyledButton("Edito", Color.FromArgb(241, 196, 15));
            btnDelete = CreateStyledButton("Fshij", Color.FromArgb(231, 76, 60));


            btnAdd.Click += BtnAdd_Click;
            btnView.Click += BtnView_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            buttonPanel.Controls.Add(btnAdd);
            buttonPanel.Controls.Add(btnView);
            buttonPanel.Controls.Add(btnEdit);
            buttonPanel.Controls.Add(btnDelete);

            this.Controls.Add(headerPanel);
            this.Controls.Add(lstUsers);
            this.Controls.Add(buttonPanel);
        }


        private void MainForm_Resize(object sender, EventArgs e)
        {
            // Kontrollo nëse është në gjendje të maximizuar
            if (this.WindowState == FormWindowState.Maximized)
            {
                // Kur është maximized - zgjero elementet
                int newHeight = this.ClientSize.Height - 180;
                if (newHeight > 100)
                {
                    lstUsers.Height = newHeight;
                    buttonPanel.Height = newHeight;
                }

                int newWidth = this.ClientSize.Width - 480;
                if (newWidth > 300)
                {
                    lstUsers.Width = newWidth;
                    buttonPanel.Left = lstUsers.Right + 20;
                }
            }
            else if (this.WindowState == FormWindowState.Normal && !isRestoring)
            {
                // Kur kthehet në normal - rivendos madhësitë origjinale
                isRestoring = true;

                lstUsers.Height = originalListHeight;
                lstUsers.Width = originalListWidth;
                buttonPanel.Height = originalButtonPanelHeight;
                buttonPanel.Left = originalButtonPanelLeft;

                isRestoring = false;
            }
        }

        private Button CreateStyledButton(String text, Color backColor)
        {
            var btn = new Button();
            btn.Text = text;
            btn.Size = new Size(180, 50);
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;

            return btn;
        }

        private void LstUsers_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var user = lstUsers.Items[e.Index] as User;
            if (user == null) return;
            e.DrawBackground();
            using (var font = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var smallFont = new Font("Segoe UI", 9, FontStyle.Regular))
            {
                var nameRect = new Rectangle(e.Bounds.X + 5, e.Bounds.Y + 5, e.Bounds.Width - 10, 20);//emri perdorusit
                var emailRect = new Rectangle(e.Bounds.X + 5, e.Bounds.Y + 25, e.Bounds.Width - 10, 15);//emaili perdoruesit 

                var nameColor = (e.State & DrawItemState.Selected) != 0 ? Color.White : Color.FromArgb(52, 73, 94);
                var emailColor = (e.State & DrawItemState.Selected) != 0 ? Color.LightGray : Color.Gray;

                using (var nameBrush = new SolidBrush(nameColor))
                using (var emailBrush = new SolidBrush(emailColor))
                {
                    e.Graphics.DrawString(user.EmriPlote, font, nameBrush, nameRect);
                    e.Graphics.DrawString(user.Email, smallFont, emailBrush, emailRect);
                }
            }
            e.DrawFocusRectangle();

        }

        private void SetupEvents()
        {
            UserSession.UserAdded += OnUserAdded;
            UserSession.UserUpdated += OnUserUpdated;
            UserSession.UserDeleted += OnUserDeleted;
        }

        private void LoadUsers()
        {
            lstUsers.Items.Clear();
            foreach(var user in UserSession.AllUsers)
            {
                lstUsers.Items.Add(user);
            }
            UpdateUserCount();
        }

        private void UpdateUserCount()
        {
            lblUserCount.Text = $"Total perdorues: {UserSession.AllUsers.Count}";
        }

        private void OnUserAdded(User user)
        {
            lstUsers.Items.Add(user);
            UpdateUserCount();

            //animacion
            lstUsers.TopIndex = lstUsers.Items.Count - 1;

        }

        private void OnUserUpdated(User user)
        {
            var index = UserSession.AllUsers.FindIndex(u => u.Id == user.Id);
            if(index >= 0)
            {
                lstUsers.Items[index] = user;
                lstUsers.Invalidate();
                
            }
            
        }

        private void OnUserDeleted(User user)
        {
            var item = lstUsers.Items.Cast<User>().FirstOrDefault(u => u.Id == user.Id);
            if (item != null)
            {
                lstUsers.Items.Remove(item);
                UpdateUserCount();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            //kalii i te dhenave permes konstruktorit
            var registerForm = new RegisterForm();
            registerForm.ShowDialog(this);
        }

        private void BtnView_Click(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItem == null)
            {
                ShowFloatingMessage("Ju lutem zgjidhni nje perdorues!", MessageType.Warning);
                return;
            
            }

            var selectedUser = lstUsers.SelectedItem as User;
            //kalimi i te dhenave permes property 
            var profileForm = new ProfileForm();
            profileForm.UserData = selectedUser;
            profileForm.ShowDialog(this);

        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if(lstUsers.SelectedItem == null)
            {
                ShowFloatingMessage("Ju lutem zgjidhni nje perdorues!", MessageType.Warning);
                return;

            }
            var selectedUser = lstUsers.SelectedItem as User;
            //kalimi i te dhenave permes konstruktorit dhe eventeve
            var editForm = new EditUserForm(selectedUser);
            editForm.UserUpdated += (updatedUser) =>
            {
                UserSession.NotifyUserUpdated(updatedUser);
                ShowFloatingMessage($"Perdoruesi {updatedUser.EmriPlote} u perditesua!", MessageType.Success);
            };
            editForm.ShowDialog(this);
        }
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItem == null)
            {
                ShowFloatingMessage("Ju lutem zgjidhni nje perdorues!", MessageType.Warning);
                return;
            }

            var selectedUser = lstUsers.SelectedItem as User;
            var result = MessageBox.Show($"A jeni i sigurt qe doni te fshini perdoruesin {selectedUser.EmriPlote} ? ", "Konfirmim Fshirjeje", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        
            if(result == DialogResult.Yes)
            {
                UserSession.AllUsers.Remove(selectedUser);
                UserSession.NotifyUserDeleted(selectedUser);
                ShowFloatingMessage($"Perdoruesi {selectedUser.EmriPlote} u fshi!", MessageType.Info);
            }
        }

        private void ShowFloatingMessage(string message, MessageType type)
        {
            //krijimi i nje mesazhi te perkohshem ne forme
            var msgLabel = new Label();
            msgLabel.Text = message;
            msgLabel.AutoSize = false;
            msgLabel.Size = new Size(300, 40);
            msgLabel.TextAlign = ContentAlignment.MiddleCenter;
            msgLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            msgLabel.BackColor = type == MessageType.Success ? Color.FromArgb(46, 204, 113) :
                type == MessageType.Warning ? Color.FromArgb(241, 196, 15) :
                Color.FromArgb(52, 152, 219);
            msgLabel.ForeColor = Color.White;
            msgLabel.Location = new Point((this.Width - 300) / 2, this.Height - 80);

            this.Controls.Add(msgLabel);
            msgLabel.BringToFront();

            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 3000;
            timer.Tick += (s, e) =>
            {
                this.Controls.Remove(msgLabel);
                msgLabel.Dispose();
                timer.Stop();
            };
            timer.Start();
        }

        private enum MessageType { Success, Warning, Info }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
