using ClassesMetier;
using Npgsql;

namespace AccesDonnees;

class PersonneContactDAO
{
    private AccesBD accesBD = new AccesBD();


                                                                // AJOUTER UNE PERSONNE DE CONTACT
    public void AjouterPersonneContact(PersonneContact personne)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"INSERT INTO personne_contact(nom, prenom, registre_national, adresse, gsm, telephone, email, type_contact)
            VALUES(@nom, @prenom, @registreNational, @adresse, @gsm, @telephone, @email, @typeContact)";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@nom", personne.Nom);
            commande.Parameters.AddWithValue("@prenom", personne.Prenom);
            commande.Parameters.AddWithValue("@registreNational", personne.RegistreNational);
            commande.Parameters.AddWithValue("@adresse", personne.Adresse);
            commande.Parameters.AddWithValue("@gsm", personne.Gsm);
            commande.Parameters.AddWithValue("@telephone", (object?)personne.Telephone ?? DBNull.Value);
            commande.Parameters.AddWithValue("@email", personne.Email);
            commande.Parameters.AddWithValue("@typeContact", personne.TypeContact);

            commande.ExecuteNonQuery();
        }
    }


                                                                // LISTER LES PERSONNES DE CONTACT
    public List<PersonneContact> ListerPersonnesContact()
    {
        List<PersonneContact> personnes = new List<PersonneContact>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = "SELECT * FROM personne_contact";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                PersonneContact personne = new PersonneContact(
                Convert.ToInt32(lecteur["id_personne"]),
                lecteur["nom"].ToString(),
                lecteur["prenom"].ToString(),
                lecteur["registre_national"].ToString(),
                lecteur["adresse"].ToString(),
                lecteur["gsm"].ToString(),
                lecteur["telephone"].ToString(),
                lecteur["email"].ToString(),
                lecteur["type_contact"].ToString());

                personnes.Add(personne);
            }
        }

        return personnes;
    }

                                                                    // CONSULTER UNE PERSONNE DE CONTACT
    public PersonneContact ConsulterPersonneContact(string registreNational)
    {
        PersonneContact personne = null;

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"SELECT * FROM personne_contact WHERE registre_national = @registreNational";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@registreNational", registreNational);

            NpgsqlDataReader lecteur = commande.ExecuteReader();

            if (lecteur.Read())
            {
                personne = new PersonneContact(Convert.ToInt32(lecteur["id_personne"]),
                lecteur["nom"].ToString(),
                lecteur["prenom"].ToString(),
                lecteur["registre_national"].ToString(),
                lecteur["adresse"].ToString(),
                lecteur["gsm"].ToString(),
                lecteur["telephone"].ToString(),
                lecteur["email"].ToString(),
                lecteur["type_contact"].ToString()
            );
            }
        }

        return personne;
    }

                                                                    // SUPPRIMER UNE PERSONNE DE CONTACT

    public bool SupprimerPersonneContact(string registreNational)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = @"DELETE FROM personne_contact WHERE registre_national = @registreNational";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@registreNational", registreNational);

            int nombreLignes = commande.ExecuteNonQuery(); // retourne le nombre de ligne supprimées 

            return nombreLignes > 0;
        }
    }

}