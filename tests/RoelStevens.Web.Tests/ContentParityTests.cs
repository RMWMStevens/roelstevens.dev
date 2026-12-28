using RoelStevens.Web.Content;

namespace RoelStevens.Web.Tests;

/// <summary>
/// The two languages hold the same content. Every text is a required parameter of its record, so
/// a text cannot miss a language; the lists inside a record stay lists, and this test keeps the
/// two languages' structure the same: the same items in the same order, and the same data that is
/// not text. NetWorth's pictures are the one exception: they have their own files per language.
/// </summary>
public sealed class ContentParityTests
{
    private static readonly ProfileTexts English = Profile.For(Language.English);
    private static readonly ProfileTexts Dutch = Profile.For(Language.Dutch);
    private static readonly HowIWorkTexts EnglishHow = HowIWork.For(Language.English);
    private static readonly HowIWorkTexts DutchHow = HowIWork.For(Language.Dutch);
    private static readonly AppPagesTexts EnglishApps = AppPages.For(Language.English);
    private static readonly AppPagesTexts DutchApps = AppPages.For(Language.Dutch);

    [Fact]
    public void Profile_HasTheSameShapeInBothLanguages()
    {
        foreach (var (en, nl) in English.Apps.Zip(Dutch.Apps))
        {
            Assert.Equal(en.Name, nl.Name);
            Assert.Equal(en.Logo, nl.Logo);
            Assert.Equal(en.Url, nl.Url);
            Assert.Equal(en.GitHub, nl.GitHub);
        }

        foreach (var (en, nl) in English.Experience.Concat(English.Education).Zip(Dutch.Experience.Concat(Dutch.Education)))
        {
            Assert.Equal(en.Skills.Count, nl.Skills.Count);
        }

        foreach (var (en, nl) in English.SelectedWork.Zip(Dutch.SelectedWork))
        {
            Assert.Equal(en.Name, nl.Name);
            Assert.Equal(en.Technologies, nl.Technologies);
            Assert.Equal(en.Url, nl.Url);
            Assert.Equal(en.GitHub, nl.GitHub);
            Assert.Equal(en.Logo, nl.Logo);
            Assert.Equal(en.Icon, nl.Icon);
        }

        foreach (var (en, nl) in English.Links.Zip(Dutch.Links))
        {
            Assert.Equal(en.Label, nl.Label);
            Assert.Equal(en.Icon, nl.Icon);
            Assert.Equal(en.Url, nl.Url);
        }
    }

    [Fact]
    public void HowIWork_HasTheSameShapeInBothLanguages()
    {
        Assert.Equal(EnglishHow.Ai.Path, DutchHow.Ai.Path);
        Assert.Equal(EnglishHow.Ai.Icon, DutchHow.Ai.Icon);
        Assert.Equal(EnglishHow.Ethos.Path, DutchHow.Ethos.Path);
        Assert.Equal(EnglishHow.Ethos.Icon, DutchHow.Ethos.Icon);

        foreach (var (en, nl) in new[] { (EnglishHow.Ai, DutchHow.Ai), (EnglishHow.Ethos, DutchHow.Ethos) })
        {
            Assert.Equal(en.About.Count, nl.About.Count);
            Assert.Equal(en.Groups.Count, nl.Groups.Count);
            foreach (var (enGroup, nlGroup) in en.Groups.Zip(nl.Groups))
            {
                Assert.Equal(enGroup.Items.Count, nlGroup.Items.Count);
            }
        }
    }

    [Fact]
    public void HardwareStory_HasTheSameShapeInBothLanguages()
    {
        var english = HardwareStory.For(Language.English);
        var dutch = HardwareStory.For(Language.Dutch);

        Assert.Equal(english.About.Count, dutch.About.Count);
        Assert.Equal(english.Now.Count, dutch.Now.Count);
        Assert.Equal(english.Efficiency.Count, dutch.Efficiency.Count);
        Assert.Equal(english.Timelines.Select(timeline => timeline.Entries.Count), dutch.Timelines.Select(timeline => timeline.Entries.Count));

        foreach (var (en, nl) in english.Timelines.SelectMany(timeline => timeline.Entries).Zip(dutch.Timelines.SelectMany(timeline => timeline.Entries)))
        {
            Assert.Equal(en.Parts.Count, nl.Parts.Count);
            Assert.Equal(
                en.Photos.Select(photo => (photo.File, photo.Width, photo.Height)),
                nl.Photos.Select(photo => (photo.File, photo.Width, photo.Height)));
        }
    }

    [Fact]
    public void AppPages_HaveTheSameShapeInBothLanguages()
    {
        Assert.Equal(EnglishApps.All.Select(app => app.Slug), DutchApps.All.Select(app => app.Slug));

        foreach (var (en, nl) in EnglishApps.All.Zip(DutchApps.All))
        {
            Assert.Equal(en.Name, nl.Name);
            Assert.Equal(en.GitHub, nl.GitHub);
            Assert.Equal(en.Release, nl.Release);
            Assert.Equal(en.Logo, nl.Logo);
            Assert.Equal(en.Icon, nl.Icon);
            Assert.Equal(en.Facts.Count, nl.Facts.Count);
            Assert.Equal(en.Features.Count, nl.Features.Count);
            Assert.Equal(en.How.Count, nl.How.Count);
            Assert.Equal(en.Example is not null, nl.Example is not null);
            Assert.Equal(en.PictureNote is not null, nl.PictureNote is not null);
            if (en.Example is not null && nl.Example is not null)
            {
                Assert.Equal(en.Example.Command, nl.Example.Command);
            }

            foreach (var (enFeature, nlFeature) in en.Features.Zip(nl.Features))
            {
                Assert.Equal(enFeature.Pictures.Count, nlFeature.Pictures.Count);
                foreach (var (enPicture, nlPicture) in enFeature.Pictures.Zip(nlFeature.Pictures))
                {
                    Assert.Equal(enPicture.Width, nlPicture.Width);
                    Assert.Equal(enPicture.Height, nlPicture.Height);
                    // NetWorth has its own pictures per language, in nl/; the rest are shared.
                    Assert.True(enPicture.File == nlPicture.File || nlPicture.File == "nl/" + enPicture.File,
                        $"{en.Slug}: {enPicture.File} and {nlPicture.File} are not the same picture.");
                }
            }
        }
    }
}
