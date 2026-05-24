namespace ClassesMetier;

class Compatibilite
{
    private int idCompatibilite;
    private string typeCompatibilite;
    private string valeurCompatibilite;
    private string descriptionCompatibilite;
    private string idAnimal; // clé étrangère vers Animal

    public Compatibilite() // pour le new compatibilite()
    {

    }

    public int IdCompatibilite
    {
        get { return idCompatibilite; }
        set { idCompatibilite = value; }
    }

    public string TypeCompatibilite
    {
        get { return typeCompatibilite; }
        set { typeCompatibilite = value; }
    }

    public string ValeurCompatibilite
    {
        get { return valeurCompatibilite; }
        set { valeurCompatibilite = value; }
    }

    public string DescriptionCompatibilite
    {
        get { return descriptionCompatibilite; }
        set { descriptionCompatibilite = value; }
    }

    public string IdAnimal
    {
        get { return idAnimal; }
        set { idAnimal = value; }
    }


    public Compatibilite(int idCompatibilite, string typeCompatibilite, string valeurCompatibilite, string descriptionCompatibilite, string idAnimal)
    {
        this.idCompatibilite = idCompatibilite;
        this.typeCompatibilite = typeCompatibilite;
        this.valeurCompatibilite = valeurCompatibilite;
        this.descriptionCompatibilite = descriptionCompatibilite;
        this.idAnimal = idAnimal;
    }

    public override string ToString()
    {
        return idCompatibilite + " - " + typeCompatibilite + " - " + valeurCompatibilite;
    }
}