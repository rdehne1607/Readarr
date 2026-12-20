using FluentAssertions;
using NUnit.Framework;
using NzbDrone.Common.Cloud;
using NzbDrone.Common.Http;
using NzbDrone.Core.Configuration;
using NzbDrone.Core.MetadataSource;
using NzbDrone.Core.Test.Framework;

namespace NzbDrone.Core.Test.MetadataSource
{
    [TestFixture]
    public class MetadataRequestBuilderFixture : CoreTest<MetadataRequestBuilder>
    {
        [SetUp]
        public void Setup()
        {
            Mocker.GetMock<IConfigService>()
                .Setup(s => s.MetadataSource)
                .Returns("");

            Mocker.GetMock<IReadarrCloudRequestBuilder>()
                .Setup(s => s.Metadata)
                .Returns(new HttpRequestBuilder("https://api.bookinfo.club/v1/{route}").CreateFactory());
        }

        [TestCase("http://rreading-glasses:8788/", "http://rreading-glasses:8788/author/123")]
        [TestCase("https://example.org/metadata///", "https://example.org/metadata/author/123")]
        public void should_use_self_hosted_api_root(string source, string expected)
        {
            Mocker.GetMock<IConfigService>().Setup(s => s.MetadataSource).Returns(source);
            Subject.GetRequestBuilder().Create().SetSegment("route", "author/123").Build().Url.ToString().Should().Be(expected);
        }

        [TestCase("file:///tmp/metadata")]
        [TestCase("https://user:password@example.org")]
        [TestCase("https://example.org?q=secret")]
        public void should_reject_invalid_metadata_bases(string source)
        {
            Mocker.GetMock<IConfigService>().Setup(s => s.MetadataSource).Returns(source);
            Assert.Throws<System.InvalidOperationException>(() => Subject.GetRequestBuilder());
        }

        private void WithCustomProvider()
        {
            Mocker.GetMock<IConfigService>()
                .Setup(s => s.MetadataSource)
                .Returns("http://api.readarr.com/api/testing/");
        }

        [TestCase]
        public void should_use_user_definied_if_not_blank()
        {
            WithCustomProvider();

            var details = Subject.GetRequestBuilder().Create();

            details.BaseUrl.ToString().Should().Contain("testing");
        }

        [TestCase]
        public void should_use_default_if_config_blank()
        {
            var details = Subject.GetRequestBuilder().Create();

            details.BaseUrl.ToString().Should().Contain("bookinfo.club/v1");
        }
    }
}
