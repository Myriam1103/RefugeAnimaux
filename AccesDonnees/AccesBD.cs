using Npgsql;

namespace AccesDonnees;

class AccesBD
{
    private string chaineConnexion =
        "Host=localhost;Port=5432;Username=postgres;Password=P@ssword;Database=refuge_animaux";

    public NpgsqlConnection Connexion()
    {
        NpgsqlConnection connexion = new NpgsqlConnection(chaineConnexion);
        connexion.Open();

        return connexion;
    }
}