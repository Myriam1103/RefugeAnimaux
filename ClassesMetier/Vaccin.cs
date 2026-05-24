namespace ClassesMetier;

class Vaccin
{
    private int idVaccin;
    private string nomVaccin;
    private DateTime? dateVaccination;
    private bool fait;
    private string idAnimal;

    public int IdVaccin
    {
        get { return idVaccin; }
        set { idVaccin = value; }
    }

    public string NomVaccin
    {
        get { return nomVaccin; }
        set { nomVaccin = value; }
    }

    public DateTime? DateVaccination
    {
        get { return dateVaccination; }
        set { dateVaccination = value; }
    }

    public bool Fait
    {
        get { return fait; }
        set { fait = value; }
    }

    public string IdAnimal
    {
        get { return idAnimal; }
        set { idAnimal = value; }
    }

    public Vaccin() // pour le new vaccin()
    {

    }

    public Vaccin(int idVaccin, string nomVaccin, DateTime? dateVaccination, bool fait, string idAnimal)
    {
        this.idVaccin = idVaccin;
        this.nomVaccin = nomVaccin;
        this.dateVaccination = dateVaccination;
        this.fait = fait;
        this.idAnimal = idAnimal;
    }

    public override string ToString() // pour afficher le nom du vaccin dans la liste des vaccins
    {
        return idVaccin + " - " + nomVaccin;
    }
}