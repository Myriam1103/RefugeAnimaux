using ClassesMetier;
using Npgsql;

namespace AccesDonnees;

class SortieDAO
{
    private AccesBD accesBD = new AccesBD();

    public void AjouterSortie(Sortie sortie)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"INSERT INTO sortie(date_sortie, motif_sortie, id_animal, id_personne)
            VALUES( @dateSortie, @motifSortie, @idAnimal, @idPersonne)"; // personne car c'est une personne qui adopte l'animal

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@dateSortie", sortie.DateSortie);

            commande.Parameters.AddWithValue("@motifSortie", sortie.MotifSortie);

            commande.Parameters.AddWithValue("@idAnimal", sortie.IdAnimal);

            commande.Parameters.AddWithValue("@idPersonne", sortie.IdPersonne);

            commande.ExecuteNonQuery();
        }
    }


    public List<Sortie> ListerSorties()
    {
        List<Sortie> sorties = new List<Sortie>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = "SELECT * FROM sortie";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while(lecteur.Read())
            {
                Sortie sortie = new Sortie(Convert.ToInt32(lecteur["id_sortie"]),
                lecteur["motif_sortie"].ToString(),
                ((DateOnly)lecteur["date_sortie"]).ToDateTime(TimeOnly.MinValue),
                lecteur["id_animal"].ToString(),
                Convert.ToInt32(lecteur["id_personne"]));

                sorties.Add(sortie);
            }
        }

        return sorties;
    }


                                                                                    // LISTER LES SORTIES D'UN ANIMAL

    public List<Sortie> ListerSortiesAnimal(string idAnimal)
    {
        List<Sortie> sorties = new List<Sortie>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"SELECT * FROM sortie WHERE id_animal = @idAnimal";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idAnimal", idAnimal);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while(lecteur.Read())
            {
                Sortie sortie = new Sortie(Convert.ToInt32(lecteur["id_sortie"]),
                lecteur["motif_sortie"].ToString(),
                ((DateOnly)lecteur["date_sortie"]).ToDateTime(TimeOnly.MinValue),
                lecteur["id_animal"].ToString(),
                Convert.ToInt32(lecteur["id_personne"]));

                sorties.Add(sortie);
            }
        }

        return sorties;
    }


    public bool SupprimerSortie(int idSortie)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"DELETE FROM sortie WHERE id_sortie = @idSortie";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idSortie", idSortie);

            int nombreLignes = commande.ExecuteNonQuery();

            return nombreLignes > 0;
        }
    }
}