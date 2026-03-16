using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab3msoa
{
    public partial class Form1 : Form
    {
        private List<Persoana> _persoane = new List<Persoana>();
        private List<string> categorii = new List<string>
        {
            "Familie", "Prieteni", "Colegi", "Altele"
        };
        public Form1()
        {
            InitializeComponent();
            CategorieBox.Items.AddRange(categorii.ToArray());
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void AdaugaButton_Click(object sender, EventArgs e)
        {
            DateTime data = DateTime.Parse(DataNasteriiPicker.Text);
            int varsta = Persoana.calculareVarsta(data);
            Categorie categorie = (Categorie)Enum.Parse(typeof(Categorie), CategorieBox.Text);

            Persoana persoana = new Persoana(
                NumeBox.Text,
                data,
                TelefonBox.Text,
                EmailBox.Text,
                AdresaBox.Text,
                categorie,
                varsta
                );

            TreeViewPersoane.Nodes.Clear();


            foreach (Categorie c in Enum.GetValues(typeof(Categorie)))
            {
                TreeNode parentNode = new TreeNode(c.ToString());
                TreeViewPersoane.Nodes.Add(parentNode);

                foreach (var p in _persoane)
                {
                    if (p.Categorie == c)
                    {
                        TreeNode childNode = new TreeNode(p.Nume);
                        childNode.Tag = p;
                        parentNode.Nodes.Add(childNode);
                    }
                }
            }

        }


    }
}
