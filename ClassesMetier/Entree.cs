namespace ClassesMetier;

class Entree
{
    private int idEntree;
    private string motifEntree;
    private DateTime dateEntree;
    private string idAnimal;
    private int idPersonne;

    public int IdEntree
    {
        get { return idEntree; }
        set { idEntree = value; }
    }

    public string MotifEntree
    {
        get { return motifEntree; }
        set { motifEntree = value; }
    }

    public DateTime DateEntree
    {
        get { return dateEntree; }
        set { dateEntree = value; }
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

    public Entree()
    {

    }

    public Entree(int idEntree, string motifEntree, DateTime dateEntree, string idAnimal, int idPersonne)
    {
        this.idEntree = idEntree;
        this.motifEntree = motifEntree;
        this.dateEntree = dateEntree;
        this.idAnimal = idAnimal;
        this.idPersonne = idPersonne;
    }

    public override string ToString()
    {
        return idEntree + " - " + motifEntree + " - " + dateEntree.ToShortDateString();
    }
}