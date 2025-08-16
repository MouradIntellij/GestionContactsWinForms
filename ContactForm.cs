using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace GestionContactsWinForms
{
    public partial class ContactForm : Form
    {
        public Contact Contact { get; private set; }

        public ContactForm(Contact contact = null)
        {
            InitializeComponent();

            if (contact != null)
            {
                Contact = contact;
                txtNom.Text = Contact.Nom;
                txtPrenom.Text = Contact.Prenom;
                txtTelephone.Text = Contact.Telephone;
                txtEmail.Text = Contact.Email;
            }
            else
            {
                Contact = new Contact();
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            Contact.Nom = txtNom.Text.Trim();
            Contact.Prenom = txtPrenom.Text.Trim();
            Contact.Telephone = txtTelephone.Text.Trim();
            Contact.Email = txtEmail.Text.Trim();

            DialogResult = DialogResult.OK;
            Close();
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Le nom est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Le prénom est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelephone.Text))
            {
                MessageBox.Show("Le téléphone est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("L'email est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("L'email n'a pas un format valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, pattern);
            }
            catch
            {
                return false;
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

       
    }
}

