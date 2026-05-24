using ClassesMetier;
using Npgsql;

namespace AccesDonnees;

class AccueilDAO
{
    private AccesBD accesBD = new AccesBD();

    public void AjouterAccueil(Accueil accueil)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"INSERT INTO accueil
            (
            date_debut_accueil,
            date_fin_accueil,
            id_animal,
            id_personne
            )
            VALUES
            (
            @dateDebutAccueil,
            @dateFinAccueil,
            @idAnimal,
            @idPersonne
            )";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@dateDebutAccueil", accueil.DateDebutAccueil);

            commande.Parameters.AddWithValue("@dateFinAccueil", (object?)accueil.DateFinAccueil ?? DBNull.Value);

            commande.Parameters.AddWithValue("@idAnimal", accueil.IdAnimal);

            commande.Parameters.AddWithValue("@idPersonne", accueil.IdPersonne);

            commande.ExecuteNonQuery();
        }
    }
}