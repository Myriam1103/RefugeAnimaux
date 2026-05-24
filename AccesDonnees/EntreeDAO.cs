using ClassesMetier;
using Npgsql;

namespace AccesDonnees;

class EntreeDAO
{
    private AccesBD accesBD = new AccesBD();


                                                                        // AJOUTER UNE ENTREE
    public void AjouterEntree(Entree entree)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"INSERT INTO entree(
            date_entree,
            motif_entree,
            id_animal,
            id_personne)

            VALUES(
            @dateEntree,
            @motifEntree,
            @idAnimal,
            @idPersonne)";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@dateEntree", entree.DateEntree);

            commande.Parameters.AddWithValue("@motifEntree",(object?)entree.MotifEntree ?? DBNull.Value);

            commande.Parameters.AddWithValue("@idAnimal", entree.IdAnimal);

            commande.Parameters.AddWithValue("@idPersonne", entree.IdPersonne);

            commande.ExecuteNonQuery();
        }
    }


                                                                // LISTER LES ENTREES
    public List<Entree> ListerEntrees()
    {
        List<Entree> entrees = new List<Entree>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = "SELECT * FROM entree";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while(lecteur.Read())
            {
                Entree entree = new Entree(Convert.ToInt32(lecteur["id_entree"]),
                lecteur["motif_entree"].ToString(),
                ((DateOnly)lecteur["date_entree"]).ToDateTime(TimeOnly.MinValue),
                lecteur["id_animal"].ToString(),
                Convert.ToInt32(lecteur["id_personne"]));

                entrees.Add(entree);
            }
        }

        return entrees;
    }



                                                                // LISTER LES ENTREES D'UN ANIMAL
    public List<Entree> ListerEntreesAnimal(string idAnimal)
    {
        List<Entree> entrees = new List<Entree>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"SELECT * FROM entree WHERE id_animal = @idAnimal";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idAnimal", idAnimal);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while(lecteur.Read())
            {
                Entree entree = new Entree(Convert.ToInt32(lecteur["id_entree"]),
                lecteur["motif_entree"].ToString(),
                ((DateOnly)lecteur["date_entree"]).ToDateTime(TimeOnly.MinValue),
                lecteur["id_animal"].ToString(),
                Convert.ToInt32(lecteur["id_personne"]));

                entrees.Add(entree);
            }
        }
        return entrees;
    }


                                                                        // SUPPRIMER UNE ENTREE
    public bool SupprimerEntree(int idEntree)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"DELETE FROM entree WHERE id_entree = @idEntree";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idEntree", idEntree);

            int nombreLignes = commande.ExecuteNonQuery();

            return nombreLignes > 0;
        }
    }
}