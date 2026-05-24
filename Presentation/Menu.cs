// pour arreter la progression d'un dotnet run je fais ctrl+c dans le terminal
// accents dans le bénévole pour type de contact, on peut faire une méthode pour les supprimer automatiquement mais j'ai décidé de ne pas le faire ici dans un premier temps
// faire une vérification pour voir si il n'y a pas deux fois le même animal enregistré ou deux fois la même personne de contact enregistrée
// pour la suppression du vaccin il faut revoir pour sa recherche (id)  
//pour la personne de contact il faudrait rajouté une vérifiation pour voir si il n'existe déja pas dans la base de données une personne de contact avec le même registre national avant de l'ajouter
using ClassesMetier;
using AccesDonnees;
using System.ComponentModel.Design;

namespace Presentation;

class Menu
{
    private AnimalDAO animalDAO = new AnimalDAO();
    private PersonneContactDAO personneContactDAO = new PersonneContactDAO();
    private VaccinDAO vaccinDAO = new VaccinDAO();
    private CompatibiliteDAO compatibiliteDAO = new CompatibiliteDAO();
    private EntreeDAO entreeDAO = new EntreeDAO();
    private SortieDAO sortieDAO = new SortieDAO();
    private AdoptionDAO adoptionDAO = new AdoptionDAO();
    private AccueilDAO accueilDAO = new AccueilDAO();
    public void AfficherMenu() // affichage à l'écran
    {
        Console.WriteLine("===== MENU REFUGE =====");
        Console.WriteLine("1. Ajouter un animal"); 
        Console.WriteLine("2. Lister les animaux");
        Console.WriteLine("3. Consulter un animal");
        Console.WriteLine("4. Supprimer un animal");
        Console.WriteLine("5. Ajouter une personne de contact");
        Console.WriteLine("6. Lister les personnes de contact");
        Console.WriteLine("7. Consulter une personne de contact");
        Console.WriteLine("8. Supprimer une personne de contact");
        Console.WriteLine("9. Ajouter un vaccin");
        Console.WriteLine("10. Lister les vaccins");
        Console.WriteLine("11. Lister les vaccins d'un animal");
        Console.WriteLine("12. Supprimer un vaccin");
        Console.WriteLine("13. Ajouter une compatibilité");
        Console.WriteLine("14. Lister les compatibilités");
        Console.WriteLine("15. Lister les compatibilités d'un animal");
        Console.WriteLine("16. Supprimer une compatibilité");
        Console.WriteLine("17. Ajouter une entrée");
        Console.WriteLine("18. Lister les entrées");
        Console.WriteLine("19. Lister les entrées d'un animal");
        Console.WriteLine("20. Supprimer une entrée");
        Console.WriteLine("21. Ajouter une sortie");
        Console.WriteLine("22. Lister les sorties");
        Console.WriteLine("23. Lister les sorties d'un animal");
        Console.WriteLine("24. Supprimer une sortie");
        Console.WriteLine("25. Ajouter une adoption");
        Console.WriteLine("26. Lister les adoptions");
        Console.WriteLine("27. Lister les adoptions d'un animal");
        Console.WriteLine("28. Supprimer une adoption");
        Console.WriteLine("29. Ajouter un accueil");
        Console.WriteLine("30. Quitter");
        
        Console.Write("Votre choix : "); // pas de writeLine pour que le curseur reste sur la même ligne

        // Dans AnimalIDAO.cs on aura toutes les méthodes pour interagir avec la base de données
    }
                                                                //  AJOUTER UN ANIMAL
    public void AjouterAnimal()
    {
        Console.WriteLine("=== AJOUT D'UN ANIMAL ===");
                                                                // ID ANIMAL
        Console.Write("Id animal : ");
        string idAnimal = Console.ReadLine();

        while (idAnimal.Length != 11 || !idAnimal.All(char.IsDigit)) // vérification que l'id contient exactement 11 chiffres, sinon on affiche un message d'erreur et on redemande l'id
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id animal : ");
            idAnimal = Console.ReadLine();
        }

                                                                // NOM

        Console.Write("Nom : ");
        string nom = Console.ReadLine();

        while (nom.Length < 2 || nom.Any(char.IsDigit)) // le nom doit contenir au moins 2 caractères et ne peut pas contenir de chiffres.
        {
            Console.WriteLine("Erreur : le nom doit contenir au moins 2 caractères et aucun chiffre.");

            Console.Write("Nom : ");
            nom = Console.ReadLine();
        }

                                                                // TYPE D'ANIMAL
        Console.Write("Type animal (chat/chien) : ");
        string typeAnimal = Console.ReadLine();

        while(typeAnimal.ToLower() != "chat" && typeAnimal.ToLower() != "chien") // le type d'animal doit être soit "chat" soit "chien" (en majuscule ou minuscule), sinon on affiche un message d'erreur et on redemande le type d'animal
        {
            Console.WriteLine("Erreur : le type d'animal doit être soit 'chat' soit 'chien'.");

            Console.Write("Type animal (chat/chien) : ");
            typeAnimal = Console.ReadLine();
        }
        typeAnimal = typeAnimal.ToLower().Trim();

