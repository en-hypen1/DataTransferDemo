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
    public partial class RegisterForm : Form
    {
        private TextBox txtEmri, txtMbiemri, txtEmail, txtMosha, txtProfesioni;
        private ComboBox cmbNgjyra;
        private Button btnSave, btnCancel;
        private Panel contentPanel;



        public RegisterForm()
        {
            InitializeRegisterForm();
        }

        private void InitializeRegisterForm()
        {
            this.Text = "Regjistro perdorues te Ri";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White; 
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            //panel me hije - stilim
            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Padding = new Padding(30);
            contentPanel.BackColor = Color.White;

            //title
            var lblTitle = new Label();
            lblTitle.Text = "Krijoni profilin tuaj";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(52, 152, 219);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Size = new Size(400, 50);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Emri
            var lblEmri = CreateLabel("Emri:");
            txtEmri = CreateTextBox();
            lblEmri.Location = new Point(30, 90);
            txtEmri.Location = new Point(150, 85);

            // Mbiemri
            var lblMbiemri = CreateLabel("Mbiemri:");
            txtMbiemri = CreateTextBox();
            lblMbiemri.Location = new Point(30, 140);
            txtMbiemri.Location = new Point(150, 135);

            // Email
            var lblEmail = CreateLabel("Email:");
            txtEmail = CreateTextBox();
            lblEmail.Location = new Point(30, 190);
            txtEmail.Location = new Point(150, 185);

            // Mosha
            var lblMosha = CreateLabel("Mosha:");
            txtMosha = CreateTextBox();
            txtMosha.Text = "18";
            lblMosha.Location = new Point(30, 240);
            txtMosha.Location = new Point(150, 235);

            // Profesioni
            var lblProfesioni = CreateLabel("Profesioni:");
            txtProfesioni = CreateTextBox();
            lblProfesioni.Location = new Point(30, 290);
            txtProfesioni.Location = new Point(150, 285);

            // Ngjyra Preferuar
            var lblNgjyra = CreateLabel("Ngjyra Preferuar:");
            cmbNgjyra = new ComboBox();
            cmbNgjyra.Items.AddRange(new[] { "🔵 Blu", "🟢 Jeshile", "🔴 Kuqe", "🟡 Verdhe", "🟣 Vjollce" });
            cmbNgjyra.SelectedIndex = 0;
            cmbNgjyra.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNgjyra.Font = new Font("Segoe UI", 11);
            cmbNgjyra.Size = new Size(200, 28);
            lblNgjyra.Location = new Point(30, 340);
            cmbNgjyra.Location = new Point(150, 335);

            // Butonat
            btnSave = new Button();
            btnSave.Text = "💾 Ruaj Përdoruesin";
            btnSave.Size = new Size(180, 45);
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnSave.Cursor = Cursors.Hand;
            btnSave.Location = new Point(60, 420);
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "❌ Anulo";
            btnCancel.Size = new Size(180, 45);
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Location = new Point(260, 420);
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
        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validimi i thjeshtë
            if (string.IsNullOrWhiteSpace(txtEmri.Text) || string.IsNullOrWhiteSpace(txtMbiemri.Text))
            {
                MessageBox.Show("Ju lutemi plotësoni emrin dhe mbiemrin!", "Validim",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Krijimi i përdoruesit të ri
            var newUser = new User
            {
                Id = UserSession.AllUsers.Count + 1,
                Emri = txtEmri.Text.Trim(),
                Mbiemri = txtMbiemri.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Mosha = int.TryParse(txtMosha.Text, out int age) ? age : 18,
                Profesioni = txtProfesioni.Text.Trim(),
                NgjyraPreferuar = cmbNgjyra.SelectedItem.ToString(),
                DataRegjistrimit = DateTime.Now
            };

            // Shtimi në listën globale
            UserSession.AllUsers.Add(newUser);

            // Njoftimi për formën kryesore (përmes eventit)
            UserSession.NotifyUserAdded(newUser);

            MessageBox.Show($"✅ Përdoruesi {newUser.EmriPlote} u regjistrua me sukses!",
                          "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }


        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}
