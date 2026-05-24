namespace ClassesMetier;

class PersonneContact
{
    private int idPersonne; // c'est un int car en SQL on utilise SERIAL
    private string nom;
    private string prenom;
    private string registreNational;
    private string adresse;
    private string gsm;
    private string telephone;
    private string email;
    private string typeContact;


                                            // PROPRIETES


    public int IdPersonne
{
    get { return idPersonne; }
    set { idPersonne = value; }
}

public string Nom
{
    get { return nom; }
    set { nom = value; }
}

public string Prenom
{
    get { return prenom; }
    set { prenom = value; }
}

public string RegistreNational
{
    get { return registreNational; }
    set { registreNational = value; }
}

public string Adresse
{
    get { return adresse; }
    set { adresse = value; }
}

public string Gsm
{
    get { return gsm; }
    set { gsm = value; }
}

public string Telephone
{
    get { return telephone; }
    set { telephone = value; }
}

public string Email
{
    get { return email; }
    set { email = value; }
}

public string TypeContact
{
    get { return typeContact; }
    set { typeContact = value; }
}


                                            // CONSTRUCTEURS
                                        
public PersonneContact() //Pour le new PersonneContact()
{

}

public PersonneContact(int idPersonne, string nom, string prenom, string registreNational, string adresse, string gsm, string telephone, string email, string typeContact)
{
    this.idPersonne = idPersonne;
    this.nom = nom;
    this.prenom = prenom;
    this.registreNational = registreNational;
    this.adresse = adresse;
    this.gsm = gsm;
    this.telephone = telephone;
    this.email = email;
    this.typeContact = typeContact;
}

public override string ToString() // Pour l'affichage 
{
    return idPersonne + " - " + nom + " " + prenom;
}

}

/*





Accueil.cs*/


                                        

