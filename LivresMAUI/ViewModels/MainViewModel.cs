using System.Collections.ObjectModel;
using System.Windows.Input;
using LivresMAUI.Models;

namespace LivresMAUI.ViewModels;

public class MainViewModel : BindableObject
{
    private readonly List<Livre> _livres = new();

    public ObservableCollection<Livre> LivresFiltres { get; } = new();

    private bool _afficherLusSeulement;
    public bool AfficherLusSeulement
    {
        get => _afficherLusSeulement;
        set
        {
            if (_afficherLusSeulement == value)
            {
                return;
            }

            _afficherLusSeulement = value;
            OnPropertyChanged();
            RafraichirLivresFiltres();
        }
    }

    public ICommand LivreTappedCommand { get; }

    public MainViewModel()
    {
        _livres.AddRange(new[]
        {
            new Livre { Titre = "Le Seigneur des Anneaux", Auteur = "J.R.R. Tolkien", Annee = 1954, Genre = "Fantasy", Lu = true },
            new Livre { Titre = "Dune", Auteur = "Frank Herbert", Annee = 1965, Genre = "SF", Lu = false },
            new Livre { Titre = "Le Comte de Monte-Cristo", Auteur = "Alexandre Dumas", Annee = 1844, Genre = "Roman", Lu = true },
            new Livre { Titre = "Sherlock Holmes", Auteur = "Arthur Conan Doyle", Annee = 1892, Genre = "Policier", Lu = false },
            new Livre { Titre = "L'Alchimiste", Auteur = "Paulo Coelho", Annee = 1988, Genre = "Autre", Lu = true }
        });

        LivreTappedCommand = new Command<Livre>(async livre =>
        {
            if (livre is null)
            {
                return;
            }

            await Application.Current!.Windows[0].Page!.DisplayAlertAsync(
                "Details du livre",
                $"Titre : {livre.Titre}\nAuteur : {livre.Auteur}\nAnnee : {livre.Annee}\nGenre : {livre.Genre}\nLu : {livre.Lu}",
                "OK");
        });

        RafraichirLivresFiltres();
    }

    private void RafraichirLivresFiltres()
    {
        LivresFiltres.Clear();

        var source = AfficherLusSeulement
            ? _livres.Where(l => l.Lu)
            : _livres;

        foreach (var livre in source)
        {
            LivresFiltres.Add(livre);
        }
    }
}
