using GestionnaireLivresWPF.Models;
using Microsoft.Data.Sqlite;
using System.IO;

namespace GestionnaireLivresWPF.Data;

public class LivreRepository
{
    private readonly string _connectionString;

    public LivreRepository()
    {
        string dbPath = Path.Combine(AppContext.BaseDirectory, "livres.db");
        _connectionString = $"Data Source={dbPath}";
        InitialiserBase();
    }

    public void InitialiserBase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS livres (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                titre TEXT NOT NULL,
                auteur TEXT NOT NULL,
                annee INTEGER,
                genre TEXT NOT NULL DEFAULT 'Autre',
                lu INTEGER NOT NULL DEFAULT 0
            );";
        cmd.ExecuteNonQuery();

        using var checkCmd = connection.CreateCommand();
        checkCmd.CommandText = "PRAGMA table_info(livres);";

        bool hasGenre = false;
        using (var reader = checkCmd.ExecuteReader())
        {
            while (reader.Read())
            {
                if (reader.GetString(1).Equals("genre", StringComparison.OrdinalIgnoreCase))
                {
                    hasGenre = true;
                    break;
                }
            }
        }

        if (!hasGenre)
        {
            using var alterCmd = connection.CreateCommand();
            alterCmd.CommandText = "ALTER TABLE livres ADD COLUMN genre TEXT NOT NULL DEFAULT 'Autre';";
            alterCmd.ExecuteNonQuery();
        }
    }

    public List<Livre> GetAll()
    {
        var livres = new List<Livre>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT id, titre, auteur, annee, genre, lu FROM livres ORDER BY id DESC";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            livres.Add(new Livre
            {
                Id = reader.GetInt32(0),
                Titre = reader.GetString(1),
                Auteur = reader.GetString(2),
                Annee = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                Genre = reader.IsDBNull(4) ? "Autre" : reader.GetString(4),
                Lu = reader.GetInt32(5) == 1
            });
        }

        return livres;
    }

    public List<Livre> GetByRecherche(string terme)
    {
        terme ??= "";

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT id, titre, auteur, annee, genre, lu
            FROM livres
            WHERE $terme = ''
               OR LOWER(titre) LIKE '%' || LOWER($terme) || '%'
               OR LOWER(auteur) LIKE '%' || LOWER($terme) || '%'
               OR LOWER(genre) LIKE '%' || LOWER($terme) || '%'
            ORDER BY id DESC;";
        cmd.Parameters.AddWithValue("$terme", terme.Trim());

        var livres = new List<Livre>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            livres.Add(new Livre
            {
                Id = reader.GetInt32(0),
                Titre = reader.GetString(1),
                Auteur = reader.GetString(2),
                Annee = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                Genre = reader.IsDBNull(4) ? "Autre" : reader.GetString(4),
                Lu = reader.GetInt32(5) == 1
            });
        }

        return livres;
    }

    public void Add(Livre livre)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO livres (titre, auteur, annee, genre, lu)
            VALUES ($titre, $auteur, $annee, $genre, $lu);";
        cmd.Parameters.AddWithValue("$titre", livre.Titre);
        cmd.Parameters.AddWithValue("$auteur", livre.Auteur);
        cmd.Parameters.AddWithValue("$annee", livre.Annee);
        cmd.Parameters.AddWithValue("$genre", livre.Genre);
        cmd.Parameters.AddWithValue("$lu", livre.Lu ? 1 : 0);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM livres WHERE id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public void Update(Livre livre)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            UPDATE livres
            SET titre = $titre,
                auteur = $auteur,
                annee = $annee,
                genre = $genre,
                lu = $lu
            WHERE id = $id;";

        cmd.Parameters.AddWithValue("$titre", livre.Titre);
        cmd.Parameters.AddWithValue("$auteur", livre.Auteur);
        cmd.Parameters.AddWithValue("$annee", livre.Annee);
        cmd.Parameters.AddWithValue("$genre", livre.Genre);
        cmd.Parameters.AddWithValue("$lu", livre.Lu ? 1 : 0);
        cmd.Parameters.AddWithValue("$id", livre.Id);

        cmd.ExecuteNonQuery();
    }
}
