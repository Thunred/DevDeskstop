using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using GestionnaireLivresWPF.Data;
using GestionnaireLivresWPF.Models;

namespace GestionnaireLivresWPF.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly LivreRepository _repository;
    public ObservableCollection<string> GenresDisponibles { get; } = new()
    {
        "Roman", "SF", "Fantasy", "Policier", "Autre"
    };

    private string _titre = "";
    public string Titre
    {
        get => _titre;
        set => SetProperty(ref _titre, value);
    }

    private string _auteur = "";
    public string Auteur
    {
        get => _auteur;
        set => SetProperty(ref _auteur, value);
    }

    private string _genre = "Autre";
    public string Genre
    {
        get => _genre;
        set => SetProperty(ref _genre, value);
    }

    private int _annee = DateTime.Now.Year;
    public int Annee
    {
        get => _annee;
        set => SetProperty(ref _annee, value);
    }

    private bool _lu;
    public bool Lu
    {
        get => _lu;
        set => SetProperty(ref _lu, value);
    }

    private string _termeRecherche = "";
    public string TermeRecherche
    {
        get => _termeRecherche;
        set
        {
            if (SetProperty(ref _termeRecherche, value))
            {
                ChargerLivres();
            }
        }
    }

    public ObservableCollection<Livre> Livres { get; } = new();

    private Livre? _livreSelectionne;
    public Livre? LivreSelectionne
    {
        get => _livreSelectionne;
        set
        {
            if (SetProperty(ref _livreSelectionne, value))
            {
                if (value is not null)
                {
                    Titre = value.Titre;
                    Auteur = value.Auteur;
                    Annee = value.Annee;
                    Genre = value.Genre;
                    Lu = value.Lu;
                }

                (_modifierCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (_supprimerCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }
    }

    private readonly ICommand _ajouterCommand;
    public ICommand AjouterCommand => _ajouterCommand;

    private readonly ICommand _modifierCommand;
    public ICommand ModifierCommand => _modifierCommand;

    private readonly ICommand _supprimerCommand;
    public ICommand SupprimerCommand => _supprimerCommand;

    private readonly ICommand _exporterCsvCommand;
    public ICommand ExporterCsvCommand => _exporterCsvCommand;

    public int TotalLivres => Livres.Count;
    public int LivresLus => Livres.Count(l => l.Lu);
    public double PourcentageLus => TotalLivres == 0 ? 0 : Math.Round((double)LivresLus / TotalLivres * 100, 1);
    public string StatistiquesTexte => $"{TotalLivres} livre(s) | {LivresLus} lu(s) | {PourcentageLus}% completes";

    public MainViewModel()
    {
        _repository = new LivreRepository();

        _ajouterCommand = new RelayCommand(_ => AjouterLivre());
        _modifierCommand = new RelayCommand(_ => ModifierLivre(), _ => LivreSelectionne is not null);
        _supprimerCommand = new RelayCommand(_ => SupprimerLivre(), _ => LivreSelectionne is not null);
        _exporterCsvCommand = new RelayCommand(_ => ExporterCsv());

        ChargerLivres();
    }

    public void ChargerLivres()
    {
        Livres.Clear();

        var source = string.IsNullOrWhiteSpace(TermeRecherche)
            ? _repository.GetAll()
            : _repository.GetByRecherche(TermeRecherche);

        foreach (var livre in source)
        {
            Livres.Add(livre);
        }

        OnPropertyChanged(nameof(TotalLivres));
        OnPropertyChanged(nameof(LivresLus));
        OnPropertyChanged(nameof(PourcentageLus));
        OnPropertyChanged(nameof(StatistiquesTexte));
    }

    private void AjouterLivre()
    {
        if (!TryValider(out var messageErreur))
        {
            MessageBox.Show(messageErreur, "Erreurs de validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _repository.Add(new Livre
        {
            Titre = Titre.Trim(),
            Auteur = Auteur.Trim(),
            Annee = Annee,
            Genre = Genre,
            Lu = Lu
        });

        ReinitialiserFormulaire();
        ChargerLivres();
    }

    private void ModifierLivre()
    {
        if (LivreSelectionne is null)
        {
            return;
        }

        if (!TryValider(out var messageErreur))
        {
            MessageBox.Show(messageErreur, "Erreurs de validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _repository.Update(new Livre
        {
            Id = LivreSelectionne.Id,
            Titre = Titre.Trim(),
            Auteur = Auteur.Trim(),
            Annee = Annee,
            Genre = Genre,
            Lu = Lu
        });

        ReinitialiserFormulaire();
        ChargerLivres();
    }

    private void SupprimerLivre()
    {
        if (LivreSelectionne is null)
        {
            return;
        }

        var confirmation = MessageBox.Show(
            $"Supprimer '{LivreSelectionne.Titre}' ?",
            "Confirmation",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirmation != MessageBoxResult.Yes)
        {
            return;
        }

        _repository.Delete(LivreSelectionne.Id);
        ReinitialiserFormulaire();
        ChargerLivres();
    }

    private void ExporterCsv()
    {
        var livres = _repository.GetAll();
        var chemin = Path.Combine(AppContext.BaseDirectory, "livres.csv");

        var csv = new StringBuilder();
        csv.AppendLine("Titre;Auteur;Annee;Genre;Lu");

        foreach (var livre in livres)
        {
            csv.AppendLine($"{EchapperCsv(livre.Titre)};{EchapperCsv(livre.Auteur)};{livre.Annee};{EchapperCsv(livre.Genre)};{livre.Lu.ToString().ToLowerInvariant()}");
        }

        File.WriteAllText(chemin, csv.ToString(), Encoding.UTF8);
        MessageBox.Show($"Export CSV termine : {chemin}", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private static string EchapperCsv(string valeur)
    {
        return valeur.Replace(";", ",").Replace("\r", " ").Replace("\n", " ").Trim();
    }

    private bool TryValider(out string erreurs)
    {
        var listeErreurs = new List<string>();

        if (string.IsNullOrWhiteSpace(Titre) || Titre.Trim().Length < 2)
        {
            listeErreurs.Add("- Titre : minimum 2 caracteres");
        }

        if (string.IsNullOrWhiteSpace(Auteur) || Auteur.Trim().Length < 2)
        {
            listeErreurs.Add("- Auteur : minimum 2 caracteres");
        }

        if (Annee < 1800 || Annee > DateTime.Now.Year)
        {
            listeErreurs.Add($"- Annee : entre 1800 et {DateTime.Now.Year}");
        }

        if (string.IsNullOrWhiteSpace(Genre))
        {
            listeErreurs.Add("- Genre : obligatoire");
        }

        erreurs = "Veuillez corriger :\n\n" + string.Join("\n", listeErreurs);
        return listeErreurs.Count == 0;
    }

    private void ReinitialiserFormulaire()
    {
        Titre = "";
        Auteur = "";
        Annee = DateTime.Now.Year;
        Genre = "Autre";
        Lu = false;
        LivreSelectionne = null;
    }
}
