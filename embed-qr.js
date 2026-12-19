import { readFileSync, writeFileSync } from 'node:fs'

const png = readFileSync('docs/ozon-sbp.png')
writeFileSync('frontend/qr.generated.ts', "export default 'data:image/png;base64," + png.toString('base64') + "'\n")
