using Hotel.Application.DTOs.Reservations;
using Hotel.Application.Services;
using Hotel.Domain.Entities;
using Hotel.Domain.Enums;
using Hotel.Tests.Fakes;

namespace Hotel.Tests;

[TestClass]
public sealed class ReservationServiceTests
{
    private InMemoryClientRepository _clients = null!;
    private InMemoryRoomRepository _rooms = null!;
    private InMemoryReservationRepository _reservations = null!;
    private ReservationService _service = null!;
    private Client _client = null!;
    private Room _room101 = null!;
    private Room _room102 = null!;

    [TestInitialize]
    public async Task Setup()
    {
        _clients = new InMemoryClientRepository();
        _rooms = new InMemoryRoomRepository();
        _reservations = new InMemoryReservationRepository();
        _service = new ReservationService(_reservations, _clients, _rooms);

        _client = new Client { FullName = "Client Test" };
        _room101 = new Room { Id = Guid.NewGuid(), Number = "101", Type = "Simple", PricePerNight = 120 };
        _room102 = new Room { Id = Guid.NewGuid(), Number = "102", Type = "Simple", PricePerNight = 120 };

        await _clients.AddAsync(_client);
        await _rooms.AddAsync(_room101);
        await _rooms.AddAsync(_room102);
    }

    private CreateReservationDto Demande(DateTime start, int nights, Guid? roomId = null) => new()
    {
        ClientId = _client.Id,
        PreferredRoomId = roomId,
        StartDate = start,
        Nights = nights
    };

    [TestMethod]
    public async Task ChambreDejaReservee_LeveUneErreur()
    {
        await _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 10), 3, _room101.Id));

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 11), 2, _room101.Id)));
    }

    [TestMethod]
    public async Task ChambreLibereeLeJourDuDepart_PeutEtreReservee()
    {
        await _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 10), 3, _room101.Id));

        var result = await _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 13), 2, _room101.Id));

        Assert.AreEqual(_room101.Id, result.RoomId);
    }

    [TestMethod]
    public async Task SansPreference_AttribueUneAutreChambreLibre()
    {
        await _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 10), 3, _room101.Id));

        var result = await _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 11), 1));

        Assert.AreEqual(_room102.Id, result.RoomId);
    }

    [TestMethod]
    public async Task ReservationAnnulee_LibereLaChambre()
    {
        var first = await _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 10), 3, _room101.Id));
        await _service.CancelReservationAsync(first.Id);

        var result = await _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 10), 3, _room101.Id));

        Assert.AreEqual(_room101.Id, result.RoomId);
    }

    [TestMethod]
    public async Task HotelComplet_LeveUneErreur()
    {
        await _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 10), 3, _room101.Id));
        await _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 10), 3, _room102.Id));

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 11), 1)));
    }

    [TestMethod]
    public async Task NombreDeNuitsInvalide_LeveUneErreur()
    {
        await Assert.ThrowsExactlyAsync<ArgumentException>(() =>
            _service.CreateReservationAsync(Demande(new DateTime(2026, 6, 10), 0, _room101.Id)));
    }

    [TestMethod]
    public async Task ClientInconnu_LeveUneErreur()
    {
        var dto = Demande(new DateTime(2026, 6, 10), 2, _room101.Id);
        dto.ClientId = Guid.NewGuid();

        await Assert.ThrowsExactlyAsync<ArgumentException>(() => _service.CreateReservationAsync(dto));
    }
}
