import { definePlugin, Field, DialogButton, ConfirmModal, showModal } from 'millennium'
import { useState, useEffect } from 'react'
import qr from './qr.generated'

function showSupport(event) {
    showModal(
        <ConfirmModal strTitle="Поддержать автора" bAlertDialog strOKButtonText="Закрыть">
            <div style={{textAlign: 'center', color: '#dce3eb', lineHeight: 1.45}}>
                <div>Отсканируйте QR-код телефоном</div>
                <img src={qr} alt="QR-код Озон Банка для перевода через СБП"
                     style={{display: 'block', width: 'min(300px, 42vh, 85%)', height: 'auto',
                             padding: 22, margin: '16px auto', background: 'white', borderRadius: 8}} />
                <strong>СБП · Озон Банк</strong>
                <div style={{fontSize: 14, marginTop: 6, color: '#acb9c8'}}>
                    Поддержка добровольная. Все функции бесплатны.
                </div>
            </div>
        </ConfirmModal>,
        event.currentTarget.ownerDocument.defaultView,
        { bNeverPopOut: true }
    )
}

function Settings() {
    const [label, setLabel] = useState('Загружаем курс ЦБ РФ…')
    useEffect(() => {
        backend.getKztRate().then(result => {
            const [date, rate] = result.split('|')
            setLabel(rate ? '100 ₸ ≈ ' + (Number(rate)*100).toLocaleString('ru-RU') + ' ₽ · ЦБ РФ на ' + date : 'Курс ЦБ РФ недоступен')
        }).catch(() => setLabel('Не удалось получить курс'))
    }, [])
    return <div>
        <Field label={label} />
        <DialogButton onClick={showSupport} style={{width: 'auto', marginTop: 12, padding: '0 24px'}}>
            Поддержать автора
        </DialogButton>
    </div>
}

export default definePlugin(() => ({
    title: 'Тенге в рублях',
    icon: <span>₽</span>,
    content: <Settings />
}))
