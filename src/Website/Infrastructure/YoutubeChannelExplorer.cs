using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;
using Website.Services;

namespace Website.Infrastructure
{
    /// <summary>
    /// register as singleton
    /// </summary>
    public class NLChannelExplorer : IYoutubeChannelExplorer
    {
        private readonly BaseClientService.Initializer _youtube;
        private readonly YouTubeService _youTubeService;
        private readonly IConfiguration _config;
        private readonly string _channelId;

        public NLChannelExplorer(IConfiguration config)
        {
            _config = config;
            _channelId = config["NorthernlionChannelId"] ?? throw new NullReferenceException("config does not have 'NorthernlionChannelId' set");

            _youtube = new BaseClientService.Initializer()
                {
                    ApiKey = _config["GoogleApiKey"],
                    ApplicationName = "The Northernlion Database"
                };

            _youTubeService = new YouTubeService(_youtube);

        }

        public async Task<SearchListResponse> IsaacVideos(DateTimeOffset start, DateTimeOffset? end = null)
        {
            var search = _youTubeService.Search.List("snippet");
            search.ChannelId = _channelId;
            search.Q = "isaac";
            search.PublishedAfterDateTimeOffset = start;
            search.PublishedBeforeDateTimeOffset = end;

            var result = await search.ExecuteAsync();

            return result;
        }
    }
}
