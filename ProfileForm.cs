using System;
using System.Drawing;
using System.Windows.Forms;

namespace DataTransferDemo
{
    public partial class ProfileForm : Form
    {
        private User user;

        // Label-at për vlerat
        private Label lblNameValue;
        private Label lblEmailValue;
        private Label lblAgeValue;
        private Label lblProfessionValue;
        private Label lblColorValue;
        private Label lblDateValue;

        public User UserData
        {
            get { return user; }
            set { user = value; LoadUserData(); }
        }

        public ProfileForm()
        {
            InitializeProfileForm();
        }

        private void InitializeProfileForm()
        {
            this.Text = "👤 Profili i Përdoruesit";
            this.Size = new Size(550, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Avatar
            var pbAvatar = new PictureBox();
            pbAvatar.Size = new Size(120, 120);
            pbAvatar.Location = new Point(40, 30);
            pbAvatar.BackColor = Color.FromArgb(52, 152, 219);
            pbAvatar.BorderStyle = BorderStyle.FixedSingle;
            pbAvatar.Paint += (s, e) =>
            {
                e.Graphics.FillEllipse(new SolidBrush(Color.White), 10, 10, 100, 100);
                e.Graphics.DrawString("👤", new Font("Segoe UI", 60), new SolidBrush(Color.FromArgb(52, 152, 219)),
                                     new RectangleF(20, 20, 80, 80));
            };

            // Krijimi i label-ave
            int yPos = 40;

            // Emri
            AddLabelPair("Emri:", ref lblNameValue, ref yPos);

            // Email
            AddLabelPair("Email:", ref lblEmailValue, ref yPos);

            // Mosha
            AddLabelPair("Mosha:", ref lblAgeValue, ref yPos);

            // Profesioni
            AddLabelPair("Profesioni:", ref lblProfessionValue, ref yPos);

            // Ngjyra Preferuar
            AddLabelPair("Ngjyra Preferuar:", ref lblColorValue, ref yPos);

            // Data e Regjistrimit
            AddLabelPair("Data e Regjistrimit:", ref lblDateValue, ref yPos);

            // Butoni mbyllje
            var btnClose = new Button();
            btnClose.Text = "🏠 Kthehu te Dashboard";
            btnClose.Size = new Size(250, 50);
            btnClose.BackColor = Color.FromArgb(52, 152, 219);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Location = new Point(140, yPos + 20);
            btnClose.Click += (s, e) => this.Close();

            // Shto të gjitha kontrollet
            this.Controls.Add(pbAvatar);
            this.Controls.Add(btnClose);
        }

        private void AddLabelPair(string title, ref Label valueLabel, ref int yPos)
        {
            // Label i titullit
            var lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(52, 73, 94);
            lblTitle.Location = new Point(180, yPos);
            lblTitle.Size = new Size(150, 25);

            // Label i vlerës
            valueLabel = new Label();
            valueLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            valueLabel.ForeColor = Color.FromArgb(44, 62, 80);
            valueLabel.Location = new Point(350, yPos);
            valueLabel.Size = new Size(200, 25);
            valueLabel.Text = "-";

            this.Controls.Add(lblTitle);
            this.Controls.Add(valueLabel);

            yPos += 60; // Rrit pozicionin për elementin tjetër
        }

        private void LoadUserData()
        {
            if (user == null) return;

            // Vendos vlerat direkt
            lblNameValue.Text = user.EmriPlote;
            lblEmailValue.Text = string.IsNullOrEmpty(user.Email) ? "-" : user.Email;
            lblAgeValue.Text = user.Mosha > 0 ? $"{user.Mosha} vjeç" : "-";
            lblProfessionValue.Text = string.IsNullOrEmpty(user.Profesioni) ? "-" : user.Profesioni;
            lblColorValue.Text = string.IsNullOrEmpty(user.NgjyraPreferuar) ? "-" : user.NgjyraPreferuar;

            // 🔥 KJO ËSHTË PJESA MË E RËNDËSISHME - DATA
            if (user.DataRegjistrimit > DateTime.MinValue)
            {
                lblDateValue.Text = user.DataRegjistrimit.ToString("dd MMM yyyy, HH:mm");
            }
            else
            {
                lblDateValue.Text = "-";
            }
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {

        }
    }
}