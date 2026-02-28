function FindProxyForURL(url, host) {
    var blockedSites = [
        "pornhub.com",
        "xvideos.com",
        "xnxx.com",
        "redtube.com",
        "youporn.com",
        "reddit.com/r/nsfw",
        "4chan.org",
        "8chan",
        "liveleak.com",
        "bestgore.com",
        "rotten.com",
        "gambling.com",
        "casino.com",
        "youtube.com",
        "www.pornhub.com",
        "www.xvideos.com",
        "www.xnxx.com",
        "www.youtube.com",
        "youtube.co.za",
        "www.youtube.co.za"
    ];

    host = host.toLowerCase();
    for (var i = 0; i < blockedSites.length; i++) {
        if (host === blockedSites[i] || host.endsWith('.' + blockedSites[i])) {
            return "PROXY 127.0.0.1:8888";
        }
    }
    return "DIRECT";
}