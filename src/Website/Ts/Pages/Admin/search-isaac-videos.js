import { AdminLink } from "./_admin-link-creator";
import { FormHelper } from "../../Framework/forms";
import { Div, form, h1, Html, t, attr, event, cl, input, formButton, div, id, button, p, a, href, P } from "../../Framework/renderer";
import { get, postResponse } from "../../Framework/http";
import { registerPage } from "../../Framework/router";

function SearchIsaacVideos() {
    this.formHelper = new FormHelper();
    this.link = new AdminLink();
}

SearchIsaacVideos.prototype = {

    /** renders the page */
    renderPage: function () {
        new Html([
            Div(
                h1(
                    t('Search Northernlion Youtube Channel')
                ),
                button(
                    t('search'),
                    event('click', this.executeSearch)
                ),
                div(
                    id('search-results'),
                    t('search results...')
                )
            )
        ])
    },

    executeSearch: function() {
        get('/Admin/search_isaac_videos').then(x => {
            for (var i = 0; i < x.items.length; ++i) {

                var title = x.items[i].snippet.title
                var videoId = x.items[i].id.videoId

                // replaces escaped characters like '&#39'
                var tempTextarea = document.createElement('textarea');
                tempTextarea.innerHTML = title;
                new Html([
                    P(
                        a(
                            t(tempTextarea.value),
                            href('https://www.youtube.com/watch?v=' + videoId),
                            attr({ target: '_blank' })
                        )
                    )
                ], 'search-results', true, i == 0)
            }
        })
    }
}
function registerSearchIsaacVideos() {
    registerPage(SearchIsaacVideos, 'Search Isaac Videos', ['Admin', 'SearchIsaacVideos'])
}


export {
    registerSearchIsaacVideos,
    SearchIsaacVideos
}