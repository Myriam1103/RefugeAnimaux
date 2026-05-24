using ClassesMetier;
using Npgsql;

namespace AccesDonnees;

class VaccinDAO
{
    private AccesBD accesBD = new AccesBD();

                                                            // AJOUTER UN VACCIN
    public void AjouterVaccin(Vaccin vaccin)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"INSERT INTO vaccin(nom_vaccin, date_vaccination, fait, id_animal)
            VALUES (@nomVaccin, @dateVaccination, @fait, @idAnimal)";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@nomVaccin", vaccin.NomVaccin);

            commande.Parameters.AddWithValue("@dateVaccination", (object?)vaccin.DateVaccination ?? DBNull.Value);

            commande.Parameters.AddWithValue("@fait", vaccin.Fait);

            commande.Parameters.AddWithValue("@idAnimal", vaccin.IdAnimal);

            commande.ExecuteNonQuery();
        }
    }

                                                            // LISTER LES VACCINS   
    public List<Vaccin> ListerVaccins()
    {
        List<Vaccin> vaccins = new List<Vaccin>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = "SELECT * FROM vaccin";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while(lecteur.Read())
            {
                Vaccin vaccin = new Vaccin(Convert.ToInt32(lecteur["id_vaccin"]),
                lecteur["nom_vaccin"].ToString(),
                lecteur["date_vaccination"] == DBNull.Value ? null: ((DateOnly)lecteur["date_vaccination"]).ToDateTime(TimeOnly.MinValue),
                Convert.ToBoolean(lecteur["fait"]),
                lecteur["id_animal"].ToString());

            vaccins.Add(vaccin);
            }
        }

    return vaccins;
    }


                                                                // LISTER LES VACCINS D'UN ANIMAL
    public List<Vaccin> ListerVaccinsAnimal(string idAnimal)
    {
        List<Vaccin> vaccins = new List<Vaccin>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"SELECT * FROM vaccin WHERE id_animal = @idAnimal";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idAnimal", idAnimal);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while(lecteur.Read())
            {
                Vaccin vaccin = new Vaccin(Convert.ToInt32(lecteur["id_vaccin"]),
                lecteur["nom_vaccin"].ToString(), 
                lecteur["date_vaccination"] == DBNull.Value? null: ((DateOnly)lecteur["date_vaccination"]).ToDateTime(TimeOnly.MinValue),
                Convert.ToBoolean(lecteur["fait"]),
                lecteur["id_animal"].ToString());

                vaccins.Add(vaccin);
            }
        }

        return vaccins;
    }


                                                            // SUPPRIMER UN VACCIN
    public bool SupprimerVaccin(int idVaccin)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"DELETE FROM vaccin WHERE id_vaccin = @idVaccin";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

                commande.Parameters.AddWithValue("@idVaccin", idVaccin);

            int nombreLignes = commande.ExecuteNonQuery();

            return nombreLignes > 0;
        }
    }

}