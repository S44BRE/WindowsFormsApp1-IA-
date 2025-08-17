using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1_IA_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Inicio de Sesión - Generado por IA";
            this.BackColor = Color.WhiteSmoke;
            this.Size = new Size(420, 320);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ========================
            // TÍTULO
            // ========================
            Label lblTitle = new Label();
            lblTitle.Text = "Bienvenido";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.AutoSize = true;
            lblTitle.Top = 20;
            lblTitle.Left = 140;
            this.Controls.Add(lblTitle);

            // ========================
            // USUARIO
            // ========================
            Label lblUser = new Label();
            lblUser.Text = "Usuario:";
            lblUser.Top = 80;
            lblUser.Left = 50;

            TextBox txtUser = new TextBox();
            txtUser.Top = 80;
            txtUser.Left = 150;
            txtUser.Width = 200;
            txtUser.ForeColor = Color.Gray;
            txtUser.Text = "Ingrese su usuario";

            // Placeholder manual
            txtUser.GotFocus += (s, e) =>
            {
                if (txtUser.Text == "Ingrese su usuario")
                {
                    txtUser.Text = "";
                    txtUser.ForeColor = Color.Black;
                }
            };
            txtUser.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtUser.Text))
                {
                    txtUser.Text = "Ingrese su usuario";
                    txtUser.ForeColor = Color.Gray;
                }
            };

            // ========================
            // CONTRASEÑA
            // ========================
            Label lblPass = new Label();
            lblPass.Text = "Contraseña:";
            lblPass.Top = 120;
            lblPass.Left = 50;

            TextBox txtPass = new TextBox();
            txtPass.Top = 120;
            txtPass.Left = 150;
            txtPass.Width = 200;
            txtPass.ForeColor = Color.Gray;
            txtPass.Text = "Ingrese su contraseña";

            // Placeholder manual para contraseña
            txtPass.GotFocus += (s, e) =>
            {
                if (txtPass.Text == "Ingrese su contraseña")
                {
                    txtPass.Text = "";
                    txtPass.PasswordChar = '*';
                    txtPass.ForeColor = Color.Black;
                }
            };
            txtPass.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    txtPass.PasswordChar = '\0';
                    txtPass.Text = "Ingrese su contraseña";
                    txtPass.ForeColor = Color.Gray;
                }
            };

            // ========================
            // CHECKBOX RECORDAR
            // ========================
            CheckBox chkRemember = new CheckBox();
            chkRemember.Text = "Recordar usuario";
            chkRemember.Top = 160;
            chkRemember.Left = 150;

            // ========================
            // BOTÓN ACEPTAR
            // ========================
            Button btnOk = new Button();
            btnOk.Text = "Iniciar sesión";
            btnOk.Top = 200;
            btnOk.Left = 80;
            btnOk.BackColor = Color.LightSteelBlue;
            btnOk.Width = 120;

            btnOk.Click += (s, e) =>
            {
                if (txtUser.Text == "admin" && txtPass.Text == "1234")
                {
                    MessageBox.Show("Bienvenido, acceso permitido",
                                    "Login OK",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }
            };

            // ========================
            // BOTÓN CANCELAR
            // ========================
            Button btnCancel = new Button();
            btnCancel.Text = "Cancelar";
            btnCancel.Top = 200;
            btnCancel.Left = 220;
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.Width = 120;

            btnCancel.Click += (s, e) => { this.Close(); };

            // ========================
            // AGREGAR CONTROLES
            // ========================
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(chkRemember);
            this.Controls.Add(btnOk);
            this.Controls.Add(btnCancel);
        }
    }
}
