namespace ClassesMetier;

class Sortie
{
    private int idSortie;
    private string motifSortie;
    private DateTime dateSortie;
    private string idAnimal;
    private int idPersonne;

    public int IdSortie
    {
        get { return idSortie; }
        set { idSortie = value; }
    }

    public string MotifSortie
    {
        get { return motifSortie; }
        set { motifSortie = value; }
    }

    public DateTime DateSortie
    {
        get { return dateSortie; }
        set { dateSortie = value; }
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

    public Sortie()
    {

    }

    public Sortie(int idSortie, string motifSortie, DateTime dateSortie, string idAnimal, int idPersonne)
    {
        this.idSortie = idSortie;
        this.motifSortie = motifSortie;
        this.dateSortie = dateSortie;
        this.idAnimal = idAnimal;
        this.idPersonne = idPersonne;
    }

    public override string ToString()
    {
        return idSortie + " - " + motifSortie + " - " + dateSortie.ToShortDateString();
    }
}