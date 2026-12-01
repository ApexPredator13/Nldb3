using Google.Apis.YouTube.v3.Data;
using System;
using System.Threading.Tasks;

namespace Website.Services
{
    public interface IYoutubeChannelExplorer
    {
        Task<SearchListResponse> IsaacVideos(DateTimeOffset start, DateTimeOffset? end = null);
    }
}
