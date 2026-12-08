// Tontikopoly PWA servis çalışanı.
// Yayında deploy.yml (ve geçici doğrulama) tüm yayımlanan sıkıştırılmamış dosyaları
// PUBLISHED_PATHS listesine yazar ve BUILD_ID'yi içerik parmak iziyle değiştirir.
// Geliştirmede (dotnet run) liste boştur: kabuk kurulumda, _framework dosyaları ise
// ilk çevrimiçi açılışta fetch üzerinden önbelleğe dolar; ağ önceliklidir ki derleme
// yenilemeleri takılmasın. Tüm yollar registration.scope altına çözülür (/tontikopoly/).

const BUILD_ID = "__TONTIK_BUILD_ID__";
const IS_DEV_BUILD = BUILD_ID.indexOf("__") === 0;
const CACHE_PREFIX = "tontikopoly-";
const CACHE_NAME = CACHE_PREFIX + (IS_DEV_BUILD ? "dev" : BUILD_ID);

const SHELL_PATHS = [
    "index.html",
    "manifest.json",
    "favicon.png",
    "icon-192.png",
    "icon-512.png",
    "css/app.css"
];

const PUBLISHED_PATHS = [/* __TONTIK_PRECACHE__ */];
const PRECACHE_PATHS = [...new Set([...SHELL_PATHS, ...PUBLISHED_PATHS])];
const SKIPPED_FILES = new Set(["sw.js", "404.html"]);

function scopedUrl(relativePath) {
    return new URL(relativePath, self.registration.scope);
}

// app.css?v=<parmak-izi> gibi sorguları tek anahtarda topla; yalnızca kapsam içi GET saklanır.
function cacheKey(input) {
    const raw = typeof input === "string" ? input : (input instanceof URL ? input.href : input.url);
    const url = new URL(raw, self.registration.scope);
    url.search = "";
    url.hash = "";
    return url.href;
}

function isCacheable(response) {
    return Boolean(response && response.ok && (response.type === "basic" || response.type === "default"));
}

async function putResponse(cache, keyUrl, response) {
    if (!isCacheable(response))
        return false;

    await cache.put(cacheKey(keyUrl), response.clone());
    return true;
}

async function precacheAll(cache) {
    let cursor = 0;
    let shellReady = false;
    let cached = 0;

    async function cacheOne(relativePath) {
        if (SKIPPED_FILES.has(relativePath) || relativePath.endsWith(".br") || relativePath.endsWith(".gz"))
            return;

        const url = scopedUrl(relativePath);
        if (url.origin !== self.location.origin)
            return;

        try {
            const response = await fetch(url.href);
            if (await putResponse(cache, url, response)) {
                cached++;
                if (relativePath === "index.html") {
                    // Kök kapsam (/tontikopoly/) ve /tontikopoly/index.html aynı kabuğu göstersin.
                    await putResponse(cache, scopedUrl("./"), response);
                    shellReady = true;
                }
            }
        } catch {
            // Tek bir isteğin ağ hatası tüm kurulumu düşürmesin; kabuk şartı aşağıda denetlenir.
        }
    }

    const workers = Array.from({ length: 6 }, async () => {
        while (cursor < PRECACHE_PATHS.length) {
            const path = PRECACHE_PATHS[cursor++];
            await cacheOne(path);
        }
    });

    await Promise.all(workers);
    if (!shellReady)
        throw new Error("Tontikopoly kabuğu (index.html) önbelleğe alınamadı.");

    return cached;
}

self.addEventListener("install", event => {
    event.waitUntil((async () => {
        const cache = await caches.open(CACHE_NAME);
        await precacheAll(cache);
        await self.skipWaiting();
    })());
});

self.addEventListener("activate", event => {
    event.waitUntil((async () => {
        const names = await caches.keys();
        await Promise.all(names
            .filter(name => name.startsWith(CACHE_PREFIX) && name !== CACHE_NAME)
            .map(name => caches.delete(name)));
        await self.clients.claim();
    })());
});

async function handleNavigation(request, cache) {
    try {
        const fresh = await fetch(request);
        if (isCacheable(fresh)) {
            await putResponse(cache, scopedUrl("index.html"), fresh);
            await putResponse(cache, scopedUrl("./"), fresh);
        }
        return fresh;
    } catch {
        const fallback = (await cache.match(cacheKey(scopedUrl("index.html")))) ||
            (await cache.match(cacheKey(scopedUrl("./"))));
        if (fallback)
            return fallback;
        throw new Error("Çevrimdışı kabuk bulunamadı.");
    }
}

async function handleAsset(request, cache) {
    const key = cacheKey(request);

    if (!IS_DEV_BUILD) {
        const hit = await cache.match(key);
        if (hit)
            return hit;
    }

    try {
        const fresh = await fetch(request);
        const url = new URL(request.url);
        if (!url.href.endsWith("/sw.js"))
            await putResponse(cache, url, fresh);
        return fresh;
    } catch (error) {
        const hit = await cache.match(key);
        if (hit)
            return hit;
        throw error;
    }
}

self.addEventListener("fetch", event => {
    const request = event.request;
    if (request.method !== "GET" || request.headers.has("range"))
        return;

    const url = new URL(request.url);
    if (url.origin !== self.location.origin || !url.href.startsWith(self.registration.scope))
        return;

    event.respondWith((async () => {
        const cache = await caches.open(CACHE_NAME);
        return request.mode === "navigate"
            ? handleNavigation(request, cache)
            : handleAsset(request, cache);
    })());
});
