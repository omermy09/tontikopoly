import { chromium } from 'playwright-core';

const baseUrl = process.env.BASE_URL || 'http://127.0.0.1:5080';
let passed = 0;
let failed = 0;

function check(cond, name) {
    if (cond) { passed++; console.log(`PASS: ${name}`); }
    else { failed++; console.log(`FAIL: ${name}`); }
}

const browser = await chromium.launch({
    executablePath: process.env.CHROME_PATH,
    headless: true,
    args: ['--no-sandbox', '--disable-dev-shm-usage']
});
const context = await browser.newContext({ viewport: { width: 1440, height: 900 }, colorScheme: 'dark' });
const page = await context.newPage();
const consoleErrors = [];
page.on('pageerror', e => consoleErrors.push(String(e)));
page.on('dialog', d => d.accept());

const widths = [1920, 1440, 1280, 1152, 1080, 1024, 900, 768, 700, 390, 320];

async function pageNoOverflow(label) {
    const diff = await page.evaluate(() => document.documentElement.scrollWidth - window.innerWidth);
    check(diff <= 1, `${label}: sayfa yatay tasma yok (fark=${diff})`);
}

async function setupAudit(width) {
    await page.setViewportSize({ width, height: 900 });
    for (const mode of ['Klasik', 'Yıldırım', 'Miras']) {
        await page.getByRole('radio', { name: mode, exact: true }).click();
        await page.waitForTimeout(200);
        const res = await page.evaluate(() => {
            const opt = document.querySelector('.mode-option');
            const inactive = document.querySelector('.mode-option:not(.active)');
            const active = document.querySelector('.mode-option.active');
            const opts = document.querySelector('.mode-options');
            const panel = document.querySelector('.setup-panel');
            const cs = getComputedStyle(opt);
            const pr = panel.getBoundingClientRect();
            let overflowChild = null;
            for (const el of panel.querySelectorAll('*')) {
                const r = el.getBoundingClientRect();
                if (r.width > 0 && r.right > pr.right + 1) { overflowChild = el.className || el.tagName; break; }
            }
            const customInput = document.querySelector('.inline-field .text-input');
            return {
                display: getComputedStyle(opts).display,
                radius: cs.borderRadius,
                appearance: cs.appearance,
                activeBg: getComputedStyle(active).backgroundColor,
                inactiveBg: getComputedStyle(inactive).backgroundColor,
                customWidth: customInput ? customInput.getBoundingClientRect().width : 0,
                overflowChild,
                panelScroll: panel.scrollWidth - panel.clientWidth
            };
        });
        check(res.display === 'grid' && res.radius === '14px' && res.activeBg !== res.inactiveBg,
            `Kurulum ${width}px ${mode}: mod secici stilleri uygulandi (radius=${res.radius})`);
        check(!res.overflowChild && res.panelScroll <= 1,
            `Kurulum ${width}px ${mode}: panel icinde tasma yok (${res.overflowChild ?? 'temiz'})`);
        if (mode !== 'Klasik') {
            check(res.customWidth > 0 && res.customWidth <= 120,
                `Kurulum ${width}px ${mode}: serbest giris kompakt (${Math.round(res.customWidth)}px)`);
        }
    }
    await pageNoOverflow(`Kurulum ${width}px`);
}

async function addPlayers(names) {
    for (const name of names) {
        await page.getByPlaceholder('Oyuncu adı').fill(name);
        await page.getByRole('button', { name: 'Ekle', exact: true }).click();
    }
}