                                                                // SEXE
        Console.Write("Sexe (M/F) : ");
        string sexe = Console.ReadLine();

        while(sexe.ToUpper().Trim()!="M" && sexe.ToUpper().Trim()!="F")
        {
            Console.WriteLine("Erreur : le sexe doit être 'M' ou 'F'.");
            Console.Write("Sexe (M/F) : ");
            sexe = Console.ReadLine();
        }
        sexe = sexe.ToUpper().Trim();

                                                                    // COULEUR
        string[] couleursAutorisees = 
        {"noir", "blanc", "gris", "brun", "marron", "beige", "roux", "orange", "creme", "tigre", "tachete", "tricolore"};

        Console.Write("Couleur : ");
        string couleur = Console.ReadLine().ToLower().Trim();

        while (!couleursAutorisees.Contains(couleur))
        {
                Console.WriteLine("Erreur : couleur invalide.");

                Console.Write("Couleur : ");
                couleur = Console.ReadLine().ToLower().Trim();
        }

                                                                    // STERILISATION
        Console.Write("Animal stérilisé (true/false) : ");
        string saisieSterilise = Console.ReadLine().ToLower().Trim(); // pour mettre tout en minuscule et éviter les espaces

        while(saisieSterilise != "true" && saisieSterilise != "false")
        {
            Console.WriteLine("Erreur : tapez true ou false.");

            Console.Write("Animal stérilisé (true/false) : ");
            saisieSterilise = Console.ReadLine().ToLower().Trim();
        }

        bool sterilise = bool.Parse(saisieSterilise);  // le parse est pou convertir le texte entrée en type booléen 
        
        

                                                                    // DESCRIPTION 
        Console.Write("Description : ");
        string description = Console.ReadLine();

        while(description.Length > 200)
        {
            Console.WriteLine("Erreur : la description ne doit pas dépasser 200 caractères.");

            Console.Write("Description : ");
            description = Console.ReadLine();
        }


                                                                    // PARTICULARITE
        Console.Write("Particularité : ");
        string particularite = Console.ReadLine();

        while(particularite.Length > 200)
        {
            Console.WriteLine("Erreur : la particularité ne doit pas dépasser 200 caractères.");

            Console.Write("Particularité : ");
            particularite = Console.ReadLine();
        }

        Animal animal = new Animal(idAnimal, nom, typeAnimal, sexe, couleur, sterilise, null, null, null, description, particularite);
        // Les 3 nulls sont respectivement les dates de stérélisation, naissance et décès

