namespace GestionContactsWinForms
{
    partial class MainForm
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
        ///
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnAnnuler;
        private void InitializeComponent()
        {

            dgvContacts = new DataGridView();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvContacts).BeginInit();
            SuspendLayout();
            // 
            // dgvContacts
            // 
            dgvContacts.AllowUserToOrderColumns = true;
            dgvContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContacts.Location = new Point(358, 23);
            dgvContacts.Name = "dgvContacts";
            dgvContacts.RowHeadersWidth = 62;
            dgvContacts.Size = new Size(360, 225);
            dgvContacts.TabIndex = 0;
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = SystemColors.ControlDark;
            btnAjouter.Location = new Point(30, 12);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(182, 39);
            btnAjouter.TabIndex = 1;
            btnAjouter.Text = "Ajouter contact";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.BackColor = SystemColors.ControlDark;
            btnModifier.Location = new Point(30, 69);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(182, 39);
            btnModifier.TabIndex = 1;
            btnModifier.Text = "Modifier contact";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = SystemColors.ControlDark;
            btnSupprimer.Location = new Point(30, 130);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(182, 39);
            btnSupprimer.TabIndex = 1;
            btnSupprimer.Text = "Supprimer contact";
            btnSupprimer.UseVisualStyleBackColor = false;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(dgvContacts);
            Name = "MainForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvContacts).EndInit();
            ResumeLayout(false);


        }

        #endregion

        private DataGridView dgvContacts;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
    }
}
