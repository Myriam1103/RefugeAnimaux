using ClassesMetier;
using Npgsql;

namespace AccesDonnees;

class AnimalDAO
{
    private AccesBD accesBD = new AccesBD();

                                            // AJOUTER UN ANIMAL
    public void AjouterAnimal(Animal animal)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        // using permet de s'assurer que la connexion est fermée et les ressources libérées même en cas d'exception
        {
            string requete = @"INSERT INTO animal
                (id_animal, nom, type_animal, sexe, couleur, sterilise, date_sterilisation, date_naissance, date_deces, description, particularite)
            VALUES
                (@idAnimal, @nom, @typeAnimal, @sexe, @couleur, @sterilise, @dateSterilisation, @dateNaissance, @dateDeces, @description, @particularite)";
                // on utilise les @ pour éviter les problèmes d'injection SQL et pour faciliter la gestion des paramètres
            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idAnimal", animal.IdAnimal);
            commande.Parameters.AddWithValue("@nom", animal.Nom);
            commande.Parameters.AddWithValue("@typeAnimal", animal.TypeAnimal);
            commande.Parameters.AddWithValue("@sexe", animal.Sexe);
            commande.Parameters.AddWithValue("@couleur", animal.Couleur);
            commande.Parameters.AddWithValue("@sterilise", animal.Sterilise);
            commande.Parameters.AddWithValue("@dateSterilisation", (object?)animal.DateSterilisation ?? DBNull.Value);
            commande.Parameters.AddWithValue("@dateNaissance", (object?)animal.DateNaissance ?? DBNull.Value);
            commande.Parameters.AddWithValue("@dateDeces", (object?)animal.DateDeces ?? DBNull.Value);
            commande.Parameters.AddWithValue("@description", animal.Description);
            commande.Parameters.AddWithValue("@particularite", animal.Particularite);

            commande.ExecuteNonQuery(); // on éxécute le instert
        }
    }

                                                    // LISTER LES ANIMAUX
    public List<Animal> ListerAnimaux()
    {
        List<Animal> animaux = new List<Animal>();

        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = "SELECT * FROM animal";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);
            NpgsqlDataReader lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                Animal animal = new Animal(lecteur["id_animal"].ToString(), lecteur["nom"].ToString(), lecteur["type_animal"].ToString(), lecteur["sexe"].ToString(), lecteur["couleur"].ToString(), Convert.ToBoolean(lecteur["sterilise"]),
                lecteur["date_sterilisation"] == DBNull.Value ? null : Convert.ToDateTime(lecteur["date_sterilisation"]), lecteur["date_naissance"] == DBNull.Value ? null : Convert.ToDateTime(lecteur["date_naissance"]),
                lecteur["date_deces"] == DBNull.Value ? null : Convert.ToDateTime(lecteur["date_deces"]), lecteur["description"].ToString(), lecteur["particularite"].ToString());

            animaux.Add(animal);
            }
        }      

        return animaux;
    }

                                                    //CONSULTER UN ANIMAL
    public Animal ConsulterAnimal(string idAnimal)
    {
        Animal animal = null; // on inisialise à null pour pouvoir vérifier ensuite si un animal à été trouvé ou pas

        using (NpgsqlConnection connexion = accesBD.Connexion())
        // NpgsqlConnection connexion: “connexion” est un objet de connexion PostgreSQL
        // le accesBD.Connexion() appelle la méthode Connexion() de la classe AccesBD qui établit une connexion à la base de données et retourne un objet NpgsqlConnection
        // using permet de s'assurer que la connexione est fermée et les ressources libérées même en cas d'exception
        {
            string requete = "SELECT * FROM animal WHERE id_animal = @idAnimal";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idAnimal", idAnimal);
            //remplace le paramètre @idAnimal par la valeur réelle reçue dans la méthode

            NpgsqlDataReader lecteur = commande.ExecuteReader();
            //exécute le SELECT et récupère le résultat sous forme de lecteur de lignes

            if (lecteur.Read())
            {
                animal = new Animal(
                lecteur["id_animal"].ToString(),
                lecteur["nom"].ToString(),
                lecteur["type_animal"].ToString(),
                lecteur["sexe"].ToString(),
                lecteur["couleur"].ToString(),
                Convert.ToBoolean(lecteur["sterilise"]),
                lecteur["date_sterilisation"] == DBNull.Value ? null : Convert.ToDateTime(lecteur["date_sterilisation"]),
                lecteur["date_naissance"] == DBNull.Value ? null : Convert.ToDateTime(lecteur["date_naissance"]),
                lecteur["date_deces"] == DBNull.Value ? null : Convert.ToDateTime(lecteur["date_deces"]),
                lecteur["description"].ToString(),
                lecteur["particularite"].ToString());
            }
        }

        return animal;
    }

                                                        //SUPPRIMER UN ANIMAL
    public bool SupprimerAnimal(string idAnimal)
    {
        using (NpgsqlConnection connexion = accesBD.Connexion())
        {
            string requete = "DELETE FROM animal WHERE id_animal = @idAnimal";

            NpgsqlCommand commande = new NpgsqlCommand(requete, connexion);

            commande.Parameters.AddWithValue("@idAnimal", idAnimal);

            int nombreLignes = commande.ExecuteNonQuery();
            //va retourner le nombre de lignes affectées par le DELETE, si c'est 0 ca veut dire qu'aucun animal n'a été supprimé

            return nombreLignes > 0;
        }
    }
}