async function panelsAudit(width, label) {
    await page.setViewportSize({ width, height: 900 });
    const res = await page.evaluate(() => {
        const warnColor = getComputedStyle(document.documentElement).getPropertyValue('--warn').trim();
        const tmp = document.createElement('span');
        tmp.style.color = warnColor;
        document.body.appendChild(tmp);
        const expectedWarn = getComputedStyle(tmp).color;
        tmp.remove();

        const net = document.querySelector('.players-strip .net-worth');
        const badge = document.querySelector('.banker-badge');
        const netFont = net ? getComputedStyle(net).fontSize : null;
        const badgeColor = badge ? getComputedStyle(badge).color : null;

        const problems = [];
        for (const panel of document.querySelectorAll('.player-panel')) {
            if (panel.scrollWidth > panel.clientWidth + 1) {
                problems.push(`panel.scroll ${panel.scrollWidth}>${panel.clientWidth}`);
            }
            const pr = panel.getBoundingClientRect();
            for (const el of panel.querySelectorAll('button, input, label.btn, .quick-row, .action-grid, .player-panel-head')) {
                const r = el.getBoundingClientRect();
                if (r.width > 0 && r.right > pr.right + 1) {
                    problems.push(`${el.className}: sag=${Math.round(r.right - pr.right)}px`);
                }
            }
        }
        for (const card of document.querySelectorAll('.players-strip .player-card')) {
            if (card.scrollWidth > card.clientWidth + 1) {
                problems.push(`strip-card.scroll ${card.scrollWidth}>${card.clientWidth}`);
            }
        }
        const passWrap = getComputedStyle(document.querySelector('.pass-start-btn')).whiteSpace;
        return { netFont, badgeColor, expectedWarn, passWrap, problems };
    });
    check(res.netFont === '12.16px', `${label} ${width}px: net servet kucuk punto (${res.netFont})`);
    check(res.badgeColor === res.expectedWarn, `${label} ${width}px: bankaci rozeti kehribar (${res.badgeColor})`);
    check(res.passWrap === 'normal', `${label} ${width}px: gecis butonu metni sarilabilir (${res.passWrap})`);
    check(res.problems.length === 0, `${label} ${width}px: hicbir kart/buton tasmadi (${res.problems.slice(0, 3).join(', ') || 'temiz'})`);
    await pageNoOverflow(`${label} ${width}px`);
}

try {
    await page.goto(baseUrl, { waitUntil: 'domcontentloaded' });
    await page.waitForSelector('.setup', { timeout: 90000 });

    // 1) Kurulum ekranı tüm genişliklerde, her üç modda
    for (const w of widths) await setupAudit(w);

    // 2) Miras + 3 uzun isimli oyuncu (kullanıcının senaryosu: tam/yarım/mobil)
    await page.setViewportSize({ width: 1440, height: 900 });
    await page.getByRole('radio', { name: 'Miras', exact: true }).click();
    await addPlayers(['Ömer Faruk Kütahyalı', 'Bekir Said Uzunisimli', 'Said Aleksandropolisk']);
    await page.getByRole('button', { name: /Oturumu Başlat/ }).click();
    await page.waitForSelector('.player-panel');
    await page.locator('.player-panel').nth(0).getByRole('button', { name: 'Çıkış Kartı Ver' }).click();
    await page.locator('.player-panel').nth(1).getByRole('button', { name: "Kodes'e Gönder" }).click();
    for (const w of widths) await panelsAudit(w, 'Miras-3oyuncu');

    // 3) 6 oyuncu + Yıldırım (en kalabalık durum) — mevcut oturumu kapatıp yeniden kur
    await page.setViewportSize({ width: 1440, height: 900 });
    await page.getByRole('button', { name: 'Yeni Oturum' }).click();
    await page.waitForSelector('.setup');
    await page.getByRole('radio', { name: 'Yıldırım', exact: true }).click();
    await addPlayers(['Dört', 'Beş', 'Altıncı Oyuncu']);
    await page.getByRole('button', { name: /Oturumu Başlat/ }).click();
    await page.waitForSelector('.player-panel');
    for (const w of [1920, 1280, 1080, 768, 375]) await panelsAudit(w, 'Yildirim-6oyuncu');

    // 4) Emlak detay modalı + diğer sekmeler masaüstü ve tablette
    for (const w of [1280, 1080, 768]) {
        await page.setViewportSize({ width: w, height: 900 });
        await page.locator('.tab-btn').filter({ hasText: 'Emlak' }).click();
        await page.locator('.prop-button').first().click();
        await page.waitForSelector('.overlay .modal');
        await pageNoOverflow(`Emlak modal ${w}px`);
        await page.locator('.overlay').getByRole('button', { name: 'Kapat', exact: true }).click();
        await page.locator('.tab-btn').filter({ hasText: 'Kartlar' }).click();
        await pageNoOverflow(`Kartlar ${w}px`);
        await page.locator('.tab-btn').filter({ hasText: 'Günlük' }).click();
        await pageNoOverflow(`Gunluk ${w}px`);
    }

    check(consoleErrors.length === 0, `JS hatasi yok (${consoleErrors.join(' | ')})`);
} catch (e) {
    failed++;
    console.log(`FAIL: Beklenmeyen hata: ${e}`);
}

await browser.close();
console.log(`SONUÇ: ${passed} geçti, ${failed} başarısız`);
process.exit(failed === 0 ? 0 : 1);
