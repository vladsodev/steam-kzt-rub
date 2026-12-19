import test from 'node:test'
import assert from 'node:assert/strict'
import {readFileSync} from 'node:fs'
import {JSDOM} from 'jsdom'
import main from './webview/store.js'

test('Steam search, discounts and dynamic prices', async t => {
    const {window} = new JSDOM(readFileSync('fixture.html','utf8'), {url:'https://store.steampowered.com/search/'})
    for (const key of ['location','document','MutationObserver']) globalThis[key] = window[key]
    globalThis.backend = {getKztRate: async () => '01.01.2026|0.18'}
    t.mock.method(globalThis,'setTimeout',()=>0)
    await main()
    await main()
    const label = el => el.getAttribute('data-kzt-rub')
    const final = document.querySelector('.discount_final_price')
    assert.equal(label(final),'≈ 972 ₽')
    assert.equal(label(document.querySelector('.discount_original_price')),null)
    assert.equal(final.textContent,'5 399,00₸')
    final.firstChild.data = '1000 KZT'
    await Promise.resolve()
    assert.equal(label(final),'≈ 180 ₽')
    final.textContent = '500 ₽'
    const added = document.createElement('div')
    added.textContent = '₸ 1,500.00'
    document.body.append(added)
    await Promise.resolve()
    assert.equal(label(final),null)
    assert.equal(label(added),'≈ 270 ₽')
    window.close()
})
