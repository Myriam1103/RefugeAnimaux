namespace ClassesMetier;

class Animal
{
    private string idAnimal;
    private string nom;
    private string typeAnimal;
    private string sexe;
    private string couleur;
    private bool sterilise;
    private DateTime? dateSterilisation; // nullable, car un animal peut ne pas être stérilisé
    private DateTime? dateNaissance; // nullable, car un animal peut ne pas avoir de date de naissance connue
    private DateTime? dateDeces;
    private string description;
    private string particularite;


                                        // PROPRIETES

    public string IdAnimal
{
    get { return idAnimal; }
    set { idAnimal = value; }
}

public string Nom
{
    get { return nom; }
    set { nom = value; }
}

public string TypeAnimal
{
    get { return typeAnimal; }
    set { typeAnimal = value; }
}

public string Sexe
{
    get { return sexe; }
    set { sexe = value; }
}

public string Couleur
{
    get { return couleur; }
    set { couleur = value; }
}

public bool Sterilise
{
    get { return sterilise; }
    set { sterilise = value; }
}

public DateTime? DateSterilisation
{
    get { return dateSterilisation; }
    set { dateSterilisation = value; }
}

public DateTime? DateNaissance
{
    get { return dateNaissance; }
    set { dateNaissance = value; }
}

public DateTime? DateDeces
{
    get { return dateDeces; }
    set { dateDeces = value; }
}

public string Description
{
    get { return description; }
    set { description = value; }
}

public string Particularite
{
    get { return particularite; }
    set { particularite = value; }
}


                                        // CONSTRUCTEUR 
public Animal() // afin de créer un objet vide (pour faire New animal)
{

}

public Animal(string idAnimal, string nom, string typeAnimal, string sexe, string couleur, bool sterilise, DateTime? dateSterilisation, DateTime? dateNaissance, DateTime? dateDeces, string description, string particularite)
{
    this.idAnimal = idAnimal;
    this.nom = nom;
    this.typeAnimal = typeAnimal;
    this.sexe = sexe;
    this.couleur = couleur;
    this.sterilise = sterilise;
    this.dateSterilisation = dateSterilisation;
    this.dateNaissance = dateNaissance;
    this.dateDeces = dateDeces;
    this.description = description;
    this.particularite = particularite;
}

public override string ToString() // Pour afficher à la console
// le override permet de redéfinir la méthode ToString() qui est héritée de la classe Object
{
    return idAnimal + " - " + nom + " - " + typeAnimal;
}










}