        try // pour éviter que le programme plante en cas d'erreur 
        {
            animalDAO.AjouterAnimal(animal); // on envoie l'information dans la couche d'accès aux données pour l'jaouter à la base de données
                                            // Le animalDAO exécute le insert into dans la base de données grâce à la connexion établie par AccesBD
            Console.WriteLine("Animal ajouté avec succès !"); // Si ca fonctionne, ce message s'affiche
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erreur : " + ex.Message); // sinon celui-ci s'affiche 
        }
    }

                                                            // LISTER LES ANIMAUX


    public void ListerAnimaux()
    {
        List<Animal> animaux = animalDAO.ListerAnimaux();

        Console.WriteLine("=== LISTE DES ANIMAUX ===");

        if(animaux.Count == 0)
        {
            Console.WriteLine("Aucun animal dans le refuge.");
        }
        else
        {
            foreach (Animal animal in animaux)
            {
                Console.WriteLine(animal);
            }
        }
    }

                                                            // CONSULTER UN ANIMAL


    public void ConsulterAnimal()
    {
        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if (animal != null)
        {
            Console.WriteLine("=== ANIMAL TROUVE ===");
            Console.WriteLine(animal); // on affiche l'animal avec la méthode TpString de la classe Animal qui affiche l'id, le nom et le type d'animal
        }
        else
        {
            Console.WriteLine("Aucun animal trouvé.");
        }
    }

                                                            // SUPPRIMER UN ANIMAL
    public void SupprimerAnimal()
    {
        Console.Write("Id de l'animal à supprimer : ");
        string idAnimal = Console.ReadLine();

        bool supprime = animalDAO.SupprimerAnimal(idAnimal);

        if (supprime)
        {
            Console.WriteLine("Animal supprimé avec succès.");
        }
        else
        {
            Console.WriteLine("Aucun animal trouvé.");
        }
    }

    // après ca, on peut vérifier avec select*from animal dans la base de données que l'animal à bien été supprimé


                                                                    // AJOUTER UNE PERSONNE DE CONTACT

    public void AjouterPersonneContact()
    {
        Console.WriteLine("=== AJOUT D'UNE PERSONNE DE CONTACT ===");

        Console.Write("Nom : ");
        string nom = Console.ReadLine();

        while(nom.Length < 3 || nom.Any(char.IsDigit)) // le nom doit contenir au moins 3 caractères et ne peut pas contenir de chiffres.
        {
            Console.WriteLine("Erreur : le nom doit contenir au moins 3 caractères et aucun chiffre.");

            Console.Write("Nom : ");
            nom = Console.ReadLine();
        }

        Console.Write("Prénom : ");
        string prenom = Console.ReadLine();

        while(prenom.Length < 3 || prenom.Any(char.IsDigit)) // le prénom doit contenir au moins 3 caractères et ne peut pas contenir de chiffres.
        {
            Console.WriteLine("Erreur : le prénom doit contenir au moins 3 caractères et aucun chiffre.");

            Console.Write("Prénom : ");
            prenom = Console.ReadLine();
        }

        Console.Write("Registre national : ");
        string registreNational = Console.ReadLine();

        while(registreNational.Length != 11 || !registreNational.All(char.IsDigit)) // tous les caractères doivent être des chiffres
        {
            Console.WriteLine("Erreur : le registre national doit contenir exactement 11 chiffres.");

            Console.Write("Registre national : ");
            registreNational = Console.ReadLine();
        } //On pourrait faire une vérification plus poussée du registre national en vérifiant que les 6 premiers chiffres correspondant à une date de naissance valide, que les 2 chiffres suivants correspondent à un code de sexe valide, etc. mais pour l'instant on se contente de vérifier que le registre national contient exactement 11 chiffres.

        Console.Write("Adresse : ");
        string adresse = Console.ReadLine().Trim();

        while(adresse.Length < 5)
        {
            Console.WriteLine("Erreur : l'adresse doit contenir au moins 5 caractères.");

            Console.Write("Adresse : ");
            adresse = Console.ReadLine().Trim();
        }







        Console.Write("Le numéro est-il belge ? (oui/non) : ");
        string numeroBelge = Console.ReadLine().ToLower().Trim();

        while(numeroBelge != "oui" && numeroBelge != "non")
        {
            Console.WriteLine("Erreur : répondez par oui ou non.");

            Console.Write("Le numéro est-il belge ? (oui/non) : ");
            numeroBelge = Console.ReadLine().ToLower().Trim();
        }

        Console.Write("GSM : ");
        string gsm = Console.ReadLine().Trim();

        if(numeroBelge == "oui")
        {
            while(!(gsm.StartsWith("04") || gsm.StartsWith("+324")) ||gsm.Length < 10)
            {
                Console.WriteLine("Erreur : le numéro belge doit commencer par 04 ou +324.");

                Console.Write("GSM : ");
                gsm = Console.ReadLine().Trim();
            }
        }
        else
        {
            while(gsm.Length < 8)
            {
                Console.WriteLine("Erreur : numéro invalide.");

                Console.Write("GSM : ");
                gsm = Console.ReadLine().Trim();
            }
        }



        Console.Write("Voulez-vous ajouter un téléphone fixe ? (oui/non) : ");
        string reponseTelephone = Console.ReadLine().ToLower().Trim(); // pour accepter les Oui OUI oUi etc et éviter les espaces

        while(reponseTelephone != "oui" && reponseTelephone != "non") 
        {
            Console.WriteLine("Erreur : répondez par oui ou non.");

            Console.Write("Voulez-vous ajouter un téléphone fixe ? (oui/non) : ");
            reponseTelephone = Console.ReadLine().ToLower().Trim();
        }

        string telephone = null; // initialisation à null pour pouvoir vérifier ensuite si un téléphone a été ajouté ou pas

        if(reponseTelephone == "oui")
        {
            Console.Write("Le numéro est-il belge ? (oui/non) : ");
            numeroBelge = Console.ReadLine().ToLower().Trim();

            while(numeroBelge != "oui" && numeroBelge != "non")
            {
                Console.WriteLine("Erreur : répondez par oui ou non.");

                Console.Write("Le numéro est-il belge ? (oui/non) : ");
                numeroBelge = Console.ReadLine().ToLower().Trim();
            }

            Console.Write("Téléphone : ");
            telephone = Console.ReadLine().Trim();

            if(numeroBelge == "oui")
            {
                while(!(telephone.StartsWith("04") || telephone.StartsWith("+324")) ||telephone.Length < 10)
                {
                    Console.WriteLine("Erreur : le numéro belge doit commencer par 04 ou +324.");

                    Console.Write("Téléphone : ");
                    telephone = Console.ReadLine().Trim();
                }
            }
            else
            {
                while(telephone.Length < 8)
                {
                Console.WriteLine("Erreur : numéro invalide.");

                    Console.Write("Téléphone : ");
                    telephone = Console.ReadLine().Trim();
                }
            }
        }




        Console.Write("Email : ");
        string email = Console.ReadLine().Trim();

        while(!email.Contains("@") || !email.Contains(".") || email.Contains(" ") || email.Length < 5)
        {
            Console.WriteLine("Erreur : email invalide.");

            Console.Write("Email : ");
            email = Console.ReadLine().Trim();
        }

        Console.Write("Type de contact : ");
        string typeContact = Console.ReadLine().ToLower().Trim();

        string[] typesAutorises ={"benevole", "adoptant", "candidat", "autres"}; // attention aux accents. On peut créer une méthode pour les supprimer automatiquement mais j'ai décidé de ne pas le faire ici dans un premier temps

        while(!typesAutorises.Contains(typeContact))
        {
            Console.WriteLine("Erreur : type de contact invalide.");

            Console.Write("Type de contact : ");    
            typeContact = Console.ReadLine().ToLower().Trim();
        }

        PersonneContact personne = new PersonneContact(0, nom, prenom, registreNational, adresse, gsm, telephone, email, typeContact);

        try
        {
            personneContactDAO.AjouterPersonneContact(personne);

            Console.WriteLine("Personne ajoutée avec succès !");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erreur : " + ex.Message);
        }
    }

                                                                        // LISTER LES PERSONNES DE CONTACT

    public void ListerPersonnesContact()
    {
        List<PersonneContact> personnes = personneContactDAO.ListerPersonnesContact();

        Console.WriteLine("=== LISTE DES PERSONNES DE CONTACT ===");

        if(personnes.Count == 0)
        {
            Console.WriteLine("Aucune personne de contact enregistrée."); 
        }
        else
        {
            foreach(PersonneContact personne in personnes)
            {
                Console.WriteLine(personne);
            }
        }
    }


    public void ConsulterPersonneContact()
    {
        Console.Write("Registre national de la personne : ");
        string registreNational = Console.ReadLine();

        while(registreNational.Length != 11 || !registreNational.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : le registre national doit contenir 11 chiffres.");

            Console.Write("Registre national de la personne : ");
            registreNational = Console.ReadLine();
        }

        PersonneContact personne = personneContactDAO.ConsulterPersonneContact(registreNational);

        if(personne != null)
        {
            Console.WriteLine("=== PERSONNE TROUVEE ===");
            Console.WriteLine(personne);
        }
        else
        {
            Console.WriteLine("Aucune personne trouvée.");
        }
    }


                                                                    // SUPPRIMER UNE PERSONNE DE CONTACT

    public void SupprimerPersonneContact()
    {
        Console.Write("Registre national de la personne : ");
        string registreNational = Console.ReadLine();

        while(registreNational.Length != 11 || !registreNational.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : le registre national doit contenir 11 chiffres.");

            Console.Write("Registre national de la personne : ");
            registreNational = Console.ReadLine();
        }

        bool supprime = personneContactDAO.SupprimerPersonneContact(registreNational);

        if(supprime)
        {
            Console.WriteLine("Personne supprimée avec succès.");
        }
        else
        {
            Console.WriteLine("Aucune personne trouvée.");
        }
    }


    public void AjouterVaccin()
    {
        Console.WriteLine("=== AJOUT D'UN VACCIN ===");

        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        while(idAnimal.Length != 11 || !idAnimal.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id de l'animal : ");
            idAnimal = Console.ReadLine();
        }

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if(animal == null)
        {
            Console.WriteLine("Erreur : aucun animal trouvé avec cet identifiant.");
            return;
        }

        Console.Write("Nom du vaccin : ");
        string nomVaccin = Console.ReadLine().Trim();

        while(nomVaccin.Length < 2)
        {
            Console.WriteLine("Erreur : nom invalide.");

            Console.Write("Nom du vaccin : ");
            nomVaccin = Console.ReadLine().Trim();
        }

        Console.Write("Vaccin effectué ? (true/false) : ");
        string saisieFait = Console.ReadLine().ToLower().Trim();

        while(saisieFait != "true" && saisieFait != "false")
        {
            Console.WriteLine("Erreur : tapez true ou false.");

            Console.Write("Vaccin effectué ? (true/false) : ");
            saisieFait = Console.ReadLine().ToLower().Trim();
        }

        bool fait = bool.Parse(saisieFait);

        Vaccin vaccin = new Vaccin(0, nomVaccin, DateTime.Now, fait, idAnimal);

        try
        {
            vaccinDAO.AjouterVaccin(vaccin);

            Console.WriteLine("Vaccin ajouté avec succès !");
        }
        catch(Exception ex)
        {
            Console.WriteLine("Erreur : " + ex.Message);
        }
    }

                                                            // LISTER LES VACCINS
    public void ListerVaccins()
    {
        List<Vaccin> vaccins = vaccinDAO.ListerVaccins();

        Console.WriteLine("=== LISTE DES VACCINS ===");

        if(vaccins.Count == 0)
        {
            Console.WriteLine("Aucun vaccin enregistré.");
        }
        else
        {
            foreach(Vaccin vaccin in vaccins)
            {
                Console.WriteLine(vaccin); // boucle pour afficher tous les vaccins avec la méthode ToString de la classe Vaccin
            }
        }
    }


                                                                    // LISTER LES VACCINS D'UN ANIMAL

    public void ListerVaccinsAnimal()
    {   
        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        while(idAnimal.Length != 11 || !idAnimal.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id de l'animal : ");
            idAnimal = Console.ReadLine();
        }

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if(animal == null)
        {
            Console.WriteLine("Aucun animal trouvé.");
            return;
        }

        List<Vaccin> vaccins = vaccinDAO.ListerVaccinsAnimal(idAnimal);

        Console.WriteLine("=== VACCINS DE L'ANIMAL ===");

        if(vaccins.Count == 0)
        {
            Console.WriteLine("Aucun vaccin enregistré pour cet animal.");
        }
        else
        {
            foreach(Vaccin vaccin in vaccins)
            {
                Console.WriteLine(vaccin);
            }
        }
    }


                                                                    // SUPPRIMER UN VACCIN

    public void SupprimerVaccin()
    {
        Console.Write("Id du vaccin : ");
        string saisieId = Console.ReadLine();

        while(!int.TryParse(saisieId, out _)) 
        {
            Console.WriteLine("Erreur : l'id doit être un nombre entier.");

            Console.Write("Id du vaccin : ");
            saisieId = Console.ReadLine();
        }

        int idVaccin = int.Parse(saisieId); // vérifie qu'un texte peut être converti en entier 

        bool supprime = vaccinDAO.SupprimerVaccin(idVaccin);

        if(supprime)
        {
            Console.WriteLine("Vaccin supprimé avec succès.");
        }
        else
        {
            Console.WriteLine("Aucun vaccin trouvé.");
        }
    }

                                                                    // AJOUTER UNE COMPATIBILITE

    public void AjouterCompatibilite()
    {
        Console.WriteLine("=== AJOUT D'UNE COMPATIBILITE ===");

        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        while(idAnimal.Length != 11 ||!idAnimal.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id de l'animal : ");
            idAnimal = Console.ReadLine();
        }

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if(animal == null)
        {
            Console.WriteLine("Aucun animal trouvé.");
            return;
        }

        Console.Write("Type de compatibilité : ");
        string typeCompatibilite = Console.ReadLine().ToLower().Trim();

        while(typeCompatibilite.Length < 2)
        {
            Console.WriteLine("Erreur : type invalide.");

            Console.Write("Type de compatibilité : ");
            typeCompatibilite = Console.ReadLine().ToLower().Trim();
        }

        string[] valeursAutorisees = {"oui", "non", "non_teste"};

    Console.Write("Valeur de compatibilité (oui/non/non_teste) : ");
    string valeurCompatibilite = Console.ReadLine().ToLower().Trim();

    while(!valeursAutorisees.Contains(valeurCompatibilite))
    {
        Console.WriteLine("Erreur : valeur invalide. Répondez par oui, non ou non_teste.");

        Console.Write("Valeur de compatibilité (oui/non/non_teste) : ");
        valeurCompatibilite = Console.ReadLine().ToLower().Trim();
    }

        Console.Write("Description : ");
        string descriptionCompatibilite = Console.ReadLine().Trim();

        Compatibilite compatibilite = new Compatibilite(0, typeCompatibilite, valeurCompatibilite, descriptionCompatibilite, idAnimal);

        try
        {
            compatibiliteDAO.AjouterCompatibilite(compatibilite);

            Console.WriteLine("Compatibilité ajoutée avec succès !");
        }
        catch(Exception ex)
        {
            Console.WriteLine("Erreur : " + ex.Message);
        }
    }



    public void ListerCompatibilites()
    {
        List<Compatibilite> compatibilites = compatibiliteDAO.ListerCompatibilites();

        Console.WriteLine("=== LISTE DES COMPATIBILITES ===");

        if(compatibilites.Count == 0)
        {
            Console.WriteLine("Aucune compatibilité enregistrée.");
        }
        else
        {
            foreach(Compatibilite compatibilite in compatibilites)
            {
                Console.WriteLine(compatibilite);
            }
        }
    }


    public void ListerCompatibilitesAnimal()
    {
        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        while(idAnimal.Length != 11 || !idAnimal.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id de l'animal : ");
            idAnimal = Console.ReadLine();
        }

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if(animal == null)
        {
            Console.WriteLine("Aucun animal trouvé.");
            return;
        }

        List<Compatibilite> compatibilites = compatibiliteDAO.ListerCompatibilitesAnimal(idAnimal);

        Console.WriteLine("=== COMPATIBILITES DE L'ANIMAL ===");

        if(compatibilites.Count == 0)
        {
            Console.WriteLine("Aucune compatibilité enregistrée pour cet animal.");
        }
        else
        {
            foreach(Compatibilite compatibilite in compatibilites)
            {
                Console.WriteLine(compatibilite);
            }
        }
    }



                                                                    // SUPPRIMER UNE COMPATIBILITE

    public void SupprimerCompatibilite()
    {
        Console.Write("Id de la compatibilité : ");
        string saisieId = Console.ReadLine();

        while(!int.TryParse(saisieId, out _))
        {
            Console.WriteLine("Erreur : l'id doit être un nombre entier.");

            Console.Write("Id de la compatibilité : ");
            saisieId = Console.ReadLine();
        }

        int idCompatibilite = int.Parse(saisieId);

        bool supprime = compatibiliteDAO.SupprimerCompatibilite(idCompatibilite);

        if(supprime)
        {
            Console.WriteLine("Compatibilité supprimée avec succès.");
        }
        else
        {
            Console.WriteLine("Aucune compatibilité trouvée.");
        }
    }

                                                                        // AJOUTER UNE ENTREE

    public void AjouterEntree()
    {
        Console.WriteLine("=== AJOUT D'UNE ENTREE ===");

        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        while(idAnimal.Length != 11 || !idAnimal.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id de l'animal : ");
            idAnimal = Console.ReadLine();
        }

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if(animal == null)
        {
            Console.WriteLine("Aucun animal trouvé.");
            return;
        }

        Console.Write("Registre national de la personne : ");
        string registreNational = Console.ReadLine();

        while(registreNational.Length != 11 || !registreNational.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : le registre national doit contenir 11 chiffres.");

            Console.Write("Registre national de la personne : ");
            registreNational = Console.ReadLine();
        }

        PersonneContact personne = personneContactDAO.ConsulterPersonneContact(registreNational);

        if(personne == null)
        {
            Console.WriteLine("Aucune personne trouvée.");
            return;
        }

        string[] motifsEntreeAutorises ={"abandon", "errant", "deces_proprietaire", "saisie", "retour_adoption"};

        Console.Write("Motif d'entrée (abandon, errant, deces_proprietaire, saisie, retour_adoption) : ");
        string motifEntree = Console.ReadLine().ToLower().Trim();

        while(!motifsEntreeAutorises.Contains(motifEntree))
        {
            Console.WriteLine("Erreur : motif invalide.");

            Console.Write("Motif d'entrée : ");
            motifEntree = Console.ReadLine().ToLower().Trim();
        }

        Entree entree = new Entree(0, motifEntree, DateTime.Now, idAnimal, personne.IdPersonne);

        try
        {
            entreeDAO.AjouterEntree(entree);

            Console.WriteLine("Entrée ajoutée avec succès !");
        }
        catch(Exception ex)
        {
            Console.WriteLine("Erreur : " + ex.Message);
        }
    }

                                                                    // LISTER LES ENTREES
    public void ListerEntrees()
    {
        List<Entree> entrees = entreeDAO.ListerEntrees();

        Console.WriteLine("=== LISTE DES ENTREES ===");

        if(entrees.Count == 0)
        {
            Console.WriteLine("Aucune entrée enregistrée.");
        }
        else
        {
            foreach(Entree entree in entrees)
            {
                Console.WriteLine(entree);
            }
        }
    }



                                                                        // LISTER LES ENTREES D'UN ANIMAL
    public void ListerEntreesAnimal()
    {
        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        while(idAnimal.Length != 11 || !idAnimal.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id de l'animal : ");
            idAnimal = Console.ReadLine();
        }

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if(animal == null)
        {
            Console.WriteLine("Aucun animal trouvé.");
            return;
        }

        List<Entree> entrees = entreeDAO.ListerEntreesAnimal(idAnimal);

        Console.WriteLine("=== ENTREES DE L'ANIMAL ===");

        if(entrees.Count == 0)
        {
            Console.WriteLine("Aucune entrée enregistrée pour cet animal.");
        }
        else
        {
            foreach(Entree entree in entrees)
            {
                Console.WriteLine(entree);
            }
        }
    }



    public void SupprimerEntree()
    {
        Console.Write("Id de l'entrée : ");
        string saisieId = Console.ReadLine();

        while(!int.TryParse(saisieId, out _))
        {
            Console.WriteLine("Erreur : l'id doit être un nombre entier.");

            Console.Write("Id de l'entrée : ");
            saisieId = Console.ReadLine();
        }

        int idEntree = int.Parse(saisieId);

        bool supprime = entreeDAO.SupprimerEntree(idEntree);

        if(supprime)
        {
            Console.WriteLine("Entrée supprimée avec succès.");
        }
        else
        {
            Console.WriteLine("Aucune entrée trouvée.");
        }
    }


                                                                            // AJOUTER UNE SORTIE
    public void AjouterSortie()
    {
        Console.WriteLine("=== AJOUT D'UNE SORTIE ===");

        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        while(idAnimal.Length != 11 || !idAnimal.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id de l'animal : ");
            idAnimal = Console.ReadLine();
        }

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if(animal == null)
        {
            Console.WriteLine("Aucun animal trouvé.");
            return;
        }

        Console.Write("Registre national de la personne : ");
        string registreNational = Console.ReadLine();

        while(registreNational.Length != 11 || !registreNational.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : le registre national doit contenir 11 chiffres.");

            Console.Write("Registre national de la personne : ");
            registreNational = Console.ReadLine();
        }

        PersonneContact personne = personneContactDAO.ConsulterPersonneContact(registreNational);

        if(personne == null)
        {
            Console.WriteLine("Aucune personne trouvée.");
            return;
        }

        string[] motifsSortieAutorises ={"adoption", "deces", "transfert", "retour_proprietaire"};

        Console.Write("Motif de sortie : ");
        string motifSortie = Console.ReadLine().ToLower().Trim();

        while(!motifsSortieAutorises.Contains(motifSortie))
        {
            Console.WriteLine("Erreur : motif invalide.");

            Console.Write("Motif de sortie : ");
            motifSortie = Console.ReadLine().ToLower().Trim();
        }

        Sortie sortie = new Sortie(0, motifSortie, DateTime.Now, idAnimal, personne.IdPersonne);

        try
        {
            sortieDAO.AjouterSortie(sortie);

            Console.WriteLine("Sortie ajoutée avec succès !");
        }
        catch(Exception ex)
        {
            Console.WriteLine("Erreur : " + ex.Message);
        }
    }


                                                                        // LISTER LES SORTIES
    public void ListerSorties()
    {
        List<Sortie> sorties = sortieDAO.ListerSorties();

        Console.WriteLine("=== LISTE DES SORTIES ===");

        if(sorties.Count == 0)
        {
            Console.WriteLine("Aucune sortie enregistrée.");
        }   
        else
        {
            foreach(Sortie sortie in sorties)
            {
                Console.WriteLine(sortie);
            }
        }
    }



                                                                            // LISTER LES SORTIES D'UN ANIMAL

    public void ListerSortiesAnimal()
    {
        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        while(idAnimal.Length != 11 || !idAnimal.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id de l'animal : ");
            idAnimal = Console.ReadLine();
        }

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if(animal == null)
        {
            Console.WriteLine("Aucun animal trouvé.");
            return;
        }

        List<Sortie> sorties =
            sortieDAO.ListerSortiesAnimal(idAnimal);

        Console.WriteLine("=== SORTIES DE L'ANIMAL ===");

        if(sorties.Count == 0)
        {
            Console.WriteLine("Aucune sortie enregistrée pour cet animal.");
        }
        else
        {
            foreach(Sortie sortie in sorties)
            {
                Console.WriteLine(sortie);
            }
        }
    }


    public void SupprimerSortie()
    {
        Console.Write("Id de la sortie : ");
        string saisieId = Console.ReadLine();

        while(!int.TryParse(saisieId, out _))
        {
            Console.WriteLine("Erreur : l'id doit être un nombre entier.");

            Console.Write("Id de la sortie : ");
            saisieId = Console.ReadLine();
        }

        int idSortie = int.Parse(saisieId);

        bool supprime = sortieDAO.SupprimerSortie(idSortie);

        if(supprime)
        {
            Console.WriteLine("Sortie supprimée avec succès.");
        }
        else
        {
            Console.WriteLine("Aucune sortie trouvée.");
        }
    }


                                                                                // AJOUTER UNE ADOPTION
    public void AjouterAdoption()
    {
        Console.WriteLine("=== AJOUT D'UNE ADOPTION ===");

        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        while(idAnimal.Length != 11 || !idAnimal.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id de l'animal : ");
            idAnimal = Console.ReadLine();
        }

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if(animal == null)
        {
            Console.WriteLine("Aucun animal trouvé.");
            return;
        }

        Console.Write("Registre national de la personne : ");
        string registreNational = Console.ReadLine();

        while(registreNational.Length != 11 || !registreNational.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : le registre national doit contenir 11 chiffres.");

            Console.Write("Registre national de la personne : ");
            registreNational = Console.ReadLine();
        }

        PersonneContact personne = personneContactDAO.ConsulterPersonneContact(registreNational);

        if(personne == null)
        {
            Console.WriteLine("Aucune personne trouvée.");
            return;
        }

        string[] statutsAutorises ={"en_attente", "validee", "refusee"};

        Console.Write("Statut de l'adoption : ");
        string statutAdoption = Console.ReadLine().ToLower().Trim();

        while(!statutsAutorises.Contains(statutAdoption))
        {
            Console.WriteLine("Erreur : statut invalide.");

            Console.Write("Statut de l'adoption : ");
            statutAdoption = Console.ReadLine().ToLower().Trim();
        }

        Adoption adoption = new Adoption(0, statutAdoption, idAnimal, personne.IdPersonne);

        try
        {
         adoptionDAO.AjouterAdoption(adoption);

            Console.WriteLine("Adoption ajoutée avec succès !");
        }
        catch(Exception ex)
        {
            Console.WriteLine("Erreur : " + ex.Message);
        }
    }



                                                                                // LISTER LES ADOPTIONS
    public void ListerAdoptions()
    {
        List<Adoption> adoptions = adoptionDAO.ListerAdoptions();

        Console.WriteLine("=== LISTE DES ADOPTIONS ===");

        if(adoptions.Count == 0)
        {
            Console.WriteLine("Aucune adoption enregistrée.");
        }
        else
        {
            foreach(Adoption adoption in adoptions)
            {
                Console.WriteLine(adoption);
            }
        }
    }




                                                                                // LISTER LES ADOPTIONS D'UN ANIMAL
    public void ListerAdoptionsAnimal()
    {
        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        while(idAnimal.Length != 11 || !idAnimal.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id de l'animal : ");
            idAnimal = Console.ReadLine();
        }

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if(animal == null)
        {
            Console.WriteLine("Aucun animal trouvé.");
            return;
        }

        List<Adoption> adoptions = adoptionDAO.ListerAdoptionsAnimal(idAnimal);

        Console.WriteLine("=== ADOPTIONS DE L'ANIMAL ===");

        if(adoptions.Count == 0)
        {
            Console.WriteLine("Aucune adoption enregistrée pour cet animal.");
        }
        else
        {
            foreach(Adoption adoption in adoptions)
            {
                Console.WriteLine(adoption);
            }
        }
    }

                                                                    // SUPPRIMER UNE ADOPTION
    public void SupprimerAdoption()
    {
        Console.Write("Id de l'adoption : ");
        string saisieId = Console.ReadLine();

        while(!int.TryParse(saisieId, out _))
        {
            Console.WriteLine("Erreur : l'id doit être un nombre entier.");

            Console.Write("Id de l'adoption : ");
            saisieId = Console.ReadLine();
        }

        int idAdoption = int.Parse(saisieId);

        bool supprime = adoptionDAO.SupprimerAdoption(idAdoption);

        if(supprime)
        {
            Console.WriteLine("Adoption supprimée avec succès.");
        }
        else
        {
            Console.WriteLine("Aucune adoption trouvée.");
        }
    }

                                                                                // AJOUTER UN ACCUEIL
    public void AjouterAccueil()
    {
        Console.WriteLine("=== AJOUT D'UN ACCUEIL ===");

        Console.Write("Id de l'animal : ");
        string idAnimal = Console.ReadLine();

        while(idAnimal.Length != 11 || !idAnimal.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : l'id doit contenir exactement 11 chiffres.");

            Console.Write("Id de l'animal : ");
            idAnimal = Console.ReadLine();
        }

        Animal animal = animalDAO.ConsulterAnimal(idAnimal);

        if(animal == null)
        {
            Console.WriteLine("Aucun animal trouvé.");
            return;
        }

        Console.Write("Registre national de la personne : ");
        string registreNational = Console.ReadLine();

        while(registreNational.Length != 11 || !registreNational.All(char.IsDigit))
        {
            Console.WriteLine("Erreur : le registre national doit contenir 11 chiffres.");

            Console.Write("Registre national de la personne : ");
            registreNational = Console.ReadLine();
        }

        PersonneContact personne = personneContactDAO.ConsulterPersonneContact(registreNational);

        if(personne == null)
        {
            Console.WriteLine("Aucune personne trouvée.");
            return;
        }

        Console.Write("L'accueil est-il terminé ? (oui/non) : ");
        string accueilTermine = Console.ReadLine().ToLower().Trim();

        while(accueilTermine != "oui" && accueilTermine != "non")
        {
            Console.WriteLine("Erreur : répondez par oui ou non.");

            Console.Write("L'accueil est-il terminé ? (oui/non) : ");
            accueilTermine = Console.ReadLine().ToLower().Trim();
        }

        DateTime? dateFinAccueil = null;

        if(accueilTermine == "oui")
        {
            dateFinAccueil = DateTime.Now;
        }

        Accueil accueil = new Accueil(0, DateTime.Now, dateFinAccueil, idAnimal, personne.IdPersonne);

        try
        {
            accueilDAO.AjouterAccueil(accueil);

            Console.WriteLine("Accueil ajouté avec succès !");
        }
        catch(Exception ex)
        {
            Console.WriteLine("Erreur : " + ex.Message);
        }
    }









                                                        // DEMARRER LE MENU


    public void Demarrer()
    {
        string choix = "";

        while (choix != "30") // pour que le menu s'affiche à l'infini jusqu'à ce que l'utilisateur choisisse le choix 6 (quitter)
        {
            AfficherMenu();

            choix = Console.ReadLine();

            if (choix == "1")
            {
                AjouterAnimal();
            }
            else if (choix == "2")
            {
                ListerAnimaux();
            }
            else if (choix == "3")
            {
                ConsulterAnimal();
            }
            else if (choix == "4")
            {
                SupprimerAnimal();
            }
            else if (choix == "5")
            {
                AjouterPersonneContact();
            }
            else if (choix == "6")
            {
                ListerPersonnesContact();
            }
            else if (choix == "7")
            {
                ConsulterPersonneContact();
            }
            else if (choix == "8")
            {
                SupprimerPersonneContact();
            }
            else if (choix == "9")
            {
                AjouterVaccin();
            }
            else if (choix == "10")
            {
                ListerVaccins();
            }
            else if (choix == "11")
            {
                ListerVaccinsAnimal();
            }
            else if (choix == "12")
            {
                SupprimerVaccin();
            }
            else if (choix == "13")
            {
                AjouterCompatibilite();
            }
            else if (choix == "14")
            {
                ListerCompatibilites();
            }
            else if (choix == "15")
            {
                ListerCompatibilitesAnimal();
            }
            else if (choix == "16")
            {
                SupprimerCompatibilite();
            }
            else if (choix == "17")
            {
                AjouterEntree();
            }
            else if (choix == "18")
            {
                ListerEntrees();
            }
            else if (choix == "19")
            {
                ListerEntreesAnimal();
            }
            else if (choix == "20")
            {
                SupprimerEntree();
            }
            else if (choix == "21")
            {
                AjouterSortie();
            }
            else if (choix == "22")
            {
                ListerSorties();
            }
            else if (choix == "23")
            {
                ListerSortiesAnimal();
            }
            else if (choix == "24")
            {
                SupprimerSortie();
            }
            else if (choix == "25")
            {
                AjouterAdoption();
            }
            else if (choix == "26")
            {
                ListerAdoptions();
            }
            else if (choix == "27")
            {
                ListerAdoptionsAnimal();
            }
            else if (choix == "28")
            {
                SupprimerAdoption();
            }
            else if (choix == "29")
            {
                AjouterAccueil();
            }
            else if (choix == "30")
            {
                Console.WriteLine("Au revoir");
            }
                else
            {
                Console.WriteLine("Choix invalide");
            }

            Console.WriteLine();
        }

     
    }
}
