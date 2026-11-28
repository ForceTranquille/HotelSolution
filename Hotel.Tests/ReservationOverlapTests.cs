using Hotel.Domain.Entities;
using Hotel.Domain.Enums;

namespace Hotel.Tests;

[TestClass]
public sealed class ReservationOverlapTests
{
    // Réservation existante : du 10 au 13 juin (3 nuits)
    private static Reservation Existing(ReservationStatus status = ReservationStatus.Booked) => new()
    {
        StartDate = new DateTime(2026, 6, 10),
        Nights = 3,
        Status = status
    };

    [TestMethod]
    public void MemesDates_Chevauche()
        => Assert.IsTrue(Existing().Overlaps(new DateTime(2026, 6, 10), 3));

    [TestMethod]
    public void ArriveePendantLeSejour_Chevauche()
        => Assert.IsTrue(Existing().Overlaps(new DateTime(2026, 6, 12), 2));

    [TestMethod]
    public void SejourQuiEnglobeLExistant_Chevauche()
        => Assert.IsTrue(Existing().Overlaps(new DateTime(2026, 6, 8), 7));

    [TestMethod]
    public void ArriveeLeJourDuDepart_NeChevauchePas()
        => Assert.IsFalse(Existing().Overlaps(new DateTime(2026, 6, 13), 2));

    [TestMethod]
    public void DepartLeJourDeLArrivee_NeChevauchePas()
        => Assert.IsFalse(Existing().Overlaps(new DateTime(2026, 6, 8), 2));

    [TestMethod]
    public void ReservationAnnulee_NeBloquePas()
        => Assert.IsFalse(Existing(ReservationStatus.Cancelled).Overlaps(new DateTime(2026, 6, 10), 3));
}
