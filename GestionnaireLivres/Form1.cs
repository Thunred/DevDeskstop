using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GestionnaireLivres
{
    public partial class Form1 : Form
    {
        private class LivreItem
        {
            public string Titre { get; set; } = "";
            public string Auteur { get; set; } = "";
            public int Annee { get; set; }
            public string Genre { get; set; } = "Autre";
            public bool Lu { get; set; }

            public override string ToString()
            {
                var luStr = Lu ? "✓" : "✗";
                return $"{Titre} — {Auteur} ({Annee}) [{Genre}] {luStr}";
            }
        }

        private TextBox txtTitre = null!;
        private TextBox txtAuteur = null!;
        private TextBox txtAnnee = null!;
        private ComboBox cmbGenre = null!;
        private CheckBox chkLu = null!;
        private Button btnModifier = null!;
        private Button btnSupprimer = null!;
        private ListBox lstLivres = null!;
        private readonly List<LivreItem> _livres = new();
        private int _indexEdition = -1;

        public Form1()
        {
            InitializeComponent();
            ConstruireInterface();
        }

        private void ConstruireInterface()
        {
            // Initialisation de la fenêtre
            this.Text = "Gestionnaire de Livres";
            this.Size = new Size(560, 520);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Création dynamique des contrôles
            var lblTitre = new Label { Text = "Titre :", Location = new Point(20, 20), AutoSize = true };
            txtTitre = new TextBox { Location = new Point(120, 18), Width = 220 };

            var lblAuteur = new Label { Text = "Auteur :", Location = new Point(20, 60), AutoSize = true };
            txtAuteur = new TextBox { Location = new Point(120, 58), Width = 220 };

            var lblAnnee = new Label { Text = "Année :", Location = new Point(20, 100), AutoSize = true };
            txtAnnee = new TextBox { Location = new Point(120, 98), Width = 120 };

            var lblGenre = new Label { Text = "Genre :", Location = new Point(20, 140), AutoSize = true };
            cmbGenre = new ComboBox { Location = new Point(120, 138), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGenre.Items.AddRange(new object[] { "Roman", "SF", "Fantasy", "Policier", "Autre" });

            chkLu = new CheckBox { Text = "Lu ?", Location = new Point(120, 172), AutoSize = true };

            var btnAjouter = new Button { Text = "Ajouter", Location = new Point(20, 210), Width = 100 };
            btnAjouter.Click += BtnAjouter_Click;

            btnModifier = new Button { Text = "Modifier", Location = new Point(130, 210), Width = 100 };
            btnModifier.Click += BtnModifier_Click;

            btnSupprimer = new Button { Text = "Supprimer", Location = new Point(240, 210), Width = 100, Enabled = false };
            btnSupprimer.Click += BtnSupprimer_Click;

            lstLivres = new ListBox { Location = new Point(20, 260), Width = 500, Height = 200 };
            lstLivres.SelectedIndexChanged += (_, _) => btnSupprimer.Enabled = lstLivres.SelectedIndex >= 0;
            lstLivres.DoubleClick += LstLivres_DoubleClick;

            // Ajout des contrôles à la fenêtre
            this.Controls.Add(lblTitre);
            this.Controls.Add(txtTitre);
            this.Controls.Add(lblAuteur);
            this.Controls.Add(txtAuteur);
            this.Controls.Add(lblAnnee);
            this.Controls.Add(txtAnnee);
            this.Controls.Add(lblGenre);
            this.Controls.Add(cmbGenre);
            this.Controls.Add(chkLu);
            this.Controls.Add(btnAjouter);
            this.Controls.Add(btnModifier);
            this.Controls.Add(btnSupprimer);
            this.Controls.Add(lstLivres);
        }

        private void BtnAjouter_Click(object? sender, EventArgs e)
        {
            if (!TryValiderFormulaire(out var titre, out var auteur, out var annee, out var genre, out var lu))
            {
                return;
            }

            _livres.Add(new LivreItem
            {
                Titre = titre,
                Auteur = auteur,
                Annee = annee,
                Genre = genre,
                Lu = lu
            });

            RafraichirListe();
            ReinitialiserFormulaire();
        }

        private void BtnModifier_Click(object? sender, EventArgs e)
        {
            if (_indexEdition < 0 || _indexEdition >= _livres.Count)
            {
                MessageBox.Show("Double-cliquez d'abord sur un livre pour le modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryValiderFormulaire(out var titre, out var auteur, out var annee, out var genre, out var lu))
            {
                return;
            }

            var livre = _livres[_indexEdition];
            livre.Titre = titre;
            livre.Auteur = auteur;
            livre.Annee = annee;
            livre.Genre = genre;
            livre.Lu = lu;

            RafraichirListe();
            ReinitialiserFormulaire();
        }

        private void BtnSupprimer_Click(object? sender, EventArgs e)
        {
            if (lstLivres.SelectedIndex < 0)
            {
                return;
            }

            var confirmation = MessageBox.Show(
                "Confirmer la suppression du livre sélectionné ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            _livres.RemoveAt(lstLivres.SelectedIndex);
            RafraichirListe();
            ReinitialiserFormulaire();
        }

        private void LstLivres_DoubleClick(object? sender, EventArgs e)
        {
            if (lstLivres.SelectedIndex < 0)
            {
                return;
            }

            _indexEdition = lstLivres.SelectedIndex;
            var livre = _livres[_indexEdition];

            txtTitre.Text = livre.Titre;
            txtAuteur.Text = livre.Auteur;
            txtAnnee.Text = livre.Annee.ToString();
            cmbGenre.SelectedItem = livre.Genre;
            chkLu.Checked = livre.Lu;
        }

        private bool TryValiderFormulaire(out string titre, out string auteur, out int annee, out string genre, out bool lu)
        {
            titre = txtTitre.Text.Trim();
            auteur = txtAuteur.Text.Trim();
            var anneeStr = txtAnnee.Text.Trim();
            genre = cmbGenre.SelectedItem?.ToString() ?? "";
            lu = chkLu.Checked;
            annee = 0;
            var erreurs = new List<string>();

            if (titre.Length < 2)
            {
                erreurs.Add("- Titre : minimum 2 caractères");
            }

            if (auteur.Length < 2)
            {
                erreurs.Add("- Auteur : minimum 2 caractères");
            }

            if (!int.TryParse(anneeStr, out annee) || annee < 1800 || annee > DateTime.Now.Year)
            {
                erreurs.Add($"- Année : entier entre 1800 et {DateTime.Now.Year}");
            }

            if (string.IsNullOrWhiteSpace(genre))
            {
                erreurs.Add("- Genre : sélection obligatoire");
            }

            if (erreurs.Any())
            {
                MessageBox.Show(
                    "Veuillez corriger les champs suivants :\n\n" + string.Join("\n", erreurs),
                    "Erreurs de validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        private void RafraichirListe()
        {
            lstLivres.Items.Clear();

            foreach (var livre in _livres)
            {
                lstLivres.Items.Add(livre);
            }
        }

        private void ReinitialiserFormulaire()
        {
            _indexEdition = -1;

            txtTitre.Clear();
            txtAuteur.Clear();
            txtAnnee.Clear();
            cmbGenre.SelectedIndex = -1;
            chkLu.Checked = false;
            lstLivres.ClearSelected();
            btnSupprimer.Enabled = false;
        }
    }
}
