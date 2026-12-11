using MyMusicLabel.Domain.Contracts;
using MyMusicLabel.Domain.Entities;
using MyMusicLabel.Domain.Exceptions;

namespace Tests.DomainTests;

/* Проверяем, что тесты, включающие в себя добавление трека, выполняются и если исполнитель и автор песни - один артист,
 и если это разные артисты */
[TestFixture("01234567-0123-4567-89ab-0123456789ab", "01234567-0123-4567-89ab-0123456789ab")]
[TestFixture("01234567-0123-4567-89ab-0123456789ab", "ba987654-0123-4567-89ab-0123456789ab")]
public class ArtistTest(string composerId, string performerId)
{
    private Artist artist;
    private Release release;
    
    private Guid _composerId = Guid.Parse(composerId);

    [SetUp]
    public void Setup()
    {
        artist = new Artist(Guid.Parse(performerId), "artist");
        release = new Release(
            Guid.NewGuid(),  
            Style.Classic, 
            "release", 
            [Guid.NewGuid()]
        );
    }
    
    [Test]
    public void TestCannotAddReleaseTwice()
    {
        artist.AddRelease(release);
        
        Assert.Throws<AlreadyPerformsException>(() => artist.AddRelease(release));
    }
    
    [Test]
    public void TestCannotAddPublishedRelease()
    {
        release.MarkPublished(Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Now));
        
        Assert.Throws<ArtistMismatchException>(() => artist.AddRelease(release));
    }

    [Test]
    public void TestCannotRemoveUnknownRelease()
    {
        Assert.Throws<ReleaseNotFoundException>(() => artist.RemoveRelease(Guid.NewGuid()));
    }

    [Test]
    public void TestThrowsOnAttemptToPublishReleaseByUnsignedArtist()
    {
        artist.AddRelease(release);
        Assert.Throws<ContractInactiveException>(
            () => artist.MarkNewPublishedRelease(release.Id, Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Now))
        );
    }

    [Test]
    public void TestCannotRemovePublishedRelease()
    {
        artist.AddRelease(release);
        artist.SignPerformerForFixedSum(0, DateOnly.MinValue, 1);
        artist.MarkNewPublishedRelease(release.Id, Guid.NewGuid(), DateOnly.FromDateTime(DateTime.Now));
        
        Assert.Throws<InvalidOperationException>(() => artist.RemoveRelease(release.Id));
    }

    [Test]
    public void TestCannotAddTrackByAnotherArtistToRelease()
    {
        artist.AddRelease(release);

        var track = new Track(Guid.NewGuid());
        var contract = new OneTimeContract(new FixedSumContract(0), DateOnly.FromDateTime(DateTime.Now));
        track.AddMusic(_composerId, contract, TimeSpan.FromSeconds(1));
        track.MarkRecorded(Guid.NewGuid());

        Assert.Throws<ArtistMismatchException>(() => artist.AddTrackToRelease(release.Id, track)); // Assert-метод
    }

    [Test]
    public void TestTrackAddition()
    {
        artist.AddRelease(release);
        var track = new Track(Guid.NewGuid());
        var contract = new OneTimeContract(new FixedSumContract(0), DateOnly.FromDateTime(DateTime.Now));
        track.AddMusic(artist.Id, contract, TimeSpan.FromSeconds(1));
        track.MarkRecorded(artist.Id);
        
        artist.AddTrackToRelease(release.Id, track);
        
        Assert.That(release.TrackIds, Is.EquivalentTo([release.TrackIds[0], track.Id])); // Assert-метод
    }

    [Test]
    public void TestTrackRemoval()
    {
        artist.AddRelease(release);
        
        artist.RemoveTrackFromRelease(release.Id, release.TrackIds[0]);
        
        Assert.That(release.TrackIds, Is.Empty); // Assert-метод
    }
}