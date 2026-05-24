using ClassesMetier;
using Npgsql;

namespace AccesDonnees;

class CompatibiliteDAO
{
    private AccesBD accesBD = new AccesBD();

                                                                // AJOUTER UNE COMPATIBILITE
    public void AjouterCompatibilite(Compatibilite compatibilite)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"INSERT INTO compatibilite
            (
                type_compatibilite,
                valeur_compatibilite,
                description_compatibilite,
                id_animal
            )
            VALUES
            (
                @typeCompatibilite,
                @valeurCompatibilite,
                @descriptionCompatibilite,
                @idAnimal
            )";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@typeCompatibilite", compatibilite.TypeCompatibilite);
            commande.Parameters.AddWithValue("@valeurCompatibilite", compatibilite.ValeurCompatibilite);
            commande.Parameters.AddWithValue("@descriptionCompatibilite", compatibilite.DescriptionCompatibilite);
            commande.Parameters.AddWithValue("@idAnimal", compatibilite.IdAnimal);

            commande.ExecuteNonQuery();
        }
    }


                                                            // LISTER LES COMPATIBILITES
    public List<Compatibilite> ListerCompatibilites()
    {
        List<Compatibilite> compatibilites = new List<Compatibilite>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = "SELECT * FROM compatibilite";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while(lecteur.Read())
            {
                Compatibilite compatibilite = new Compatibilite(Convert.ToInt32(lecteur["id_compatibilite"]),
                lecteur["type_compatibilite"].ToString(),
                lecteur["valeur_compatibilite"].ToString(),
                lecteur["description_compatibilite"].ToString(),
                lecteur["id_animal"].ToString());

                compatibilites.Add(compatibilite);
            }
        }

        return compatibilites;
    }


                                                                // LISTER LES COMPATIBILITES D'UN ANIMAL

    public List<Compatibilite> ListerCompatibilitesAnimal(string idAnimal)
    {
        List<Compatibilite> compatibilites = new List<Compatibilite>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"SELECT * FROM compatibilite WHERE id_animal = @idAnimal";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idAnimal", idAnimal);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while(lecteur.Read())
            {
                Compatibilite compatibilite = new Compatibilite(Convert.ToInt32(lecteur["id_compatibilite"]),
                lecteur["type_compatibilite"].ToString(),
                lecteur["valeur_compatibilite"].ToString(),
                lecteur["description_compatibilite"].ToString(),
                lecteur["id_animal"].ToString());

                compatibilites.Add(compatibilite);
            }
        }
        return compatibilites;
    }


                                                                // SUPPRIMER UNE COMPATIBILITE
    public bool SupprimerCompatibilite(int idCompatibilite)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"DELETE FROM compatibilite WHERE id_compatibilite = @idCompatibilite";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idCompatibilite", idCompatibilite);

            int nombreLignes = commande.ExecuteNonQuery();

            return nombreLignes > 0;
        }
    }
}