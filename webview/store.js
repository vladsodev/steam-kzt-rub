const price = /^(?:₸|KZT)?\s*(\d{1,3}(?:[\s,.]\d{3})+|\d+)(?:[.,](\d{2}))?\s*(?:₸|KZT)?$/i
const marker = 'data-kzt-rub'
const format = new Intl.NumberFormat('ru-RU', {maximumFractionDigits: 0})

function amount(text) {
    if (!/₸|KZT/i.test(text)) return
    const match = text.trim().match(price)
    if (match) return Number(match[1].replace(/\D/g, '')) + Number(match[2] || 0)/100
}

export default async function main() {
    if (location.origin !== 'https://store.steampowered.com') return
    if (document.readyState === 'loading')
        await new Promise(resolve => document.addEventListener('DOMContentLoaded', resolve, {once:true}))
    if (document.getElementById('kzt-rub-style')) return
    const style = document.createElement('style')
    style.id = 'kzt-rub-style'
    style.textContent = '[data-kzt-rub]::after{content:attr(data-kzt-rub);display:inline-block;margin-left:5px;color:#a4d8ff;font-size:.88em;white-space:nowrap;pointer-events:none}'
    document.head.append(style)

    let rate = 0
    function update(el) {
        const value = el.childElementCount === 0 && !el.closest('s,del,strike,script,style,textarea,[contenteditable],.discount_original_price,.discount_aria_label')
            ? amount(el.textContent) : undefined
        if (value > 0 && rate) el.setAttribute(marker, '≈ ' + format.format(value * rate) + ' ₽')
        else if (el.hasAttribute(marker)) el.removeAttribute(marker)
    }
    function scan(root) {
        update(root)
        for (const el of root.querySelectorAll('*')) update(el)
    }
    const observer = new MutationObserver(records => {
        for (const change of records) {
            const parent = change.target.nodeType === 1 ? change.target : change.target.parentElement
            if (parent) update(parent)
            for (const node of change.addedNodes) if (node.nodeType === 1) scan(node)
        }
    })
    async function refresh() {
        try {
            const result = await backend.getKztRate()
            const next = Number(result.split('|')[1])
            if (Number.isFinite(next) && next > 0 && next !== rate) {
                rate = next
                scan(document.body)
                observer.observe(document.body, {subtree:true, childList:true, characterData:true})
            }
        } catch (error) { console.warn('KZT/RUB', error) }
        setTimeout(refresh, rate ? 3600000 : 300000)
    }
    await refresh()
}
