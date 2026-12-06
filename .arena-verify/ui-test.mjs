import { chromium } from 'playwright-core';

const baseUrl = process.env.BASE_URL || 'http://127.0.0.1:5080';
const num = s => s.replace(/[^0-9-]/g, '');
const executablePath = process.env.CHROME_PATH;
let passed = 0;
let failed = 0;

function check(cond, name) {
    if (cond) {
        passed++;
        console.log(`PASS: ${name}`);
    } else {
        failed++;
        console.log(`FAIL: ${name}`);
    }
}

const browser = await chromium.launch({
    executablePath,
    headless: true,
    args: ['--no-sandbox', '--disable-dev-shm-usage']
});
const context = await browser.newContext({ viewport: { width: 1280, height: 900 }, acceptDownloads: true });
const page = await context.newPage();
const consoleErrors = [];
page.on('console', msg => { if (msg.type() === 'error') consoleErrors.push(msg.text()); });
page.on('pageerror', err => consoleErrors.push(String(err)));
page.on('dialog', d => d.accept());

try {
    await page.goto(baseUrl, { waitUntil: 'domcontentloaded' });
    await page.waitForSelector('.setup', { timeout: 90000 });
    check(await page.locator('.mode-options').isVisible(), 'Kurulumda oyun modu secici gorunur');

    // --- Yıldırım (2 tur) ---
    await page.getByRole('radio', { name: 'Yıldırım' }).click();
    await page.getByLabel('Serbest tur sayısı').fill('2');
    await page.getByLabel('Serbest tur sayısı').blur();
    check(await page.locator('.mode-option.active').innerText() === 'Yıldırım', 'Yıldırım secildi');

    await page.getByPlaceholder('Oyuncu adı').fill('Bankaci');
    await page.getByRole('button', { name: 'Ekle', exact: true }).click();
    await page.getByPlaceholder('Oyuncu adı').fill('Ayse');
    await page.getByRole('button', { name: 'Ekle', exact: true }).click();
    check(await page.locator('.setup-player .banker-badge').count() === 1, 'Ilk oyuncu bankaci/tur sayaci rozeti aldi');

    await page.getByRole('button', { name: /Oturumu Başlat/ }).click();
    await page.waitForSelector('.mode-strip');
    check((await page.locator('.mode-strip-title').innerText()).includes('Tur 1 / 2'), 'Yildirim Tur 1 / 2 ile acildi');
    check((await page.locator('.players-strip .net-worth').allInnerTexts()).every(t => num(t).includes('1500')), 'Ust seritte canli net servet 1.500 TL');

    const banker = page.locator('.player-panel').filter({ has: page.locator('.pass-start-btn.primary') });
    const ayse = page.locator('.player-panel').nth(1);
    check(await ayse.locator('input.name-input').inputValue() === 'Ayse', 'Ikinci oyuncu karti Ayse');

    check((await banker.locator('.pass-start-btn').innerText()).includes('Turu İlerlet'), 'Bankaci gecis butonu Turu Ilerlet diyor');
    await ayse.locator('.pass-start-btn').click();
    check((await page.locator('.mode-strip-title').innerText()).includes('Tur 1 / 2'), 'Ayse gecisi turu ilerletmedi');

    await banker.locator('.pass-start-btn').click();
    check((await page.locator('.mode-strip-title').innerText()).includes('Tur 2 / 2'), 'Bankaci gecisi Tur 2 / 2 yapti');
    check((await page.locator('.mode-strip-note').innerText()).includes('Son tur!'), 'Son tur seridi gorundu');
    check((await banker.locator('.pass-start-btn').innerText()).includes('Turu Bitir'), 'Son turda buton Turu Bitir diyor');

    await page.getByRole('button', { name: /Geçişi Geri Al/ }).click();
    check((await page.locator('.mode-strip-title').innerText()).includes('Tur 1 / 2'), 'Gecisi Geri Al turu 1 e dusurdu');
    check(num(await banker.locator('.big-balance').innerText()).includes('1.500'.replace('.', '')), 'Gecisi Geri Al +200 TL yi geri aldi');

    await banker.locator('.pass-start-btn').click();
    await ayse.getByRole('button', { name: '+500', exact: true }).click();
    check(num(await ayse.locator('.net-worth').innerText()).includes('2.000'.replace('.', '')), 'Oyuncu kartinda net servet guncellendi');

    await banker.locator('.pass-start-btn').click();
    await page.waitForSelector('.overlay .wealth-table');
    check((await page.locator('.overlay h2').innerText()).includes('Kazanan: Ayse'), 'Bitis modalinda kazanan Ayse');
    check(await banker.locator('.pass-start-btn').isDisabled(), 'Bitis modalinda oyun islemleri kilitli');
    check(num(await page.locator('.overlay .wealth-table tr.winner td.net').innerText()).includes('2.000'.replace('.', '')), 'Seffaf dokum net serveti 2.000 TL gosteriyor');

    await page.locator('.overlay').getByRole('button', { name: /Son Geçişi Geri Al/ }).click();
    check(await page.locator('.overlay').count() === 0, 'Modaldan Son Gecisi Geri Al modali kapatir');
    check(num(await banker.locator('.big-balance').innerText()).includes('1.700'.replace('.', '')), 'Son gecis geri alininca bankaci 1.700 TL');

    await banker.locator('.pass-start-btn').click();
    await page.waitForSelector('.overlay .wealth-table');
    const downloadPromise = page.waitForEvent('download');
    await page.getByRole('button', { name: /Tasfiye Et ve Oturumu Bitir/ }).click();
    const download = await downloadPromise;
    check(download.suggestedFilename().startsWith('tontikopoly-ani-'), 'Tasfiye sonrasi ani JSON indirildi');
    await page.waitForSelector('.setup');
    check((await page.locator('.message.ok').first().innerText()).includes('anı dosyası indirildi'), 'Kurulum ekraninda ani duyurusu cikti');

    await page.reload({ waitUntil: 'domcontentloaded' });
    await page.waitForSelector('.setup', { timeout: 90000 });

    // --- Miras (1.600 TL hedef, esitlik ve uzatma) ---
    await page.getByRole('radio', { name: 'Miras' }).click();
    await page.getByLabel('Serbest hedef servet').fill('1600');
    await page.getByLabel('Serbest hedef servet').blur();
    await page.getByRole('button', { name: /Oturumu Başlat/ }).click();
    await page.waitForSelector('.mode-strip');
    check(num(await page.locator('.mode-strip-title').innerText()).includes('1600'), 'Miras 1.600 TL hedefle acildi');
    check(await page.locator('.players-strip .wealth-bar').count() === 2, 'Ust seritte Miras ilerleme cubuklari var');

    await page.locator('.tab-btn').filter({ hasText: 'Geçmiş' }).click();
    await page.getByRole('button', { name: 'Detayı Aç' }).first().click();
    check((await page.locator('.memory-card').first().innerText()).includes('Yıldırım'), 'Ani kartinda mod rozeti (Yildirim) gorunur');
    check(await page.locator('.memory-card .wealth-table').count() === 1, 'Ani detayinda servet dokum tablosu gorunur');
    check(num(await page.locator('.memory-card .wealth-table tr.winner td.net').innerText()).includes('2.000'.replace('.', '')), 'Ani detayinda kazanan net serveti 2.000 TL');
    await page.locator('.tab-btn').filter({ hasText: 'Oyuncular' }).click();

    const mBanker = page.locator('.player-panel').filter({ has: page.locator('.pass-start-btn.primary') });
    const mAyse = page.locator('.player-panel').nth(1);

    await mAyse.getByRole('button', { name: '+200', exact: true }).click();
    check((await page.locator('.mode-strip-note').innerText()).includes('Hedef aşıldı'), 'Miras hedef asildi seridi cikti');
    check(await page.locator('.overlay').count() === 0, 'Hedef asilinca oyun hemen bitmedi');

    await mAyse.locator('.pass-start-btn').click();
    check(await page.locator('.overlay').count() === 0, 'Bankaci disindaki gecis turu bitirmedi');

    await mBanker.locator('.pass-start-btn').click();
    await page.waitForSelector('.overlay .wealth-table');
    check((await page.locator('.overlay h2').innerText()).includes('Kazanan: Ayse'), 'Miras tur sonunda hedefi gecen Ayse kazandi');

    // Eşitlik -> 1 Tur Daha Devam
    await page.locator('.overlay').getByRole('button', { name: /Son Geçişi Geri Al/ }).click();
    await mBanker.getByRole('button', { name: '+200', exact: true }).click(); // Bankaci 1.700 + 200 gecis = 1.900, Ayse 1.900
    await mBanker.locator('.pass-start-btn').click();
    await page.waitForSelector('.overlay .wealth-table');
    check((await page.locator('.overlay h2').innerText()).includes('Eşitlik'), 'Miras tepede esitlik modali acildi');
    await page.getByRole('button', { name: '1 Tur Daha Devam' }).click();
    check(await page.locator('.overlay').count() === 0, 'Devam secilince modal kapandi');
    check((await page.locator('.mode-strip-title').innerText()).includes('Tur 2'), 'Uzatma Tur 2 olarak ilerledi');

    // Mobil gorunumde yatay tasma olmamali
    await page.setViewportSize({ width: 375, height: 800 });
    const overflow = await page.evaluate(() => document.documentElement.scrollWidth - window.innerWidth);
    check(overflow <= 1, `Mobil (375px) yatay tasma yok (fark=${overflow})`);

    const blazorErrorVisible = await page.locator('#blazor-error-ui').isVisible();
    check(!blazorErrorVisible, 'Blazor hata cubugu kapali');
    check(consoleErrors.length === 0, `Konsolda hata yok (${consoleErrors.join(' | ')})`);
} catch (err) {
    failed++;
    console.log(`FAIL: Beklenmeyen hata: ${err}`);
}

await browser.close();
console.log(`SONUÇ: ${passed} geçti, ${failed} başarısız`);
process.exit(failed === 0 ? 0 : 1);
