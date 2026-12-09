namespace CroustyClickCollect.Services;

/// <summary>
/// Calcul des créneaux de retrait (règle RG3 du cahier des charges).
/// </summary>
public static class CreneauService
{
    public const int DureeCreneauMinutes = 15;        // 12:00, 12:15, 12:30…
    public const int DelaiPreparationMinutes = 20;    // temps minimum pour préparer

    /// <summary>
    /// Renvoie le début de chaque créneau de retrait encore possible aujourd'hui.
    /// Les créneaux partent de l'heure d'ouverture, toutes les 15 minutes.
    /// Exemple : restaurant ouvert de 11:30 à 23:00, il est 12:07
    ///   → 12:30, 12:45, 13:00 … 22:45 (le dernier créneau finit à 23:00).
    /// </summary>
public static List<DateTime> CreneauxDisponibles(DateTime maintenant, TimeSpan ouverture, TimeSpan fermeture)
{
    var creneaux = new List<DateTime>();

    // Première heure possible du jour : 11:30, 11:45, 12:00… (l'ouverture + multiples de 15 min)
    var debut = maintenant.Date + ouverture;

    // Un créneau est proposé seulement s'il commence au moins 20 min après « maintenant »
    var prochainCreneauPossible = maintenant.AddMinutes(DelaiPreparationMinutes);
    while (debut < prochainCreneauPossible)
    {
        debut = debut.AddMinutes(DureeCreneauMinutes);
    }

    // Le dernier créneau doit SE TERMINER au plus tard à la fermeture
    var fermetureDuJour = maintenant.Date + fermeture;
    var duree = TimeSpan.FromMinutes(DureeCreneauMinutes);
    while (debut + duree <= fermetureDuJour)
    {
        creneaux.Add(debut);
        debut = debut.AddMinutes(DureeCreneauMinutes);
    }

    return creneaux;
    }
}
