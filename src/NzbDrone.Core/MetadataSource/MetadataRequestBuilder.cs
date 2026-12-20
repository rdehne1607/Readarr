using System;
using NzbDrone.Common.Cloud;
using NzbDrone.Common.Extensions;
using NzbDrone.Common.Http;
using NzbDrone.Core.Configuration;

namespace NzbDrone.Core.MetadataSource
{
    public interface IMetadataRequestBuilder
    {
        IHttpRequestBuilderFactory GetRequestBuilder();
    }

    public class MetadataRequestBuilder : IMetadataRequestBuilder
    {
        private readonly IConfigService _configService;

        private readonly IReadarrCloudRequestBuilder _defaultRequestFactory;

        public MetadataRequestBuilder(IConfigService configService, IReadarrCloudRequestBuilder defaultRequestBuilder)
        {
            _configService = configService;
            _defaultRequestFactory = defaultRequestBuilder;
        }

        public IHttpRequestBuilderFactory GetRequestBuilder()
        {
            var source = _configService.MetadataSource;
            if (string.IsNullOrWhiteSpace(source))
            {
                source = Environment.GetEnvironmentVariable("READARR_METADATA_URL");
            }

            source = source?.Trim().TrimEnd('/');
            if (!string.IsNullOrWhiteSpace(source) &&
                (!Uri.TryCreate(source, UriKind.Absolute, out var uri) ||
                 (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
                 uri.UserInfo.Length != 0 || uri.Query.Length != 0 || uri.Fragment.Length != 0))
            {
                throw new InvalidOperationException("Use an HTTP or HTTPS metadata base URL without credentials, query or fragment.");
            }

            if (source.IsNotNullOrWhiteSpace())
            {
                return new HttpRequestBuilder(source + "/{route}").KeepAlive().CreateFactory();
            }
            else
            {
                return _defaultRequestFactory.Metadata;
            }
        }
    }
}
