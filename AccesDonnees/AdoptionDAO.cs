using ClassesMetier;
using Npgsql;

namespace AccesDonnees;

class AdoptionDAO
{
    private AccesBD accesBD = new AccesBD();


    public void AjouterAdoption(Adoption adoption)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"INSERT INTO adoption(statut_adoption, id_animal, id_personne)
            VALUES(@statutAdoption, @idAnimal,@idPersonne)";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@statutAdoption", adoption.StatutAdoption);

            commande.Parameters.AddWithValue("@idAnimal", adoption.IdAnimal);

            commande.Parameters.AddWithValue("@idPersonne", adoption.IdPersonne);

            commande.ExecuteNonQuery();
        }
    }

    public List<Adoption> ListerAdoptions()
    {
        List<Adoption> adoptions = new List<Adoption>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = "SELECT * FROM adoption";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while(lecteur.Read())
            {
                Adoption adoption = new Adoption(Convert.ToInt32(lecteur["id_adoption"]), lecteur["statut_adoption"].ToString(), lecteur["id_animal"].ToString(), Convert.ToInt32(lecteur["id_personne"]));

                adoptions.Add(adoption);
            }
        }

        return adoptions;
    }


    public List<Adoption> ListerAdoptionsAnimal(string idAnimal)
    {
        List<Adoption> adoptions = new List<Adoption>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"SELECT * FROM adoption WHERE id_animal = @idAnimal";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idAnimal", idAnimal);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while(lecteur.Read())
            {
                Adoption adoption = new Adoption(Convert.ToInt32(lecteur["id_adoption"]), lecteur["statut_adoption"].ToString(),lecteur["id_animal"].ToString(), Convert.ToInt32(lecteur["id_personne"]));

                adoptions.Add(adoption);
            }
        }

        return adoptions;
    }


    public bool SupprimerAdoption(int idAdoption)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"DELETE FROM adoptionWHERE id_adoption = @idAdoption";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idAdoption", idAdoption);

            int nombreLignes = commande.ExecuteNonQuery();

            return nombreLignes > 0;
        }
    }

}