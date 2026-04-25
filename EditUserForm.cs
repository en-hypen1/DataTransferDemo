using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataTransferDemo
{
    public partial class EditUserForm : Form
    {
        private User currentUser;
        private TextBox txtEmri, txtMbiemri, txtEmail, txtMosha, txtProfesioni;
        private ComboBox cmbNgjyra;
        private Button btnSave, btnCancel;

        public event Action<User> UserUpdated;

        public EditUserForm(User user)
        {
            currentUser = user;
            InitializeEditedUserForm();
            LoadUserData();
        }

        private void InitializeEditedUserForm()
        {
            this.Text = "✏️ Redakto Përdoruesin";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Padding = new Padding(30);

            var lblTitle = new Label();
            lblTitle.Text = "📝 Redaktoni të Dhënat";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(241, 196, 15);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Size = new Size(400, 40);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Emri
            var lblEmri = CreateLabel("Emri:");
            txtEmri = CreateTextBox();
            lblEmri.Location = new Point(30, 80);
            txtEmri.Location = new Point(150, 75);

            // Mbiemri
            var lblMbiemri = CreateLabel("Mbiemri:");
            txtMbiemri = CreateTextBox();
            lblMbiemri.Location = new Point(30, 130);
            txtMbiemri.Location = new Point(150, 125);

            // Email
            var lblEmail = CreateLabel("Email:");
            txtEmail = CreateTextBox();
            lblEmail.Location = new Point(30, 180);
            txtEmail.Location = new Point(150, 175);

            // Mosha
            var lblMosha = CreateLabel("Mosha:");
            txtMosha = CreateTextBox();
            lblMosha.Location = new Point(30, 230);
            txtMosha.Location = new Point(150, 225);

            // Profesioni
            var lblProfesioni = CreateLabel("Profesioni:");
            txtProfesioni = CreateTextBox();
            lblProfesioni.Location = new Point(30, 280);
            txtProfesioni.Location = new Point(150, 275);

            // Ngjyra
            var lblNgjyra = CreateLabel("Ngjyra Preferuar:");
            cmbNgjyra = new ComboBox();
            cmbNgjyra.Items.AddRange(new[] { "🔵 Blu", "🟢 Jeshile", "🔴 Kuqe", "🟡 Verdhe", "🟣 Vjollce" });
            cmbNgjyra.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNgjyra.Font = new Font("Segoe UI", 11);
            cmbNgjyra.Size = new Size(200, 28);
            lblNgjyra.Location = new Point(30, 330);
            cmbNgjyra.Location = new Point(150, 325);

            btnSave = new Button();
            btnSave.Text = "💾 Ruaj Ndryshimet";
            btnSave.Size = new Size(180, 45);
            btnSave.BackColor = Color.FromArgb(241, 196, 15);
            btnSave.ForeColor = Color.FromArgb(51, 51, 51);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnSave.Cursor = Cursors.Hand;
            btnSave.Location = new Point(60, 410);
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "❌ Anulo";
            btnCancel.Size = new Size(180, 45);
            btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Location = new Point(260, 410);
            btnCancel.Click += (s, e) => this.Close();

            contentPanel.Controls.Add(lblTitle);
            contentPanel.Controls.Add(lblEmri);
            contentPanel.Controls.Add(txtEmri);
            contentPanel.Controls.Add(lblMbiemri);
            contentPanel.Controls.Add(txtMbiemri);
            contentPanel.Controls.Add(lblEmail);
            contentPanel.Controls.Add(txtEmail);
            contentPanel.Controls.Add(lblMosha);
            contentPanel.Controls.Add(txtMosha);
            contentPanel.Controls.Add(lblProfesioni);
            contentPanel.Controls.Add(txtProfesioni);
            contentPanel.Controls.Add(lblNgjyra);
            contentPanel.Controls.Add(cmbNgjyra);
            contentPanel.Controls.Add(btnSave);
            contentPanel.Controls.Add(btnCancel);

            this.Controls.Add(contentPanel);
        }

        private Label CreateLabel(string text)
        {
            var label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(52, 73, 94);
            label.Size = new Size(100, 25);
            return label;
        }

        private TextBox CreateTextBox()
        {
            var textBox = new TextBox();
            textBox.Font = new Font("Segoe UI", 11);
            textBox.Size = new Size(200, 28);
            textBox.BorderStyle = BorderStyle.FixedSingle;
            return textBox;
        }

        private void LoadUserData()
        {
            txtEmri.Text = currentUser.Emri;
            txtMbiemri.Text = currentUser.Mbiemri;
            txtEmail.Text = currentUser.Email;
            txtMosha.Text = currentUser.Mosha.ToString();
            txtProfesioni.Text = currentUser.Profesioni;

            // Zgjedhja e ngjyrës në combobox
            int index = cmbNgjyra.FindString(currentUser.NgjyraPreferuar);
            if (index >= 0) cmbNgjyra.SelectedIndex = index;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Përditësimi i të dhënave
            currentUser.Emri = txtEmri.Text.Trim();
            currentUser.Mbiemri = txtMbiemri.Text.Trim();
            currentUser.Email = txtEmail.Text.Trim();
            currentUser.Mosha = int.TryParse(txtMosha.Text, out int age) ? age : 18;
            currentUser.Profesioni = txtProfesioni.Text.Trim();
            currentUser.NgjyraPreferuar = cmbNgjyra.SelectedItem.ToString();

            // Njoftimi përmes eventit
            UserUpdated?.Invoke(currentUser);

            MessageBox.Show($"✅ Përdoruesi {currentUser.EmriPlote} u përditësua!",
                          "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }

private void EditUserForm_Load(object sender, EventArgs e)
        {

        }
    }
}
