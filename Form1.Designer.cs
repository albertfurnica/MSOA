
namespace lab3msoa
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.DataNasteriiPicker = new System.Windows.Forms.DateTimePicker();
            this.NumeBox = new System.Windows.Forms.TextBox();
            this.TreeViewPersoane = new System.Windows.Forms.TreeView();
            this.TelefonBox = new System.Windows.Forms.TextBox();
            this.EmailBox = new System.Windows.Forms.TextBox();
            this.AdresaBox = new System.Windows.Forms.TextBox();
            this.CategorieBox = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.AdaugaButton = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.CautaBox = new System.Windows.Forms.Button();
            this.NumeCautareBox = new System.Windows.Forms.TextBox();
            this.SalveazaButton = new System.Windows.Forms.Button();
            this.PropertyGridPersoana = new System.Windows.Forms.PropertyGrid();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nume";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Telefon";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Data nasterii";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(43, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Email";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(35, 151);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Adresa";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(23, 177);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Categorie";
            // 
            // DataNasteriiPicker
            // 
            this.DataNasteriiPicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DataNasteriiPicker.Location = new System.Drawing.Point(99, 78);
            this.DataNasteriiPicker.Name = "DataNasteriiPicker";
            this.DataNasteriiPicker.Size = new System.Drawing.Size(100, 20);
            this.DataNasteriiPicker.TabIndex = 7;
            // 
            // NumeBox
            // 
            this.NumeBox.Location = new System.Drawing.Point(99, 52);
            this.NumeBox.Name = "NumeBox";
            this.NumeBox.Size = new System.Drawing.Size(150, 20);
            this.NumeBox.TabIndex = 8;
            // 
            // TreeViewPersoane
            // 
            this.TreeViewPersoane.Location = new System.Drawing.Point(12, 236);
            this.TreeViewPersoane.Name = "TreeViewPersoane";
            this.TreeViewPersoane.Size = new System.Drawing.Size(264, 220);
            this.TreeViewPersoane.TabIndex = 9;
            // 
            // TelefonBox
            // 
            this.TelefonBox.Location = new System.Drawing.Point(99, 104);
            this.TelefonBox.Name = "TelefonBox";
            this.TelefonBox.Size = new System.Drawing.Size(100, 20);
            this.TelefonBox.TabIndex = 10;
            // 
            // EmailBox
            // 
            this.EmailBox.Location = new System.Drawing.Point(99, 130);
            this.EmailBox.Name = "EmailBox";
            this.EmailBox.Size = new System.Drawing.Size(150, 20);
            this.EmailBox.TabIndex = 11;
            // 
            // AdresaBox
            // 
            this.AdresaBox.Location = new System.Drawing.Point(99, 156);
            this.AdresaBox.Name = "AdresaBox";
            this.AdresaBox.Size = new System.Drawing.Size(150, 20);
            this.AdresaBox.TabIndex = 12;
            // 
            // CategorieBox
            // 
            this.CategorieBox.FormattingEnabled = true;
            this.CategorieBox.Location = new System.Drawing.Point(99, 185);
            this.CategorieBox.Name = "CategorieBox";
            this.CategorieBox.Size = new System.Drawing.Size(150, 21);
            this.CategorieBox.TabIndex = 14;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(370, 218);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Persoana";
            // 
            // AdaugaButton
            // 
            this.AdaugaButton.Location = new System.Drawing.Point(282, 185);
            this.AdaugaButton.Name = "AdaugaButton";
            this.AdaugaButton.Size = new System.Drawing.Size(75, 21);
            this.AdaugaButton.TabIndex = 16;
            this.AdaugaButton.Text = "Adauga";
            this.AdaugaButton.UseVisualStyleBackColor = true;
            this.AdaugaButton.Click += new System.EventHandler(this.AdaugaButton_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.NumeCautareBox);
            this.groupBox2.Controls.Add(this.CautaBox);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Location = new System.Drawing.Point(388, 142);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(202, 88);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Cauta";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 16);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(35, 13);
            this.label8.TabIndex = 6;
            this.label8.Text = "Nume";
            // 
            // CautaBox
            // 
            this.CautaBox.Location = new System.Drawing.Point(119, 59);
            this.CautaBox.Name = "CautaBox";
            this.CautaBox.Size = new System.Drawing.Size(75, 21);
            this.CautaBox.TabIndex = 18;
            this.CautaBox.Text = "Cauta";
            this.CautaBox.UseVisualStyleBackColor = true;
            // 
            // NumeCautareBox
            // 
            this.NumeCautareBox.Location = new System.Drawing.Point(9, 32);
            this.NumeCautareBox.Name = "NumeCautareBox";
            this.NumeCautareBox.Size = new System.Drawing.Size(185, 20);
            this.NumeCautareBox.TabIndex = 19;
            // 
            // SalveazaButton
            // 
            this.SalveazaButton.Location = new System.Drawing.Point(126, 462);
            this.SalveazaButton.Name = "SalveazaButton";
            this.SalveazaButton.Size = new System.Drawing.Size(150, 21);
            this.SalveazaButton.TabIndex = 18;
            this.SalveazaButton.Text = "Salveaza in fisier";
            this.SalveazaButton.UseVisualStyleBackColor = true;
            // 
            // PropertyGridPersoana
            // 
            this.PropertyGridPersoana.Location = new System.Drawing.Point(282, 236);
            this.PropertyGridPersoana.Name = "PropertyGridPersoana";
            this.PropertyGridPersoana.Size = new System.Drawing.Size(308, 220);
            this.PropertyGridPersoana.TabIndex = 19;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(639, 534);
            this.Controls.Add(this.PropertyGridPersoana);
            this.Controls.Add(this.SalveazaButton);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.AdaugaButton);
            this.Controls.Add(this.CategorieBox);
            this.Controls.Add(this.AdresaBox);
            this.Controls.Add(this.EmailBox);
            this.Controls.Add(this.TelefonBox);
            this.Controls.Add(this.TreeViewPersoane);
            this.Controls.Add(this.NumeBox);
            this.Controls.Add(this.DataNasteriiPicker);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker DataNasteriiPicker;
        private System.Windows.Forms.TextBox NumeBox;
        private System.Windows.Forms.TreeView TreeViewPersoane;
        private System.Windows.Forms.TextBox TelefonBox;
        private System.Windows.Forms.TextBox EmailBox;
        private System.Windows.Forms.TextBox AdresaBox;
        private System.Windows.Forms.ComboBox CategorieBox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button AdaugaButton;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox NumeCautareBox;
        private System.Windows.Forms.Button CautaBox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button SalveazaButton;
        private System.Windows.Forms.PropertyGrid PropertyGridPersoana;
    }
}

