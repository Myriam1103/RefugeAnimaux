namespace ClassesMetier;

class Adoption
{
    private int idAdoption;
    private string statutAdoption;
    private string idAnimal;
    private int idPersonne;

    public int IdAdoption
    {
        get { return idAdoption; }
        set { idAdoption = value; }
    }

    public string StatutAdoption
    {
        get { return statutAdoption; }
        set { statutAdoption = value; }
    }

    public string IdAnimal
    {
        get { return idAnimal; }
        set { idAnimal = value; }
    }

    public int IdPersonne
    {
        get { return idPersonne; }
        set { idPersonne = value; }
    }

    public Adoption()
    {

    }

    public Adoption(int idAdoption, string statutAdoption, string idAnimal, int idPersonne)
    {
        this.idAdoption = idAdoption;
        this.statutAdoption = statutAdoption;
        this.idAnimal = idAnimal;
        this.idPersonne = idPersonne;
    }

    public override string ToString()
    {
        return idAdoption + " - " + statutAdoption;
    }
}