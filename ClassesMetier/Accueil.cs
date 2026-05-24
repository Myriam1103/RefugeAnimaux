namespace ClassesMetier;

class Accueil
{
    private int idAccueil;
    private DateTime dateDebutAccueil;
    private DateTime? dateFinAccueil;
    private string idAnimal;
    private int idPersonne;

    public int IdAccueil
    {
        get { return idAccueil; }
        set { idAccueil = value; }
    }

    public DateTime DateDebutAccueil
    {
        get { return dateDebutAccueil; }
        set { dateDebutAccueil = value; }
    }

    public DateTime? DateFinAccueil
    {
        get { return dateFinAccueil; }
        set { dateFinAccueil = value; }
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

    public Accueil()
    {

    }

    public Accueil(int idAccueil, DateTime dateDebutAccueil, DateTime? dateFinAccueil, string idAnimal, int idPersonne)
    {
        this.idAccueil = idAccueil;
        this.dateDebutAccueil = dateDebutAccueil;
        this.dateFinAccueil = dateFinAccueil;
        this.idAnimal = idAnimal;
        this.idPersonne = idPersonne;
    }

    public override string ToString()
    {
        return idAccueil + " - " + dateDebutAccueil;
    }
}