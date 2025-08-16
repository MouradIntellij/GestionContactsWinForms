namespace GestionContactsWinForms
{
    partial class ContactForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl1 = new Label();
            lbl2 = new Label();
            lbl3 = new Label();
            lbl4 = new Label();
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            txtTelephone = new TextBox();
            txtEmail = new TextBox();
            btnEnregistrer = new Button();
            btnAnnuler = new Button();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(114, 38);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(52, 25);
            lbl1.TabIndex = 0;
            lbl1.Text = "Nom";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(114, 112);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(74, 25);
            lbl2.TabIndex = 0;
            lbl2.Text = "Prénom";
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Location = new Point(114, 190);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(92, 25);
            lbl3.TabIndex = 0;
            lbl3.Text = "Téléphone";
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.Location = new Point(114, 257);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(54, 25);
            lbl4.TabIndex = 0;
            lbl4.Text = "Email";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(293, 35);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(150, 31);
            txtNom.TabIndex = 1;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(293, 112);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(150, 31);
            txtPrenom.TabIndex = 1;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(293, 190);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(150, 31);
            txtTelephone.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(293, 257);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(150, 31);
            txtEmail.TabIndex = 1;
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.Location = new Point(88, 329);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(174, 45);
            btnEnregistrer.TabIndex = 2;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.UseVisualStyleBackColor = true;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(453, 329);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(174, 45);
            btnAnnuler.TabIndex = 2;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // ContactForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAnnuler);
            Controls.Add(btnEnregistrer);
            Controls.Add(txtEmail);
            Controls.Add(txtTelephone);
            Controls.Add(txtPrenom);
            Controls.Add(txtNom);
            Controls.Add(lbl4);
            Controls.Add(lbl3);
            Controls.Add(lbl2);
            Controls.Add(lbl1);
            Name = "ContactForm";
            Text = "ContactForm";
           
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl1;
        private Label lbl2;
        private Label lbl3;
        private Label lbl4;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private TextBox txtTelephone;
        private TextBox txtEmail;
        private Button btnEnregistrer;
        private Button btnAnnuler;
    }
}