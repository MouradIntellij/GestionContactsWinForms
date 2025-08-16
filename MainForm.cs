using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GestionContactsWinForms
{
    public partial class MainForm : Form
    {
        private List<Contact> contacts = new List<Contact>();
        private int nextId = 1;

        public MainForm()
        {
            InitializeComponent();
            dgvContacts.AutoGenerateColumns = false;

            // Définir les colonnes du DataGridView
            dgvContacts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 50
            });
            dgvContacts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nom",
                HeaderText = "Nom",
                Width = 120
            });
            dgvContacts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Prenom",
                HeaderText = "Prénom",
                Width = 120
            });
            dgvContacts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telephone",
                HeaderText = "Téléphone",
                Width = 120
            });
            dgvContacts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Email",
                HeaderText = "Email",
                Width = 150
            });

            RefreshGrid();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            var form = new ContactForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                var contact = form.Contact;
                contact.Id = nextId++;
                contacts.Add(contact);
                RefreshGrid();
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null) return;

            Contact selected = (Contact)dgvContacts.CurrentRow.DataBoundItem;
            var form = new ContactForm(selected);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshGrid();
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null) return;

            Contact selected = (Contact)dgvContacts.CurrentRow.DataBoundItem;

            if (MessageBox.Show($"Supprimer {selected.Nom} ?", "Confirmer", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                contacts.Remove(selected);
                RefreshGrid();
            }
        }

        private void RefreshGrid()
        {
            dgvContacts.DataSource = null;
            dgvContacts.DataSource = contacts;
        }

        
    }
}
