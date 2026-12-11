using Moq;
using MyMusicLabel.Domain.Contracts;
using MyMusicLabel.Domain.Entities;
using MyMusicLabel.Domain.Exceptions;
using MyMusicLabel.Domain.Repos;
using MyMusicLabel.Domain.Services;

namespace Tests.DomainTests;

public class StreamingPlatformDomainServiceTest
{
    private Mock<IStreamingPlatformAppService> _appServiceMock;
    private Mock<IArtistRepository> _artistRepoMock;
    private Mock<ITrackRepository> _trackRepoMock;
    private StreamingPlatformDomainService _streamingPlatformDomainService;
    
    private Track _track;
    private Artist _artist;
    private Release _release;
    
    [SetUp]
    public void SetUp() {
        _artist = new Artist(Guid.NewGuid(), "artist");
        _artist.SignPerformerForFixedSum(0, DateOnly.FromDateTime(DateTime.Now).AddDays(-1), 1);
        _track = new Track(Guid.NewGuid());
        var contract = new OneTimeContract(new FixedSumContract(0), DateOnly.MinValue);
        _track.AddMusic(_artist.Id, contract, TimeSpan.FromSeconds(30));
        _release = new Release(Guid.NewGuid(), Style.Pop, "", [_track.Id]);
        _artist.AddRelease(_release);

        _appServiceMock = new Mock<IStreamingPlatformAppService>();
        
        _artistRepoMock = new Mock<IArtistRepository>();
        _artistRepoMock.Setup(repo => repo.GetArtist(_artist.Id)).Returns(_artist);
        
        _trackRepoMock = new Mock<ITrackRepository>();
        _trackRepoMock.Setup(
            repo => repo.GetTrackList(
                It.Is<IEnumerable<Guid>>(
                    list => list.Count() == 1 && list.First() == _track.Id
                )
            )
        ).Returns([_track]);
        
        _streamingPlatformDomainService = new StreamingPlatformDomainService(
            _appServiceMock.Object, 
            _trackRepoMock.Object, 
            _artistRepoMock.Object
        );
    }
    
    [Test]
    public void TestPublish()
    {
        var publicationDate = DateOnly.FromDateTime(DateTime.Now);
        _track.MarkRecorded(_artist.Id);
        
        _streamingPlatformDomainService.Publish(_release, _artist.Id, Guid.NewGuid(), publicationDate);

        _artistRepoMock.Verify(repo => repo.GetArtist(_artist.Id));
        Assert.That(_release.IsPublishedAnywhere, Is.True);
        _appServiceMock.Verify(service => service.Publish(_release, _artist.Id, publicationDate));
        _artistRepoMock.Verify(repo => repo.StoreArtist(_artist));
    }

    [Test]
    public void TestCannotPublishReleaseWhichIsNotReady()
    {
        var publicationDate = DateOnly.FromDateTime(DateTime.Now);
        Assert.Throws<ReleaseNotReadyException>(
            () => _streamingPlatformDomainService.Publish(
                _release, 
                _artist.Id, 
                Guid.NewGuid(), 
                publicationDate
            )
        );
    }
}